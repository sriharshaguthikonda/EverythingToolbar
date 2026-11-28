using System;
using System.Collections.Generic;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Find and Select (RESULTS-017): locate the first result whose file name contains the query
    /// (case-insensitive substring). Pure logic so the matching rules are unit-testable.
    /// </summary>
    public static class FindAndSelectResolver
    {
        /// <summary>
        /// Index of the first file name containing <paramref name="query"/>, searched from
        /// <paramref name="startIndex"/> onward, or -1 when nothing matches.
        /// </summary>
        public static int FindIndex(IReadOnlyList<string> fileNames, string? query, int startIndex = 0)
        {
            if (fileNames is not { Count: > 0 } || string.IsNullOrEmpty(query))
                return -1;

            for (var i = Math.Clamp(startIndex, 0, fileNames.Count - 1); i < fileNames.Count; i++)
            {
                var name = fileNames[i];
                if (name is not null && name.Contains(query, StringComparison.OrdinalIgnoreCase))
                    return i;
            }

            return -1;
        }

        /// <summary>
        /// Index of the last file name containing <paramref name="query"/> before
        /// <paramref name="beforeIndex"/> (searched from the end), or -1 when nothing matches.
        /// Used for stepping backwards through the matches of a find bar.
        /// </summary>
        public static int FindLastIndexBefore(IReadOnlyList<string> fileNames, string? query, int beforeIndex)
        {
            if (fileNames is not { Count: > 0 } || string.IsNullOrEmpty(query))
                return -1;

            for (var i = Math.Min(beforeIndex, fileNames.Count) - 1; i >= 0; i--)
            {
                var name = fileNames[i];
                if (name is not null && name.Contains(query, StringComparison.OrdinalIgnoreCase))
                    return i;
            }

            return -1;
        }
    }
}
