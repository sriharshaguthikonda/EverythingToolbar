using System;
using System.Collections.Generic;

namespace EverythingToolbar.Core.Data
{
    /// <summary>
    /// Computes the secondary/tertiary sort list for a Shift-click on a results column header
    /// (RESULTS-007). A slot that holds the clicked column cycles ascending → descending →
    /// cleared; a click on a different column fills the first empty slot; when both slots are
    /// full the oldest entry is shifted out. An empty slot is the (Name, false) default, since
    /// a Name secondary would be redundant with the primary sort anyway. Returns null when the
    /// click changes nothing, so the caller can skip the rebuild.
    /// </summary>
    public static class SecondarySortShiftResolver
    {
        // Everything supports a primary plus two secondary sorts.
        private const int MaxSecondarySortCount = 2;

        public static IReadOnlyList<(SortBy SortBy, bool Descending)>? Next(
            IReadOnlyList<(SortBy SortBy, bool Descending)>? current,
            SortBy clicked
        )
        {
            var slots = new (SortBy SortBy, bool Descending)[MaxSecondarySortCount];
            if (current is not null)
                for (var i = 0; i < Math.Min(current.Count, slots.Length); i++)
                    slots[i] = current[i];

            for (var slot = 0; slot < slots.Length; slot++)
            {
                if (slots[slot].SortBy != clicked)
                    continue;

                if (!slots[slot].Descending)
                {
                    slots[slot] = (clicked, true);
                    return Changed(slots, current);
                }

                slots[slot] = default;
                return Changed(slots, current);
            }

            for (var slot = 0; slot < slots.Length; slot++)
            {
                if (slots[slot].SortBy != default)
                    continue;

                slots[slot] = (clicked, false);
                return Changed(slots, current);
            }

            slots[0] = slots[1];
            slots[1] = (clicked, false);
            return Changed(slots, current);
        }

        private static IReadOnlyList<(SortBy SortBy, bool Descending)>? Changed(
            (SortBy SortBy, bool Descending)[] slots,
            IReadOnlyList<(SortBy SortBy, bool Descending)>? current
        )
        {
            if (
                current is not null
                && current.Count == slots.Length
                && current[0] == slots[0]
                && current[1] == slots[1]
            )
                return null;

            return slots;
        }
    }
}
