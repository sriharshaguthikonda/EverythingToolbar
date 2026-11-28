using System;
using System.IO;
using Config.Net;
using EverythingToolbar.App;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// "Zoom" (UI-007) is a plain integer setting, so this pins the round-trip and default behavior
    /// exactly as the other int settings do — 100 by default, survives an ini reload.
    /// </summary>
    public sealed class ZoomSettingsPersistenceTests : IDisposable
    {
        private readonly string _iniPath = Path.Combine(
            Path.GetTempPath(),
            "etb-zoom-" + Guid.NewGuid().ToString("N") + ".ini"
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
        public void ZoomPercent_DefaultsToHundredAndPersistsRoundTrip()
        {
            var settings = Load();
            Assert.Equal(100, settings.ZoomPercent);

            settings.ZoomPercent = 150;

            var reloaded = Load();
            Assert.Equal(150, reloaded.ZoomPercent);
        }

        [Fact]
        public void ZoomPercent_Missing_FallsBackToDefault()
        {
            File.WriteAllText(_iniPath, "PopupHeight=700\n");

            var settings = Load();

            Assert.Equal(100, settings.ZoomPercent);
        }
    }
}
