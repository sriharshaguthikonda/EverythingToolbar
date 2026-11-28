using System;
using System.IO;
using Config.Net;
using EverythingToolbar.App;
using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// The three status bar formats are plain string settings in Everything's $variable syntax, so
    /// this pins each default and round-trip behavior exactly as the other string settings do — the
    /// fork defaults surviving an ini reload, and falling back to those defaults when absent.
    /// </summary>
    public sealed class StatusBarFormatSettingsPersistenceTests : IDisposable
    {
        private readonly string _iniPath = Path.Combine(
            Path.GetTempPath(),
            "etb-statusbarformat-" + Guid.NewGuid().ToString("N") + ".ini"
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
        public void StatusBarFormats_DefaultsAreTheThreeConstants()
        {
            var settings = Load();

            Assert.Equal(StatusBarFormat.DefaultNoSelectionFormat, settings.StatusBarFormat);
            Assert.Equal(StatusBarFormat.DefaultSelectedItemFormat, settings.StatusBarSelectedItemFormat);
            Assert.Equal(StatusBarFormat.DefaultSelectionFormat, settings.StatusBarSelectionFormat);
        }

        [Fact]
        public void StatusBarFormats_RoundTripAllThree()
        {
            var settings = Load();

            settings.StatusBarFormat = "$o";
            settings.StatusBarSelectedItemFormat = "$x selected";
            settings.StatusBarSelectionFormat = "$x sel";

            var reloaded = Load();

            Assert.Equal("$o", reloaded.StatusBarFormat);
            Assert.Equal("$x selected", reloaded.StatusBarSelectedItemFormat);
            Assert.Equal("$x sel", reloaded.StatusBarSelectionFormat);
        }

        [Fact]
        public void StatusBarFormats_Missing_FallsBackToDefaults()
        {
            File.WriteAllText(_iniPath, "IsTrayIconEnabled=true\n");

            var settings = Load();

            Assert.Equal(StatusBarFormat.DefaultNoSelectionFormat, settings.StatusBarFormat);
            Assert.Equal(StatusBarFormat.DefaultSelectedItemFormat, settings.StatusBarSelectedItemFormat);
            Assert.Equal(StatusBarFormat.DefaultSelectionFormat, settings.StatusBarSelectionFormat);
        }
    }
}
