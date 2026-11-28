using System;
using System.Collections.Generic;
using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Find and Select (RESULTS-017) matching rules: case-insensitive substring on file names,
    /// searched forward from a start index, -1 when nothing matches or the query is empty.
    /// </summary>
    public sealed class FindAndSelectResolverTests
    {
        private static readonly IReadOnlyList<string> Names = new[]
        {
            "Report.docx",
            "notes.txt",
            "ANNUAL-REPORT.xlsx",
            "report2.pdf",
        };

        [Fact]
        public void EmptyQueryReturnsMinusOne()
        {
            Assert.Equal(-1, FindAndSelectResolver.FindIndex(Names, null));
            Assert.Equal(-1, FindAndSelectResolver.FindIndex(Names, ""));
        }

        [Fact]
        public void EmptyListReturnsMinusOne()
        {
            Assert.Equal(-1, FindAndSelectResolver.FindIndex(Array.Empty<string>(), "report"));
        }

        [Fact]
        public void MatchesCaseInsensitivelyFromStart()
        {
            Assert.Equal(0, FindAndSelectResolver.FindIndex(Names, "report"));
        }

        [Fact]
        public void StartIndexSkipsEarlierMatches()
        {
            Assert.Equal(2, FindAndSelectResolver.FindIndex(Names, "report", 1));
            Assert.Equal(3, FindAndSelectResolver.FindIndex(Names, "report", 3));
        }

        [Fact]
        public void StartIndexBeyondEndIsClamped()
        {
            Assert.Equal(3, FindAndSelectResolver.FindIndex(Names, "report", 99));
        }

        [Fact]
        public void NoMatchReturnsMinusOne()
        {
            Assert.Equal(-1, FindAndSelectResolver.FindIndex(Names, "missing"));
        }

        /// <summary>
        /// Step-backwards matching (SEARCH-048): index of the last match before a start index.
        /// </summary>
        [Theory]
        [InlineData(4, "alpha", 2)]
        [InlineData(2, "alpha", 0)]
        [InlineData(3, "ALPHA", 2)]
        [InlineData(4, "zzz", -1)]
        [InlineData(4, "", -1)]
        [InlineData(4, null, -1)]
        [InlineData(99, "alpha", 2)]
        [InlineData(0, "alpha", -1)]
        [InlineData(-3, "alpha", -1)]
        public void FindLastIndexBeforeStepsBackwards(int before, string? query, int expected)
        {
            var names = new[] { "alpha.txt", "beta.txt", "alpha2.txt", "gamma.txt" };
            Assert.Equal(expected, FindAndSelectResolver.FindLastIndexBefore(names, query, before));
        }

        [Fact]
        public void FindLastIndexBeforeHandlesAnEmptyList()
        {
            Assert.Equal(-1, FindAndSelectResolver.FindLastIndexBefore(Array.Empty<string>(), "a", 5));
        }
    }
}
