using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Xml.Serialization;
using EverythingToolbar.App;
using EverythingToolbar.App.Search;
using EverythingToolbar.App.Services;
using EverythingToolbar.FuzzySearch.Tests.Support;
using EverythingToolbar.Markup;
using EverythingToolbar.Services;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests;

[Collection("WPF window scopes")]
public sealed class SearchHistoryMenuTests
{
    private const string ConfigDirectoryPrefix = "EverythingToolbar-SearchHistory-";

    [Fact]
    public void History_menu_lists_recent_first_selects_entries_and_clear_stays_cleared_on_close()
    {
        var configDirectory = CreateConfigDirectory();

        RunWpfTestAndCleanup(
            configDirectory,
            () =>
            {
                var services = CreateServices(configDirectory);
                try
                {
                    var settings = services.PrimaryServices.GetRequiredService<ISettings>();
                    settings.IsImportFilters = false;
                    settings.IsEnableHistory = true;
                    var history = services.PrimaryServices.GetRequiredService<SearchHistory>();
                    history.AddToHistory("older query");
                    history.AddToHistory("newer_query");
                    history.WaitForPendingSave();

                    var controller = services.PrimaryServices.GetRequiredService<SearchWindowController>();
                    controller.ShowExpanded();
                    PumpDispatcher();
                    var window = Assert.Single(Application.Current!.Windows.OfType<ExpandedSearchWindow>());
                    var searchState = services.PrimaryServices.GetRequiredService<SearchState>();

                    searchState.SearchTerm = "uncommitted draft";
                    Assert.Equal(new[] { "newer_query", "older query" }, history.GetRecentItems());

                    var historyMenu = Assert.IsType<MenuItem>(window.FindName("HistoryMenu"));
                    OpenHistoryMenu(historyMenu);
                    var entries = historyMenu.Items.OfType<MenuItem>().Where(item => item.Tag is string).ToArray();
                    Assert.Equal(new[] { "newer_query", "older query" }, entries.Select(item => (string)item.Tag!));
                    Assert.Equal("newer_query", Assert.IsType<TextBlock>(entries[0].Header).Text);

                    entries[0].RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent, entries[0]));
                    Assert.Equal("newer_query", searchState.SearchTerm);

                    OpenHistoryMenu(historyMenu);
                    var clearHistory = Assert.Single(
                        historyMenu.Items.OfType<MenuItem>(),
                        item => Equals(item.Header, "Clear History")
                    );
                    Assert.True(clearHistory.IsEnabled);
                    clearHistory.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent, clearHistory));
                    Assert.Empty(history.GetRecentItems());

                    window.Close();
                    PumpDispatcher();
                    Assert.Empty(history.GetRecentItems());
                    history.WaitForPendingSave();
                    Assert.Empty(ReadHistory(configDirectory));
                }
                finally
                {
                    services.Dispose();
                }
            }
        );
    }

    [Fact]
    public void User_close_commits_query_once_but_service_shutdown_does_not_commit_draft()
    {
        var configDirectory = CreateConfigDirectory();

        RunWpfTestAndCleanup(
            configDirectory,
            () =>
            {
                var services = CreateServices(configDirectory);
                try
                {
                    var settings = services.PrimaryServices.GetRequiredService<ISettings>();
                    settings.IsImportFilters = false;
                    settings.IsEnableHistory = true;
                    var history = services.PrimaryServices.GetRequiredService<SearchHistory>();
                    var controller = services.PrimaryServices.GetRequiredService<SearchWindowController>();
                    var searchState = services.PrimaryServices.GetRequiredService<SearchState>();

                    controller.ShowExpanded();
                    PumpDispatcher();
                    var userClosedWindow = Assert.Single(Application.Current!.Windows.OfType<ExpandedSearchWindow>());
                    searchState.SearchTerm = "committed on close";
                    Assert.Empty(history.GetRecentItems());

                    userClosedWindow.Close();
                    PumpDispatcher();
                    history.WaitForPendingSave();
                    Assert.Equal(new[] { "committed on close" }, history.GetRecentItems());

                    controller.ShowExpanded();
                    PumpDispatcher();
                    var shutdownWindow = Assert.Single(Application.Current!.Windows.OfType<ExpandedSearchWindow>());
                    searchState.SearchTerm = "shutdown draft";
                    var disposingWhenClosed = false;
                    shutdownWindow.Closed += (_, _) => disposingWhenClosed = controller.IsDisposing;

                    services.Dispose();
                    PumpDispatcher();

                    Assert.True(disposingWhenClosed);
                    Assert.True(controller.IsDisposing);
                    history.WaitForPendingSave();
                    Assert.Equal(new[] { "committed on close" }, history.GetRecentItems());
                }
                finally
                {
                    services.Dispose();
                }
            }
        );
    }

    [Fact]
    public void Disabled_history_at_startup_gates_but_preserves_persisted_queries()
    {
        var configDirectory = CreateConfigDirectory();
        WriteHistory(configDirectory, new List<string> { "private old query" });
        var historyPath = Path.Combine(configDirectory, "history.xml");
        var persistedHistoryBytes = File.ReadAllBytes(historyPath);

        RunWpfTestAndCleanup(
            configDirectory,
            () =>
            {
                var services = CreateServices(configDirectory);
                try
                {
                    var settings = services.PrimaryServices.GetRequiredService<ISettings>();
                    settings.IsImportFilters = false;
                    settings.IsEnableHistory = false;
                    var history = services.PrimaryServices.GetRequiredService<SearchHistory>();

                    Assert.Empty(history.GetRecentItems());
                    Assert.Equal(new[] { "private old query" }, history.GetHistorySnapshot());
                    Assert.Equal(string.Empty, history.GetPreviousItem());
                    Assert.Equal(string.Empty, history.GetNextItem());
                    history.WaitForPendingSave();
                    Assert.Equal(persistedHistoryBytes, File.ReadAllBytes(historyPath));

                    var controller = services.PrimaryServices.GetRequiredService<SearchWindowController>();
                    controller.ShowExpanded();
                    PumpDispatcher();
                    var window = Assert.Single(Application.Current!.Windows.OfType<ExpandedSearchWindow>());
                    var historyMenu = Assert.IsType<MenuItem>(window.FindName("HistoryMenu"));
                    OpenHistoryMenu(historyMenu);
                    Assert.DoesNotContain(historyMenu.Items.OfType<MenuItem>(), item => item.Tag is string);
                    Assert.Contains(
                        historyMenu.Items.OfType<MenuItem>(),
                        item => Equals(item.Header, "(no history)") && !item.IsEnabled
                    );

                    services.PrimaryServices.GetRequiredService<SearchState>().SearchTerm = "private new query";
                    window.Close();
                    PumpDispatcher();
                    Assert.Empty(history.GetRecentItems());
                    history.WaitForPendingSave();
                    Assert.Equal(persistedHistoryBytes, File.ReadAllBytes(historyPath));

                    settings.IsEnableHistory = true;
                    Assert.Equal(new[] { "private old query" }, history.GetRecentItems());
                    history.AddToHistory("new enabled query");
                    history.WaitForPendingSave();
                    settings.IsEnableHistory = false;
                    Assert.Empty(history.GetRecentItems());
                    history.WaitForPendingSave();
                    Assert.Empty(ReadHistory(configDirectory));
                }
                finally
                {
                    services.Dispose();
                }
            }
        );
    }

    [Fact]
    public void Menu_clear_invalidates_other_windows_and_allows_a_new_query_after_clear()
    {
        var configDirectory = CreateConfigDirectory();

        RunWpfTestAndCleanup(
            configDirectory,
            () =>
            {
                var services = CreateServices(configDirectory);
                try
                {
                    var settings = services.PrimaryServices.GetRequiredService<ISettings>();
                    settings.IsImportFilters = false;
                    settings.IsEnableHistory = true;
                    var history = services.PrimaryServices.GetRequiredService<SearchHistory>();
                    history.AddToHistory("existing query");
                    history.WaitForPendingSave();

                    var controller = services.PrimaryServices.GetRequiredService<SearchWindowController>();
                    controller.ShowExpanded();
                    controller.OpenNewExpandedWindow();
                    PumpDispatcher();

                    var windows = Application.Current!.Windows.OfType<ExpandedSearchWindow>().ToArray();
                    Assert.Equal(2, windows.Length);
                    var primaryWindow = Assert.Single(
                        windows,
                        window =>
                            ReferenceEquals(WindowServiceContext.GetRequiredProvider(window), services.PrimaryServices)
                    );
                    var secondaryWindow = Assert.Single(windows, window => !ReferenceEquals(window, primaryWindow));
                    var primaryState = services.PrimaryServices.GetRequiredService<SearchState>();
                    var secondaryState = WindowServiceContext
                        .GetRequiredProvider(secondaryWindow)
                        .GetRequiredService<SearchState>();
                    primaryState.SearchTerm = "primary pending before clear";
                    secondaryState.SearchTerm = "secondary pending before clear";

                    var historyMenu = Assert.IsType<MenuItem>(primaryWindow.FindName("HistoryMenu"));
                    OpenHistoryMenu(historyMenu);
                    var clearHistory = Assert.Single(
                        historyMenu.Items.OfType<MenuItem>(),
                        item => Equals(item.Header, "Clear History")
                    );
                    clearHistory.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent, clearHistory));
                    Assert.Empty(history.GetRecentItems());

                    primaryState.SearchTerm = "new query after clear";
                    secondaryWindow.Close();
                    PumpDispatcher();
                    Assert.Empty(history.GetRecentItems());

                    primaryWindow.Close();
                    PumpDispatcher();
                    history.WaitForPendingSave();
                    Assert.Equal(new[] { "new query after clear" }, history.GetRecentItems());
                }
                finally
                {
                    services.Dispose();
                }
            }
        );
    }

    [Fact]
    public void Settings_clear_invalidates_the_current_expanded_query()
    {
        var configDirectory = CreateConfigDirectory();

        RunWpfTestAndCleanup(
            configDirectory,
            () =>
            {
                var services = CreateServices(configDirectory);
                try
                {
                    var settings = services.PrimaryServices.GetRequiredService<ISettings>();
                    settings.IsImportFilters = false;
                    settings.IsEnableHistory = true;
                    var history = services.PrimaryServices.GetRequiredService<SearchHistory>();
                    history.AddToHistory("existing query");
                    history.WaitForPendingSave();

                    var controller = services.PrimaryServices.GetRequiredService<SearchWindowController>();
                    controller.ShowExpanded();
                    PumpDispatcher();
                    var window = Assert.Single(Application.Current!.Windows.OfType<ExpandedSearchWindow>());
                    var searchState = services.PrimaryServices.GetRequiredService<SearchState>();
                    searchState.SearchTerm = "query before settings clear";

                    // Settings.Search.OnClearHistoryClicked invokes this same SearchState method.
                    searchState.ClearHistory();
                    window.Close();
                    PumpDispatcher();

                    history.WaitForPendingSave();
                    Assert.Empty(history.GetRecentItems());
                    Assert.Empty(ReadHistory(configDirectory));
                }
                finally
                {
                    services.Dispose();
                }
            }
        );
    }

    [Fact]
    public void Query_changed_while_history_is_disabled_is_not_committed_after_reenable()
    {
        var configDirectory = CreateConfigDirectory();

        RunWpfTestAndCleanup(
            configDirectory,
            () =>
            {
                var services = CreateServices(configDirectory);
                try
                {
                    var settings = services.PrimaryServices.GetRequiredService<ISettings>();
                    settings.IsImportFilters = false;
                    settings.IsEnableHistory = true;
                    var history = services.PrimaryServices.GetRequiredService<SearchHistory>();
                    history.AddToHistory("existing query");
                    history.WaitForPendingSave();

                    var controller = services.PrimaryServices.GetRequiredService<SearchWindowController>();
                    controller.ShowExpanded();
                    PumpDispatcher();
                    var window = Assert.Single(Application.Current!.Windows.OfType<ExpandedSearchWindow>());
                    var searchState = services.PrimaryServices.GetRequiredService<SearchState>();
                    searchState.SearchTerm = "query before disable";

                    settings.IsEnableHistory = false;
                    searchState.SearchTerm = "query entered while disabled";
                    settings.IsEnableHistory = true;
                    window.Close();
                    PumpDispatcher();
                    history.WaitForPendingSave();
                    Assert.Empty(history.GetRecentItems());

                    controller.ShowExpanded();
                    PumpDispatcher();
                    window = Assert.Single(Application.Current!.Windows.OfType<ExpandedSearchWindow>());
                    searchState.SearchTerm = "new query while enabled";
                    window.Close();
                    PumpDispatcher();
                    history.WaitForPendingSave();
                    Assert.Equal(new[] { "new query while enabled" }, history.GetRecentItems());
                }
                finally
                {
                    services.Dispose();
                }
            }
        );
    }

    private static SearchApplicationServices CreateServices(string configDirectory) =>
        AppServices.CreateApplicationServices(
            configDirectory,
            new FakeEverythingClient(),
            Path.Combine(configDirectory, "history.xml")
        );

    private static void OpenHistoryMenu(MenuItem historyMenu) =>
        historyMenu.RaiseEvent(new RoutedEventArgs(MenuItem.SubmenuOpenedEvent, historyMenu));

    private static string CreateConfigDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), ConfigDirectoryPrefix + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private static void WriteHistory(string configDirectory, List<string> history)
    {
        using var writer = File.CreateText(Path.Combine(configDirectory, "history.xml"));
        new XmlSerializer(typeof(List<string>)).Serialize(writer, history);
    }

    private static List<string> ReadHistory(string configDirectory)
    {
        using var reader = File.OpenRead(Path.Combine(configDirectory, "history.xml"));
        return new XmlSerializer(typeof(List<string>)).Deserialize(reader) as List<string> ?? [];
    }

    private static void RunWpfTestAndCleanup(string configDirectory, Action action)
    {
        var wpfTimedOut = false;
        try
        {
            WpfTestHost.Run(action);
        }
        catch (TimeoutException)
        {
            // The dispatcher action may still be running. Leave its config directory in place.
            wpfTimedOut = true;
            throw;
        }
        finally
        {
            if (!wpfTimedOut)
                DeleteConfigDirectory(configDirectory);
        }
    }

    private static void DeleteConfigDirectory(string configDirectory)
    {
        var tempRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.GetTempPath()));
        var target = Path.TrimEndingDirectorySeparator(Path.GetFullPath(configDirectory));
        var targetName = Path.GetFileName(target);
        var resolvedTempRoot = ResolveDirectoryPath(tempRoot);

        if (
            !string.Equals(Path.GetDirectoryName(target), tempRoot, StringComparison.OrdinalIgnoreCase)
            || !targetName.StartsWith(ConfigDirectoryPrefix, StringComparison.Ordinal)
            || !Guid.TryParseExact(targetName[ConfigDirectoryPrefix.Length..], "N", out _)
            || !string.Equals(
                ResolveDirectoryPath(target),
                Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.Combine(resolvedTempRoot, targetName))),
                StringComparison.OrdinalIgnoreCase
            )
        )
        {
            return;
        }

        if (
            !Directory.Exists(target)
            || (File.GetAttributes(target) & FileAttributes.ReparsePoint) != 0
            || ContainsReparsePoint(target)
        )
            return;

        Directory.Delete(target, recursive: true);
    }

    private static string ResolveDirectoryPath(string path)
    {
        var fullPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
        var target = new DirectoryInfo(fullPath).ResolveLinkTarget(returnFinalTarget: true);
        return Path.TrimEndingDirectorySeparator(Path.GetFullPath(target?.FullName ?? fullPath));
    }

    private static bool ContainsReparsePoint(string directory)
    {
        var pendingDirectories = new Stack<string>();
        pendingDirectories.Push(directory);

        try
        {
            while (pendingDirectories.Count > 0)
            {
                var currentDirectory = pendingDirectories.Pop();
                foreach (var entry in Directory.EnumerateFileSystemEntries(currentDirectory))
                {
                    var attributes = File.GetAttributes(entry);
                    if ((attributes & FileAttributes.ReparsePoint) != 0)
                        return true;
                    if ((attributes & FileAttributes.Directory) != 0)
                        pendingDirectories.Push(entry);
                }
            }
        }
        catch (IOException)
        {
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            return true;
        }

        return false;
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
}
