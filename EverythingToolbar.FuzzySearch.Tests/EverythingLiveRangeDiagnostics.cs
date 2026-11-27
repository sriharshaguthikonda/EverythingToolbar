using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Search;
using EverythingToolbar.Platform.Search;
using Xunit;
using Xunit.Abstractions;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Diagnostic-only live probe (LIVE_EVERYTHING=1): isolates why QueryRangeSync can
    /// return zero rows while the count for the same query is non-zero. Runs the production
    /// search configuration step by step against the real SDK3 pipe and prints total count,
    /// viewport count and last error for each variant. No product code is changed by this test.
    /// </summary>
    [Trait("Category", "LiveEverything")]
    public class EverythingLiveRangeDiagnostics
    {
        private const uint PropertyIdName = 0;
        private const uint PropertyIdPath = 1;
        private const uint PropertyIdSize = 2;
        private const uint PropertyIdDateModified = 5;
        private const uint PropertyIdPathAndName = 240;

        private readonly ITestOutputHelper _output;

        public EverythingLiveRangeDiagnostics(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public void Probe_RangeViewportBehaviour()
        {
            if (Environment.GetEnvironmentVariable("LIVE_EVERYTHING") is null)
            {
                _output.WriteLine("Skipped: set LIVE_EVERYTHING=1 with Everything 1.5 Beta running.");
                return;
            }

            var testDir = Path.Combine(Path.GetTempPath(), "etb-range-probe-" + Guid.NewGuid().ToString("N")[..8]);
            Directory.CreateDirectory(testDir);
            File.WriteAllText(Path.Combine(testDir, "ProbeAlpha_ONE.txt"), "x");
            File.WriteAllText(Path.Combine(testDir, "ProbeBeta_TWO.txt"), "x");

            try
            {
                var pipeClient = new EverythingPipeClient();
                Assert.True(pipeClient.TryConnect(), "the intended Everything pipe must be reachable");
                _output.WriteLine("Everything version: " + pipeClient.GetEverythingVersion());

                // path: also matches the generated directory itself. Target its immediate files
                // so the expected count measures the two fixtures rather than three objects.
                var fixtureQuery = "file: parent:\"" + testDir + "\"";
                var query = new SearchQuery(fixtureQuery, SortBy.Name, false, false, false, false, false);

                var count = pipeClient.QueryCountSync(query, 256, default);
                var indexingWait = Stopwatch.StartNew();
                while (count < 2 && indexingWait.Elapsed < TimeSpan.FromSeconds(10))
                {
                    Thread.Sleep(100);
                    count = pipeClient.QueryCountSync(query, 256, default);
                }
                var rows = pipeClient.QueryRangeSync(query, 0, 256, default);
                _output.WriteLine($"[PROBE] production path: count={count} rangeRows={rows.Count}");

                // Variant A: minimal request - no sort, single property request.
                Raw("A no-sort minimal", fixtureQuery, withSort: false, fullRequests: false);

                // Variant B: production sort added.
                Raw("B no-sort? sort-only", fixtureQuery, withSort: true, fullRequests: false);

                // Variant C: full production property requests.
                Raw("C full production", fixtureQuery, withSort: true, fullRequests: true);

                // Variant D: plain text query without path syntax.
                Raw("D plain text", "ProbeAlpha", withSort: true, fullRequests: true);

                // Variant E: bigger viewport request.
                Raw("E viewport 16", fixtureQuery, withSort: true, fullRequests: true, viewport: 16);

                Assert.Equal(2, count);
                Assert.Equal(2, rows.Count);
                Assert.All(rows, row => Assert.Equal(testDir, row.Path));
                foreach (var row in rows)
                    _output.WriteLine(
                        $"[PROPERTIES] {row.FileName}: attributes={row.Attributes}, accessed={row.DateAccessed.HasValue}, recentlyChanged={row.DateRecentlyChanged.HasValue}, runDate={row.DateRun.HasValue}, runCount={row.RunCount}"
                    );
            }
            finally
            {
                Directory.Delete(testDir, recursive: true);
            }
        }

        [Fact]
        public void Probe_ExtensionSortKeepsAsciiCaseVariantsTogetherAndReturnsRawKeys()
        {
            if (Environment.GetEnvironmentVariable("LIVE_EVERYTHING") is null)
            {
                _output.WriteLine("Skipped: set LIVE_EVERYTHING=1 with Everything 1.5 Beta running.");
                return;
            }

            var tempRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.GetTempPath()));
            var testDir = Path.Combine(tempRoot, "etb-group-native-" + Guid.NewGuid().ToString("N"));
            var fixtureFileNames = new[]
            {
                "probe-a.GroupProbe",
                "probe-b.groupprobe",
                "probe-other.OtherProbe",
                "probe-no-extension",
            };

            try
            {
                Directory.CreateDirectory(testDir);
                var fullTestDir = ValidateGeneratedFixtureDirectory(testDir, tempRoot);
                foreach (var fileName in fixtureFileNames)
                    File.WriteAllText(Path.Combine(fullTestDir, fileName), "generated");

                var client = new EverythingPipeClient();
                Assert.True(client.TryConnect(), "the intended Everything pipe must be reachable");
                var query = new SearchQuery(
                    "file: parent:\"" + testDir + "\"",
                    SortBy.Extension,
                    false,
                    false,
                    false,
                    false,
                    false
                );

                var count = client.QueryCountSync(query, 64, CancellationToken.None);
                var indexingWait = Stopwatch.StartNew();
                while (count < 4 && indexingWait.Elapsed < TimeSpan.FromSeconds(10))
                {
                    Thread.Sleep(100);
                    count = client.QueryCountSync(query, 64, CancellationToken.None);
                }

                var rows = client.QueryRangeSync(query, 0, 64, CancellationToken.None);
                Assert.Equal(4, count);
                Assert.Equal(4, rows.Count);

                var noExtension = Assert.Single(rows, row => row.FileName == "probe-no-extension");
                Assert.True(string.IsNullOrEmpty(noExtension.Extension));

                var caseVariants = rows.Select((row, index) => (row, index))
                    .Where(pair =>
                        string.Equals(pair.row.Extension, "GroupProbe", StringComparison.Ordinal)
                        || string.Equals(pair.row.Extension, "groupprobe", StringComparison.Ordinal)
                    )
                    .ToArray();
                Assert.Equal(2, caseVariants.Length);
                Assert.Equal(1, caseVariants[1].index - caseVariants[0].index);

                var otherIndex = Array.FindIndex(rows.ToArray(), row => row.Extension == "OtherProbe");
                Assert.True(otherIndex > caseVariants[1].index);
                _output.WriteLine(string.Join(" | ", rows.Select(row => $"{row.FileName} => [{row.Extension}]")));
            }
            finally
            {
                if (Directory.Exists(testDir))
                {
                    var fullTestDir = ValidateGeneratedFixtureDirectory(testDir, tempRoot);

                    // QueryRangeSync is synchronous and has returned before fixture cleanup begins.
                    foreach (var fileName in fixtureFileNames)
                    {
                        var fullFixturePath = Path.GetFullPath(Path.Combine(fullTestDir, fileName));
                        if (
                            !string.Equals(
                                Path.GetDirectoryName(fullFixturePath),
                                fullTestDir,
                                StringComparison.OrdinalIgnoreCase
                            ) || !string.Equals(Path.GetFileName(fullFixturePath), fileName, StringComparison.Ordinal)
                        )
                            throw new InvalidOperationException(
                                "Refusing to delete an unverified grouping fixture file."
                            );

                        if (!File.Exists(fullFixturePath))
                            continue;

                        if ((File.GetAttributes(fullFixturePath) & FileAttributes.ReparsePoint) != 0)
                            throw new InvalidOperationException("Refusing to delete a reparse-point grouping fixture.");

                        File.Delete(fullFixturePath);
                    }

                    // Non-recursive deletion leaves any unexpected content untouched and fails visibly.
                    Directory.Delete(fullTestDir, recursive: false);
                }
            }
        }

        private static string ValidateGeneratedFixtureDirectory(string path, string tempRoot)
        {
            var fullPath = Path.GetFullPath(path);
            var directoryName = Path.GetFileName(fullPath);
            const string prefix = "etb-group-native-";
            if (
                !string.Equals(Path.GetDirectoryName(fullPath), tempRoot, StringComparison.OrdinalIgnoreCase)
                || !directoryName.StartsWith(prefix, StringComparison.Ordinal)
                || !Guid.TryParseExact(directoryName[prefix.Length..], "N", out _)
            )
                throw new InvalidOperationException("Refusing to access an unverified grouping fixture path.");

            if (Directory.Exists(fullPath) && (File.GetAttributes(fullPath) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidOperationException("Refusing to access a reparse-point grouping fixture directory.");

            return fullPath;
        }

        private void Raw(string label, string searchText, bool withSort, bool fullRequests, int viewport = 256)
        {
            // Same connection order as the production pipe client: default instance first,
            // then the historical named instance for compatibility. No instance is reconfigured.
            var client = Everything3_ConnectW(null);
            if (client == IntPtr.Zero)
            {
                client = Everything3_ConnectW("1.5a");
            }

            Assert.True(client != IntPtr.Zero, "raw connect failed");

            try
            {
                var state = Everything3_CreateSearchState();
                Assert.True(state != IntPtr.Zero, "search state alloc failed");

                try
                {
                    Everything3_SetSearchTextW(state, searchText);
                    if (withSort)
                    {
                        Everything3_AddSearchSort(state, PropertyIdName, ascending: true);
                    }

                    if (fullRequests)
                    {
                        Everything3_AddSearchPropertyRequest(state, PropertyIdPathAndName);
                        Everything3_AddSearchPropertyRequestHighlighted(state, PropertyIdName);
                        Everything3_AddSearchPropertyRequestHighlighted(state, PropertyIdPath);
                        Everything3_AddSearchPropertyRequest(state, PropertyIdSize);
                        Everything3_AddSearchPropertyRequest(state, PropertyIdDateModified);
                    }
                    else
                    {
                        Everything3_AddSearchPropertyRequest(state, PropertyIdPathAndName);
                    }

                    Everything3_SetSearchViewportOffset(state, 0);
                    Everything3_SetSearchViewportCount(state, (nuint)viewport);

                    var resultList = Everything3_Search(client, state);
                    if (resultList == IntPtr.Zero)
                    {
                        _output.WriteLine($"[PROBE] {label}: SEARCH FAILED error=0x{Everything3_GetLastError():X8}");
                        return;
                    }

                    try
                    {
                        var total = Everything3_GetResultListCount(resultList);
                        var viewportCount = Everything3_GetResultListViewportCount(resultList);
                        var error = Everything3_GetLastError();
                        _output.WriteLine(
                            $"[PROBE] {label}: total={total} viewport={viewportCount} error=0x{error:X8}"
                        );
                    }
                    finally
                    {
                        Everything3_DestroyResultList(resultList);
                    }
                }
                finally
                {
                    Everything3_DestroySearchState(state);
                }
            }
            finally
            {
                Everything3_DestroyClient(client);
            }
        }

        [DllImport("Everything3.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr Everything3_ConnectW(string? lpInstanceName);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_DestroyClient(IntPtr client);

        [DllImport("Everything3.dll")]
        private static extern uint Everything3_GetLastError();

        [DllImport("Everything3.dll")]
        private static extern IntPtr Everything3_CreateSearchState();

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_DestroySearchState(IntPtr searchState);

        [DllImport("Everything3.dll", CharSet = CharSet.Unicode)]
        private static extern bool Everything3_SetSearchTextW(IntPtr searchState, string lpSearchText);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_AddSearchSort(IntPtr searchState, uint propertyId, bool ascending);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_AddSearchPropertyRequest(IntPtr searchState, uint propertyId);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_AddSearchPropertyRequestHighlighted(IntPtr searchState, uint propertyId);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_SetSearchViewportOffset(IntPtr searchState, nuint offset);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_SetSearchViewportCount(IntPtr searchState, nuint count);

        [DllImport("Everything3.dll")]
        private static extern IntPtr Everything3_Search(IntPtr client, IntPtr searchState);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_DestroyResultList(IntPtr resultList);

        [DllImport("Everything3.dll")]
        private static extern nuint Everything3_GetResultListCount(IntPtr resultList);

        [DllImport("Everything3.dll")]
        private static extern nuint Everything3_GetResultListViewportCount(IntPtr resultList);
    }
}
