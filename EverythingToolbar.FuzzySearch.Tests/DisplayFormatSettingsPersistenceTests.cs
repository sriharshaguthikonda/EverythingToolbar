using System;
using System.IO;
using Config.Net;
using EverythingToolbar.App;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Size standard, size format (RESULTS-029) and date format (RESULTS-034) are plain
    /// settings: pins their defaults and the round-trip exactly as the other settings do.
    /// </summary>
    public sealed class DisplayFormatSettingsPersistenceTests : IDisposable
    {
        private readonly string _iniPath = Path.Combine(
            Path.GetTempPath(),
            "etb-displayformat-" + Guid.NewGuid().ToString("N") + ".ini"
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
        public void DisplayFormatSettings_DefaultAndRoundTrip()
        {
            var settings = Load();
            Assert.Equal(0, settings.SizeStandard);
            Assert.Equal(0, settings.SizeFormat);
            Assert.Equal("", settings.DateFormat);

            settings.SizeStandard = 1;
            settings.SizeFormat = 3;
            settings.DateFormat = "yyyy-MM-dd";

            var reloaded = Load();
            Assert.Equal(1, reloaded.SizeStandard);
            Assert.Equal(3, reloaded.SizeFormat);
            Assert.Equal("yyyy-MM-dd", reloaded.DateFormat);
        }
    }
}
