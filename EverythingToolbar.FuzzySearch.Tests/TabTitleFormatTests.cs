using System;
using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Tab title format (UI-004): Everything's tabs_title_format. The default joins search, filter
    /// and directory with " - " without the empty parts; a custom format renders through the shared
    /// $variable engine with the tab variables.
    /// </summary>
    public sealed class TabTitleFormatTests
    {
        private static readonly TabTitleFormat.Values Full = new(
            "foo bar",
            "Audio",
            @"C:\Windows\Media",
            "1.2.3",
            "Main"
        );

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("<TEXTJOIN:\" - \",TRUE,$s,$a,$d>")]
        [InlineData(" <textjoin:\" - \",true,$s,$a,$d> ")]
        public void DefaultFormatJoinsSearchFilterAndDirectory(string? format)
        {
            Assert.Equal(@"foo bar - Audio - C:\Windows\Media", TabTitleFormat.Render(format, Full));
        }

        [Fact]
        public void DefaultSkipsEmptyParts()
        {
            Assert.Equal("foo bar", TabTitleFormat.Render(null, Full with { Filter = "", Directory = "" }));
            Assert.Equal(@"Audio - C:\Windows\Media", TabTitleFormat.Render("", Full with { Search = "" }));
            Assert.Equal("", TabTitleFormat.Render(null, Full with { Search = "", Filter = "", Directory = "" }));
        }

        [Theory]
        [InlineData("$s", "foo bar")]
        [InlineData("$a", "Audio")]
        [InlineData("$d", @"C:\Windows\Media")]
        [InlineData("$v", "1.2.3")]
        [InlineData("$i", "Main")]
        [InlineData("$t", "EverythingToolbar")]
        [InlineData("$search:", "foo bar")]
        [InlineData("$filter:", "Audio")]
        [InlineData("$current-filter:", "Audio")]
        [InlineData("$directory:", @"C:\Windows\Media")]
        [InlineData("$version:", "1.2.3")]
        [InlineData("$instance:", "Main")]
        [InlineData("$a?{$a - }$s", "Audio - foo bar")]
        [InlineData("[$$]", "[$]")]
        [InlineData("$nope", "")]
        public void CustomFormatRendersTabVariables(string format, string expected)
        {
            Assert.Equal(expected, TabTitleFormat.Render(format, Full));
        }

        [Fact]
        public void ConditionalsSkipEmptyVariables()
        {
            var none = Full with { Search = "", Filter = "", Directory = "" };
            Assert.Equal("x", TabTitleFormat.Render("$s?{$s - }$a?{$a - }$d?{$d - }x", none));
            Assert.Equal(
                @"foo bar - C:\Windows\Media",
                TabTitleFormat.Render("$s?{$s - }$a?{$a - }$d", Full with { Filter = "" })
            );
        }

        [Fact]
        public void BlankCaptionShowsNewTab()
        {
            var none = Full with { Search = "", Filter = "", Directory = "" };
            Assert.Equal("New Tab", TabTitleFormat.RenderCaption("$s", none));
            Assert.Equal("foo bar", TabTitleFormat.RenderCaption("$s", Full));
        }

        [Fact]
        public void NullValuesThrow()
        {
            Assert.Throws<ArgumentNullException>(() => TabTitleFormat.Render("$s", null!));
        }
    }
}
