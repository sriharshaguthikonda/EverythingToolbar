using System;
using System.IO;
using Config.Net;
using EverythingToolbar.App;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// "Select the file name only when renaming" defaults to Everything parity (on) and
    /// survives an ini reload, exactly as the other bool settings do.
    /// </summary>
    public sealed class RenameSelectionSettingsPersistenceTests : IDisposable
    {
        private readonly string _iniPath = Path.Combine(
            Path.GetTempPath(),
            "etb-renamesel-" + Guid.NewGuid().ToString("N") + ".ini"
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
        public void IsSelectFileNameOnlyWhenRenaming_DefaultsOnAndPersistsRoundTrip()
        {
            var settings = Load();
            Assert.True(settings.IsSelectFileNameOnlyWhenRenaming);

            settings.IsSelectFileNameOnlyWhenRenaming = false;

            var reloaded = Load();
            Assert.False(reloaded.IsSelectFileNameOnlyWhenRenaming);
        }

        [Fact]
        public void IsSelectFileNameOnlyWhenRenaming_Missing_FallsBackToDefaultOn()
        {
            File.WriteAllText(_iniPath, "IsTrayIconEnabled=true\n");

            var settings = Load();

            Assert.True(settings.IsSelectFileNameOnlyWhenRenaming);
        }
    }
}
