using EverythingToolbar.App.Helpers;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Custom settings file (SETTINGS-030): without the variable settings.ini in the config
    /// directory is used; the variable's value wins, relative to the config directory, and an
    /// unusable value falls back to the default.
    /// </summary>
    public sealed class SettingsFileOverrideTests
    {
        private const string Config = @"C:\Users\u\AppData\Roaming\EverythingToolbar";
        private const string Default = Config + @"\settings.ini";

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void NoVariableKeepsTheDefaultFile(string? value)
        {
            Assert.Equal(Default, SettingsFileOverride.Resolve(value, Config));
        }

        [Fact]
        public void AbsoluteValueWins()
        {
            Assert.Equal(@"D:\portable\etb.ini", SettingsFileOverride.Resolve(@"D:\portable\etb.ini", Config));
        }

        [Fact]
        public void RelativeValueIsTakenAgainstTheConfigDirectory()
        {
            Assert.Equal(Config + @"\alt.ini", SettingsFileOverride.Resolve("alt.ini", Config));
            Assert.Equal(@"C:\Users\u\AppData\x.ini", SettingsFileOverride.Resolve(@"..\..\x.ini", Config));
        }

        [Fact]
        public void SurroundingWhitespaceIsTrimmed()
        {
            Assert.Equal(@"D:\a.ini", SettingsFileOverride.Resolve("  D:\\a.ini  ", Config));
        }

        [Fact]
        public void SurroundingQuotesAreDropped()
        {
            Assert.Equal(@"D:\a.ini", SettingsFileOverride.Resolve("\"D:\\a.ini\"", Config));
        }

        [Fact]
        public void UnusableValueFallsBack()
        {
            Assert.Equal(Default, SettingsFileOverride.Resolve("D:\\bad\0path.ini", Config));
        }
    }
}
