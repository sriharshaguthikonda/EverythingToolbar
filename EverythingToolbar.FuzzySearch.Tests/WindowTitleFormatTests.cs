using EverythingToolbar.App.Search;
using Xunit;
using Values = EverythingToolbar.App.Search.WindowTitleFormat.Values;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Window title format (UI-005): Everything's $variable syntax — long and short forms, the
    /// match-state and is-admin flags as 1/0, "$$ $ ? ${ $ }" escapes, and "$var?{text}" conditionals.
    /// </summary>
    public sealed class WindowTitleFormatTests
    {
        private static Values V(
            string search = "",
            string filter = "",
            string directory = "",
            string version = "",
            string instance = "",
            bool isMatchCase = false,
            bool isMatchPath = false,
            bool isMatchRegex = false
        )
        {
            return new Values(
                Search: search,
                Filter: filter,
                Directory: directory,
                Version: version,
                Instance: instance,
                IsMatchCase: isMatchCase,
                IsMatchDiacritics: false,
                IsMatchPath: isMatchPath,
                IsMatchWholeWords: false,
                IsMatchPrefix: false,
                IsMatchSuffix: false,
                IsIgnorePunctuation: false,
                IsIgnoreWhitespace: false,
                IsMatchRegex: isMatchRegex,
                IsAdmin: false
            );
        }

        [Theory]
        [InlineData("$t", "", "EverythingToolbar")]
        [InlineData("$t$s?{ - $s}", "abc", "EverythingToolbar - abc")]
        [InlineData("$t$s?{ - $s}", "", "EverythingToolbar")]
        [InlineData("[$s]", "a b", "[a b]")]
        [InlineData("$search:!", "x", "x!")]
        [InlineData("$$ $? ${ $}", "", "$ ? { }")]
        [InlineData("$unknown:$z", "q", "")]
        [InlineData("a$", "", "a$")]
        [InlineData("$T", "", "$T")]
        [InlineData("$ss", "", "")]
        [InlineData("$s?{no close", "q", "")]
        [InlineData("$s?{[$s]}", "", "")]
        [InlineData("$s?{[$s]}", "q", "[q]")]
        [InlineData("$t $a?{[$a] }$s", "abc", "EverythingToolbar abc")]
        public void RendersDocumentedSyntax(string format, string search, string expected)
        {
            Assert.Equal(expected, WindowTitleFormat.Render(format, V(search: search)));
        }

        [Fact]
        public void EmptyFormatUsesDefault()
        {
            var withSearch = V(search: "abc");

            Assert.Equal(
                WindowTitleFormat.Render(WindowTitleFormat.DefaultFormat, withSearch),
                WindowTitleFormat.Render(null, withSearch)
            );
            Assert.Equal(
                WindowTitleFormat.Render(WindowTitleFormat.DefaultFormat, withSearch),
                WindowTitleFormat.Render("", withSearch)
            );
            Assert.Equal(
                WindowTitleFormat.Render(WindowTitleFormat.DefaultFormat, withSearch),
                WindowTitleFormat.Render("   ", withSearch)
            );
            Assert.Equal("EverythingToolbar - abc", WindowTitleFormat.Render(null, withSearch));

            var emptySearch = V();

            Assert.Equal(
                WindowTitleFormat.Render(WindowTitleFormat.DefaultFormat, emptySearch),
                WindowTitleFormat.Render(null, emptySearch)
            );
            Assert.Equal("EverythingToolbar", WindowTitleFormat.Render(null, emptySearch));
        }

        [Fact]
        public void RenamesFiltersVersionInstanceAndDirectory()
        {
            Assert.Equal(
                "Docs|1.2.3|work|c:\\temp",
                WindowTitleFormat.Render(
                    "$a|$v|$i|$d",
                    V(filter: "Docs", version: "1.2.3", instance: "work", directory: "c:\\temp")
                )
            );

            Assert.Equal("Docs", WindowTitleFormat.Render("$current-filter:$directory:", V(filter: "Docs")));
        }

        [Fact]
        public void FlagsRenderAsOneOrZero()
        {
            const string flagsFormat =
                "$match-case:$match-diacritics:$match-path:$match-whole-words:$match-prefix:$match-suffix:$ignore-punctuation:$ignore-white-space:$match-regex:$is-admin:";

            var allTrue = new Values(
                Search: "",
                Filter: "",
                Directory: "",
                Version: "",
                Instance: "",
                IsMatchCase: true,
                IsMatchDiacritics: true,
                IsMatchPath: true,
                IsMatchWholeWords: true,
                IsMatchPrefix: true,
                IsMatchSuffix: true,
                IsIgnorePunctuation: true,
                IsIgnoreWhitespace: true,
                IsMatchRegex: true,
                IsAdmin: true
            );

            Assert.Equal("1111111111", WindowTitleFormat.Render(flagsFormat, allTrue));
            Assert.Equal("0000000000", WindowTitleFormat.Render(flagsFormat, V()));
        }
    }
}
