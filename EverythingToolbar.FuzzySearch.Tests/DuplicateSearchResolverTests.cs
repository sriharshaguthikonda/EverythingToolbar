using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Pins the Find Duplicates header command (SEARCH-052): built-in layout keys map to
    /// dupe:&lt;canonical&gt;, dynamic Property-N keys resolve through the generated catalogue,
    /// and unknown or missing keys produce null so the command is not offered.
    /// </summary>
    public class DuplicateSearchResolverTests
    {
        [Theory]
        [InlineData("Name", "dupe:name")]
        [InlineData("Path", "dupe:path")]
        [InlineData("Size", "dupe:size")]
        [InlineData("DateModified", "dupe:date-modified")]
        [InlineData("DateCreated", "dupe:date-created")]
        [InlineData("Extension", "dupe:extension")]
        [InlineData("TypeName", "dupe:type-name")]
        [InlineData("Attributes", "dupe:attributes")]
        [InlineData("DateAccessed", "dupe:date-accessed")]
        [InlineData("DateRecentlyChanged", "dupe:date-recently-changed")]
        [InlineData("DateRun", "dupe:date-run")]
        [InlineData("RunCount", "dupe:run-count")]
        public void BuiltInColumnKeysMapToDupeTerms(string columnKey, string expected)
        {
            Assert.Equal(expected, DuplicateSearchResolver.TryBuildSearchTerm(columnKey));
        }

        [Theory]
        [InlineData("Property-25", "dupe:title")]
        [InlineData("Property-18", "dupe:length")]
        [InlineData("Property-13", "dupe:width")]
        public void DynamicColumnKeysResolveThroughTheCatalogue(string columnKey, string expected)
        {
            Assert.Equal(expected, DuplicateSearchResolver.TryBuildSearchTerm(columnKey));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("NoSuchColumn")]
        [InlineData("Property-9999")]
        [InlineData("Property-not-a-number")]
        public void UnknownKeysReturnNull(string? columnKey)
        {
            Assert.Null(DuplicateSearchResolver.TryBuildSearchTerm(columnKey));
        }
    }
}
