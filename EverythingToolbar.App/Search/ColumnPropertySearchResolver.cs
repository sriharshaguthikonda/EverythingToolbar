using System;
using System.Collections.Generic;
using EverythingToolbar.Core.Data;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Builds the column-header search commands (SEARCH-052, SEARCH-063) from a column's
    /// stable layout key. Built-in columns map through their keys; dynamic property columns
    /// (Property-N keys) resolve their canonical name through the generated built-in
    /// catalogue. Every builder returns null for keys without a known property, so callers can
    /// omit the command instead of offering a broken one.
    /// </summary>
    public static class ColumnPropertySearchResolver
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

        /// <summary>The Everything canonical property name behind a column, or null.</summary>
        public static string? TryGetCanonicalName(string? columnKey)
        {
            if (string.IsNullOrEmpty(columnKey))
                return null;

            if (BuiltInCanonicals.TryGetValue(columnKey, out var canonical))
                return canonical;

            if (
                columnKey.StartsWith(DynamicKeyPrefix, StringComparison.Ordinal)
                && uint.TryParse(columnKey[DynamicKeyPrefix.Length..], out var propertyId)
            )
                return EverythingBuiltInProperties.ById(propertyId)?.CanonicalName;

            return null;
        }

        /// <summary>
        /// The dupe:&lt;property&gt; term for the Find Duplicates command (SEARCH-052), which
        /// keeps only rows sharing a value of the column's property.
        /// </summary>
        public static string? TryBuildDuplicatesTerm(string? columnKey) =>
            TryGetCanonicalName(columnKey) is { } canonical ? $"dupe:{canonical}" : null;

        /// <summary>
        /// The &lt;property&gt;: term for the Search For command (SEARCH-063): a property-
        /// restricted search ready for the user's value, same as Everything's own
        /// Search for Property header command.
        /// </summary>
        public static string? TryBuildPropertySearchTerm(string? columnKey) =>
            TryGetCanonicalName(columnKey) is { } canonical ? $"{canonical}:" : null;
    }
}
