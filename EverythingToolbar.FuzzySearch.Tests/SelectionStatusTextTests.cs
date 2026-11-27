using System;
using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Status bar selection summary (RESULTS-019): empty under two items, count text otherwise,
    /// size text only when any selected item reported a size.
    /// </summary>
    public sealed class SelectionStatusTextTests
    {
        [Fact]
        public void FewerThanTwoItemsProduceEmptyText()
        {
            Assert.Equal(string.Empty, SelectionStatusText.Build(0, 0));
            Assert.Equal(string.Empty, SelectionStatusText.Build(1, 12345));
        }

        [Fact]
        public void TwoOrMoreItemsReportTheCount()
        {
            Assert.Equal("2 items selected", SelectionStatusText.Build(2, 0));
            Assert.Equal("5 items selected", SelectionStatusText.Build(5, -1));
        }

        [Fact]
        public void KnownSizesAppendHumanReadableTotal()
        {
            var text = SelectionStatusText.Build(3, 2048);
            Assert.StartsWith("3 items selected, ", text, StringComparison.Ordinal);
            Assert.Contains("2", text, StringComparison.Ordinal);
        }
    }
}
