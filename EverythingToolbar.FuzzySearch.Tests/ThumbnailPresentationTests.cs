using System;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using EverythingToolbar.App;
using EverythingToolbar.Controls;
using EverythingToolbar.Core.Data;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    public class ThumbnailPresentationTests
    {
        [Fact]
        public void ThumbnailGrid_WrapsAndVirtualizesLargeResults()
        {
            RunSta(() =>
            {
                var resources = LoadPresentation();
                var list = new ListView
                {
                    ItemsPanel = (ItemsPanelTemplate)resources["ThumbnailItemsPanel"],
                    ItemsSource = Enumerable.Range(0, 100_000).ToArray(),
                    SelectionMode = SelectionMode.Extended,
                };
                ScrollViewer.SetCanContentScroll(list, true);
                ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Disabled);
                VirtualizingPanel.SetIsVirtualizing(list, true);
                VirtualizingPanel.SetVirtualizationMode(list, VirtualizationMode.Recycling);
                using var host = new LayoutHost(list);
                Layout(list);

                var panel = FindPanel(list);
                Assert.NotNull(panel);
                Assert.InRange(panel!.Children.Count, 2, 300);
                var first = (FrameworkElement)list.ItemContainerGenerator.ContainerFromIndex(0);
                var second = (FrameworkElement)list.ItemContainerGenerator.ContainerFromIndex(1);
                Assert.Equal(first.TranslatePoint(new Point(), list).Y, second.TranslatePoint(new Point(), list).Y);
                Assert.True(second.TranslatePoint(new Point(), list).X > first.TranslatePoint(new Point(), list).X);

                list.SelectedIndex = 0;
                first.Focus();
                first.RaiseEvent(
                    new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(list), 0, Key.Down)
                    {
                        RoutedEvent = Keyboard.KeyDownEvent,
                    }
                );
                Assert.Equal(3, list.SelectedIndex);

                list.SelectedIndex = 99_990;
                list.ScrollIntoView(list.SelectedItem);
                Layout(list);
                Assert.NotNull(list.ItemContainerGenerator.ContainerFromIndex(99_990));
                Assert.InRange(panel.Children.Count, 1, 300);
                Assert.Equal(99_990, list.SelectedIndex);
            });
        }

        [Fact]
        public void ThumbnailGrid_ResizeAndDetailsSwitchRetainSelection()
        {
            RunSta(() =>
            {
                var resources = LoadPresentation();
                var list = new ListView { ItemsSource = Enumerable.Range(0, 1000).ToArray() };
                var originalPanel = list.ItemsPanel;
                list.ItemsPanel = (ItemsPanelTemplate)resources["ThumbnailItemsPanel"];
                ScrollViewer.SetCanContentScroll(list, true);
                ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Disabled);
                using var host = new LayoutHost(list);
                list.SelectedIndex = 20;
                Layout(list);
                Layout(list, 320);
                Assert.Equal(20, list.SelectedIndex);
                Assert.InRange(FindPanel(list)!.Children.Count, 1, 100);
                list.ItemsPanel = originalPanel;
                list.View = new GridView();
                Layout(list);
                Assert.Equal(20, list.SelectedIndex);
            });
        }

        [Fact]
        public void ResultViews_PreserveSelectionAndBoundRealizationAcrossLayouts()
        {
            RunSta(() =>
            {
                var resources = LoadPresentation();
                var list = new ListView
                {
                    ItemsSource = Enumerable.Range(0, 100_000).ToArray(),
                    SelectionMode = SelectionMode.Extended,
                };
                var detailsPanel = list.ItemsPanel;
                var detailsTemplate = list.ItemTemplate;
                var detailsView = new GridView();
                ScrollViewer.SetCanContentScroll(list, true);
                VirtualizingPanel.SetIsVirtualizing(list, true);
                VirtualizingPanel.SetVirtualizationMode(list, VirtualizationMode.Recycling);
                using var host = new LayoutHost(list);
                list.SelectedIndex = 20;

                foreach (var mode in Enum.GetValues<SearchResultsViewMode>())
                {
                    ApplyTestPresentation(list, resources, detailsPanel, detailsTemplate, detailsView, mode);
                    list.ScrollIntoView(list.SelectedItem);
                    Layout(list);

                    Assert.Equal(20, list.SelectedIndex);
                    Assert.InRange(GetRealizedContainerCount(list, mode), 1, 300);
                    if (
                        mode
                        is SearchResultsViewMode.SmallIcons
                            or SearchResultsViewMode.LargeIcons
                            or SearchResultsViewMode.Thumbnails
                    )
                        AssertWrapGeometry(list, mode);
                }
            });
        }

        [Fact]
        public void DetailsAndListViewsRenderVisibleHeadersOnlyAtGroupBoundaries()
        {
            RunSta(() =>
            {
                var detailsResources = new SearchResultsDataView();
                var nameTemplate = (DataTemplate)detailsResources.Resources["NameCellTemplate"];
                var rowStyle = (Style)detailsResources.Resources["ResultItemStyle"];
                var results = new[]
                {
                    MakeResult(@"C:\alpha.txt", "txt", isGroupStart: true),
                    MakeResult(@"C:\beta.txt", null, isGroupStart: false),
                };

                var details = new ListView
                {
                    ItemsSource = results,
                    ItemContainerStyle = rowStyle,
                    View = new GridView
                    {
                        Columns = { new GridViewColumn { CellTemplate = nameTemplate } },
                    },
                };
                using (var host = new LayoutHost(details))
                {
                    Layout(details);
                    AssertGroupHeader(details, 0, ".txt", Visibility.Visible);
                    AssertGroupHeader(
                        details,
                        1,
                        EverythingToolbar.Properties.Resources.SearchResultsGroupNoExtension,
                        Visibility.Collapsed
                    );
                }

                var listResources = LoadPresentation();
                var list = new ListView
                {
                    ItemsSource = results,
                    ItemTemplate = (DataTemplate)listResources["ListItemTemplate"],
                };
                using (var host = new LayoutHost(list))
                {
                    Layout(list);
                    AssertGroupHeader(list, 0, ".txt", Visibility.Visible);
                    AssertGroupHeader(
                        list,
                        1,
                        EverythingToolbar.Properties.Resources.SearchResultsGroupNoExtension,
                        Visibility.Collapsed
                    );
                }
            });
        }

        private static SearchResult MakeResult(string path, string? extension, bool isGroupStart) =>
            new(
                path,
                System.IO.Path.GetFileName(path),
                System.IO.Path.GetDirectoryName(path) ?? "",
                IsFile: true,
                FileSize: 0,
                default,
                Extension: extension,
                IsGroupStart: isGroupStart,
                GroupHeader: extension
            );

        private static void AssertGroupHeader(ListView list, int index, string expectedText, Visibility expectedVisibility)
        {
            var container = list.ItemContainerGenerator.ContainerFromIndex(index);
            Assert.NotNull(container);
            var header = FindVisualChildren<TextBlock>(container!)
                .Single(textBlock => textBlock.Name == "GroupHeaderText");
            Assert.Equal(expectedText, header.Text);
            Assert.Equal(expectedVisibility, header.Visibility);
        }

        private static System.Collections.Generic.IEnumerable<T> FindVisualChildren<T>(DependencyObject root)
            where T : DependencyObject
        {
            if (root is T match)
                yield return match;

            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                foreach (var child in FindVisualChildren<T>(VisualTreeHelper.GetChild(root, i)))
                    yield return child;
            }
        }

        private static void ApplyTestPresentation(
            ListView list,
            ResourceDictionary resources,
            ItemsPanelTemplate detailsPanel,
            DataTemplate? detailsTemplate,
            GridView detailsView,
            SearchResultsViewMode mode
        )
        {
            if (mode == SearchResultsViewMode.Details)
            {
                list.ItemsPanel = detailsPanel;
                list.ItemTemplate = detailsTemplate;
                list.View = detailsView;
                ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Auto);
                return;
            }

            list.View = null;
            switch (mode)
            {
                case SearchResultsViewMode.List:
                    list.ItemsPanel = detailsPanel;
                    list.ItemTemplate = (DataTemplate)resources["ListItemTemplate"];
                    ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Auto);
                    break;
                case SearchResultsViewMode.SmallIcons:
                    list.ItemsPanel = (ItemsPanelTemplate)resources["SmallIconsItemsPanel"];
                    list.ItemTemplate = (DataTemplate)resources["SmallIconItemTemplate"];
                    ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Disabled);
                    break;
                case SearchResultsViewMode.LargeIcons:
                    list.ItemsPanel = (ItemsPanelTemplate)resources["LargeIconsItemsPanel"];
                    list.ItemTemplate = (DataTemplate)resources["LargeIconItemTemplate"];
                    ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Disabled);
                    break;
                case SearchResultsViewMode.Thumbnails:
                    list.ItemsPanel = (ItemsPanelTemplate)resources["ThumbnailItemsPanel"];
                    list.ItemTemplate = (DataTemplate)resources["ThumbnailTileCellTemplate"];
                    ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Disabled);
                    break;
            }
        }

        private static int GetRealizedContainerCount(ListView list, SearchResultsViewMode mode)
        {
            return
                mode
                    is SearchResultsViewMode.SmallIcons
                        or SearchResultsViewMode.LargeIcons
                        or SearchResultsViewMode.Thumbnails
                ? FindPanel(list)!.Children.Count
                : FindStackPanel(list)!.Children.Count;
        }

        private static void AssertWrapGeometry(ListView list, SearchResultsViewMode mode)
        {
            var panel = FindPanel(list)!;
            var itemSizeProperty = panel.GetType().GetProperty("ItemSize");
            Assert.NotNull(itemSizeProperty);
            var itemSize = Assert.IsType<Size>(itemSizeProperty!.GetValue(panel));
            var expectedSize = mode switch
            {
                SearchResultsViewMode.SmallIcons => new Size(168, 42),
                SearchResultsViewMode.LargeIcons => new Size(152, 112),
                _ => new Size(176, 104),
            };
            Assert.Equal(expectedSize, itemSize);

            var positions = panel
                .Children.OfType<FrameworkElement>()
                .Select(element => element.TranslatePoint(new Point(), list))
                .ToArray();
            var xOffsets = positions
                .Select(position => Math.Round(position.X, 1))
                .Distinct()
                .OrderBy(value => value)
                .ToArray();
            var yOffsets = positions
                .Select(position => Math.Round(position.Y, 1))
                .Distinct()
                .OrderBy(value => value)
                .ToArray();

            Assert.True(xOffsets.Length > 1, $"{mode} items should wrap into multiple columns");
            Assert.True(yOffsets.Length > 1, $"{mode} items should wrap into multiple rows");
            Assert.InRange(xOffsets[1] - xOffsets[0], itemSize.Width - 1, itemSize.Width + 1);
            Assert.InRange(yOffsets[1] - yOffsets[0], itemSize.Height - 1, itemSize.Height + 1);
        }

        private static ResourceDictionary LoadPresentation() =>
            (ResourceDictionary)
                Application.LoadComponent(
                    new Uri("/EverythingToolbar;component/Styles/ThumbnailResults.xaml", UriKind.Relative)
                );

        private static void Layout(FrameworkElement element, double width = 640)
        {
            if (Window.GetWindow(element) is { } window)
                window.Width = width;
            element.Measure(new Size(width, 480));
            element.Arrange(new Rect(0, 0, width, 480));
            element.UpdateLayout();
            Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
            element.UpdateLayout();
        }

        private static Wpf.Ui.Controls.VirtualizingWrapPanel? FindPanel(DependencyObject root)
        {
            if (root is Wpf.Ui.Controls.VirtualizingWrapPanel panel)
                return panel;
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var found = FindPanel(VisualTreeHelper.GetChild(root, i));
                if (found != null)
                    return found;
            }
            return null;
        }

        private static VirtualizingStackPanel? FindStackPanel(DependencyObject root)
        {
            if (root is VirtualizingStackPanel panel)
                return panel;
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var found = FindStackPanel(VisualTreeHelper.GetChild(root, i));
                if (found != null)
                    return found;
            }
            return null;
        }

        private static void RunSta(Action action)
        {
            Exception? failure = null;
            var thread = new Thread(() =>
            {
                try
                {
                    action();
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
            Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "WPF layout test timed out");
            if (failure != null)
                ExceptionDispatchInfo.Capture(failure).Throw();
        }

        private sealed class LayoutHost : IDisposable
        {
            private readonly Window _window;

            public LayoutHost(FrameworkElement content)
            {
                _window = new Window
                {
                    Content = content,
                    Width = 640,
                    Height = 480,
                    Left = -10000,
                    Top = -10000,
                    ShowActivated = false,
                    ShowInTaskbar = false,
                    WindowStyle = WindowStyle.None,
                };
                _window.Show();
            }

            public void Dispose() => _window.Close();
        }
    }
}
