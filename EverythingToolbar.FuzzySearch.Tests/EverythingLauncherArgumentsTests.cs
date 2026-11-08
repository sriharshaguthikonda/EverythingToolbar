using System.Collections.Generic;
using EverythingToolbar.App.Search;
using EverythingToolbar.Core.Data;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    public class EverythingLauncherArgumentsTests
    {
        [Fact]
        public void BuildRenameArguments_QuotesEachPath()
        {
            var paths = new List<string> { @"C:\a\b.txt", @"C:\c d\e.png" };

            var args = EverythingLauncherArguments.BuildRenameArguments(paths);

            Assert.Equal(new[] { "\"C:\\a\\b.txt\"", "\"C:\\c d\\e.png\"" }, args);
        }

        [Fact]
        public void BuildRenameArguments_EmptyList_YieldsNoArguments()
        {
            Assert.Empty(EverythingLauncherArguments.BuildRenameArguments(new List<string>()));
        }

        [Fact]
        public void BuildRenameArguments_EscapesEmbeddedQuotes()
        {
            var args = EverythingLauncherArguments.BuildRenameArguments(new List<string> { @"C:\a""b.txt" });

            Assert.Equal(new[] { "\"C:\\a\"\"b.txt\"" }, args);
        }

        [Fact]
        public void BuildFileListArguments_QuotesPathWithSpacesAsOneArgument()
        {
            var args = EverythingLauncherArguments.BuildFileListArguments(@"C:\lists\Work files.efu");

            Assert.Equal(new[] { "\"C:\\lists\\Work files.efu\"" }, args);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public void BuildFileListArguments_RejectsBlankPath(string path)
        {
            Assert.Throws<System.ArgumentException>(() => EverythingLauncherArguments.BuildFileListArguments(path));
        }

        [Fact]
        public void BuildFileListArguments_RejectsNullPath()
        {
            Assert.Throws<System.ArgumentException>(() => EverythingLauncherArguments.BuildFileListArguments(null!));
        }

        [Fact]
        public void AdditionalSortArguments_PreserveSlotsAndDirections()
        {
            Assert.Equal(
                " -secondary-sort \"Date Modified\" -secondary-sort-descending -tertiary-sort \"Path\" -tertiary-sort-ascending",
                EverythingLauncherArguments.BuildAdditionalSortArguments(
                    new[] { (SortBy.DateModified, true), (SortBy.Path, false) }
                )
            );
            Assert.Equal("", EverythingLauncherArguments.BuildAdditionalSortArguments(null));
            Assert.Equal(
                " -secondary-sort \"Name\" -secondary-sort-ascending -tertiary-sort \"Size\" -tertiary-sort-descending",
                EverythingLauncherArguments.BuildAdditionalSortArguments(
                    new[] { (SortBy.Name, false), (SortBy.Size, true), (SortBy.Path, true) }
                )
            );
        }

        [Fact]
        public void DuplicateNamesSearchTerm_IsBareDupeFunction()
        {
            // The Tools > Find Duplicate Names menu item sets the tab query to exactly this.
            Assert.Equal("dupe:", EverythingLauncherArguments.DuplicateNamesSearchTerm);
        }
    }
}
