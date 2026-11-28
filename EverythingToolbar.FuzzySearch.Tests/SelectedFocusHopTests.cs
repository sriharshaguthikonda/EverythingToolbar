using System;
using System.Linq;
using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Tests for SelectedFocusHop (RESULTS-027): F4 / Shift+F4 hop between the selected results.
    /// </summary>
    public class SelectedFocusHopTests
    {
        private static int[] Parse(string csv) =>
            string.IsNullOrEmpty(csv) ? Array.Empty<int>() : csv.Split(',').Select(int.Parse).ToArray();

        [Theory]
        [InlineData("2,5,9", 5, true, 9)]
        [InlineData("2,5,9", 5, false, 2)]
        [InlineData("2,5,9", 9, true, 2)]
        [InlineData("2,5,9", 2, false, 9)]
        [InlineData("2,5,9", -1, true, 2)]
        [InlineData("2,5,9", -1, false, 9)]
        [InlineData("2,5,9", 6, true, 9)]
        [InlineData("2,5,9", 6, false, 5)]
        [InlineData("4", 4, true, 4)]
        [InlineData("4", 0, true, 4)]
        [InlineData("", 3, true, -1)]
        [InlineData("", 3, false, -1)]
        [InlineData("3,3,1", 3, true, 1)]
        [InlineData("3,3,1", 2, false, 1)]
        public void FindsTheAdjacentSelectedIndex(string selectedCsv, int current, bool forward, int expected)
        {
            var indices = Parse(selectedCsv);
            Assert.Equal(expected, SelectedFocusHop.FindIndex(indices, current, forward));
        }

        [Fact]
        public void NullThrows() =>
            Assert.Throws<ArgumentNullException>(() => SelectedFocusHop.FindIndex(null!, 0, true));
    }
}
