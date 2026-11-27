using System;
using System.IO;
using Config.Net;
using EverythingToolbar.App;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// "Always on Top" is a plain boolean setting, so this pins the round-trip and default
    /// behavior exactly as the other bool settings do — off by default, survives an ini reload.
    /// </summary>
    public sealed class AlwaysOnTopSettingsPersistenceTests : IDisposable
    {
        private readonly string _iniPath = Path.Combine(
            Path.GetTempPath(),
            "etb-alwaysontop-" + Guid.NewGuid().ToString("N") + ".ini"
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
        public void IsAlwaysOnTopEnabled_DefaultsOffAndPersistsRoundTrip()
        {
            var settings = Load();
            Assert.False(settings.IsAlwaysOnTopEnabled);

            settings.IsAlwaysOnTopEnabled = true;

            var reloaded = Load();
            Assert.True(reloaded.IsAlwaysOnTopEnabled);
        }

        [Fact]
        public void IsAlwaysOnTopEnabled_Missing_FallsBackToDefaultOff()
        {
            File.WriteAllText(_iniPath, "IsTrayIconEnabled=true\n");

            var settings = Load();

            Assert.False(settings.IsAlwaysOnTopEnabled);
        }
    }
}
