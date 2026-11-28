using System;
using System.Collections.Generic;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Focus next and previous selected (RESULTS-027): F4 moves the keyboard focus to the next
    /// selected result, Shift+F4 to the previous one, wrapping around at both ends.
    /// </summary>
    public static class SelectedFocusHop
    {
        /// <summary>
        /// The selected index after <paramref name="currentIndex"/> when walking forward, or before
        /// it when walking backward, wrapping around. Duplicates are ignored and order does not
        /// matter. -1 when nothing is selected.
        /// </summary>
        public static int FindIndex(IReadOnlyList<int> selectedIndices, int currentIndex, bool forward)
        {
            ArgumentNullException.ThrowIfNull(selectedIndices);

            var indices = new List<int>(new HashSet<int>(selectedIndices));
            if (indices.Count == 0)
                return -1;

            indices.Sort();
            if (forward)
            {
                foreach (var index in indices)
                {
                    if (index > currentIndex)
                        return index;
                }

                return indices[0];
            }

            for (var i = indices.Count - 1; i >= 0; i--)
            {
                if (indices[i] < currentIndex)
                    return indices[i];
            }

            return indices[^1];
        }
    }
}
