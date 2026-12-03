using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Web;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.DependencyInjection;
using EverythingToolbar.App.SettingsSearch;
using Wpf.Ui.Controls;

namespace EverythingToolbar.Settings
{
    public readonly record struct SettingsPageDescriptor(
        string Title,
        SymbolRegular Icon,
        Type PageType,
        Type? InsertAfterPageType
    );

    /// <summary>View model for one search result row in the settings search popup.</summary>
    public sealed class SettingsSearchResult
    {
        public SettingsSearchResult(SettingsSearchEntry entry)
        {
            Entry = entry;
            Title = entry.Title();
            PageName = entry.PageName();
        }

        public SettingsSearchEntry Entry { get; }
        public string Title { get; }
        public string PageName { get; }
    }

    public partial class SettingsWindow
    {
        private static readonly List<SettingsPageDescriptor> ExternalPages = new();
        private readonly IEverythingClient _everythingClient = Ioc.Default.GetRequiredService<IEverythingClient>();
        private readonly ISettings _settings = Ioc.Default.GetRequiredService<ISettings>();
        private readonly IReadOnlyList<SettingsSearchEntry> _searchCatalog = SettingsSearchIndex.Build();

        public static void RegisterPage(SettingsPageDescriptor descriptor)
        {
            ExternalPages.Add(descriptor);
        }

        public SettingsWindow()
        {
            InitializeComponent();
            AddExternalPages();

            Loaded += (_, _) => Dispatcher.BeginInvoke(() => ThisNavigationView.Navigate(typeof(About)));
        }

        private void OnSettingsSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            var query = SettingsSearchBox.Text;
            var matches = SettingsSearchFilter.Filter(_searchCatalog, query);
            var results = new List<SettingsSearchResult>(matches.Count);
            foreach (var match in matches)
            {
                results.Add(new SettingsSearchResult(match));
            }

            SearchResultsList.ItemsSource = results;
            SearchResultsPopup.IsOpen = results.Count > 0;
        }

        private void OnSettingsSearchBoxKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Down when SearchResultsPopup.IsOpen && SearchResultsList.Items.Count > 0:
                    SearchResultsList.SelectedIndex = Math.Max(SearchResultsList.SelectedIndex, 0);
                    SearchResultsList.Focus();
                    e.Handled = true;
                    break;
                case Key.Enter:
                    if (NavigateToResult(SearchResultsList.SelectedItem as SettingsSearchResult))
                        e.Handled = true;
                    break;
                case Key.Escape when SearchResultsPopup.IsOpen:
                    SearchResultsPopup.IsOpen = false;
                    e.Handled = true;
                    break;
                case Key.Escape:
                    SettingsSearchBox.Clear();
                    e.Handled = true;
                    break;
            }
        }

        private void OnSearchResultKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    NavigateToResult(SearchResultsList.SelectedItem as SettingsSearchResult);
                    e.Handled = true;
                    break;
                case Key.Escape:
                    SearchResultsPopup.IsOpen = false;
                    SettingsSearchBox.Focus();
                    e.Handled = true;
                    break;
            }
        }

        private void OnSearchResultClick(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is DependencyObject source)
            {
                if (ContainerFromItem(SearchResultsList, source) is SettingsSearchResult result)
                {
                    SearchResultsList.SelectedItem = result;
                    NavigateToResult(result);
                    e.Handled = true;
                }
            }
        }

        private bool NavigateToResult(SettingsSearchResult? result)
        {
            if (result is null)
                return false;

            SearchResultsPopup.IsOpen = false;
            ThisNavigationView.Navigate(result.Entry.PageType);
            var anchor = (result.Entry.AnchorTitle ?? result.Entry.Title)();
            // The NavigationView hosts the page inside an internal frame, so the visual-tree walk
            // starts at the NavigationView itself and finds the SettingItem once the page is loaded.
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () => TryScrollToSettingItem(ThisNavigationView, anchor));
            return true;
        }

        private static bool TryScrollToSettingItem(DependencyObject? root, string title)
        {
            if (root is null)
                return false;

            var children = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < children; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is Controls.SettingItem item && string.Equals(item.Title, title, StringComparison.Ordinal))
                {
                    item.BringIntoView();
                    item.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
                    return true;
                }

                if (TryScrollToSettingItem(child, title))
                    return true;
            }

            return false;
        }

        private static object? ContainerFromItem(ItemsControl control, DependencyObject source)
        {
            while (source is not null && source is not ListBoxItem)
            {
                source = VisualTreeHelper.GetParent(source);
            }

            return source is ListBoxItem item && control.ItemContainerGenerator.ItemFromContainer(item) is { } content
                ? content
                : null;
        }

        private void AddExternalPages()
        {
            foreach (var descriptor in ExternalPages)
            {
                var item = new NavigationViewItem
                {
                    Content = descriptor.Title,
                    Icon = new SymbolIcon { Symbol = descriptor.Icon },
                    TargetPageType = descriptor.PageType,
                };

                var index = -1;
                if (descriptor.InsertAfterPageType != null)
                {
                    for (var i = 0; i < ThisNavigationView.MenuItems.Count; i++)
                    {
                        if (
                            ThisNavigationView.MenuItems[i] is NavigationViewItem existing
                            && existing.TargetPageType == descriptor.InsertAfterPageType
                        )
                        {
                            index = i + 1;
                            break;
                        }
                    }
                }

                if (index >= 0)
                    ThisNavigationView.MenuItems.Insert(index, item);
                else
                    ThisNavigationView.MenuItems.Add(item);
            }
        }

        /// <summary>
        /// Open the raw settings file (SETTINGS-027): launches Notepad on the toolbar's
        /// settings.ini. EverythingToolbar reads changed values back when the file is next
        /// reloaded (or after a restart, since the ini is the Config.Net source of truth).
        /// </summary>
        private void OnOpenSettingsFileClick(object sender, RoutedEventArgs e)
        {
            var iniPath = SettingsIniPath();
            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "notepad.exe",
                    Arguments = "\"" + iniPath + "\"",
                    UseShellExecute = true,
                }
            );
        }

        /// <summary>The Config.Net source of truth for every settings page.</summary>
        private static string SettingsIniPath()
        {
            return System.IO.Path.Combine(App.Helpers.ConfigPaths.GetConfigDirectory(), "settings.ini");
        }

        /// <summary>
        /// Export settings (SETTINGS-023): saves a copy of the live settings.ini to a
        /// user-chosen location. The ini is the complete Config.Net source of truth, so
        /// the copy is a complete backup of the toolbar's settings.
        /// </summary>
        private void OnExportSettingsClick(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Title = Properties.Resources.SettingsExportSettings,
                Filter = "INI file (*.ini)|*.ini",
                DefaultExt = ".ini",
                FileName = "settings.ini",
            };
            if (dialog.ShowDialog(this) != true)
                return;

            System.IO.File.Copy(SettingsIniPath(), dialog.FileName, overwrite: false);
        }

        /// <summary>
        /// Import settings (SETTINGS-023): validates the chosen file, confirms the
        /// replacement, then copies it over the live settings.ini. Config.Net reads the
        /// imported values at the next reload or restart.
        /// </summary>
        private async void OnImportSettingsClick(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = Properties.Resources.SettingsImportSettingsTitle,
                Filter = "INI file (*.ini)|*.ini",
                DefaultExt = ".ini",
            };
            if (dialog.ShowDialog(this) != true)
                return;

            if (!EverythingToolbar.Core.Data.SettingsIniValidator.IsValidImportFile(dialog.FileName))
            {
                await Controls
                    .FluentMessageBox.CreateError(
                        Properties.Resources.SettingsImportInvalid,
                        Properties.Resources.SettingsImportSettingsTitle
                    )
                    .ShowDialogAsync();
                return;
            }

            var result = await Controls
                .FluentMessageBox.CreateYesNo(
                    Properties.Resources.SettingsImportConfirm,
                    Properties.Resources.SettingsImportSettingsTitle
                )
                .ShowDialogAsync();
            if (result != Wpf.Ui.Controls.MessageBoxResult.Primary)
                return;

            System.IO.File.Copy(dialog.FileName, SettingsIniPath(), overwrite: true);

            await Controls
                .FluentMessageBox.CreateRegular(
                    Properties.Resources.SettingsImportDone,
                    Properties.Resources.SettingsImportSettingsTitle
                )
                .ShowDialogAsync();
        }

        /// <summary>
        /// Back up settings and data (SETTINGS-028): one zip with settings.ini and the store
        /// files, written to a user-chosen location.
        /// </summary>
        private async void OnBackupSettingsClick(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Title = Properties.Resources.SettingsBackupTitle,
                Filter = "ZIP archive (*.zip)|*.zip",
                DefaultExt = ".zip",
                FileName = "EverythingToolbar-backup-" + DateTime.Now.ToString("yyyy-MM-dd") + ".zip",
            };
            if (dialog.ShowDialog(this) != true)
                return;

            try
            {
                var included = EverythingToolbar.Core.Data.SettingsBackup.Create(
                    App.Helpers.ConfigPaths.GetConfigDirectory(),
                    dialog.FileName
                );
                await Controls
                    .FluentMessageBox.CreateRegular(
                        string.Format(Properties.Resources.SettingsBackupDone, included.Count, dialog.FileName),
                        Properties.Resources.SettingsBackupTitle
                    )
                    .ShowDialogAsync();
            }
            catch (Exception ex)
            {
                await Controls
                    .FluentMessageBox.CreateError(ex.Message, Properties.Resources.SettingsBackupTitle)
                    .ShowDialogAsync();
            }
        }

        /// <summary>
        /// Restore a backup (SETTINGS-028): checks the archive's settings.ini, confirms, then
        /// writes the archive's settings and store files back into the config directory. Config.Net
        /// and the stores read them at the next start.
        /// </summary>
        private async void OnRestoreBackupClick(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = Properties.Resources.SettingsBackupTitle,
                Filter = "ZIP archive (*.zip)|*.zip",
                DefaultExt = ".zip",
            };
            if (dialog.ShowDialog(this) != true)
                return;

            try
            {
                if (!EverythingToolbar.Core.Data.SettingsBackup.HasValidSettings(dialog.FileName))
                {
                    await Controls
                        .FluentMessageBox.CreateError(
                            Properties.Resources.SettingsBackupInvalid,
                            Properties.Resources.SettingsBackupTitle
                        )
                        .ShowDialogAsync();
                    return;
                }

                var entries = EverythingToolbar.Core.Data.SettingsBackup.ListEntries(dialog.FileName);
                var result = await Controls
                    .FluentMessageBox.CreateYesNo(
                        string.Format(Properties.Resources.SettingsRestoreBackupConfirm, string.Join(", ", entries)),
                        Properties.Resources.SettingsBackupTitle
                    )
                    .ShowDialogAsync();
                if (result != Wpf.Ui.Controls.MessageBoxResult.Primary)
                    return;

                var outcome = EverythingToolbar.Core.Data.SettingsBackup.Restore(
                    dialog.FileName,
                    App.Helpers.ConfigPaths.GetConfigDirectory()
                );
                await Controls
                    .FluentMessageBox.CreateRegular(
                        string.Format(Properties.Resources.SettingsRestoreBackupDone, outcome.Restored.Count),
                        Properties.Resources.SettingsBackupTitle
                    )
                    .ShowDialogAsync();
            }
            catch (Exception ex)
            {
                await Controls
                    .FluentMessageBox.CreateError(ex.Message, Properties.Resources.SettingsBackupTitle)
                    .ShowDialogAsync();
            }
        }

        /// <summary>
        /// Restore default settings (SETTINGS-029): confirmed in place, then every declared
        /// setting is written back to its default; the proxy persists the values and the bound
        /// pages update live. A few options (UI language) note that a restart applies them fully.
        /// </summary>
        private async void OnRestoreDefaultsClicked(object sender, RoutedEventArgs e)
        {
            var result = await Controls
                .FluentMessageBox.CreateYesNo(
                    Properties.Resources.SettingsRestoreDefaultsConfirm,
                    Properties.Resources.SettingsRestoreDefaults
                )
                .ShowDialogAsync();

            if (result != Wpf.Ui.Controls.MessageBoxResult.Primary)
                return;

            App.Search.SettingsResetService.ResetToDefaults(_settings);
        }

        private void OnReportABugClicked(object sender, RoutedEventArgs e)
        {
            string version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "";
            string everythingVersion = _everythingClient.GetEverythingVersion().ToString();
            string osVersion = Environment.OSVersion.ToString();
            string url =
                $"https://github.com/srwi/EverythingToolbar/issues/new?template=bug_report.yml"
                + $"&version={HttpUtility.UrlEncode(version)}"
                + $"&et_version={HttpUtility.UrlEncode(everythingVersion)}"
                + $"&windows_version={HttpUtility.UrlEncode(osVersion)}";

            Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
        }
    }
}
