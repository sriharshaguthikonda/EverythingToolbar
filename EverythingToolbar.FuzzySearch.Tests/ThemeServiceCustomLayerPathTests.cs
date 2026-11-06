using EverythingToolbar.Services;
using Wpf.Ui.Appearance;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Tests for <see cref="ThemeService.GetCustomLayerPaths"/> — the pure profile/theme → resource
    /// dictionary path mapping shared by both surfaces. No WPF dispatcher, no I/O.
    /// </summary>
    public class ThemeServiceCustomLayerPathTests
    {
        [Theory]
        [InlineData("Win10", Theme.Light)]
        [InlineData("Win11", Theme.Dark)]
        public void HighContrastOverridesCustomLayersAndWpfUiTheme(string profile, Theme theme)
        {
            var paths = ThemeService.GetCustomLayerPaths(profile, theme, highContrast: true);
            Assert.Equal(3, paths.Count);
            Assert.Equal("Themes/HighContrast.xaml", paths[2]);
            Assert.Equal(ApplicationTheme.Light, ThemeService.GetApplicationTheme(theme, true));
            Assert.Equal(
                theme == Theme.Light ? ApplicationTheme.Light : ApplicationTheme.Dark,
                ThemeService.GetApplicationTheme(theme, false)
            );
        }

        [Fact]
        public void Win11DarkSelectsWin11DarkVariant()
        {
            var paths = ThemeService.GetCustomLayerPaths("Win11", Theme.Dark);

            Assert.Equal(new[] { "Themes/Win11/Dark.xaml", "Themes/Win11/Controls.xaml" }, paths);
        }

        [Fact]
        public void Win10LightSelectsWin10LightVariant()
        {
            var paths = ThemeService.GetCustomLayerPaths("Win10", Theme.Light);

            Assert.Equal(new[] { "Themes/Win10/Light.xaml", "Themes/Win10/Controls.xaml" }, paths);
        }

        [Fact]
        public void DarkVariantIsAlwaysDarkRegardlessOfProfile()
        {
            Assert.EndsWith("Dark.xaml", ThemeService.GetCustomLayerPaths("Win11", Theme.Dark)[0]);
            Assert.EndsWith("Dark.xaml", ThemeService.GetCustomLayerPaths("Win10", Theme.Dark)[0]);
        }

        [Fact]
        public void LightVariantIsAlwaysLightRegardlessOfProfile()
        {
            Assert.EndsWith("Light.xaml", ThemeService.GetCustomLayerPaths("Win11", Theme.Light)[0]);
            Assert.EndsWith("Light.xaml", ThemeService.GetCustomLayerPaths("Win10", Theme.Light)[0]);
        }

        [Fact]
        public void AlwaysIncludesControlsXamlAsSecondLayer()
        {
            var paths = ThemeService.GetCustomLayerPaths("Win11", Theme.Dark);

            Assert.Equal(2, paths.Count);
            Assert.EndsWith("Controls.xaml", paths[1]);
        }
    }
}
