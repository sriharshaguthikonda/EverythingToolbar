// Portions adapted from Files Community (MIT) — https://github.com/files-community/Files —
// src/Files.App/Utils/Shell/ShellFileOperations2.cs (minimal IFileOperation subset only:
// Copy/Move/Delete + PerformOperations; no progress sink, no new-item operation).

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using NLog;

namespace EverythingToolbar.Platform.Shell
{
    /// <summary>
    /// Pure codec for the shell "Preferred DropEffect" clipboard format: the value Explorer
    /// reads to decide whether a pasted file drop list should be copied or moved.
    /// Kept pure so the cut/copy marking can be round-trip tested without touching the
    /// real Windows clipboard.
    /// </summary>
    public static class PreferredDropEffectCodec
    {
        public const string FormatName = "Preferred DropEffect";

        public const int CopyEffect = 1; // DROPEFFECT_COPY
        public const int MoveEffect = 2; // DROPEFFECT_MOVE

        /// <summary>Encodes the DWORD that accompanies a CF_HDROP on the clipboard.</summary>
        public static byte[] Encode(bool isCut) => BitConverter.GetBytes(isCut ? MoveEffect : CopyEffect);

        /// <summary>Decodes whether a "Preferred DropEffect" payload requests a move (cut).</summary>
        public static bool DecodeIsCut(byte[]? data) =>
            data != null && data.Length >= 4 && (BitConverter.ToInt32(data, 0) & MoveEffect) != 0;
    }

    public enum FileOperationStatus
    {
        NoOp,
        NotStarted,
        ShellCompleted,
        Stopped,
        AbortStatusUnavailable,
        ShellFailed,
    }

    public enum FileOperationFailureStage
    {
        InvalidInput,
        Apartment,
        SetFlags,
        CreateDestination,
        CreateSource,
        Queue,
        Perform,
        AbortQuery,
        Unexpected,
    }

    public sealed record FileOperationIssue(
        FileOperationFailureStage Stage,
        string? Path,
        int? HResult,
        string? Detail = null
    );

    /// <summary>
    /// Aggregate report from IFileOperation. QueuedCount means the shell accepted that many
    /// requests; it is not a count of items confirmed complete. The current service does not
    /// install an IFileOperationProgressSink, so per-item completion is unavailable.
    /// </summary>
    public sealed class FileOperationResult
    {
        internal FileOperationResult(
            FileOperationStatus status,
            int requestedCount,
            int queuedCount,
            bool performWasCalled,
            int? performHResult,
            int? abortQueryHResult,
            bool? operationsAborted,
            IReadOnlyList<FileOperationIssue> issues
        )
        {
            Status = status;
            RequestedCount = requestedCount;
            QueuedCount = queuedCount;
            PerformWasCalled = performWasCalled;
            PerformHResult = performHResult;
            AbortQueryHResult = abortQueryHResult;
            OperationsAborted = operationsAborted;
            Issues = Array.AsReadOnly(issues.ToArray());
        }

        public FileOperationStatus Status { get; }

        public int RequestedCount { get; }

        public int QueuedCount { get; }

        public bool PerformWasCalled { get; }

        public int? PerformHResult { get; }

        public int? AbortQueryHResult { get; }

        public bool? OperationsAborted { get; }

        public bool AbortStatusUnavailable => PerformWasCalled && OperationsAborted == null;

        public IReadOnlyList<FileOperationIssue> Issues { get; }

        public bool PerItemResultsAvailable => false;

        public bool MayHaveChangedFiles => PerformWasCalled;

        public int InvalidInputCount => Issues.Count(issue => issue.Stage == FileOperationFailureStage.InvalidInput);

        public int QueueFailureCount =>
            Issues.Count(issue =>
                issue.Stage == FileOperationFailureStage.CreateSource || issue.Stage == FileOperationFailureStage.Queue
            );

        public bool NeedsAttention =>
            Status is not (FileOperationStatus.NoOp or FileOperationStatus.ShellCompleted) || Issues.Count > 0;

        /// <summary>Details suitable for a user-facing error message; never implies rollback.</summary>
        public string GetUserDetails()
        {
            var details = new List<string>();
            switch (Status)
            {
                case FileOperationStatus.NotStarted:
                    details.Add("The shell operation could not be started.");
                    break;
                case FileOperationStatus.Stopped:
                    details.Add("The shell reported that the operation was stopped.");
                    break;
                case FileOperationStatus.AbortStatusUnavailable:
                    details.Add("The shell operation ran, but its stopped status could not be read.");
                    break;
                case FileOperationStatus.ShellFailed:
                    details.Add("The shell reported an operation failure.");
                    break;
                case FileOperationStatus.ShellCompleted:
                    details.Add("The shell call returned without reporting a stop.");
                    break;
            }

            if (OperationsAborted == true && Status != FileOperationStatus.Stopped)
                details.Add("The shell also reported that the operation was stopped.");

            if (InvalidInputCount > 0)
                details.Add($"{InvalidInputCount} invalid item(s) were skipped before shell submission.");

            if (QueueFailureCount > 0)
                details.Add(
                    $"{QueueFailureCount} of {RequestedCount - InvalidInputCount} valid item(s) could not be submitted."
                );

            if (MayHaveChangedFiles)
                details.Add(
                    "Some files may already have changed. No automatic rollback was attempted; review before retrying."
                );
            else
                details.Add("No shell operation was started, so this attempt made no file changes.");

            if (MayHaveChangedFiles && !PerItemResultsAvailable)
                details.Add("Per-item completion results are unavailable.");

            foreach (var issue in Issues.Take(5))
            {
                var path = string.IsNullOrWhiteSpace(issue.Path) ? string.Empty : $" {issue.Path}";
                var hresult = issue.HResult.HasValue ? $" (HRESULT 0x{issue.HResult.Value:X8})" : string.Empty;
                var detail = string.IsNullOrWhiteSpace(issue.Detail) ? string.Empty : $": {issue.Detail}";
                details.Add($"{issue.Stage}{path}{hresult}{detail}");
            }

            if (Issues.Count > 5)
                details.Add($"And {Issues.Count - 5} more issue(s).");

            return string.Join(Environment.NewLine, details);
        }
    }

    public interface IFileOperationsService
    {
        FileOperationResult Delete(IEnumerable<string> paths);

        FileOperationResult DeletePermanent(IEnumerable<string> paths);

        FileOperationResult CopyTo(IEnumerable<string> paths, string destinationFolder);

        FileOperationResult MoveTo(IEnumerable<string> paths, string destinationFolder);

        FileOperationResult Rename(string path, string newName);

        FileOperationResult RenameManyWithOutcome(IEnumerable<(string Path, string NewName)> items);

        void CopyToClipboard(IEnumerable<string> paths);

        void CutToClipboard(IEnumerable<string> paths);
    }

    internal enum FileOperationKind
    {
        Copy,
        Move,
        Delete,
        DeletePermanent,
        Rename,
    }

    internal interface IFileOperationSession : IDisposable
    {
        int Initialize(FileOperationKind kind, string? destination, out FileOperationFailureStage failureStage);

        int Queue(string path, string? newName, out FileOperationFailureStage failureStage);

        int PerformOperations();

        int GetAnyOperationsAborted(out int aborted);
    }

    /// <summary>
    /// Explorer-parity file operations on selected search results:
    /// shell IFileOperation for Delete (to the recycle bin, undoable via Explorer's
    /// Edit &gt; Undo), Copy and Move (used by Paste), and CF_HDROP clipboard set/read with
    /// the "Preferred DropEffect" marking that distinguishes copy from cut.
    /// All methods must run on an STA UI thread; every failure is logged and never thrown.
    /// </summary>
    public sealed class FileOperationsService : IFileOperationsService
    {
        private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

        private const uint FOF_ALLOWUNDO = 0x0040; // recycle bin + Explorer undo
        private const uint FOF_NOCONFIRMMKDIR = 0x0200;
        private const uint FOF_DEFAULT_FOR_MOVE = FOF_ALLOWUNDO | FOF_NOCONFIRMMKDIR;

        private readonly Func<IFileOperationSession> _sessionFactory;

        public FileOperationsService()
            : this(() => new ComFileOperationSession()) { }

        internal FileOperationsService(Func<IFileOperationSession> sessionFactory)
        {
            _sessionFactory = sessionFactory ?? throw new ArgumentNullException(nameof(sessionFactory));
        }

        /// <summary>
        /// Deletes the given paths via the shell with FOF_ALLOWUNDO (recycle bin). The shell's
        /// own confirmation and progress dialogs are deliberately left enabled (no
        /// FOF_SILENT / FOF_NOCONFIRMDIALOG), matching Everything and Explorer.
        /// </summary>
        public FileOperationResult Delete(IEnumerable<string> paths) =>
            Perform(FileOperationKind.Delete, paths?.Select(path => (path, (string?)null)), null);

        /// <summary>
        /// Permanently deletes the given paths via the shell (ACTION-008, Shift+Delete). The
        /// session leaves out FOF_ALLOWUNDO for this kind, so the shell asks its own
        /// "permanently delete?" confirmation and shows its progress UI, like Explorer.
        /// </summary>
        public FileOperationResult DeletePermanent(IEnumerable<string> paths) =>
            Perform(FileOperationKind.DeletePermanent, paths?.Select(path => (path, (string?)null)), null);

        /// <summary>Copies the given paths into the destination folder via the shell.</summary>
        public FileOperationResult CopyTo(IEnumerable<string> paths, string destinationFolder) =>
            Perform(FileOperationKind.Copy, paths?.Select(path => (path, (string?)null)), destinationFolder);

        /// <summary>Moves the given paths into the destination folder via the shell.</summary>
        public FileOperationResult MoveTo(IEnumerable<string> paths, string destinationFolder) =>
            Perform(FileOperationKind.Move, paths?.Select(path => (path, (string?)null)), destinationFolder);

        /// <summary>
        /// Renames a single file system item in place via the shell (IFileOperation.RenameItem),
        /// Everything/F2 parity. Undoable through Explorer's Edit &gt; Undo (FOF_ALLOWUNDO).
        /// </summary>
        public FileOperationResult Rename(string path, string newName) =>
            Perform(FileOperationKind.Rename, new[] { (path, (string?)newName) }, destination: null);

        /// <summary>
        /// Renames many items in ONE shell IFileOperation batch: every RenameItem op is queued
        /// first (same queue pattern as Files Community's QueueRenameOperation), then a single
        /// PerformOperations runs them, so the shell's native conflict/progress UI handles the
        /// whole set at once. This compatibility wrapper is true only when the shell completed
        /// its queued requests without reported queue failures or an abort. Per-item completion
        /// is not confirmed because no progress sink is installed.
        /// </summary>
        public bool RenameMany(IEnumerable<(string Path, string NewName)> items)
        {
            var result = RenameManyWithOutcome(items);
            return !result.NeedsAttention;
        }

        public FileOperationResult RenameManyWithOutcome(IEnumerable<(string Path, string NewName)> items)
        {
            return Perform(
                FileOperationKind.Rename,
                items?.Select(item => (item.Path, (string?)item.NewName)),
                destination: null
            );
        }

        /// <summary>
        /// Puts the given paths on the clipboard as a file drop list marked for copy.
        /// Implemented with System.Windows.Clipboard (WPF DataObject, converted to OLE by WPF):
        /// CF_HDROP + "Preferred DropEffect" = DROPEFFECT_COPY.
        /// </summary>
        public void CopyToClipboard(IEnumerable<string> paths) => SetClipboard(paths, isCut: false);

        /// <summary>
        /// Puts the given paths on the clipboard as a file drop list marked for cut.
        /// CF_HDROP + "Preferred DropEffect" = DROPEFFECT_MOVE, so Explorer pastes it as a move.
        /// </summary>
        public void CutToClipboard(IEnumerable<string> paths) => SetClipboard(paths, isCut: true);

        /// <summary>
        /// Reads the clipboard file drop list and whether it is marked as cut.
        /// Returns false when the clipboard holds no file drop list; never throws.
        /// </summary>
        public static bool TryGetClipboardFiles(out IReadOnlyList<string> files, out bool isCut)
        {
            files = Array.Empty<string>();
            isCut = false;
            try
            {
                if (!Clipboard.ContainsFileDropList())
                    return false;

                var dropList = Clipboard.GetFileDropList();
                var paths = new List<string>(dropList.Count);
                foreach (var path in dropList)
                {
                    if (!string.IsNullOrWhiteSpace(path))
                        paths.Add(path);
                }

                if (paths.Count == 0)
                    return false;

                isCut = ReadPreferredDropEffectIsCut();
                files = paths;
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Failed to read the clipboard file drop list.");
                return false;
            }
        }

        private static void SetClipboard(IEnumerable<string>? paths, bool isCut)
        {
            try
            {
                var dropList = new StringCollection();
                if (paths != null)
                {
                    foreach (var path in paths)
                    {
                        if (!string.IsNullOrWhiteSpace(path))
                            dropList.Add(path);
                    }
                }

                if (dropList.Count == 0)
                    return;

                var data = new DataObject();
                data.SetFileDropList(dropList);
                using var effect = new MemoryStream(PreferredDropEffectCodec.Encode(isCut));
                data.SetData(PreferredDropEffectCodec.FormatName, effect);
                Clipboard.SetDataObject(data, true);
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Failed to put files on the clipboard.");
            }
        }

        private static bool ReadPreferredDropEffectIsCut()
        {
            try
            {
                if (Clipboard.GetData(PreferredDropEffectCodec.FormatName) is not MemoryStream stream)
                    return false;

                return PreferredDropEffectCodec.DecodeIsCut(stream.ToArray());
            }
            catch (Exception ex)
            {
                Logger.Warn(ex, "Failed to read the clipboard Preferred DropEffect; assuming copy.");
                return false;
            }
        }

        private FileOperationResult Perform(
            FileOperationKind kind,
            IEnumerable<(string Path, string? NewName)>? items,
            string? destination
        )
        {
            var issues = new List<FileOperationIssue>();
            var normalizedItems = new List<(string Path, string? NewName)>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (items != null)
                {
                    foreach (var (path, newName) in items)
                    {
                        if (string.IsNullOrWhiteSpace(path))
                        {
                            issues.Add(
                                new FileOperationIssue(
                                    FileOperationFailureStage.InvalidInput,
                                    path,
                                    null,
                                    "The source path is blank; this item was skipped."
                                )
                            );
                            continue;
                        }

                        if (kind == FileOperationKind.Rename && string.IsNullOrWhiteSpace(newName))
                        {
                            issues.Add(
                                new FileOperationIssue(
                                    FileOperationFailureStage.InvalidInput,
                                    path,
                                    null,
                                    "The rename target is blank; this item was skipped."
                                )
                            );
                            continue;
                        }

                        if (!seen.Add(path))
                            continue;

                        normalizedItems.Add((path, newName));
                    }
                }
            }
            catch (Exception exception)
            {
                Logger.Error(exception, "Failed to enumerate paths for a shell file operation.");
                return new FileOperationResult(
                    FileOperationStatus.NotStarted,
                    normalizedItems.Count + InvalidInputCountFrom(issues),
                    queuedCount: 0,
                    performWasCalled: false,
                    performHResult: null,
                    abortQueryHResult: null,
                    operationsAborted: null,
                    issues: issues
                        .Concat(
                            new[]
                            {
                                new FileOperationIssue(
                                    FileOperationFailureStage.Unexpected,
                                    null,
                                    exception.HResult,
                                    exception.Message
                                ),
                            }
                        )
                        .ToArray()
                );
            }

            var requestedCount = normalizedItems.Count + InvalidInputCountFrom(issues);
            if (requestedCount == 0)
                return new FileOperationResult(
                    FileOperationStatus.NoOp,
                    requestedCount: 0,
                    queuedCount: 0,
                    performWasCalled: false,
                    performHResult: null,
                    abortQueryHResult: null,
                    operationsAborted: null,
                    issues: Array.Empty<FileOperationIssue>()
                );

            if (normalizedItems.Count == 0)
                return new FileOperationResult(
                    FileOperationStatus.NotStarted,
                    requestedCount,
                    queuedCount: 0,
                    performWasCalled: false,
                    performHResult: null,
                    abortQueryHResult: null,
                    operationsAborted: null,
                    issues: issues
                );

            var queuedCount = 0;
            var performWasCalled = false;
            int? performHResult = null;
            int? abortQueryHResult = null;
            bool? operationsAborted = null;
            var performSucceeded = false;
            var abortQuerySucceeded = false;
            var status = FileOperationStatus.NotStarted;
            IFileOperationSession? session = null;

            if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
            {
                const string detail = "Shell file operations require an STA thread.";
                Logger.Error("{0} Operation skipped.", detail);
                issues.Add(new FileOperationIssue(FileOperationFailureStage.Apartment, null, null, detail));
                return new FileOperationResult(
                    status,
                    requestedCount,
                    queuedCount,
                    performWasCalled,
                    performHResult,
                    abortQueryHResult,
                    operationsAborted,
                    issues
                );
            }

            try
            {
                session = _sessionFactory();
                var initialized = false;
                try
                {
                    var initializeHResult = session.Initialize(kind, destination, out var initializeFailureStage);
                    if (initializeHResult >= 0)
                    {
                        initialized = true;
                    }
                    else
                    {
                        issues.Add(
                            new FileOperationIssue(
                                initializeFailureStage,
                                destination,
                                initializeHResult,
                                "The shell operation could not be initialized."
                            )
                        );
                        Logger.Error(
                            "IFileOperation initialization failed at {0} with HRESULT 0x{1:X8}.",
                            initializeFailureStage,
                            initializeHResult
                        );
                    }
                }
                catch (Exception exception)
                {
                    issues.Add(
                        new FileOperationIssue(
                            FileOperationFailureStage.Unexpected,
                            destination,
                            exception.HResult,
                            exception.Message
                        )
                    );
                    Logger.Error(exception, "Could not initialize the shell file operation.");
                }

                if (initialized)
                {
                    foreach (var (path, newName) in normalizedItems)
                    {
                        try
                        {
                            var hr = session.Queue(path, newName, out var failureStage);
                            if (hr >= 0)
                            {
                                queuedCount++;
                                continue;
                            }

                            issues.Add(
                                new FileOperationIssue(failureStage, path, hr, "The shell did not accept this item.")
                            );
                            Logger.Error(
                                "IFileOperation {0} failed for {1} with HRESULT 0x{2:X8}.",
                                failureStage,
                                path,
                                hr
                            );
                        }
                        catch (Exception exception)
                        {
                            issues.Add(
                                new FileOperationIssue(
                                    FileOperationFailureStage.Queue,
                                    path,
                                    exception.HResult,
                                    exception.Message
                                )
                            );
                            Logger.Error(exception, "Could not queue shell file operation for {0}.", path);
                        }
                    }

                    if (queuedCount > 0)
                    {
                        performWasCalled = true;
                        try
                        {
                            var hrPerform = session.PerformOperations();
                            performHResult = hrPerform;
                            performSucceeded = hrPerform >= 0;
                            if (hrPerform < 0)
                            {
                                issues.Add(
                                    new FileOperationIssue(
                                        FileOperationFailureStage.Perform,
                                        null,
                                        hrPerform,
                                        "IFileOperation.PerformOperations failed."
                                    )
                                );
                                Logger.Error(
                                    "IFileOperation.PerformOperations failed with HRESULT 0x{0:X8}.",
                                    hrPerform
                                );
                            }
                        }
                        catch (Exception exception)
                        {
                            performHResult = exception.HResult;
                            issues.Add(
                                new FileOperationIssue(
                                    FileOperationFailureStage.Perform,
                                    null,
                                    exception.HResult,
                                    exception.Message
                                )
                            );
                            Logger.Error(exception, "IFileOperation.PerformOperations threw.");
                        }

                        var rawAborted = 0;
                        try
                        {
                            var hrAbortQuery = session.GetAnyOperationsAborted(out rawAborted);
                            abortQueryHResult = hrAbortQuery;
                            if (hrAbortQuery >= 0)
                            {
                                abortQuerySucceeded = true;
                                operationsAborted = rawAborted != 0;
                            }
                            else
                                issues.Add(
                                    new FileOperationIssue(
                                        FileOperationFailureStage.AbortQuery,
                                        null,
                                        hrAbortQuery,
                                        "IFileOperation.GetAnyOperationsAborted failed."
                                    )
                                );
                        }
                        catch (Exception exception)
                        {
                            abortQueryHResult = exception.HResult;
                            issues.Add(
                                new FileOperationIssue(
                                    FileOperationFailureStage.AbortQuery,
                                    null,
                                    exception.HResult,
                                    exception.Message
                                )
                            );
                            Logger.Error(exception, "IFileOperation.GetAnyOperationsAborted threw.");
                        }

                        status =
                            !performSucceeded ? FileOperationStatus.ShellFailed
                            : !abortQuerySucceeded ? FileOperationStatus.AbortStatusUnavailable
                            : operationsAborted == true ? FileOperationStatus.Stopped
                            : FileOperationStatus.ShellCompleted;
                    }
                }
            }
            catch (Exception exception)
            {
                issues.Add(
                    new FileOperationIssue(
                        FileOperationFailureStage.Unexpected,
                        null,
                        exception.HResult,
                        exception.Message
                    )
                );
                status = performWasCalled ? FileOperationStatus.ShellFailed : FileOperationStatus.NotStarted;
                Logger.Error(exception, "Failed to perform the shell file operation.");
            }
            finally
            {
                try
                {
                    session?.Dispose();
                }
                catch (Exception exception)
                {
                    issues.Add(
                        new FileOperationIssue(
                            FileOperationFailureStage.Unexpected,
                            null,
                            exception.HResult,
                            exception.Message
                        )
                    );
                    Logger.Error(exception, "Failed to release the shell file operation session.");
                }
            }

            return new FileOperationResult(
                status,
                requestedCount,
                queuedCount,
                performWasCalled,
                performHResult,
                abortQueryHResult,
                operationsAborted,
                issues
            );
        }

        private static int InvalidInputCountFrom(IEnumerable<FileOperationIssue> issues) =>
            issues.Count(issue => issue.Stage == FileOperationFailureStage.InvalidInput);

        private sealed class ComFileOperationSession : IFileOperationSession
        {
            private const int E_FAIL = unchecked((int)0x80004005);
            private const int E_INVALIDARG = unchecked((int)0x80070057);
            private readonly IFileOperation _operation = (IFileOperation)new CFileOperation();
            private readonly List<IntPtr> _sourcePointers = new();
            private IntPtr _destinationPointer;
            private FileOperationKind _kind;

            public int Initialize(
                FileOperationKind kind,
                string? destination,
                out FileOperationFailureStage failureStage
            )
            {
                _kind = kind;
                // Without FOF_ALLOWUNDO a delete is permanent and the shell asks for confirmation.
                var hr = _operation.SetOperationFlags(
                    kind == FileOperationKind.DeletePermanent ? FOF_NOCONFIRMMKDIR : FOF_DEFAULT_FOR_MOVE
                );
                if (hr < 0)
                {
                    failureStage = FileOperationFailureStage.SetFlags;
                    return hr;
                }

                if (kind is FileOperationKind.Copy or FileOperationKind.Move)
                {
                    hr = CreateShellItem(destination, out _destinationPointer);
                    if (hr < 0)
                    {
                        failureStage = FileOperationFailureStage.CreateDestination;
                        return hr;
                    }
                }

                failureStage = default;
                return 0;
            }

            public int Queue(string path, string? newName, out FileOperationFailureStage failureStage)
            {
                var hr = CreateShellItem(path, out var itemPointer);
                if (hr < 0)
                {
                    failureStage = FileOperationFailureStage.CreateSource;
                    return hr;
                }

                _sourcePointers.Add(itemPointer);
                hr = _kind switch
                {
                    FileOperationKind.Copy => _operation.CopyItem(
                        itemPointer,
                        _destinationPointer,
                        IntPtr.Zero,
                        IntPtr.Zero
                    ),
                    FileOperationKind.Move => _operation.MoveItem(
                        itemPointer,
                        _destinationPointer,
                        IntPtr.Zero,
                        IntPtr.Zero
                    ),
                    FileOperationKind.Rename => _operation.RenameItem(
                        itemPointer,
                        newName ?? string.Empty,
                        IntPtr.Zero
                    ),
                    _ => _operation.DeleteItem(itemPointer, IntPtr.Zero),
                };
                failureStage = FileOperationFailureStage.Queue;
                return hr;
            }

            public int PerformOperations() => _operation.PerformOperations();

            public int GetAnyOperationsAborted(out int aborted) => _operation.GetAnyOperationsAborted(out aborted);

            public void Dispose()
            {
                foreach (var pointer in _sourcePointers)
                {
                    if (pointer != IntPtr.Zero)
                        Marshal.Release(pointer);
                }

                if (_destinationPointer != IntPtr.Zero)
                    Marshal.Release(_destinationPointer);

                Marshal.ReleaseComObject(_operation);
            }

            private static int CreateShellItem(string? path, out IntPtr shellItem)
            {
                shellItem = IntPtr.Zero;
                if (string.IsNullOrWhiteSpace(path))
                    return E_INVALIDARG;

                var iidShellItem = new Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE"); // IShellItem
                var hr = SHCreateItemFromParsingName(path, IntPtr.Zero, in iidShellItem, out shellItem);
                if (hr < 0)
                    return hr;
                return shellItem == IntPtr.Zero ? E_FAIL : hr;
            }
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHCreateItemFromParsingName(
            [MarshalAs(UnmanagedType.LPWStr)] string pszPath,
            IntPtr pbc,
            in Guid riid,
            out IntPtr ppv
        );

        // Not sealed: casting the co-class to the ComImport interface requires an unsealed class.
        [ComImport]
        [Guid("3AD05575-8857-4850-9277-11B85BDB8E09")]
        private class CFileOperation { }

        /// <summary>IFileOperation ABI declaration, including unused slots in Windows SDK order.</summary>
        [ComImport]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        [Guid("947AAB5F-0A5C-4C13-B4D6-4BF7836FC9F8")]
        private interface IFileOperation
        {
            [PreserveSig]
            int Advise(IntPtr pfops, out uint pdwCookie);

            [PreserveSig]
            int Unadvise(uint dwCookie);

            [PreserveSig]
            int SetOperationFlags(uint fFlags);

            [PreserveSig]
            int SetProgressMessage([MarshalAs(UnmanagedType.LPWStr)] string pszMessage);

            [PreserveSig]
            int SetProgressDialog(IntPtr popd);

            [PreserveSig]
            int SetProperties(IntPtr pproparray);

            [PreserveSig]
            int SetOwnerWindow(IntPtr hwndOwner);

            [PreserveSig]
            int ApplyPropertiesToItem(IntPtr psiItem);

            [PreserveSig]
            int ApplyPropertiesToItems(IntPtr punkItems);

            [PreserveSig]
            int RenameItem(IntPtr psiItem, [MarshalAs(UnmanagedType.LPWStr)] string pszNewName, IntPtr pfopsItem);

            [PreserveSig]
            int RenameItems(IntPtr ppsiItemArray, IntPtr pszNewName);

            [PreserveSig]
            int MoveItem(IntPtr psiItem, IntPtr psiDestinationFolder, IntPtr pszNewName, IntPtr pfopsItem);

            [PreserveSig]
            int MoveItems(IntPtr ppsiItemArray, IntPtr psiDestinationFolder);

            [PreserveSig]
            int CopyItem(IntPtr psiItem, IntPtr psiDestinationFolder, IntPtr pszCopyName, IntPtr pfopsItem);

            [PreserveSig]
            int CopyItems(IntPtr ppsiItemArray, IntPtr psiDestinationFolder);

            [PreserveSig]
            int DeleteItem(IntPtr psiItem, IntPtr pfopsItem);

            [PreserveSig]
            int DeleteItems(IntPtr ppsiItemArray);

            [PreserveSig]
            int NewItem(
                IntPtr psiDestinationFolder,
                uint dwFileAttributes,
                IntPtr pszName,
                IntPtr pszTemplateName,
                IntPtr pfopsItem
            );

            [PreserveSig]
            int PerformOperations();

            [PreserveSig]
            int GetAnyOperationsAborted(out int pfAnyOperationsAborted);
        }
    }
}
