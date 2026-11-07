using System;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Threading;
using EverythingToolbar.Platform.Shell;
using Xunit;
using Xunit.Abstractions;

namespace EverythingToolbar.FuzzySearch.Tests
{
    [Trait("Category", "LiveShellFileOperations")]
    public sealed class ShellFileOperationsLiveTests
    {
        private const string FixturePrefix = "everythingtoolbar-shell-file-operations-";
        private static readonly TimeSpan OperationTimeout = TimeSpan.FromSeconds(60);
        private readonly ITestOutputHelper _output;

        public ShellFileOperationsLiveTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public void ShellCopyMoveAndRenameOperationsChangeOnlyTheFixtureFiles()
        {
            if (
                !string.Equals(
                    Environment.GetEnvironmentVariable("LIVE_SHELL_FILE_OPERATIONS"),
                    "1",
                    StringComparison.Ordinal
                )
            )
            {
                _output.WriteLine(
                    "Not run: set LIVE_SHELL_FILE_OPERATIONS=1 to exercise the real Windows shell file operations."
                );
                return;
            }

            var tempRoot = NormalizeDirectory(Path.GetTempPath());
            var fixtureName = FixturePrefix + Guid.NewGuid().ToString("N");
            var fixtureRoot = Path.GetFullPath(Path.Combine(tempRoot, fixtureName));
            ValidateFixtureRoot(tempRoot, fixtureName, fixtureRoot);

            Exception? failure = null;
            var thread = new Thread(() =>
            {
                try
                {
                    ExerciseOperations(fixtureRoot);
                }
                catch (Exception exception)
                {
                    failure = exception;
                }
                finally
                {
                    try
                    {
                        DeleteFixtureRoot(tempRoot, fixtureName, fixtureRoot);
                    }
                    catch (Exception cleanupException)
                    {
                        failure =
                            failure == null
                                ? cleanupException
                                : new AggregateException(
                                    "Shell file operations failed and fixture cleanup also failed.",
                                    failure,
                                    cleanupException
                                );
                    }
                }
            })
            {
                IsBackground = true,
                Name = "ShellFileOperationsLiveTest",
            };
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();

            var completed = thread.Join(OperationTimeout);
            Assert.True(
                completed,
                $"Shell file operations did not finish within {OperationTimeout.TotalSeconds:0} seconds. The unique fixture root is '{fixtureRoot}'; no shell dialog was auto-approved."
            );

            if (failure != null)
                ExceptionDispatchInfo.Capture(failure).Throw();

            _output.WriteLine(
                "Copy, move, single rename, and batch rename changed only their generated fixture files."
            );
        }

        private static void ExerciseOperations(string fixtureRoot)
        {
            Directory.CreateDirectory(fixtureRoot);
            var sourceFolder = Path.Combine(fixtureRoot, "sources");
            var copyDestination = Path.Combine(fixtureRoot, "copies");
            var moveDestination = Path.Combine(fixtureRoot, "moves");
            Directory.CreateDirectory(sourceFolder);
            Directory.CreateDirectory(copyDestination);
            Directory.CreateDirectory(moveDestination);

            var copySource = Path.Combine(sourceFolder, "copy-source.txt");
            var moveSource = Path.Combine(sourceFolder, "move-source.txt");
            var singleRenameSource = Path.Combine(sourceFolder, "single-before.txt");
            var batchRenameOneSource = Path.Combine(sourceFolder, "batch-one-before.txt");
            var batchRenameTwoSource = Path.Combine(sourceFolder, "batch-two-before.txt");

            var copyContents = "copy fixture " + Guid.NewGuid().ToString("N");
            var moveContents = "move fixture " + Guid.NewGuid().ToString("N");
            var singleRenameContents = "single rename fixture " + Guid.NewGuid().ToString("N");
            var batchRenameOneContents = "batch rename one fixture " + Guid.NewGuid().ToString("N");
            var batchRenameTwoContents = "batch rename two fixture " + Guid.NewGuid().ToString("N");

            File.WriteAllText(copySource, copyContents);
            File.WriteAllText(moveSource, moveContents);
            File.WriteAllText(singleRenameSource, singleRenameContents);
            File.WriteAllText(batchRenameOneSource, batchRenameOneContents);
            File.WriteAllText(batchRenameTwoSource, batchRenameTwoContents);

            var service = new FileOperationsService();

            var copyResult = service.CopyTo(new[] { copySource }, copyDestination);
            Assert.Equal(FileOperationStatus.ShellCompleted, copyResult.Status);
            Assert.False(copyResult.NeedsAttention);
            AssertFileContents(copySource, copyContents, "CopyTo source");
            AssertFileContents(
                Path.Combine(copyDestination, Path.GetFileName(copySource)),
                copyContents,
                "CopyTo destination"
            );

            var moveResult = service.MoveTo(new[] { moveSource }, moveDestination);
            Assert.Equal(FileOperationStatus.ShellCompleted, moveResult.Status);
            Assert.False(moveResult.NeedsAttention);
            Assert.False(File.Exists(moveSource), $"MoveTo left the source file in place: '{moveSource}'.");
            AssertFileContents(
                Path.Combine(moveDestination, Path.GetFileName(moveSource)),
                moveContents,
                "MoveTo destination"
            );

            const string singleRenameNewName = "single-after.txt";
            var renameResult = service.Rename(singleRenameSource, singleRenameNewName);
            Assert.Equal(FileOperationStatus.ShellCompleted, renameResult.Status);
            Assert.False(renameResult.NeedsAttention);
            Assert.False(
                File.Exists(singleRenameSource),
                $"Rename left the old file in place: '{singleRenameSource}'."
            );
            AssertFileContents(
                Path.Combine(sourceFolder, singleRenameNewName),
                singleRenameContents,
                "Rename destination"
            );

            const string batchRenameOneNewName = "batch-one-after.txt";
            const string batchRenameTwoNewName = "batch-two-after.txt";
            var renameManySucceeded = service.RenameMany(
                new[] { (batchRenameOneSource, batchRenameOneNewName), (batchRenameTwoSource, batchRenameTwoNewName) }
            );
            Assert.True(renameManySucceeded, "RenameMany reported that the shell batch did not complete.");
            Assert.False(
                File.Exists(batchRenameOneSource),
                $"RenameMany left the first old file in place: '{batchRenameOneSource}'."
            );
            Assert.False(
                File.Exists(batchRenameTwoSource),
                $"RenameMany left the second old file in place: '{batchRenameTwoSource}'."
            );
            AssertFileContents(
                Path.Combine(sourceFolder, batchRenameOneNewName),
                batchRenameOneContents,
                "RenameMany first destination"
            );
            AssertFileContents(
                Path.Combine(sourceFolder, batchRenameTwoNewName),
                batchRenameTwoContents,
                "RenameMany second destination"
            );
        }

        private static void AssertFileContents(string path, string expectedContents, string operation)
        {
            Assert.True(File.Exists(path), $"{operation} did not create the expected file: '{path}'.");
            Assert.Equal(expectedContents, File.ReadAllText(path));
        }

        private static void DeleteFixtureRoot(string tempRoot, string fixtureName, string fixtureRoot)
        {
            if (!Directory.Exists(fixtureRoot))
                return;

            var normalizedRoot = Path.GetFullPath(fixtureRoot);
            if (
                !string.Equals(
                    NormalizeDirectory(Path.GetDirectoryName(normalizedRoot)!),
                    tempRoot,
                    StringComparison.OrdinalIgnoreCase
                ) || !string.Equals(Path.GetFileName(normalizedRoot), fixtureName, StringComparison.Ordinal)
            )
            {
                throw new InvalidOperationException(
                    $"Refusing to clean an unexpected shell-operation fixture path: '{normalizedRoot}'."
                );
            }

            if ((File.GetAttributes(normalizedRoot) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidOperationException(
                    $"Refusing to clean a reparse-point fixture root: '{normalizedRoot}'."
                );

            Directory.Delete(normalizedRoot, recursive: true);
        }

        private static void ValidateFixtureRoot(string tempRoot, string fixtureName, string fixtureRoot)
        {
            if (
                !string.Equals(
                    NormalizeDirectory(Path.GetDirectoryName(fixtureRoot)!),
                    tempRoot,
                    StringComparison.OrdinalIgnoreCase
                )
                || !fixtureName.StartsWith(FixturePrefix, StringComparison.Ordinal)
                || !string.Equals(Path.GetFileName(fixtureRoot), fixtureName, StringComparison.Ordinal)
            )
            {
                throw new InvalidOperationException(
                    $"Generated an unexpected shell-operation fixture path: '{fixtureRoot}'."
                );
            }
        }

        private static string NormalizeDirectory(string path) =>
            Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
    }
}
