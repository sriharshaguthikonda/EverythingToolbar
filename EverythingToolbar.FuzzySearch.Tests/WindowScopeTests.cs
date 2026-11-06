using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using EverythingToolbar;
using EverythingToolbar.App;
using EverythingToolbar.App.Search;
using EverythingToolbar.Controls;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Search;
using EverythingToolbar.FuzzySearch.Tests.Support;
using EverythingToolbar.Markup;
using EverythingToolbar.Services;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests;

[CollectionDefinition("WPF window scopes", DisableParallelization = true)]
public sealed class WpfWindowScopeCollection { }

[Collection("WPF window scopes")]
public sealed class WindowScopeTests
{
    [Fact]
    public void Extra_windows_own_their_search_state_and_dispose_independently_with_deferred_views()
    {
        WpfTestHost.Run(
            () =>
            {
                var application = Application.Current!;
                var configDirectory = Path.Combine(
                    Path.GetTempPath(),
                    "EverythingToolbar-WindowScopes-" + Guid.NewGuid().ToString("N")
                );
                Directory.CreateDirectory(configDirectory);

                var fakeEverything = new FakeEverythingClient();
                var services = AppServices.CreateApplicationServices(
                    configDirectory,
                    fakeEverything,
                    Path.Combine(configDirectory, "history.xml")
                );
                var sharedSettings = services.PrimaryServices.GetRequiredService<ISettings>();
                sharedSettings.IsImportFilters = false;
                var primarySession = services.PrimaryServices.GetRequiredService<SearchSession>();

                SearchWindow? compactWindow = null;
                try
                {
                    // Construct the compact lane through its actual XAML with no Ioc.Default setup.
                    compactWindow = services.PrimaryServices.GetRequiredService<SearchWindow>();
                    Assert.Same(services.PrimaryServices, WindowServiceContext.GetRequiredProvider(compactWindow));

                    var primarySearchState = services.PrimaryServices.GetRequiredService<SearchState>();
                    var primaryTabs = services.PrimaryServices.GetRequiredService<SearchTabManager>();
                    primaryTabs.Load();
                    primarySearchState.SearchTerm = "primary-snapshot";
                    primaryTabs.Save();
                    var tabsSnapshot = File.ReadAllBytes(Path.Combine(configDirectory, "tabs.json"));

                    var controller = services.PrimaryServices.GetRequiredService<SearchWindowController>();
                    controller.ShowExpanded();
                    PumpDispatcher();
                    var expandedWindows = application.Windows.OfType<ExpandedSearchWindow>().ToArray();
                    Assert.Single(expandedWindows);
                    var primaryExpandedWindow = expandedWindows[0];
                    controller.ShowExpanded();
                    PumpDispatcher();
                    Assert.Single(application.Windows.OfType<ExpandedSearchWindow>());

                    // The actual File > New Window menu item and Ctrl+N route both create
                    // independent windows through the controller.
                    var newWindowMenuItem = Assert.IsType<MenuItem>(
                        primaryExpandedWindow.FindName("NewWindowMenuItem")
                    );
                    Assert.Equal("Ctrl+N", newWindowMenuItem.InputGestureText);
                    newWindowMenuItem.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                    PumpDispatcher();
                    var firstIndependentWindow = application
                        .Windows.OfType<ExpandedSearchWindow>()
                        .Single(window => !ReferenceEquals(window, primaryExpandedWindow));
                    Assert.True(firstIndependentWindow.TryHandleNewWindowShortcut(Key.N, ModifierKeys.Control));
                    PumpDispatcher();
                    expandedWindows = application.Windows.OfType<ExpandedSearchWindow>().ToArray();
                    Assert.Equal(3, expandedWindows.Length);

                    var windowA = expandedWindows[1];
                    var windowB = expandedWindows[2];
                    var servicesA = WindowServiceContext.GetRequiredProvider(windowA);
                    var servicesB = WindowServiceContext.GetRequiredProvider(windowB);
                    var stateA = servicesA.GetRequiredService<SearchState>();
                    var stateB = servicesB.GetRequiredService<SearchState>();
                    var sessionA = servicesA.GetRequiredService<SearchSession>();
                    var sessionB = servicesB.GetRequiredService<SearchSession>();
                    var tabsA = servicesA.GetRequiredService<SearchTabManager>();
                    var tabsB = servicesB.GetRequiredService<SearchTabManager>();

                    Assert.NotSame(stateA, stateB);
                    Assert.NotSame(sessionA, sessionB);
                    Assert.NotSame(tabsA, tabsB);
                    Assert.Same(fakeEverything, servicesA.GetRequiredService<IEverythingClient>());
                    Assert.Same(fakeEverything, servicesB.GetRequiredService<IEverythingClient>());
                    Assert.Same(
                        services.PrimaryServices.GetRequiredService<ISettings>(),
                        servicesA.GetRequiredService<ISettings>()
                    );

                    stateA.SearchTerm = "window-a";
                    stateB.SearchTerm = "window-b";
                    sessionA.SelectedIndex = 4;
                    sessionB.SelectedIndex = 9;
                    Assert.NotEqual(tabsA.Tabs[tabsA.ActiveIndex].Id, tabsB.Tabs[tabsB.ActiveIndex].Id);
                    Assert.Equal("window-a", stateA.SearchTerm);
                    Assert.Equal("window-b", stateB.SearchTerm);
                    Assert.Equal(4, sessionA.SelectedIndex);
                    Assert.Equal(9, sessionB.SelectedIndex);

                    // The content is created after both windows exist. The nested UserControl must
                    // inherit A's service context after its own InitializeComponent has completed.
                    var root = Assert.IsType<Grid>(windowA.Content);
                    var templateHost = AddDeferredTemplate<SearchResultsDataView>(root);
                    windowA.UpdateLayout();
                    PumpDispatcher();
                    var deferredView = FindVisualChild<SearchResultsDataView>(templateHost);
                    Assert.NotNull(deferredView);
                    Assert.Same(servicesA, WindowServiceContext.GetRequiredProvider(deferredView!));
                    var sessionField = typeof(SearchResultsDataView).GetField(
                        "_session",
                        BindingFlags.Instance | BindingFlags.NonPublic
                    );
                    Assert.Same(sessionA, sessionField!.GetValue(deferredView));

                    // Restore through the real File > Sessions submenu click path. The independent
                    // window must receive the saved tab set locally without replacing the primary
                    // window's persisted tab snapshot.
                    var sessionStore = services.PrimaryServices.GetRequiredService<SearchSessionStore>();
                    var savedSession = new SearchSessionSnapshot(
                        "Independent restore",
                        new[]
                        {
                            new SearchTab { SearchTerm = "session-inactive" },
                            new SearchTab { SearchTerm = "session-active" },
                        },
                        activeIndex: 1
                    );
                    sessionStore.Save(savedSession.Name, savedSession);
                    var sessionsMenu = Assert.IsType<MenuItem>(windowB.FindName("SessionsMenu"));
                    sessionsMenu.RaiseEvent(new RoutedEventArgs(MenuItem.SubmenuOpenedEvent, sessionsMenu));
                    var sessionMenuItem = Assert.Single(
                        sessionsMenu.Items.OfType<MenuItem>(),
                        item => item.Tag is SearchSessionSnapshot
                    );
                    sessionMenuItem.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent, sessionMenuItem));
                    PumpDispatcher();
                    Assert.Equal(2, tabsB.Tabs.Count);
                    Assert.Equal(1, tabsB.ActiveIndex);
                    Assert.Equal("session-active", stateB.SearchTerm);
                    Assert.Equal("session-active", tabsB.Tabs[tabsB.ActiveIndex].SearchTerm);
                    Assert.Equal(tabsSnapshot, File.ReadAllBytes(Path.Combine(configDirectory, "tabs.json")));

                    windowA.Close();
                    PumpDispatcher();
                    Assert.True(sessionA.IsDisposed);
                    Assert.Equal(1, sessionA.DisposeCount);
                    Assert.True(stateA.IsDisposed);
                    Assert.Equal(1, stateA.DisposeCount);
                    Assert.False(sessionB.IsDisposed);
                    Assert.False(stateB.IsDisposed);
                    Assert.Equal(tabsSnapshot, File.ReadAllBytes(Path.Combine(configDirectory, "tabs.json")));

                    sharedSettings.IsMatchCase = false;
                    sharedSettings.IsMatchCase = true;
                    Assert.False(stateA.IsMatchCase);
                    Assert.True(stateB.IsMatchCase);
                    stateB.SearchTerm = "window-b-still-works";
                    Assert.Equal("window-b-still-works", stateB.SearchTerm);
                    Assert.False(sessionB.IsDisposed);

                    windowB.Close();
                    PumpDispatcher();
                    Assert.True(sessionB.IsDisposed);
                    Assert.Equal(1, sessionB.DisposeCount);
                    Assert.True(stateB.IsDisposed);
                    Assert.Equal(1, stateB.DisposeCount);
                    Assert.Equal(tabsSnapshot, File.ReadAllBytes(Path.Combine(configDirectory, "tabs.json")));

                    primaryExpandedWindow.Close();
                    PumpDispatcher();
                    services.Dispose();
                    Assert.True(primarySession.IsDisposed);
                    Assert.Equal(1, primarySession.DisposeCount);
                }
                finally
                {
                    if (compactWindow != null)
                    {
                        try
                        {
                            compactWindow.Close();
                        }
                        catch (InvalidOperationException)
                        {
                            // A never-shown WPF Window can already be closed by the framework.
                        }
                    }

                    services.Dispose();
                    foreach (var window in application.Windows.OfType<Window>().ToArray())
                        window.Close();
                    Directory.Delete(configDirectory, recursive: true);
                }
            },
            TimeSpan.FromSeconds(60)
        );
    }

    [Fact]
    public void Bookmark_run_in_secondary_window_keeps_query_lanes_isolated_and_dispatcher_responsive()
    {
        WpfTestHost.Run(
            () =>
            {
                var application = Application.Current!;
                var fixtureRoot = Path.Combine(
                    Path.GetTempPath(),
                    "EverythingToolbar-BookmarkScopes-" + Guid.NewGuid().ToString("N")
                );
                var configDirectory = Path.Combine(fixtureRoot, "config");
                var filesDirectory = Path.Combine(fixtureRoot, "files");
                Directory.CreateDirectory(configDirectory);
                Directory.CreateDirectory(filesDirectory);

                var pathCorpus = Enumerable
                    .Range(1, 120)
                    .Select(index =>
                    {
                        var group =
                            index <= 40 ? "First"
                            : index <= 80 ? "Second"
                            : "Anchor";
                        var path = Path.Combine(filesDirectory, $"{group} generated result {index:D3}.txt");
                        File.WriteAllText(path, $"Generated scope fixture {index}.");
                        return path;
                    })
                    .ToArray();

                var fakeEverything = new FakeEverythingClient { PathCorpus = pathCorpus };
                var services = AppServices.CreateApplicationServices(
                    configDirectory,
                    fakeEverything,
                    Path.Combine(configDirectory, "history.xml")
                );
                var settings = services.PrimaryServices.GetRequiredService<ISettings>();
                settings.IsImportFilters = false;
                settings.IsEnableHistory = false;
                settings.IsHideEmptySearchResults = true;
                settings.IsBookmarkBarEnabled = true;
                settings.IsPreviewPaneEnabled = false;

                try
                {
                    var controller = services.PrimaryServices.GetRequiredService<SearchWindowController>();
                    controller.ShowExpanded();
                    controller.OpenNewExpandedWindow();
                    PumpDispatcher();

                    var windows = application.Windows.OfType<ExpandedSearchWindow>().ToArray();
                    Assert.Equal(2, windows.Length);
                    var windowA = windows[0];
                    var windowB = windows[1];
                    ((SearchResultPreviewPane)windowA.FindName("PreviewPane")!).AllowNativePreview = false;
                    ((SearchResultPreviewPane)windowB.FindName("PreviewPane")!).AllowNativePreview = false;

                    var servicesA = WindowServiceContext.GetRequiredProvider(windowA);
                    var servicesB = WindowServiceContext.GetRequiredProvider(windowB);
                    var stateA = servicesA.GetRequiredService<SearchState>();
                    var stateB = servicesB.GetRequiredService<SearchState>();
                    var sessionA = servicesA.GetRequiredService<SearchSession>();
                    var sessionB = servicesB.GetRequiredService<SearchSession>();
                    var tabsA = servicesA.GetRequiredService<SearchTabManager>();
                    var tabsB = servicesB.GetRequiredService<SearchTabManager>();

                    stateA.SearchTerm = "Anchor";
                    stateB.SearchTerm = "Second";
                    PumpDispatcherUntil(
                        () => fakeEverything.CorpusCountQueries >= 2,
                        TimeSpan.FromSeconds(5),
                        "Both expanded windows should reach the fake Everything client."
                    );
                    // The fake client returns completed Tasks. Rebuilding after the initial async-void
                    // count completion ensures SearchSession has subscribed to the collection reset.
                    sessionA.Start();
                    sessionB.Start();
                    PumpDispatcherUntil(
                        () => sessionA.TotalCount == 40 && sessionB.TotalCount == 40,
                        TimeSpan.FromSeconds(5),
                        $"Both scoped fake searches should produce their 40 matching paths; A='{stateA.SearchTerm}'/{sessionA.TotalCount}, B='{stateB.SearchTerm}'/{sessionB.TotalCount}, last='{fakeEverything.LastQuery?.SearchText}', counts={fakeEverything.CorpusCountQueries}/{fakeEverything.CorpusRangeQueries}."
                    );
                    sessionA.SelectedIndex = 0;
                    sessionB.SelectedIndex = 0;
                    windowA.UpdateLayout();
                    windowB.UpdateLayout();
                    PumpDispatcher();

                    var bookmarkStore = services.PrimaryServices.GetRequiredService<SearchBookmarkStore>();
                    bookmarkStore.Add(
                        "Generated First bookmark",
                        "First",
                        stateA.Filter?.Name,
                        stateA.EffectiveSortBy,
                        stateA.EffectiveIsSortDescending
                    );

                    var bookmarkBarItems = Assert.IsType<ItemsControl>(windowB.FindName("BookmarkBarItems"));
                    PumpDispatcherUntil(
                        () => bookmarkBarItems.Items.Count == 1,
                        TimeSpan.FromSeconds(5),
                        "The second window should materialize the shared bookmark button."
                    );
                    windowB.UpdateLayout();
                    var bookmarkButton = FindVisualChild<Button>(bookmarkBarItems);
                    Assert.NotNull(bookmarkButton);
                    Assert.IsType<SearchBookmark>(bookmarkButton!.DataContext);

                    var dispatcherTicks = 0;
                    var heartbeat = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(20) };
                    heartbeat.Tick += (_, _) => dispatcherTicks++;
                    heartbeat.Start();
                    try
                    {
                        // Raise the real generated Button.Click route used by the bookmark bar.
                        bookmarkButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent, bookmarkButton));
                        PumpDispatcherFor(TimeSpan.FromMilliseconds(250));
                    }
                    finally
                    {
                        heartbeat.Stop();
                    }

                    Assert.True(
                        dispatcherTicks > 0,
                        "The dispatcher should continue servicing queued UI work after the bookmark run."
                    );
                    Assert.Equal("Anchor", stateA.SearchTerm);
                    Assert.Equal("First", stateB.SearchTerm);
                    Assert.Equal("Anchor", tabsA.Tabs[tabsA.ActiveIndex].SearchTerm);
                    Assert.Equal("First", tabsB.Tabs[tabsB.ActiveIndex].SearchTerm);
                    Assert.Equal(40, sessionA.TotalCount);
                    Assert.Equal(40, sessionB.TotalCount);

                    var resultsViewB = Assert.IsType<SearchResultsDataView>(windowB.FindName("ResultsView"));
                    var resultsListB = Assert.IsType<ListView>(resultsViewB.FindName("ResultsListView"));
                    PumpDispatcherUntil(
                        () =>
                            resultsListB.ItemContainerGenerator.ContainerFromIndex(0)
                                is ListViewItem { DataContext: SearchResult },
                        TimeSpan.FromSeconds(5),
                        "The first real result row should finish materializing in window B."
                    );
                    var firstRow = Assert.IsType<SearchResult>(
                        ((ListViewItem)resultsListB.ItemContainerGenerator.ContainerFromIndex(0)!).DataContext
                    );
                    Assert.Contains("First generated result", firstRow.FileName, StringComparison.OrdinalIgnoreCase);
                    Assert.Equal(0, sessionA.SelectedIndex);
                    Assert.Equal(0, sessionB.SelectedIndex);
                }
                finally
                {
                    services.Dispose();
                    foreach (var window in application.Windows.OfType<Window>().ToArray())
                        window.Close();
                    Directory.Delete(fixtureRoot, recursive: true);
                }
            },
            TimeSpan.FromSeconds(60)
        );
    }

    private static ContentControl AddDeferredTemplate<T>(Grid ownerGrid)
        where T : FrameworkElement
    {
#pragma warning disable CS0618 // FrameworkElementFactory remains the supported programmatic DataTemplate tree API.
        var factory = new FrameworkElementFactory(typeof(T));
#pragma warning restore CS0618
        var host = new ContentControl
        {
            Width = 1,
            Height = 1,
            Opacity = 0,
            IsHitTestVisible = false,
            Content = new object(),
            ContentTemplate = new DataTemplate { VisualTree = factory },
        };
        ownerGrid.Children.Add(host);
        host.ApplyTemplate();
        host.UpdateLayout();
        return host;
    }

    private static T? FindVisualChild<T>(DependencyObject root)
        where T : DependencyObject
    {
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var index = 0; index < count; index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            if (child is T match)
                return match;

            if (FindVisualChild<T>(child) is { } nested)
                return nested;
        }

        return null;
    }

    private static void PumpDispatcher()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(
            DispatcherPriority.ApplicationIdle,
            new Action(() => frame.Continue = false)
        );
        Dispatcher.PushFrame(frame);
    }

    private static void PumpDispatcherFor(TimeSpan duration)
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer { Interval = duration };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            frame.Continue = false;
        };
        timer.Start();
        Dispatcher.PushFrame(frame);
    }

    private static void PumpDispatcherUntil(Func<bool> condition, TimeSpan timeout, string timeoutMessage)
    {
        if (condition())
            return;

        var frame = new DispatcherFrame();
        var deadline = DateTime.UtcNow + timeout;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(20) };
        timer.Tick += (_, _) =>
        {
            if (condition() || DateTime.UtcNow >= deadline)
            {
                timer.Stop();
                frame.Continue = false;
            }
        };
        timer.Start();
        Dispatcher.PushFrame(frame);
        Assert.True(condition(), timeoutMessage);
    }
}
