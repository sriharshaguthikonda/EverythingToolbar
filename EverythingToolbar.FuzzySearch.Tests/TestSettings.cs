using Config.Net;
using EverythingToolbar.App;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>In-memory toolbar settings for tests that need a real ISettings instance.</summary>
    public static class TestSettings
    {
        public static ISettings Create()
        {
            return SettingsProxy.Create(new ConfigurationBuilder<IToolbarSettings>().Build());
        }
    }
}
