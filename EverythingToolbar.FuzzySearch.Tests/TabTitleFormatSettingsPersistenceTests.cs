using System;
using System.IO;
using Config.Net;
using EverythingToolbar.App;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Tab title format (UI-004) is a plain string setting: pins the empty default and the
    /// round-trip exactly as the other string settings do.
    /// </summary>
    public sealed class TabTitleFormatSettingsPersistenceTests : IDisposable
    {
        private readonly string _iniPath = Path.Combine(
            Path.GetTempPath(),
            "etb-tabtitle-" + Guid.NewGuid().ToString("N") + ".ini"
        );

        public void Dispose()
        {
            try
            {
                File.Delete(_iniPath);
            }
            catch (IOException)
            {
                // Temp cleanup is best-effort.
            }
        }

        private ISettings Load()
        {
            return SettingsProxy.Create(new ConfigurationBuilder<IToolbarSettings>().UseIniFile(_iniPath).Build());
        }

        [Fact]
        public void TabTitleFormat_DefaultsToEmptyAndPersistsRoundTrip()
        {
            var settings = Load();
            Assert.Equal("", settings.TabTitleFormat);

            settings.TabTitleFormat = "$a?{$a - }$s";

            var reloaded = Load();
            Assert.Equal("$a?{$a - }$s", reloaded.TabTitleFormat);
        }

        [Fact]
        public void TabTitleFormat_Missing_FallsBackToEmpty()
        {
            File.WriteAllText(_iniPath, "UiScalePercent=125\n");

            var settings = Load();

            Assert.Equal("", settings.TabTitleFormat);
        }
    }
}
