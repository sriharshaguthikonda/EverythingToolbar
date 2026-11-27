using System.Linq;
using Config.Net;
using EverythingToolbar.App;
using EverythingToolbar.App.Search;
using EverythingToolbar.Core.Data;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Restore default settings (SETTINGS-029): every declared-DefaultValue property returns to
    /// its default and the count covers all of them, including enum-typed options.
    /// </summary>
    public sealed class SettingsResetServiceTests
    {
        [Fact]
        public void ResetToDefaults_RestoresChangedSettings()
        {
            var settings = TestSettings.Create();
            settings.IsAlternateRowColorEnabled = true;
            settings.IsAlwaysOnTopEnabled = true;
            settings.IsSelectFileNameOnlyWhenRenaming = false;
            settings.PopupWidth = 1234;
            settings.ThemeOverride = "Dark";
            settings.ListFocusBehavior = FocusBehavior.Clamp;

            var changed = SettingsResetService.ResetToDefaults(settings);

            Assert.False(settings.IsAlternateRowColorEnabled);
            Assert.False(settings.IsAlwaysOnTopEnabled);
            Assert.True(settings.IsSelectFileNameOnlyWhenRenaming);
            Assert.Equal(700, settings.PopupWidth);
            Assert.Equal(string.Empty, settings.ThemeOverride);
            Assert.Equal(FocusBehavior.Repeat, settings.ListFocusBehavior);
            Assert.True(changed > 0);
        }

        [Fact]
        public void ResetToDefaults_CoversEveryDeclaredSetting()
        {
            var declaredCount = typeof(IToolbarSettings)
                .GetProperties()
                .Count(p =>
                    p.GetCustomAttributes(inherit: false).Any(a => a is OptionAttribute { DefaultValue: not null })
                );

            var changed = SettingsResetService.ResetToDefaults(TestSettings.Create());

            Assert.Equal(declaredCount, changed);
        }

        [Fact]
        public void ResetToDefaults_NullThrows()
        {
            Assert.Throws<System.ArgumentNullException>(() => SettingsResetService.ResetToDefaults(null!));
        }
    }
}
