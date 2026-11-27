using System.Linq;
using System.Text.RegularExpressions;
using EverythingToolbar.App.Search;
using EverythingToolbar.Core.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Pins the Insert Function data and insertion (SEARCH-047): the generated catalogue is
    /// complete and clean, and the caret insertion helper inserts the token exactly at the
    /// caret and reports the caret after it.
    /// </summary>
    public class SearchTextInsertionTests
    {
        [Fact]
        public void CatalogueIsCompleteAndClean()
        {
            Assert.True(SearchFunctionCatalog.All.Count >= 200);

            var names = SearchFunctionCatalog.All.Select(f => f.Name).ToList();
            Assert.Equal(names.Count, names.Distinct().Count());
            Assert.All(names, name => Assert.Matches("^[a-z0-9][a-z0-9\\-]*$", name));
            Assert.All(
                SearchFunctionCatalog.All,
                function => Assert.False(string.IsNullOrWhiteSpace(function.Description))
            );
        }

        [Fact]
        public void CatalogueContainsCoreFunctions()
        {
            Assert.Contains(SearchFunctionCatalog.All, f => f.Name == "size");
            Assert.Contains(SearchFunctionCatalog.All, f => f.Name == "content");
            Assert.Contains(SearchFunctionCatalog.All, f => f.Name == "date-modified");
            Assert.Contains(SearchFunctionCatalog.All, f => f.Name == "add-columns");
        }

        [Fact]
        public void InsertAtCaretInsertsExactlyAtTheCaret()
        {
            var (text, caret) = SearchTextInsertion.InsertAtCaret("abc", 1, "size:");

            Assert.Equal("asize:bc", text);
            Assert.Equal(6, caret);
        }

        [Fact]
        public void InsertAtEmptyTextAppendsAndClampsOutOfRangeCarets()
        {
            var (empty, emptyCaret) = SearchTextInsertion.InsertAtCaret("", 0, "dm:");
            Assert.Equal("dm:", empty);
            Assert.Equal(3, emptyCaret);

            var (clamped, clampedCaret) = SearchTextInsertion.InsertAtCaret("abc", 99, "len:");
            Assert.Equal("abclen:", clamped);
            Assert.Equal(7, clampedCaret);

            var (negative, negativeCaret) = SearchTextInsertion.InsertAtCaret("abc", -5, "ext:");
            Assert.Equal("ext:abc", negative);
            Assert.Equal(4, negativeCaret);
        }
    }
}
