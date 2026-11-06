using System;
using System.IO;
using Config.Net;
using EverythingToolbar.App;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    public sealed class ColumnLayoutSettingsPersistenceTests : IDisposable
    {
        private readonly string _iniPath = Path.Combine(
            Path.GetTempPath(),
            "etb-columns-" + Guid.NewGuid().ToString("N") + ".ini"
        );

        public void Dispose()
        {
            try
            {
                File.Delete(_iniPath);
            }
            catch (IOException)
            {
                // Temporary test file cleanup is best-effort.
            }
        }

        [Fact]
        public void LayoutSettings_DefaultEmptyAndPersistAcrossReload()
        {
            var settings = Load();
            Assert.Equal(string.Empty, settings.ResultColumnOrder);
            Assert.Equal(string.Empty, settings.ResultColumnWidths);

            settings.ResultColumnOrder = "Path|Name|DateModified";
            settings.ResultColumnWidths = "Path=260.5|Name=280";

            var reloaded = Load();
            Assert.Equal("Path|Name|DateModified", reloaded.ResultColumnOrder);
            Assert.Equal("Path=260.5|Name=280", reloaded.ResultColumnWidths);
        }

        private ISettings Load()
        {
            return SettingsProxy.Create(new ConfigurationBuilder<IToolbarSettings>().UseIniFile(_iniPath).Build());
        }
    }
}
