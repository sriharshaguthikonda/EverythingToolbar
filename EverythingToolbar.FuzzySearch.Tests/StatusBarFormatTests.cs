using EverythingToolbar.App.Search;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Helpers;
using Xunit;
using Values = EverythingToolbar.App.Search.StatusBarFormat.Values;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Status bar formats (UI-032): the shared $variable syntax across the three selection states,
    /// reproducing the fork's earlier fixed count and selection texts exactly through the defaults.
    /// </summary>
    public sealed class StatusBarFormatTests
    {
        private static Values V(
            int resultCount = 0,
            int selectionCount = 0,
            long totalSelectionSizeBytes = 0L,
            int? queryMs = null,
            string search = "",
            string version = "",
            string instance = "",
            bool isMaximized = false,
            bool isOnTop = false,
            string view = "",
            bool isMatchCase = false,
            bool isMatchDiacritics = false,
            bool isMatchPath = false,
            bool isMatchWholeWords = false,
            bool isMatchPrefix = false,
            bool isMatchSuffix = false,
            bool isIgnorePunctuation = false,
            bool isIgnoreWhitespace = false,
            bool isMatchRegex = false,
            bool isAdmin = false
        )
        {
            return new Values(
                ResultCount: resultCount,
                SelectionCount: selectionCount,
                TotalSelectionSizeBytes: totalSelectionSizeBytes,
                QueryMilliseconds: queryMs,
                Search: search,
                Version: version,
                Instance: instance,
                IsMaximized: isMaximized,
                IsOnTop: isOnTop,
                View: view,
                IsMatchCase: isMatchCase,
                IsMatchDiacritics: isMatchDiacritics,
                IsMatchPath: isMatchPath,
                IsMatchWholeWords: isMatchWholeWords,
                IsMatchPrefix: isMatchPrefix,
                IsMatchSuffix: isMatchSuffix,
                IsIgnorePunctuation: isIgnorePunctuation,
                IsIgnoreWhitespace: isIgnoreWhitespace,
                IsMatchRegex: isMatchRegex,
                IsAdmin: isAdmin
            );
        }

        [Theory]
        [InlineData(0, null, "0 objects")]
        [InlineData(0, 0, "0 objects (0 ms)")]
        [InlineData(1, 3, "1 objects (3 ms)")]
        [InlineData(1234, 42, "1,234 objects (42 ms)")]
        [InlineData(1234567, 999, "1,234,567 objects (999 ms)")]
        public void DefaultsReproduceTheCountText(int total, int? ms, string expected)
        {
            var values = V(resultCount: total, queryMs: ms);

            Assert.Equal(expected, StatusBarFormat.RenderForSelection(null, null, null, values));
            Assert.Equal(
                StatusBarText.CountAndLatency(total, ms),
                StatusBarFormat.RenderForSelection(null, null, null, values)
            );
        }

        [Theory]
        [InlineData(2, 0L)]
        [InlineData(3, 1536L)]
        [InlineData(5000, 0L)]
        public void DefaultsReproduceTheSelectionText(int count, long size)
        {
            var values = V(selectionCount: count, totalSelectionSizeBytes: size);

            Assert.Equal(
                SelectionStatusText.Build(count, size),
                StatusBarFormat.RenderForSelection(null, null, null, values)
            );
        }

        [Fact]
        public void OneSelectedItemUsesTheSelectedItemFormat()
        {
            Assert.Equal(string.Empty, StatusBarFormat.RenderForSelection(null, null, null, V(selectionCount: 1)));

            Assert.Equal(
                "1 selected",
                StatusBarFormat.RenderForSelection("$o", "$x selected", "$x sel", V(selectionCount: 1))
            );

            Assert.Equal(
                "4 sel",
                StatusBarFormat.RenderForSelection("$o", "$x selected", "$x sel", V(selectionCount: 4))
            );
        }

        [Theory]
        [InlineData("$result-count:|$o|$selection-count:|$selection-count-plain:", 1234, 5, "1,234|1,234|5|5")]
        public void RendersDocumentedVariables(string format, int resultCount, int selectionCount, string expected)
        {
            Assert.Equal(
                expected,
                StatusBarFormat.Render(format, "", V(resultCount: resultCount, selectionCount: selectionCount))
            );
        }

        [Fact]
        public void SelectionSizeIsHumanReadable()
        {
            string human = FileSizeFormatter.GetHumanReadableFileSize(1536);

            Assert.Equal(
                $"{human}|{human}",
                StatusBarFormat.Render(
                    "$total-selection-size:|$z",
                    "",
                    V(selectionCount: 2, totalSelectionSizeBytes: 1536)
                )
            );
        }

        [Fact]
        public void FlagsRenderAsOneOrZero()
        {
            Assert.Equal(
                "ab10110",
                StatusBarFormat.Render(
                    "$search:$is-maximized:$isontop:$view:$match-case:$is-admin:",
                    "",
                    V(search: "ab", isMaximized: true, isOnTop: false, view: "1", isMatchCase: true, isAdmin: false)
                )
            );
        }

        [Fact]
        public void EmptyFormatFallsBackToItsDefault()
        {
            Assert.Equal("7 items", StatusBarFormat.Render(null, "$o items", V(resultCount: 7)));
            Assert.Equal("7 items", StatusBarFormat.Render("   ", "$o items", V(resultCount: 7)));
            Assert.Equal("7 files", StatusBarFormat.Render("$o files", "$o items", V(resultCount: 7)));
        }

        [Fact]
        public void UnknownVariablesRenderEmpty()
        {
            Assert.Equal("||", StatusBarFormat.Render("$total-result-size:|$y|$folder-result-count:", "", V()));
        }
    }
}
