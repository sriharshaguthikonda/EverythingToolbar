using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Rename selection (ACTION-017): name-only mode preselects the stem without the extension;
    /// hidden files (leading dot) and extension-less names keep the whole name. Whole-name mode
    /// preselects everything.
    /// </summary>
    public sealed class RenameSelectionPlannerTests
    {
        [Theory]
        [InlineData(4, "read.me", true)] // stops before the last dot
        [InlineData(6, "report.docx", true)]
        [InlineData(12, "no-extension", true)]
        [InlineData(10, ".gitignore", true)] // hidden file: the dot is the name
        [InlineData(0, "", true)]
        [InlineData(11, "report.docx", false)] // whole name
        [InlineData(0, "", false)]
        public void SelectLengthMatchesEverythingRules(int expected, string fileName, bool nameOnly)
        {
            Assert.Equal(expected, RenameSelectionPlanner.SelectLength(fileName, nameOnly));
        }

        [Fact]
        public void NullNameSelectsNothing()
        {
            Assert.Equal(0, RenameSelectionPlanner.SelectLength(null, true));
            Assert.Equal(0, RenameSelectionPlanner.SelectLength(null, false));
        }
    }
}
