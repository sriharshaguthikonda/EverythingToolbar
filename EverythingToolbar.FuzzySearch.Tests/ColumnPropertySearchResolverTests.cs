using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Pins the column-header search commands (SEARCH-052, SEARCH-063): built-in layout keys
    /// and dynamic Property-N keys resolve through their canonical property names into
    /// dupe:&lt;property&gt; and &lt;property&gt;: terms; unknown or malformed keys produce
    /// null so the commands are not offered.
    /// </summary>
    public class ColumnPropertySearchResolverTests
    {
        [Theory]
        [InlineData("Name", "name")]
        [InlineData("Path", "path")]
        [InlineData("Size", "size")]
        [InlineData("DateModified", "date-modified")]
        [InlineData("DateCreated", "date-created")]
        [InlineData("Extension", "extension")]
        [InlineData("TypeName", "type-name")]
        [InlineData("Attributes", "attributes")]
        [InlineData("DateAccessed", "date-accessed")]
        [InlineData("DateRecentlyChanged", "date-recently-changed")]
        [InlineData("DateRun", "date-run")]
        [InlineData("RunCount", "run-count")]
        public void BuiltInColumnKeysMapToCanonicalNames(string columnKey, string expected)
        {
            Assert.Equal(expected, ColumnPropertySearchResolver.TryGetCanonicalName(columnKey));
        }

        [Theory]
        [InlineData("Property-25", "title")]
        [InlineData("Property-18", "length")]
        [InlineData("Property-13", "width")]
        [InlineData("Property-417", "separator")]
        public void DynamicColumnKeysResolveThroughTheCatalogue(string columnKey, string expected)
        {
            Assert.Equal(expected, ColumnPropertySearchResolver.TryGetCanonicalName(columnKey));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("NoSuchColumn")]
        [InlineData("Property-9999")]
        [InlineData("Property-not-a-number")]
        public void UnknownKeysReturnNull(string? columnKey)
        {
            Assert.Null(ColumnPropertySearchResolver.TryGetCanonicalName(columnKey));
        }

        [Theory]
        [InlineData("Name", "dupe:name")]
        [InlineData("Size", "dupe:size")]
        [InlineData("DateModified", "dupe:date-modified")]
        [InlineData("Property-25", "dupe:title")]
        public void DuplicatesTermsAreBuiltFromTheCanonicalName(string columnKey, string expected)
        {
            Assert.Equal(expected, ColumnPropertySearchResolver.TryBuildDuplicatesTerm(columnKey));
        }

        [Theory]
        [InlineData("Name", "name:")]
        [InlineData("Size", "size:")]
        [InlineData("DateModified", "date-modified:")]
        [InlineData("Property-25", "title:")]
        public void PropertySearchTermsEndWithTheCanonicalColon(string columnKey, string expected)
        {
            Assert.Equal(expected, ColumnPropertySearchResolver.TryBuildPropertySearchTerm(columnKey));
        }

        [Fact]
        public void UnresolvableKeysBuildNoTerms()
        {
            Assert.Null(ColumnPropertySearchResolver.TryBuildDuplicatesTerm("NoSuchColumn"));
            Assert.Null(ColumnPropertySearchResolver.TryBuildPropertySearchTerm("Property-9999"));
        }
    }
}
