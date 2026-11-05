using System;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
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
