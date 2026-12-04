using System;
using System.Collections.Generic;
using EverythingToolbar.Core.Helpers;
using FILETIME = System.Runtime.InteropServices.ComTypes.FILETIME;

namespace EverythingToolbar.Core.Data
{
    public sealed record SearchResult(
        string HighlightedPath,
        string HighlightedFileName,
        string FullPathAndFileName,
        bool IsFile,
        long FileSize,
        FILETIME DateModified,
        string? Extension = null,
        string? TypeName = null,
        DateTime? DateCreated = null,
        uint? Attributes = null,
        DateTime? DateAccessed = null,
        DateTime? DateRecentlyChanged = null,
        DateTime? DateRun = null,
        uint? RunCount = null,
        bool IsGroupStart = false,
        string? GroupHeader = null,
        // Text of the dynamic property columns (C01) requested through
        // SearchQuery.ExtraPropertyIds. Null when none were requested. Not part of the
        // positional record equality (rows are compared by their core fields).
        IReadOnlyDictionary<uint, string>? DynamicProperties = null
    )
    {
        public string Path => System.IO.Path.GetDirectoryName(FullPathAndFileName) ?? "";

        public string FileName => System.IO.Path.GetFileName(FullPathAndFileName);

        public string HumanReadableFileSize
        {
            get
            {
                // Everything 1.5 reports folder sizes when folder-size indexing is on; show them
                // like the native UI instead of gating on IsFile. Zero-size folders and unknown
                // (non-positive) sizes stay blank, while 0-byte files still render "0 B".
                if (!IsFile && FileSize <= 0)
                    return string.Empty;

                return FileSizeFormatter.GetHumanReadableFileSize(FileSize);
            }
        }

        public string HumanReadableDateModified
        {
            get
            {
                long dateModified = ((long)DateModified.dwHighDateTime << 32) | (uint)DateModified.dwLowDateTime;
                return DateTime.FromFileTime(dateModified).ToString(DisplayFormats.DateFormat);
            }
        }

        // Format in code rather than a XAML StringFormat: bindings format with the element's
        // Language (fixed en-US), not the thread culture the other date columns use.
        public string HumanReadableDateCreated => DateCreated?.ToString(DisplayFormats.DateFormat) ?? string.Empty;
        public string HumanReadableDateAccessed => DateAccessed?.ToString(DisplayFormats.DateFormat) ?? string.Empty;
        public string HumanReadableDateRecentlyChanged =>
            DateRecentlyChanged?.ToString(DisplayFormats.DateFormat) ?? string.Empty;
        public string HumanReadableDateRun => DateRun?.ToString(DisplayFormats.DateFormat) ?? string.Empty;
        public string HumanReadableAttributes =>
            Attributes is { } value ? ((System.IO.FileAttributes)value).ToString() : string.Empty;
    }
}
