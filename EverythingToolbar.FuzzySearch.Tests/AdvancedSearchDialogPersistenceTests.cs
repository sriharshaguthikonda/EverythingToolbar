using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Controls;
using System.Windows.Threading;
using EverythingToolbar;
using EverythingToolbar.App;
using EverythingToolbar.App.Search;
using EverythingToolbar.FuzzySearch.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests;

[Collection("WPF window scopes")]
public sealed class AdvancedSearchDialogPersistenceTests
{
    private const string ConfigDirectoryPrefix = "EverythingToolbar-AdvancedSearch-";

    [Fact]
    public void Cancel_closes_without_searching_and_reopen_restores_the_form_draft()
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
                    var searchState = services.PrimaryServices.GetRequiredService<SearchState>();
                    var originalSearchTerm = searchState.SearchTerm;

                    var dialog = new AdvancedSearchDialog(searchState, settings);
                    dialog.Loaded += (_, _) =>
                    {
                        ((TextBox)dialog.FindName("FilenameBox")!).Text = "annual report";
                        ((TextBox)dialog.FindName("PathBox")!).Text = @"C:\Reports\2024";
                        ((TextBox)dialog.FindName("ExtensionBox")!).Text = ".pdf";
                        ((TextBox)dialog.FindName("SizeMinBox")!).Text = "2.5";
                        ((ComboBox)dialog.FindName("SizeMinUnit")!).SelectedIndex = 2;
                        ((TextBox)dialog.FindName("SizeMaxBox")!).Text = "10";
                        ((ComboBox)dialog.FindName("SizeMaxUnit")!).SelectedIndex = 1;
                        ((DatePicker)dialog.FindName("DateModifiedFromPicker")!).SelectedDate = new DateTime(
                            2024,
                            1,
                            5
                        );
                        ((DatePicker)dialog.FindName("DateCreatedToPicker")!).SelectedDate = new DateTime(2023, 12, 31);
                        ((TextBox)dialog.FindName("AttributesBox")!).Text = "h";

                        dialog.Dispatcher.BeginInvoke(
                            DispatcherPriority.Background,
                            new Action(() => dialog.DialogResult = false)
                        );
                    };

                    Assert.False(dialog.ShowDialog());
                    Assert.Equal(originalSearchTerm, searchState.SearchTerm);

                    var reopened = new AdvancedSearchDialog(searchState, settings);
                    Assert.Equal("annual report", ((TextBox)reopened.FindName("FilenameBox")!).Text);
                    Assert.Equal(@"C:\Reports\2024", ((TextBox)reopened.FindName("PathBox")!).Text);
                    Assert.Equal(".pdf", ((TextBox)reopened.FindName("ExtensionBox")!).Text);
                    Assert.Equal("2.5", ((TextBox)reopened.FindName("SizeMinBox")!).Text);
                    Assert.Equal(2, ((ComboBox)reopened.FindName("SizeMinUnit")!).SelectedIndex);
                    Assert.Equal("10", ((TextBox)reopened.FindName("SizeMaxBox")!).Text);
                    Assert.Equal(1, ((ComboBox)reopened.FindName("SizeMaxUnit")!).SelectedIndex);
                    Assert.Equal(
                        new DateTime(2024, 1, 5),
                        ((DatePicker)reopened.FindName("DateModifiedFromPicker")!).SelectedDate
                    );
                    Assert.Equal(
                        new DateTime(2023, 12, 31),
                        ((DatePicker)reopened.FindName("DateCreatedToPicker")!).SelectedDate
                    );
                    Assert.Equal("h", ((TextBox)reopened.FindName("AttributesBox")!).Text);
                    reopened.Close();
                }
                finally
                {
                    services.Dispose();
                }
            }
        );
    }

    [Theory]
    [InlineData("{not-json")]
    [InlineData("{\"Version\":99,\"Filename\":\"future draft\"}")]
    [InlineData("{\"Version\":1,\"SizeMinUnitIndex\":99}")]
    [InlineData("{\"Version\":1,\"FutureField\":true}")]
    public void Unsupported_or_malformed_saved_state_is_preserved_until_the_form_changes(string savedState)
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
                    settings.LastAdvancedSearchFormState = savedState;
                    var searchState = services.PrimaryServices.GetRequiredService<SearchState>();

                    var dialog = new AdvancedSearchDialog(searchState, settings);
                    dialog.Show();
                    dialog.Close();

                    Assert.Equal(savedState, settings.LastAdvancedSearchFormState);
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

    private static string CreateConfigDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), ConfigDirectoryPrefix + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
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
}
