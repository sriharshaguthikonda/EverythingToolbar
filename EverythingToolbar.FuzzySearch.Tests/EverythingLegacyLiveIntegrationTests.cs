using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Search;
using EverythingToolbar.Platform.Search;
using Xunit;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Explicit live acceptance of the SDK2 EverythingIpcClient against the installed Everything
    /// Beta. This returns without touching Everything unless LIVE_EVERYTHING_LEGACY=1 is set.
    /// </summary>
    [Trait("Category", "LiveEverythingLegacy")]
    public sealed class EverythingLegacyLiveIntegrationTests
    {
        private const int PageSize = 256;
        private readonly ITestOutputHelper _output;

        public EverythingLegacyLiveIntegrationTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public void LiveLegacyClient_CountRangeSortAndQueryFlags()
        {
            if (
                !string.Equals(
                    Environment.GetEnvironmentVariable("LIVE_EVERYTHING_LEGACY"),
                    "1",
                    StringComparison.Ordinal
                )
            )
            {
                _output.WriteLine(
                    "Not run: set LIVE_EVERYTHING_LEGACY=1 to query the installed Everything Beta through SDK2."
                );
                return;
            }

            var betaExePath = ValidateInstalledBetaEndpoint();
            var client = new EverythingIpcClient();
            Version endpointApplicationVersion;
            try
            {
                // The SDK2 API reports the connected Everything application version. The
                // executable's own file version is validated separately above.
                endpointApplicationVersion = client.GetEverythingVersion();
            }
            catch (Exception exception)
                when (exception is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException)
            {
                throw new XunitException(
                    $"The SDK2 Everything64.dll client could not query the installed Beta at '{betaExePath}': {exception.Message}"
                );
            }

            Assert.True(
                endpointApplicationVersion.Major == 1 && endpointApplicationVersion.Minor == 5,
                $"The SDK2 endpoint reported application version {endpointApplicationVersion}; expected the installed 1.5 Beta at '{betaExePath}'."
            );
            _output.WriteLine($"SDK2 endpoint application version: {endpointApplicationVersion}");

            var testDir = Path.Combine(
                Path.GetTempPath(),
                "everythingtoolbar-legacy-sdk2-" + Guid.NewGuid().ToString("N")
            );
            Directory.CreateDirectory(testDir);
            try
            {
                var nonce = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
                var caseToken = "LegacyCase" + nonce;
                var wholeWordToken = "LegacyWhole" + nonce;
                var pathToken = "LegacyPath" + nonce;
                var fixtureFiles = new (string RelativePath, int Size)[]
                {
                    (caseToken + "-UPPER.txt", 1),
                    (caseToken.ToLowerInvariant() + "-lower.txt", 2),
                    (wholeWordToken + ".txt", 3),
                    ("prefix" + wholeWordToken + "suffix.txt", 4),
                    ("RegexProbe" + nonce + ".txt", 5),
                    (Path.Combine(pathToken, "PathOnly.txt"), 6),
                };

                foreach (var (relativePath, size) in fixtureFiles)
                {
                    var fullPath = Path.Combine(testDir, relativePath);
                    Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
                    File.WriteAllText(fullPath, new string('x', size));
                }

                var expectedPaths = fixtureFiles
                    .Select(fixture => Path.GetFullPath(Path.Combine(testDir, fixture.RelativePath)))
                    .ToArray();
                var scopedText = $"file: path:\"{testDir}\" ext:txt";
                var scopedQuery = Query(scopedText, SortBy.Name);
                var indexedCount = 0;
                var indexed = WaitFor(
                    () =>
                    {
                        indexedCount = client.QueryCountSync(scopedQuery, PageSize, CancellationToken.None);
                        return indexedCount >= expectedPaths.Length;
                    },
                    TimeSpan.FromSeconds(30)
                );
                Assert.True(
                    indexed,
                    $"Everything Beta did not index the SDK2 fixtures within 30 seconds: {indexedCount}/{expectedPaths.Length} files."
                );
                Assert.Equal(expectedPaths.Length, indexedCount);

                var range = client.QueryRangeSync(scopedQuery, 0, PageSize, CancellationToken.None);
                Assert.Equal(expectedPaths.Length, range.Count);
                Assert.Equal(
                    expectedPaths.OrderBy(path => path, StringComparer.OrdinalIgnoreCase).ToArray(),
                    range
                        .Select(result => Path.GetFullPath(result.FullPathAndFileName))
                        .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                        .ToArray(),
                    StringComparer.OrdinalIgnoreCase
                );
                Assert.All(
                    range,
                    result => Assert.True(result.IsFile, $"Expected file result, got '{result.FullPathAndFileName}'.")
                );
                foreach (var fixture in fixtureFiles)
                {
                    var expectedPath = Path.GetFullPath(Path.Combine(testDir, fixture.RelativePath));
                    var result = Assert.Single(
                        range,
                        item =>
                            string.Equals(
                                Path.GetFullPath(item.FullPathAndFileName),
                                expectedPath,
                                StringComparison.OrdinalIgnoreCase
                            )
                    );
                    Assert.Equal(fixture.Size, result.FileSize);
                }
                _output.WriteLine(
                    $"SDK2 indexed {range.Count} fixture files and returned their exact paths and sizes."
                );

                var fallbackPipeClient = new EverythingPipeClient();
                fallbackPipeClient.SetInstanceName("EverythingToolbarMissing-" + Guid.NewGuid().ToString("N"));
                Assert.False(
                    fallbackPipeClient.TryConnect(),
                    "The deliberately nonexistent SDK3 instance unexpectedly accepted a connection."
                );

                var router = new EverythingClientRouter(fallbackPipeClient, new EverythingIpcClient());
                var routerCount = router.QueryCountSync(scopedQuery, PageSize, CancellationToken.None);
                Assert.False(
                    router.IsPipeClientActive,
                    "The router should select its default SDK2 client after SDK3 cannot resolve the missing instance."
                );
                Assert.Equal(expectedPaths.Length, routerCount);

                var routerRange = router.QueryRangeSync(scopedQuery, 0, PageSize, CancellationToken.None);
                Assert.Equal(
                    expectedPaths.OrderBy(path => path, StringComparer.OrdinalIgnoreCase).ToArray(),
                    routerRange
                        .Select(result => Path.GetFullPath(result.FullPathAndFileName))
                        .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                        .ToArray(),
                    StringComparer.OrdinalIgnoreCase
                );
                _output.WriteLine(
                    "The router rejected the missing SDK3 instance and returned fixture results through SDK2."
                );

                var expectedBySize = fixtureFiles
                    .OrderBy(fixture => fixture.Size)
                    .Select(fixture => Path.GetFullPath(Path.Combine(testDir, fixture.RelativePath)))
                    .ToArray();
                var ascendingQuery = Query(scopedText, SortBy.Size);
                Assert.Equal(
                    expectedPaths.Length,
                    client.QueryCountSync(ascendingQuery, PageSize, CancellationToken.None)
                );
                var ascending = client.QueryRangeSync(ascendingQuery, 0, PageSize, CancellationToken.None);
                Assert.Equal(
                    expectedBySize,
                    ascending.Select(result => Path.GetFullPath(result.FullPathAndFileName)).ToArray(),
                    StringComparer.OrdinalIgnoreCase
                );

                var descendingQuery = Query(scopedText, SortBy.Size, descending: true);
                Assert.Equal(
                    expectedPaths.Length,
                    client.QueryCountSync(descendingQuery, PageSize, CancellationToken.None)
                );
                var descending = client.QueryRangeSync(descendingQuery, 0, PageSize, CancellationToken.None);
                Assert.Equal(
                    expectedBySize.Reverse().ToArray(),
                    descending.Select(result => Path.GetFullPath(result.FullPathAndFileName)).ToArray(),
                    StringComparer.OrdinalIgnoreCase
                );

                Assert.Equal(2, client.QueryCountSync(Query("file: " + caseToken), PageSize, CancellationToken.None));
                Assert.Equal(
                    1,
                    client.QueryCountSync(
                        Query("file: " + caseToken, matchCase: true),
                        PageSize,
                        CancellationToken.None
                    )
                );

                Assert.Equal(
                    2,
                    client.QueryCountSync(Query("file: " + wholeWordToken), PageSize, CancellationToken.None)
                );
                Assert.Equal(
                    1,
                    client.QueryCountSync(
                        Query("file: " + wholeWordToken, matchWholeWord: true),
                        PageSize,
                        CancellationToken.None
                    )
                );

                Assert.Equal(0, client.QueryCountSync(Query("file: " + pathToken), PageSize, CancellationToken.None));
                Assert.Equal(
                    1,
                    client.QueryCountSync(
                        Query("file: " + pathToken, matchPath: true),
                        PageSize,
                        CancellationToken.None
                    )
                );

                var regex = "^RegexProbe" + nonce + @"\.txt$";
                Assert.Equal(
                    1,
                    client.QueryCountSync(
                        Query(regex, matchCase: true, useRegex: true),
                        PageSize,
                        CancellationToken.None
                    )
                );
                _output.WriteLine("SDK2 case, whole-word, path, and regex flags returned the expected counts.");
            }
            finally
            {
                Directory.Delete(testDir, recursive: true);
            }
        }

        private static string ValidateInstalledBetaEndpoint()
        {
            var expectedExePath = Path.GetFullPath(
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    "Everything",
                    "Everything.exe"
                )
            );
            Assert.True(
                File.Exists(expectedExePath),
                $"The intended Everything Beta executable was not found at '{expectedExePath}'."
            );

            var fileVersion = FileVersionInfo.GetVersionInfo(expectedExePath);
            var productVersion = fileVersion.ProductVersion ?? fileVersion.FileVersion ?? "unknown";
            Assert.True(
                fileVersion.FileMajorPart == 1 && fileVersion.FileMinorPart == 5,
                $"The executable at '{expectedExePath}' reports application version '{productVersion}', not the intended 1.5 Beta."
            );

            var processes = Process.GetProcessesByName("Everything");
            using var currentProcess = Process.GetCurrentProcess();
            var currentSessionId = currentProcess.SessionId;
            string[] runningPaths;
            try
            {
                var currentSessionProcesses = processes
                    .Where(process => process.SessionId == currentSessionId)
                    .ToArray();

                runningPaths = currentSessionProcesses
                    .Select(process =>
                    {
                        try
                        {
                            return process.MainModule?.FileName;
                        }
                        catch (Win32Exception exception)
                        {
                            throw new XunitException(
                                $"Could not inspect an Everything desktop process in the current session. Run the opted-in test at the same elevation as Everything. {exception.Message}"
                            );
                        }
                    })
                    .Where(path => !string.IsNullOrWhiteSpace(path))
                    .Select(path => Path.GetFullPath(path!))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray();
            }
            finally
            {
                foreach (var process in processes)
                    process.Dispose();
            }

            Assert.True(
                runningPaths.Any(path => string.Equals(path, expectedExePath, StringComparison.OrdinalIgnoreCase)),
                $"Expected a current-session Everything desktop process to use the installed Beta at '{expectedExePath}', found: {string.Join(", ", runningPaths)}."
            );

            return expectedExePath;
        }

        private static SearchQuery Query(
            string text,
            SortBy sortBy = SortBy.Name,
            bool descending = false,
            bool matchCase = false,
            bool matchPath = false,
            bool matchWholeWord = false,
            bool useRegex = false
        ) => new(text, sortBy, descending, matchCase, matchPath, matchWholeWord, useRegex);

        private static bool WaitFor(Func<bool> condition, TimeSpan timeout)
        {
            var deadline = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < deadline)
            {
                if (condition())
                    return true;
                Thread.Sleep(250);
            }

            return condition();
        }
    }
}
