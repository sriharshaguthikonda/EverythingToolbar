using System;
using System.IO;
using Config.Net;
using EverythingToolbar.App;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// ACTION-016 "External file manager" command is a plain string setting, so this pins the empty
    /// default and the round-trip exactly as the other string settings do — "" by default, survives an ini reload.
    /// </summary>
    public sealed class ExternalFileManagerSettingsPersistenceTests : IDisposable
    {
        private readonly string _iniPath = Path.Combine(
            Path.GetTempPath(),
            "etb-extfm-" + Guid.NewGuid().ToString("N") + ".ini"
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
        public void ExternalFileManagerCommand_DefaultsToEmptyAndPersistsRoundTrip()
        {
            var settings = Load();
            Assert.Equal("", settings.ExternalFileManagerCommand);

            settings.ExternalFileManagerCommand = "fm.exe -select %1";

            var reloaded = Load();
            Assert.Equal("fm.exe -select %1", reloaded.ExternalFileManagerCommand);
        }

        [Fact]
        public void ExternalFileManagerCommand_Missing_FallsBackToEmpty()
        {
            File.WriteAllText(_iniPath, "UiScalePercent=125\n");

            var settings = Load();

            Assert.Equal("", settings.ExternalFileManagerCommand);
        }
    }
}
