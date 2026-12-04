using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices.ComTypes;
using System.Threading;
using EverythingToolbar.App;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Platform;
using EverythingToolbar.Platform.Shell;
using EverythingToolbar.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    public sealed class FileOperationOutcomeTests
    {
        [Fact]
        public void ShellCompletionCountsQueuedRequestsWithoutClaimingPerItemCompletion()
        {
            var session = new FakeSession
            {
                InitializeHResult = 1, // Positive HRESULTs are successful COM results.
                PerformHResult = 1,
                AbortQueryHResult = 1,
            };
            var service = new FileOperationsService(() => session);

            var result = OnSta(() => service.Delete(new[] { "first", "second", "FIRST" }));

            Assert.Equal(FileOperationStatus.ShellCompleted, result.Status);
            Assert.Equal(2, result.RequestedCount);
            Assert.Equal(2, result.QueuedCount);
            Assert.True(result.PerformWasCalled);
            Assert.False(result.PerItemResultsAvailable);
            Assert.False(result.NeedsAttention);
            Assert.True(session.Disposed);
        }

        [Fact]
        public void MixedValidAndInvalidInputsReportSkippedItemWithoutHidingAcceptedWork()
        {
            var session = new FakeSession();
            var service = new FileOperationsService(() => session);

            var result = OnSta(() =>
                service.RenameManyWithOutcome(new[] { ("valid", "renamed"), ("invalid-target", "  ") })
            );

            Assert.Equal(FileOperationStatus.ShellCompleted, result.Status);
            Assert.Equal(2, result.RequestedCount);
            Assert.Equal(1, result.QueuedCount);
            Assert.Equal(1, result.InvalidInputCount);
            Assert.True(result.MayHaveChangedFiles);
            Assert.True(result.NeedsAttention);
            Assert.Contains(result.Issues, issue => issue.Stage == FileOperationFailureStage.InvalidInput);
            Assert.Contains("1 invalid item(s) were skipped", result.GetUserDetails());
            Assert.Contains("returned without reporting a stop", result.GetUserDetails());
            Assert.DoesNotContain("finished the requests", result.GetUserDetails());
        }

        [Fact]
        public void AllInvalidRenameInputsAreReportedAndDoNotCreateAShellSession()
        {
            var session = new FakeSession();
            var service = new FileOperationsService(() => session);

            var result = OnSta(() =>
                service.RenameManyWithOutcome(new[] { ("source-with-blank-target", "  "), (" ", "target") })
            );

            Assert.Equal(FileOperationStatus.NotStarted, result.Status);
            Assert.Equal(2, result.RequestedCount);
            Assert.Equal(2, result.InvalidInputCount);
            Assert.Equal(0, result.QueuedCount);
            Assert.False(result.PerformWasCalled);
            Assert.False(session.InitializeCalled);
            Assert.Contains(result.Issues, issue => issue.Detail?.Contains("rename target is blank") == true);
            Assert.Contains(result.Issues, issue => issue.Detail?.Contains("source path is blank") == true);
        }

        [Fact]
        public void QueueFailureReportsPartialSubmissionAndPossibleChanges()
        {
            var session = new FakeSession();
            session.QueueResults["rejected"] = (E_FAIL, FileOperationFailureStage.Queue);
            var service = new FileOperationsService(() => session);

            var result = OnSta(() => service.Delete(new[] { "accepted", "rejected" }));

            Assert.Equal(FileOperationStatus.ShellCompleted, result.Status);
            Assert.Equal(1, result.QueuedCount);
            Assert.Equal(1, result.QueueFailureCount);
            Assert.True(result.MayHaveChangedFiles);
            Assert.True(result.NeedsAttention);
            Assert.Contains("could not be submitted", result.GetUserDetails());
            Assert.Contains("No automatic rollback", result.GetUserDetails());
            Assert.Contains("Per-item completion results are unavailable", result.GetUserDetails());
        }

        [Fact]
        public void AllQueueFailuresPreventPerformAndConfirmNoChangesFromThisAttempt()
        {
            var session = new FakeSession();
            session.QueueResults["rejected"] = (E_FAIL, FileOperationFailureStage.CreateSource);
            var service = new FileOperationsService(() => session);

            var result = OnSta(() => service.Delete(new[] { "rejected" }));

            Assert.Equal(FileOperationStatus.NotStarted, result.Status);
            Assert.Equal(0, result.QueuedCount);
            Assert.Equal(1, result.QueueFailureCount);
            Assert.False(result.PerformWasCalled);
            Assert.False(result.MayHaveChangedFiles);
            Assert.False(session.PerformCalled);
        }

        [Fact]
        public void PerformFailureIsReportedAndAbortStatusIsStillQueried()
        {
            var session = new FakeSession { PerformHResult = E_FAIL, OperationsAborted = true };
            var service = new FileOperationsService(() => session);

            var result = OnSta(() => service.Delete(new[] { "file" }));

            Assert.Equal(FileOperationStatus.ShellFailed, result.Status);
            Assert.Equal(E_FAIL, result.PerformHResult);
            Assert.True(result.MayHaveChangedFiles);
            Assert.True(result.NeedsAttention);
            Assert.True(session.AbortQueryCalled);
            Assert.Equal(true, result.OperationsAborted);
        }

        [Fact]
        public void AbortedShellOperationIsReportedAsStoppedWithoutAssumingRollback()
        {
            var session = new FakeSession { OperationsAborted = true };
            var service = new FileOperationsService(() => session);

            var result = OnSta(() => service.RenameManyWithOutcome(new[] { ("file", "renamed") }));

            Assert.Equal(FileOperationStatus.Stopped, result.Status);
            Assert.Equal(true, result.OperationsAborted);
            Assert.True(result.MayHaveChangedFiles);
            Assert.Contains("stopped", result.GetUserDetails());
            Assert.Contains("No automatic rollback", result.GetUserDetails());
        }

        [Fact]
        public void FailedAbortQueryIsNotReportedAsShellCompletion()
        {
            var session = new FakeSession { AbortQueryHResult = E_FAIL };
            var service = new FileOperationsService(() => session);

            var result = OnSta(() => service.CopyTo(new[] { "file" }, "destination"));

            Assert.Equal(FileOperationStatus.AbortStatusUnavailable, result.Status);
            Assert.Equal(E_FAIL, result.AbortQueryHResult);
            Assert.Null(result.OperationsAborted);
            Assert.True(result.MayHaveChangedFiles);
            Assert.True(result.NeedsAttention);
        }

        [Fact]
        public void InitializationFailureDoesNotCallPerform()
        {
            var session = new FakeSession
            {
                InitializeHResult = E_FAIL,
                InitializeFailureStage = FileOperationFailureStage.SetFlags,
            };
            var service = new FileOperationsService(() => session);

            var result = OnSta(() => service.MoveTo(new[] { "file" }, "destination"));

            Assert.Equal(FileOperationStatus.NotStarted, result.Status);
            Assert.False(result.PerformWasCalled);
            Assert.False(session.PerformCalled);
            Assert.Contains(result.Issues, issue => issue.Stage == FileOperationFailureStage.SetFlags);
        }

        [Fact]
        public void ControllerSurfacesIncompleteOutcomeDetails()
        {
            var result = MakeResult(FileOperationStatus.Stopped, performWasCalled: true, aborted: true);
            var operations = new FakeFileOperationsService(result);
            var notifier = new RecordingNotifier();
            var controller = new EditOperationsController(operations, notifier, TestSettings.Create());

            controller.Delete(new[] { SearchResultFor(@"C:\fixture.txt") });

            var notification = Assert.Single(notifier.Errors);
            Assert.Equal("MessageBoxFileOperationNeedsAttention", notification.ResourceKey);
            Assert.Contains("stopped", notification.Detail ?? string.Empty);
            Assert.Contains("No automatic rollback", notification.Detail ?? string.Empty);
        }

        [Fact]
        public void ControllerDoesNotShowBlanketSuccessForShellCompletedAggregate()
        {
            var result = MakeResult(FileOperationStatus.ShellCompleted, performWasCalled: true);
            var operations = new FakeFileOperationsService(result);
            var notifier = new RecordingNotifier();
            var controller = new EditOperationsController(operations, notifier, TestSettings.Create());

            controller.Delete(new[] { SearchResultFor(@"C:\fixture.txt") });

            Assert.Empty(notifier.Errors);
        }

        [Fact]
        public void BatchDialogClosesAfterPossibleChangesToPreventRetryFromStalePreview()
        {
            var stopped = MakeResult(FileOperationStatus.Stopped, performWasCalled: true, aborted: true);
            var notStarted = MakeResult(FileOperationStatus.NotStarted, performWasCalled: false);

            Assert.True(BatchRenameDialog.ShouldCloseAfterOutcome(stopped));
            Assert.False(BatchRenameDialog.ShouldCloseAfterOutcome(notStarted));
        }

        [Fact]
        public void BatchDialogClosesAfterPartialQueueingToPreventRetryFromStalePreview()
        {
            var partial = MakeResult(
                FileOperationStatus.ShellCompleted,
                performWasCalled: true,
                issues: new[]
                {
                    new FileOperationIssue(
                        FileOperationFailureStage.Queue,
                        "rejected",
                        E_FAIL,
                        "The shell did not accept this item."
                    ),
                }
            );

            Assert.True(partial.NeedsAttention);
            Assert.True(BatchRenameDialog.ShouldCloseAfterOutcome(partial));
        }

        private static FileOperationResult MakeResult(
            FileOperationStatus status,
            bool performWasCalled,
            bool? aborted = null,
            IReadOnlyList<FileOperationIssue>? issues = null
        ) =>
            new(
                status,
                requestedCount: 1,
                queuedCount: performWasCalled ? 1 : 0,
                performWasCalled: performWasCalled,
                performHResult: performWasCalled ? 0 : null,
                abortQueryHResult: performWasCalled ? 0 : null,
                operationsAborted: aborted ?? (performWasCalled ? false : null),
                issues: issues ?? Array.Empty<FileOperationIssue>()
            );

        private static SearchResult SearchResultFor(string path) =>
            new("fixture.txt", "", path, IsFile: true, 0, new FILETIME());

        private static T OnSta<T>(Func<T> action)
        {
            T? result = default;
            Exception? exception = null;
            var thread = new Thread(() =>
            {
                try
                {
                    result = action();
                }
                catch (Exception error)
                {
                    exception = error;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            if (exception != null)
                ExceptionDispatchInfo.Capture(exception).Throw();

            return result!;
        }

        [Fact]
        public void DeletePermanent_InitializesTheSessionWithThePermanentDeleteKind()
        {
            var session = new FakeSession();
            var service = new FileOperationsService(() => session);

            // Every test in this class runs the shell call on an STA thread (Perform requires it).
            var result = OnSta(() => service.DeletePermanent(new[] { @"C:\a.txt" }));

            Assert.True(session.InitializeCalled);
            Assert.Equal(FileOperationKind.DeletePermanent, session.InitializedKind);
            Assert.True(session.PerformCalled);
            Assert.True(result.MayHaveChangedFiles);
        }

        private const int E_FAIL = unchecked((int)0x80004005);

        private sealed class FakeSession : IFileOperationSession
        {
            public int InitializeHResult { get; set; }

            public FileOperationFailureStage InitializeFailureStage { get; set; } = FileOperationFailureStage.SetFlags;

            public int PerformHResult { get; set; }

            public int AbortQueryHResult { get; set; }

            public bool OperationsAborted { get; set; }

            public bool PerformCalled { get; private set; }

            public bool InitializeCalled { get; private set; }

            public FileOperationKind? InitializedKind { get; private set; }

            public bool AbortQueryCalled { get; private set; }

            public bool Disposed { get; private set; }

            public Dictionary<string, (int HResult, FileOperationFailureStage Stage)> QueueResults { get; } =
                new(StringComparer.OrdinalIgnoreCase);

            public int Initialize(
                FileOperationKind kind,
                string? destination,
                out FileOperationFailureStage failureStage
            )
            {
                InitializeCalled = true;
                InitializedKind = kind;
                failureStage = InitializeFailureStage;
                return InitializeHResult;
            }

            public int Queue(string path, string? newName, out FileOperationFailureStage failureStage)
            {
                if (QueueResults.TryGetValue(path, out var result))
                {
                    failureStage = result.Stage;
                    return result.HResult;
                }

                failureStage = FileOperationFailureStage.Queue;
                return 0;
            }

            public int PerformOperations()
            {
                PerformCalled = true;
                return PerformHResult;
            }

            public int GetAnyOperationsAborted(out int aborted)
            {
                AbortQueryCalled = true;
                aborted = OperationsAborted ? 1 : 0;
                return AbortQueryHResult;
            }

            public void Dispose() => Disposed = true;
        }

        private sealed class FakeFileOperationsService : IFileOperationsService
        {
            private readonly FileOperationResult _result;

            public FakeFileOperationsService(FileOperationResult result) => _result = result;

            public FileOperationResult Delete(IEnumerable<string> paths) => _result;

            public FileOperationResult DeletePermanent(IEnumerable<string> paths) => _result;

            public FileOperationResult CopyTo(IEnumerable<string> paths, string destinationFolder) => _result;

            public FileOperationResult MoveTo(IEnumerable<string> paths, string destinationFolder) => _result;

            public FileOperationResult Rename(string path, string newName) => _result;

            public FileOperationResult RenameManyWithOutcome(IEnumerable<(string Path, string NewName)> items) =>
                _result;

            public void CopyToClipboard(IEnumerable<string> paths) { }

            public void CutToClipboard(IEnumerable<string> paths) { }
        }

        private sealed class RecordingNotifier : INotifier
        {
            public List<(string ResourceKey, string? Detail)> Errors { get; } = new();

            public void ShowError(string messageResourceKey, string? detail = null) =>
                Errors.Add((messageResourceKey, detail));

            public void ShowInformation(string messageResourceKey) { }
        }
    }
}
