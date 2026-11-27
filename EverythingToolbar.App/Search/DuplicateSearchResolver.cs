using System;
using System.Collections.Generic;
using EverythingToolbar.Core.Data;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Builds the dupe:&lt;property&gt; search term for the column-header "Find Duplicates"
    /// command (SEARCH-052). Built-in columns map through their stable layout keys; dynamic
    /// property columns (Property-N keys) resolve their canonical name through the generated
    /// built-in catalogue. Returns null for keys without a known property, so callers can skip
    /// them instead of offering a broken command.
    /// </summary>
    public static class DuplicateSearchResolver
    {
        private const string DynamicKeyPrefix = "Property-";

        private static readonly Dictionary<string, string> BuiltInCanonicals = new(StringComparer.Ordinal)
        {
            ["Name"] = "name",
            ["Path"] = "path",
            ["Size"] = "size",
            ["DateModified"] = "date-modified",
            ["DateCreated"] = "date-created",
            ["Extension"] = "extension",
            ["TypeName"] = "type-name",
            ["Attributes"] = "attributes",
            ["DateAccessed"] = "date-accessed",
            ["DateRecentlyChanged"] = "date-recently-changed",
            ["DateRun"] = "date-run",
            ["RunCount"] = "run-count",
        };

        public static string? TryBuildSearchTerm(string? columnKey)
        {
            if (string.IsNullOrEmpty(columnKey))
                return null;

            if (BuiltInCanonicals.TryGetValue(columnKey, out var canonical))
                return $"dupe:{canonical}";

            if (
                columnKey.StartsWith(DynamicKeyPrefix, StringComparison.Ordinal)
                && uint.TryParse(columnKey[DynamicKeyPrefix.Length..], out var propertyId)
            )
            {
                var seed = EverythingBuiltInProperties.ById(propertyId);
                if (seed is not null)
                    return $"dupe:{seed.CanonicalName}";
            }

            return null;
        }
    }
}
