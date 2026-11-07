using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices.ComTypes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using EverythingToolbar.Controls;
using EverythingToolbar.Core.Data;
using EverythingToolbar.FuzzySearch.Tests.Support;
using EverythingToolbar.Services;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    [Collection("WPF window scopes")]
    public sealed class DetailsSelectionThemeTests
    {
        public static IEnumerable<object[]> ThemeProfiles()
        {
            yield return new object[] { "Win10", "Light" };
            yield return new object[] { "Win10", "Dark" };
            yield return new object[] { "Win11", "Light" };
            yield return new object[] { "Win11", "Dark" };
        }

        [Theory]
        [MemberData(nameof(ThemeProfiles))]
        public void SelectedDetailsRow_UsesThemeBrushAndRendersColumns(string profile, string variant)
        {
            WpfTestHost.Run(() =>
            {
                var view = new SearchResultsDataView();
                AddTheme(view, profile, variant, highContrast: false);
                var result = CreateResult();
                SetResults(view, result);
                var list = GetResultsList(view);
                Layout(view);

                var row = Assert.IsType<ListViewItem>(list.ItemContainerGenerator.ContainerFromIndex(0));
                Assert.True(row.IsSelected);
                Assert.Equal(0, list.SelectedIndex);
                var expectedBackground = Assert.IsType<SolidColorBrush>(
                    view.FindResource("SearchResultBackgroundActive")
                );
                Assert.Equal(expectedBackground.Color, Assert.IsType<SolidColorBrush>(row.Background).Color);

                var rowBorder = Assert.IsType<Border>(row.Template.FindName("ResultRowBorder", row));
                Assert.Equal(expectedBackground.Color, Assert.IsType<SolidColorBrush>(rowBorder.Background).Color);

                var renderedText = FindVisualChildren<TextBlock>(row).Select(textBlock => textBlock.Text).ToArray();
                Assert.Contains(result.FileName, renderedText);
                Assert.Contains(result.Path, renderedText);
                Assert.Contains(result.HumanReadableFileSize, renderedText);
                Assert.Contains(result.TypeName!, renderedText);
            });
        }

        [Fact]
        public void SelectedDetailsRow_InHighContrastKeepsSystemOutlineAndWindowFill()
        {
            WpfTestHost.Run(() =>
            {
                var view = new SearchResultsDataView();
                AddTheme(view, "Win10", "Light", highContrast: true);
                SetResults(view, CreateResult());
                var list = GetResultsList(view);
                Layout(view);
                var row = list.ItemContainerGenerator.ContainerFromIndex(0) as ListViewItem;
                Assert.NotNull(row);
                Assert.True(row!.IsSelected);
                Assert.Equal(0, list.SelectedIndex);
                row!.SetValue(ThemeService.IsHighContrastProperty, true);
                Layout(view);

                var rowBorder = Assert.IsType<Border>(row.Template.FindName("ResultRowBorder", row));
                Assert.Equal(2, row.BorderThickness.Left);
                Assert.Equal(SystemColors.WindowColor, Assert.IsType<SolidColorBrush>(rowBorder.Background).Color);
                Assert.Equal(SystemColors.HighlightColor, Assert.IsType<SolidColorBrush>(row.BorderBrush).Color);
            });
        }

        private static void AddTheme(SearchResultsDataView view, string profile, string variant, bool highContrast)
        {
            view.Resources.MergedDictionaries.Add(LoadDictionary($"Themes/{profile}/{variant}.xaml"));
            if (highContrast)
                view.Resources.MergedDictionaries.Add(LoadDictionary("Themes/HighContrast.xaml"));
        }

        private static ResourceDictionary LoadDictionary(string path) =>
            new() { Source = new Uri($"pack://application:,,,/EverythingToolbar;component/{path}", UriKind.Absolute) };

        private static ListView GetResultsList(SearchResultsDataView view) =>
            (ListView)
                view.GetType()
                    .GetField("ResultsListView", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .GetValue(view)!;

        private static void SetResults(SearchResultsDataView view, SearchResult result)
        {
            view.DataContext = new TestResultsSource(result);
            view.SelectedResult = result;
        }

        private static SearchResult CreateResult()
        {
            var modified = DateTime.FromFileTimeUtc(1_700_000_000_000_000_000);
            var fileTime = modified.ToFileTimeUtc();
            return new SearchResult(
                HighlightedPath: @"C:\Selected\Folder",
                HighlightedFileName: "Selected File.txt",
                FullPathAndFileName: @"C:\Selected\Folder\Selected File.txt",
                IsFile: true,
                FileSize: 12345,
                DateModified: new FILETIME
                {
                    dwLowDateTime = unchecked((int)(fileTime & 0xffffffff)),
                    dwHighDateTime = unchecked((int)(fileTime >> 32)),
                },
                Extension: ".txt",
                TypeName: "Text Document"
            );
        }

        private static void Layout(FrameworkElement view)
        {
            view.Measure(new Size(1600, 320));
            view.Arrange(new Rect(0, 0, 1600, 320));
            view.UpdateLayout();
        }

        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject parent)
            where T : DependencyObject
        {
            for (var index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
            {
                var child = VisualTreeHelper.GetChild(parent, index);
                if (child is T match)
                    yield return match;

                foreach (var descendant in FindVisualChildren<T>(child))
                    yield return descendant;
            }
        }

        private sealed class TestResultsSource(SearchResult result)
        {
            public IReadOnlyList<SearchResult> Results { get; } = new[] { result };

            public int SelectedIndex { get; set; }
        }
    }
}
