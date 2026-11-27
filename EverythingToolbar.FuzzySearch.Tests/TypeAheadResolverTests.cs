using System;
using System.Collections.Generic;
using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Type-ahead jump (UI-051) matching rules: case-insensitive prefix on file names, searched
    /// forward from the current selection and wrapped to the top, -1 when nothing matches.
    /// </summary>
    public sealed class TypeAheadResolverTests
    {
        private static readonly IReadOnlyList<string> Names = new[]
        {
            "alpha.txt",
            "Beta.csv",
            "bravo.txt",
            "charlie.pdf",
        };

        [Fact]
        public void EmptyQueryReturnsMinusOne()
        {
            Assert.Equal(-1, TypeAheadResolver.FindIndex(Names, null, 0));
            Assert.Equal(-1, TypeAheadResolver.FindIndex(Names, "", 0));
        }

        [Fact]
        public void EmptyListReturnsMinusOne()
        {
            Assert.Equal(-1, TypeAheadResolver.FindIndex(Array.Empty<string>(), "a", 0));
        }

        [Fact]
        public void MatchesCaseInsensitivelyFromSelection()
        {
            Assert.Equal(1, TypeAheadResolver.FindIndex(Names, "b", 1));
            Assert.Equal(2, TypeAheadResolver.FindIndex(Names, "br", 1));
        }

        [Fact]
        public void WrapsToTopPastTheSelection()
        {
            Assert.Equal(0, TypeAheadResolver.FindIndex(Names, "a", 1));
        }

        [Fact]
        public void NoSelectionStartsAtTop()
        {
            Assert.Equal(0, TypeAheadResolver.FindIndex(Names, "al", -1));
        }

        [Fact]
        public void NoMatchReturnsMinusOne()
        {
            Assert.Equal(-1, TypeAheadResolver.FindIndex(Names, "zzz", 0));
        }
    }
}
