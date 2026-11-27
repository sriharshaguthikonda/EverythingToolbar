using System;
using System.Collections.Generic;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Jump to item by typing (UI-051): match a type-ahead prefix against file names, searching
    /// forward from the current selection first and then wrapping to the top. Pure logic so the
    /// matching rules are unit-testable.
    /// </summary>
    public static class TypeAheadResolver
    {
        public static int FindIndex(IReadOnlyList<string> fileNames, string prefix, int currentIndex)
        {
            if (fileNames is not { Count: > 0 } || string.IsNullOrEmpty(prefix))
                return -1;

            var first = currentIndex < 0 ? 0 : currentIndex;
            for (var i = first; i < fileNames.Count; i++)
            {
                if (Matches(fileNames[i], prefix))
                    return i;
            }

            if (first == 0)
                return -1;

            for (var i = 0; i < first; i++)
            {
                if (Matches(fileNames[i], prefix))
                    return i;
            }

            return -1;
        }

        private static bool Matches(string? name, string prefix)
        {
            return name is not null && name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
        }
    }
}
