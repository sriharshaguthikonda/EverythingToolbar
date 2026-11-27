using System;
using System.Collections.Generic;
using System.Globalization;

namespace EverythingToolbar.Core.Data
{
    /// <summary>
    /// Parses and serializes the user's enabled dynamic property columns. The persisted form is
    /// an ordered, pipe-separated list of Everything property ids ("25|18"); the order in the
    /// string is the order the columns appear in. Name (0) and Path (1) always exist as built-in
    /// columns and can never be dynamic.
    /// </summary>
    public static class DynamicPropertyColumnState
    {
        public const uint NamePropertyId = 0;
        public const uint PathPropertyId = 1;
        public const int MaxDynamicColumns = 32;

        public static IReadOnlyList<uint> Parse(string? saved)
        {
            var ids = new List<uint>();
            if (string.IsNullOrWhiteSpace(saved))
                return ids;

            foreach (var raw in saved.Split('|'))
            {
                if (
                    !uint.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
                    || id == NamePropertyId
                    || id == PathPropertyId
                    || ids.Contains(id)
                )
                    continue;

                ids.Add(id);
                if (ids.Count >= MaxDynamicColumns)
                    break;
            }

            return ids;
        }

        public static string Serialize(IEnumerable<uint> ids)
        {
            var serialized = new List<string>();
            var included = new HashSet<uint>();
            foreach (var id in ids)
            {
                if (id == NamePropertyId || id == PathPropertyId || !included.Add(id))
                    continue;
                if (serialized.Count >= MaxDynamicColumns)
                    break;

                serialized.Add(id.ToString(CultureInfo.InvariantCulture));
            }

            return string.Join("|", serialized);
        }

        /// <summary>Adds the selected ids to the enabled set, keeping the existing order first.</summary>
        public static string Merge(string? saved, IEnumerable<uint> addedIds)
        {
            var merged = new List<uint>(Parse(saved));
            foreach (var id in addedIds)
                if (!merged.Contains(id))
                    merged.Add(id);

            return Serialize(merged);
        }

        /// <summary>Removes one id from the enabled set; other ids keep their relative order.</summary>
        public static string Remove(string? saved, uint removedId)
        {
            var remaining = new List<uint>(Parse(saved));
            remaining.Remove(removedId);
            return Serialize(remaining);
        }

        /// <summary>Stable key for the shared column-layout persistence ("Property-25").</summary>
        public static string ColumnKey(uint id) => $"Property-{id.ToString(CultureInfo.InvariantCulture)}";
    }
}
