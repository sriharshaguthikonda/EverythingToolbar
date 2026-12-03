using System;
using System.Collections;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using EverythingToolbar.Services;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    public sealed class HighContrastResourceTests
    {
        [Fact]
        public void ContrastDictionary_LoadsAndOverridesEveryCustomColor()
        {
            Exception? failure = null;
            var thread = new Thread(() =>
            {
                try
                {
                    var contrast = Load("HighContrast");
                    var palette = ThemeService.CreateContrastPalette();
                    Assert.Equal(
                        SystemColors.WindowColor,
                        ((SolidColorBrush)palette["ApplicationBackgroundBrush"]).Color
                    );
                    Assert.Equal(
                        SystemColors.WindowTextColor,
                        ((SolidColorBrush)palette["TextFillColorPrimaryBrush"]).Color
                    );
                    Assert.Equal(
                        SystemColors.HighlightTextColor,
                        ((SolidColorBrush)palette["AccentButtonForeground"]).Color
                    );
                    Assert.Equal(SystemColors.ControlTextColor, ((SolidColorBrush)palette["ButtonForeground"]).Color);
                    Assert.Equal(
                        SystemColors.HighlightColor,
                        ((SolidColorBrush)palette["AccentButtonBackgroundPressed"]).Color
                    );
                    Assert.Equal(
                        SystemColors.HighlightTextColor,
                        ((SolidColorBrush)palette["AccentButtonForegroundPressed"]).Color
                    );
                    Assert.Equal(
                        SystemColors.GrayTextColor,
                        ((SolidColorBrush)palette["TextFillColorDisabledBrush"]).Color
                    );
                    Assert.Equal(
                        SystemColors.HighlightColor,
                        ((SolidColorBrush)palette["AccentFillColorDefaultBrush"]).Color
                    );
                    Assert.Equal(
                        SystemColors.HighlightTextColor,
                        ((SolidColorBrush)palette["TextOnAccentFillColorPrimaryBrush"]).Color
                    );
                    Assert.Equal(
                        SystemColors.HighlightTextColor,
                        ((SolidColorBrush)palette["ToggleButtonForegroundChecked"]).Color
                    );
                    foreach (DictionaryEntry entry in palette)
                        Assert.NotNull(entry.Value); // Materialize every deferred entry, including forward references.
                    foreach (var profile in new[] { "Win10/Light", "Win10/Dark", "Win11/Light", "Win11/Dark" })
                    {
                        foreach (DictionaryEntry entry in Load(profile))
                        {
                            if (entry.Value is SolidColorBrush || entry.Value is Color)
                                Assert.True(contrast.Contains(entry.Key), $"Missing contrast override: {entry.Key}");
                        }
                    }
                    Assert.Equal(SystemColors.WindowColor, ((SolidColorBrush)contrast["SearchWindowBackground"]).Color);
                    Assert.Equal(
                        SystemColors.WindowTextColor,
                        ((SolidColorBrush)contrast["SearchResultFileName"]).Color
                    );
                    Assert.Equal(SystemColors.WindowTextColor, ((SolidColorBrush)contrast["SearchResultPath"]).Color);
                    Assert.Equal(SystemColors.HighlightColor, ((SolidColorBrush)contrast["AccentColor"]).Color);
                    Assert.Equal(
                        SystemColors.HighlightTextColor,
                        ((SolidColorBrush)contrast["TabForegroundActive"]).Color
                    );
                    var child = new System.Windows.Controls.Border();
                    var root = new System.Windows.Controls.Border { Child = child };
                    root.SetValue(ThemeService.IsHighContrastProperty, true);
                    Assert.True(ThemeService.GetIsHighContrast(child));
                    root.SetValue(ThemeService.IsHighContrastProperty, false);
                    Assert.False(ThemeService.GetIsHighContrast(child));
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
                finally
                {
                    Dispatcher.CurrentDispatcher.InvokeShutdown();
                }
            })
            {
                IsBackground = true,
            };
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            Assert.True(thread.Join(TimeSpan.FromSeconds(60)), "Contrast resource load timed out.");
            if (failure != null)
                ExceptionDispatchInfo.Capture(failure).Throw();
        }

        private static ResourceDictionary Load(string name) =>
            (ResourceDictionary)
                Application.LoadComponent(
                    new Uri($"/EverythingToolbar;component/Themes/{name}.xaml", UriKind.Relative)
                );
    }
}
