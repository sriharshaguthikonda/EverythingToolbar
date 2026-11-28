using System;
using System.IO;
using Config.Net;
using EverythingToolbar.App;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// The window title format is a plain string setting in Everything's $variable syntax, so this
    /// pins the default and round-trip behavior exactly as the other string settings do — the fork
    /// default "$t$s?{ - $s}", surviving an ini reload, and falling back to that default when absent.
    /// </summary>
    public sealed class WindowTitleFormatSettingsPersistenceTests : IDisposable
    {
        private readonly string _iniPath = Path.Combine(
            Path.GetTempPath(),
            "etb-windowtitleformat-" + Guid.NewGuid().ToString("N") + ".ini"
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
        public void WindowTitleFormat_DefaultsAndPersistsRoundTrip()
        {
            var settings = Load();
            Assert.Equal("$t$s?{ - $s}", settings.WindowTitleFormat);

            settings.WindowTitleFormat = "$s";

            var reloaded = Load();
            Assert.Equal("$s", reloaded.WindowTitleFormat);
        }

        [Fact]
        public void WindowTitleFormat_Missing_FallsBackToDefault()
        {
            File.WriteAllText(_iniPath, "IsTrayIconEnabled=true\n");

            var settings = Load();

            Assert.Equal("$t$s?{ - $s}", settings.WindowTitleFormat);
        }
    }
}
