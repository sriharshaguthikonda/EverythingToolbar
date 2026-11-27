using EverythingToolbar.Core.Data;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Pins the loose settings-ini import validation (SETTINGS-023): a real Config.Net-style
    /// ini passes, and empty, comment-only, non-ini and oversized content is rejected before
    /// the import can overwrite the live file.
    /// </summary>
    public class SettingsIniValidatorTests
    {
        [Fact]
        public void ConfigNetStyleIniIsValid()
        {
            var content =
                "IsMatchCase=False\r\nIsRegExEnabled=True\r\nSortBy=1\r\n\r\nDynamicPropertyColumns=25|18\r\n";
            Assert.True(SettingsIniValidator.IsValidImportContent(content));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void EmptyContentIsInvalid(string? content)
        {
            Assert.False(SettingsIniValidator.IsValidImportContent(content!));
        }

        [Fact]
        public void CommentOnlyContentIsInvalid()
        {
            Assert.False(SettingsIniValidator.IsValidImportContent("# comment\r\n; another\r\n[Section]\r\n"));
        }

        [Fact]
        public void LinesWithoutKeysAreInvalid()
        {
            Assert.False(SettingsIniValidator.IsValidImportContent("just some text\r\nno separator here\r\n"));
        }

        [Fact]
        public void OversizedContentIsInvalid()
        {
            var oversized = new string('x', (int)SettingsIniValidator.MaximumIniBytes + 1);
            Assert.False(SettingsIniValidator.IsValidImportContent(oversized));
        }

        [Fact]
        public void MissingFileIsInvalid()
        {
            Assert.False(SettingsIniValidator.IsValidImportFile("C:/definitely/not/here/settings.ini"));
        }
    }
}
