using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EverythingToolbar.Core.Data
{
    /// <summary>Serializes and validates user-defined result-column layout settings.</summary>
    public static class ColumnLayoutPersistence
    {
        public const double MaximumColumnWidth = 4096;

        public static IReadOnlyList<string> RestoreOrder(IEnumerable<string> knownKeys, string? savedOrder)
        {
            var known = DistinctKeys(knownKeys).ToArray();
            var knownSet = new HashSet<string>(known, StringComparer.Ordinal);
            var ordered = new List<string>(known.Length);
            var included = new HashSet<string>(StringComparer.Ordinal);

            if (!string.IsNullOrWhiteSpace(savedOrder))
            {
                foreach (var rawKey in savedOrder.Split('|'))
                {
                    var key = rawKey.Trim();
                    if (knownSet.Contains(key) && included.Add(key))
                        ordered.Add(key);
                }
            }

            foreach (var key in known)
            {
                if (included.Add(key))
                    ordered.Add(key);
            }

            return ordered;
        }

        public static string SerializeOrder(IEnumerable<string> orderedKeys)
        {
            return string.Join("|", DistinctKeys(orderedKeys));
        }

        public static IReadOnlyDictionary<string, double> ParseWidths(
            string? serializedWidths,
            IEnumerable<string> knownKeys
        )
        {
            var known = new HashSet<string>(DistinctKeys(knownKeys), StringComparer.Ordinal);
            var parsed = new Dictionary<string, double>(StringComparer.Ordinal);
            if (string.IsNullOrWhiteSpace(serializedWidths))
                return parsed;

            foreach (var entry in serializedWidths.Split('|'))
            {
                var separator = entry.IndexOf('=');
                if (separator <= 0 || separator == entry.Length - 1)
                    continue;

                var key = entry[..separator].Trim();
                var value = entry[(separator + 1)..].Trim();
                if (!known.Contains(key) || parsed.ContainsKey(key))
                    continue;

                if (
                    double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var width)
                    && IsValidWidth(width)
                )
                    parsed.Add(key, width);
            }

            return parsed;
        }

        public static string SerializeWidths(IEnumerable<KeyValuePair<string, double>> widths)
        {
            var entries = new List<string>();
            var included = new HashSet<string>(StringComparer.Ordinal);
            foreach (var pair in widths)
            {
                if (!IsValidKey(pair.Key) || !IsValidWidth(pair.Value) || !included.Add(pair.Key))
                    continue;

                entries.Add(pair.Key + "=" + pair.Value.ToString("R", CultureInfo.InvariantCulture));
            }

            return string.Join("|", entries);
        }

        public static bool IsValidWidth(double width)
        {
            return !double.IsNaN(width) && !double.IsInfinity(width) && width > 0 && width <= MaximumColumnWidth;
        }

        private static IEnumerable<string> DistinctKeys(IEnumerable<string> keys)
        {
            var included = new HashSet<string>(StringComparer.Ordinal);
            foreach (var key in keys)
            {
                if (IsValidKey(key) && included.Add(key))
                    yield return key;
            }
        }

        private static bool IsValidKey(string? key)
        {
            return !string.IsNullOrWhiteSpace(key)
                && key.All(character => char.IsLetterOrDigit(character) || character is '_' or '-');
        }
    }
}
