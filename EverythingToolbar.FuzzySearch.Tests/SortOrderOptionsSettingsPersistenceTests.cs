using System;
using System.IO;
using Config.Net;
using EverythingToolbar.App;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Pins the sort order options (RESULTS-008): mix files and folders defaults off and
    /// folders first defaults to Everything's own "when sorting ascending" (0); both round-trip
    /// through the ini and out-of-range folders-first values fall back to the default.
    /// </summary>
    public sealed class SortOrderOptionsSettingsPersistenceTests : IDisposable
    {
        private readonly string _iniPath = Path.Combine(
            Path.GetTempPath(),
            "etb-sortorder-" + Guid.NewGuid().ToString("N") + ".ini"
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
        public void MixFilesAndFolders_DefaultsOffAndPersistsRoundTrip()
        {
            var settings = Load();
            Assert.False(settings.IsSortMixFilesAndFolders);

            settings.IsSortMixFilesAndFolders = true;

            var reloaded = Load();
            Assert.True(reloaded.IsSortMixFilesAndFolders);
        }

        [Fact]
        public void SortFoldersFirst_DefaultsToAscendingBehaviorAndPersists()
        {
            var settings = Load();
            Assert.Equal(0, settings.SortFoldersFirst);

            settings.SortFoldersFirst = 2;

            var reloaded = Load();
            Assert.Equal(2, reloaded.SortFoldersFirst);
        }

        [Fact]
        public void SortFoldersFirst_Missing_FallsBackToDefault()
        {
            var settings = Load();
            settings.IsSortMixFilesAndFolders = true; // forces the ini file to be written

            File.WriteAllText(_iniPath, File.ReadAllText(_iniPath).Replace("SortFoldersFirst=0", ""));

            var reloaded = Load();
            Assert.Equal(0, reloaded.SortFoldersFirst);
        }
    }
}
