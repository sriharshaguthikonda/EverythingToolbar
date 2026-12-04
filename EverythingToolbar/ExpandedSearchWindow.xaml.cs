using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Markup;
using EverythingToolbar.Search;
using Microsoft.Extensions.DependencyInjection;
using NLog;

namespace EverythingToolbar
{
    public sealed record ExpandedWindowOptions(bool PersistTabsSnapshot, bool PersistWindowPlacement = true);

    public partial class ExpandedSearchWindow : Window
    {
        private const string RepoUrl = "https://github.com/srwi/EverythingToolbar";

        private static readonly ILogger Logger = ToolbarLogger.GetLogger<ExpandedSearchWindow>();

        private readonly bool _persistTabsSnapshot;
        private readonly bool _persistWindowPlacement;
        private readonly ISettings _settings;
        private readonly SearchCommands _commands;
        private readonly App.Search.ResultsExportService _exportService;
        private readonly SearchWindowController _controller;
        private readonly App.Search.SearchTabManager _tabManager;
        private readonly App.Search.SearchBookmarkStore _bookmarkStore;
        private readonly App.Search.SearchSessionStore _sessionStore;
        private readonly App.Search.SearchSession _searchSession;
        private readonly App.Search.SearchState _searchState;
        private readonly App.Services.SearchHistory _searchHistory;
        private readonly EditOperationsController _editOperations;
        private readonly App.Services.FilterProvider _filterProvider;
        private readonly IFilterNames _filterNames;
        private readonly App.Search.EverythingSearchLauncher _everythingLauncher;
        private CancellationTokenSource? _exportCts;
        private readonly DispatcherTimer _placementSaveTimer;
        private readonly DispatcherTimer _findBarTimer;
        private readonly System.Windows.Media.ScaleTransform _zoomScale = new(1, 1);
        private Point _toolbarDragOrigin;
        private bool _toolbarDragArmed;

        public ExpandedSearchWindow(IServiceProvider ownerServices, ExpandedWindowOptions options)
        {
            _persistTabsSnapshot = options.PersistTabsSnapshot;
            _persistWindowPlacement = options.PersistWindowPlacement;
            _settings = ownerServices.GetRequiredService<ISettings>();
            _commands = ownerServices.GetRequiredService<SearchCommands>();
            _exportService = ownerServices.GetRequiredService<App.Search.ResultsExportService>();
            _controller = ownerServices.GetRequiredService<SearchWindowController>();
            _tabManager = ownerServices.GetRequiredService<App.Search.SearchTabManager>();
            _bookmarkStore = ownerServices.GetRequiredService<App.Search.SearchBookmarkStore>();
            _sessionStore = ownerServices.GetRequiredService<App.Search.SearchSessionStore>();
            _searchSession = ownerServices.GetRequiredService<App.Search.SearchSession>();
            _searchState = ownerServices.GetRequiredService<App.Search.SearchState>();
            _searchHistory = ownerServices.GetRequiredService<App.Services.SearchHistory>();
            _editOperations = ownerServices.GetRequiredService<EditOperationsController>();
            _filterProvider = ownerServices.GetRequiredService<App.Services.FilterProvider>();
            _filterNames = ownerServices.GetRequiredService<IFilterNames>();
            _everythingLauncher = ownerServices.GetRequiredService<App.Search.EverythingSearchLauncher>();

            WindowServiceContext.SetProvider(this, ownerServices);
            InitializeComponent();
            ((FrameworkElement)Content).LayoutTransform = _zoomScale;
            ApplyZoom(_settings.ZoomPercent, resizeWindow: false);
            RestoreSavedPlacement();

            // Debounced live save: the maximized flag and normal bounds persist even when the
            // app is later killed (or the window's closed-time save is skipped), not only on a
            // graceful close.
            _placementSaveTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _placementSaveTimer.Tick += (_, _) =>
            {
                _placementSaveTimer.Stop();
                SavePlacement();
            };

            // Findbar (SEARCH-048): typing applies after a short pause.
            _findBarTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            _findBarTimer.Tick += (_, _) =>
            {
                _findBarTimer.Stop();
                ApplyFindBarQuery();
            };
            StateChanged += (_, _) => SchedulePlacementSave();
            LocationChanged += (_, _) => SchedulePlacementSave();

            Loaded += OnWindowLoaded;
            Closed += OnWindowClosed;
            _searchState.PropertyChanged += OnSearchStatePropertyChanged;
            Activated += (_, _) =>
            {
                UpdateWindowTitle();
                RefreshStatusBar();
                ApplyZoom(_settings.ZoomPercent, resizeWindow: false);
            };
            SearchBox.PreviewMouseLeftButtonDown += OnToolbarPreviewMouseLeftButtonDown;
            PreviewMouseMove += OnToolbarDragMouseMove;
            PreviewMouseLeftButtonUp += OnToolbarDragMouseUp;
        }

        /// <summary>Status bar selection summary (RESULTS-019, UI-032): rendered from the status bar formats.</summary>
        private void OnSelectionSummaryChanged(object? sender, EventArgs e) => UpdateSelectionStatusText();

        /// <summary>Re-renders the selection part of the status bar for the current selection.</summary>
        private void UpdateSelectionStatusText()
        {
            long totalSize = 0;
            var count = 0;
            foreach (var result in ResultsView.GetSelectedResults())
            {
                if (result is null)
                    continue;

                count++;
                if (result.FileSize >= 0)
                    totalSize += result.FileSize;
            }

            SelectionStatusText.Text = App.Search.StatusBarFormat.RenderForSelection(
                _settings.StatusBarFormat,
                _settings.StatusBarSelectedItemFormat,
                _settings.StatusBarSelectionFormat,
                BuildStatusBarValues(count, totalSize)
            );
        }

        /// <summary>Re-renders both status bar texts, e.g. after a format setting changed.</summary>
        private void RefreshStatusBar()
        {
            _searchSession.RefreshStatusText();
            UpdateSelectionStatusText();
        }

        private static bool IsRunningAsAdmin()
        {
            var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
            return new System.Security.Principal.WindowsPrincipal(identity).IsInRole(
                System.Security.Principal.WindowsBuiltInRole.Administrator
            );
        }

        private static string CurrentVersion()
        {
            var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            return version is { } v ? $"{v.Major}.{v.Minor}.{v.Build}" : "";
        }

        /// <summary>
        /// Status bar values (UI-032): counts and size for the given selection; everything else comes
        /// from the session, the search state and this window.
        /// </summary>
        private App.Search.StatusBarFormat.Values BuildStatusBarValues(int selectionCount, long totalSelectionSizeBytes)
        {
            return new App.Search.StatusBarFormat.Values(
                ResultCount: _searchSession.TotalCount,
                SelectionCount: selectionCount,
                TotalSelectionSizeBytes: totalSelectionSizeBytes,
                QueryMilliseconds: _searchSession.LastQueryMilliseconds,
                Search: _searchState.SearchTerm ?? "",
                Version: CurrentVersion(),
                Instance: _settings.InstanceName ?? "",
                IsMaximized: WindowState == WindowState.Maximized,
                IsOnTop: Topmost,
                View: App.ResultViewModeSettings.GetMode(_settings) == App.SearchResultsViewMode.Thumbnails ? "1" : "0",
                IsMatchCase: _searchState.IsMatchCase,
                IsMatchDiacritics: _searchState.IsMatchDiacritics,
                IsMatchPath: _searchState.IsMatchPath,
                IsMatchWholeWords: _searchState.IsMatchWholeWord,
                IsMatchPrefix: _searchState.IsMatchPrefix,
                IsMatchSuffix: _searchState.IsMatchSuffix,
                IsIgnorePunctuation: _searchState.IsIgnorePunctuation,
                IsIgnoreWhitespace: _searchState.IsIgnoreWhitespace,
                IsMatchRegex: _searchState.IsRegExEnabled,
                IsAdmin: IsRunningAsAdmin()
            );
        }

        /// <summary>Re-renders the title when the search, the filter or a match toggle changes (UI-005).</summary>
        private void OnSearchStatePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (
                e.PropertyName
                is nameof(App.Search.SearchState.SearchTerm)
                    or nameof(App.Search.SearchState.Filter)
                    or nameof(App.Search.SearchState.IsMatchCase)
                    or nameof(App.Search.SearchState.IsMatchDiacritics)
                    or nameof(App.Search.SearchState.IsMatchPath)
                    or nameof(App.Search.SearchState.IsMatchWholeWord)
                    or nameof(App.Search.SearchState.IsMatchPrefix)
                    or nameof(App.Search.SearchState.IsMatchSuffix)
                    or nameof(App.Search.SearchState.IsIgnorePunctuation)
                    or nameof(App.Search.SearchState.IsIgnoreWhitespace)
                    or nameof(App.Search.SearchState.IsRegExEnabled)
            )
                UpdateWindowTitle();
        }

        /// <summary>Applies the WindowTitleFormat setting (UI-005); the match flags come from the search state.</summary>
        private void UpdateWindowTitle()
        {
            // Tab captions (UI-004) refresh wherever the title does.
            _tabManager.CaptionContext = new App.Search.TabTitleFormat.Values(
                "",
                "",
                "",
                CurrentVersion(),
                _settings.InstanceName ?? ""
            );
            _tabManager.TitleFormat = _settings.TabTitleFormat;

            Title = App.Search.WindowTitleFormat.Render(
                _settings.WindowTitleFormat,
                new App.Search.WindowTitleFormat.Values(
                    Search: _searchState.SearchTerm ?? "",
                    Filter: _searchState.Filter?.Name ?? "",
                    Directory: "",
                    Version: CurrentVersion(),
                    Instance: _settings.InstanceName ?? "",
                    IsMatchCase: _searchState.IsMatchCase,
                    IsMatchDiacritics: _searchState.IsMatchDiacritics,
                    IsMatchPath: _searchState.IsMatchPath,
                    IsMatchWholeWords: _searchState.IsMatchWholeWord,
                    IsMatchPrefix: _searchState.IsMatchPrefix,
                    IsMatchSuffix: _searchState.IsMatchSuffix,
                    IsIgnorePunctuation: _searchState.IsIgnorePunctuation,
                    IsIgnoreWhitespace: _searchState.IsIgnoreWhitespace,
                    IsMatchRegex: _searchState.IsRegExEnabled,
                    IsAdmin: IsRunningAsAdmin()
                )
            );
        }

        private void SchedulePlacementSave()
        {
            if (!_persistWindowPlacement)
                return;

            _placementSaveTimer.Stop();
            _placementSaveTimer.Start();
        }

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            // Only the primary lane restores the shared snapshot. Independent windows start with
            // one empty tab and never replace the primary window's saved tabs.
            _tabManager.Load(restoreFromDisk: _persistTabsSnapshot);

            // Same pattern for bookmarks.json (no-op on later windows).
            _bookmarkStore.Load();
            RebuildBookmarksMenu();
            _bookmarkStore.Bookmarks.CollectionChanged += OnBookmarksCollectionChanged;

            // And sessions.json.
            _sessionStore.Load();

            ApplyFolderSidebarVisibility(_settings.IsFolderSidebarEnabled);
            ApplyBookmarkBarVisibility();
            ApplyViewMenuChecks();
            Topmost = _settings.IsAlwaysOnTopEnabled;
            UpdateWindowTitle();

            _searchSession.StatusCountFormatter = (_, _) =>
                App.Search.StatusBarFormat.Render(
                    _settings.StatusBarFormat,
                    App.Search.StatusBarFormat.DefaultNoSelectionFormat,
                    BuildStatusBarValues(0, 0)
                );
            RefreshStatusBar();

            ResultsView.SelectionSummaryChanged += OnSelectionSummaryChanged;
        }

        private void OnWindowClosed(object? sender, EventArgs e)
        {
            _searchState.PropertyChanged -= OnSearchStatePropertyChanged;
            _placementSaveTimer.Stop();
            if (_persistWindowPlacement)
                SavePlacement();

            if (!_controller.IsDisposing)
                _searchState.CommitSearchHistory();

            _bookmarkStore.Bookmarks.CollectionChanged -= OnBookmarksCollectionChanged;
            _tabManager.Save(persistToDisk: _persistTabsSnapshot);
        }

        /// <summary>
        /// Applies the persisted placement before the window is shown. Bounds are stored as a
        /// "left,top,width,height" string and clamped to the CURRENT virtual screen so a monitor
        /// disconnect or DPI change can never restore the window off-screen; the maximized state
        /// is stored separately so the normal bounds stay intact underneath a maximized session.
        /// </summary>
        private void RestoreSavedPlacement()
        {
            if (!_persistWindowPlacement)
                return;

            if (!App.Search.WindowPlacementStore.TryParse(_settings.ExpandedWindowPlacement, out var stored))
                return;

            var clamped = App.Search.WindowPlacementStore.ClampToVirtualScreen(
                stored,
                (int)SystemParameters.VirtualScreenLeft,
                (int)SystemParameters.VirtualScreenTop,
                (int)SystemParameters.VirtualScreenWidth,
                (int)SystemParameters.VirtualScreenHeight
            );

            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = clamped.Left;
            Top = clamped.Top;
            Width = clamped.Width;
            Height = clamped.Height;

            if (_settings.IsExpandedWindowMaximized)
                WindowState = WindowState.Maximized;
        }

        private void SavePlacement()
        {
            if (!_persistWindowPlacement)
                return;

            // Store the normal bounds (RestoreBounds keeps the pre-maximize rect) so a maximized
            // session restores maximized with its previous size intact underneath.
            var bounds =
                WindowState == WindowState.Normal ? new Rect(Left, Top, ActualWidth, ActualHeight) : RestoreBounds;
            if (bounds.Width < 1 || bounds.Height < 1)
                return;

            _settings.ExpandedWindowPlacement = App.Search.WindowPlacementStore.Format(
                new App.Search.WindowPlacement((int)bounds.Left, (int)bounds.Top, (int)bounds.Width, (int)bounds.Height)
            );
            _settings.IsExpandedWindowMaximized = WindowState == WindowState.Maximized;
        }

        public void FocusSearchBox()
        {
            SearchBox.Focus();
            Keyboard.Focus(SearchBox);
        }

        /// <summary>Window size presets (UI-006): apply a preset from the View > Window Size submenu.</summary>
        private void OnWindowSizeSubmenuOpened(object sender, RoutedEventArgs e)
        {
            var isNormal =
                WindowState == WindowState.Normal
                && !App.Search.WindowFullscreenLogic.IsFullscreen(WindowStyle, WindowState);
            foreach (var item in WindowSizeMenu.Items.OfType<MenuItem>())
            {
                var matches =
                    isNormal
                    && item.Tag is string tag
                    && App.Search.WindowSizePreset.TryParse(tag, out var preset)
                    && Math.Abs(ActualWidth - preset.Width) < 8
                    && Math.Abs(ActualHeight - preset.Height) < 8;
                item.IsChecked = matches;
            }
        }

        private void OnWindowSizeClick(object sender, RoutedEventArgs e)
        {
            if (
                sender is not MenuItem { Tag: string tag }
                || !App.Search.WindowSizePreset.TryParse(tag, out var preset)
            )
                return;

            if (WindowState != WindowState.Normal)
                WindowState = WindowState.Normal;

            WindowStyle = WindowStyle.SingleBorderWindow;
            _preFullscreenChrome = null;
            ResizeMode = ResizeMode.CanResize;

            Width = preset.Width;
            Height = preset.Height;
            ApplyViewMenuChecks();
        }

        /// <summary>Frame focus cycling (UI-052): Ctrl+Tab walks the window's focusable frames.</summary>
        private void CycleFrameFocus(bool backwards = false)
        {
            var sidebarVisible = NavigationSidebar.Visibility == Visibility.Visible;

            App.Search.FrameFocusTarget current;
            if (SearchBox.IsKeyboardFocusWithin)
                current = FrameFocusTarget.SearchBox;
            else if (NavigationSidebar.IsKeyboardFocusWithin && sidebarVisible)
                current = FrameFocusTarget.Sidebar;
            else
                current = FrameFocusTarget.Results;

            var next = backwards
                ? App.Search.FrameFocusCycleResolver.Previous(current, sidebarVisible)
                : App.Search.FrameFocusCycleResolver.Next(current, sidebarVisible);
            switch (next)
            {
                case FrameFocusTarget.SearchBox:
                    FocusSearchBox();
                    break;
                case FrameFocusTarget.Sidebar:
                    NavigationSidebar.Focus();
                    Keyboard.Focus(NavigationSidebar);
                    break;
                case FrameFocusTarget.Results:
                    ResultsView.FocusResultsFrame();
                    break;
            }
        }

        /// <summary>Zooms to a level, resizes the window with it and persists the level (UI-007).</summary>
        private void SetZoom(int percent) => ApplyZoom(percent, resizeWindow: true);

        /// <summary>
        /// Scales the window content to the zoom level times the UI scale. A normal-state window is resized by the
        /// same ratio so the whole layout stays visible; the level is persisted.
        /// </summary>
        private void ApplyZoom(int percent, bool resizeWindow)
        {
            percent = App.Search.ZoomLevel.Clamp(percent);
            var oldFactor = _zoomScale.ScaleX;
            // The UI scale (UI-008) multiplies the zoom level.
            var factor =
                App.Search.ZoomLevel.ToScaleFactor(percent) * Math.Clamp(_settings.UiScalePercent, 50, 500) / 100.0;
            if (resizeWindow && WindowState == WindowState.Normal && oldFactor > 0)
            {
                var ratio = factor / oldFactor;
                Width = Math.Clamp(Width * ratio, MinWidth, SystemParameters.WorkArea.Width);
                Height = Math.Clamp(Height * ratio, MinHeight, SystemParameters.WorkArea.Height);
            }

            _zoomScale.ScaleX = factor;
            _zoomScale.ScaleY = factor;
            _settings.ZoomPercent = percent;
        }

        private void OnZoomInClick(object sender, RoutedEventArgs e) =>
            SetZoom(App.Search.ZoomLevel.ZoomIn(_settings.ZoomPercent));

        private void OnZoomOutClick(object sender, RoutedEventArgs e) =>
            SetZoom(App.Search.ZoomLevel.ZoomOut(_settings.ZoomPercent));

        private void OnZoomResetClick(object sender, RoutedEventArgs e) => SetZoom(App.Search.ZoomLevel.DefaultPercent);

        /// <summary>
        /// Move window from toolbar drag (UI-013): a press on the blank part of the search box,
        /// right of the text, arms a window drag instead of a caret placement.
        /// </summary>
        private void OnToolbarPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _toolbarDragArmed = false;
            if (IsOverButton(e.OriginalSource as DependencyObject))
                return;

            var index = SearchBox.TextBox.GetCharacterIndexFromPoint(
                e.GetPosition(SearchBox.TextBox),
                snapToText: true
            );
            if (index < SearchBox.TextBox.Text.Length)
                return;

            _toolbarDragArmed = true;
            _toolbarDragOrigin = e.GetPosition(SearchBox);
            SearchBox.Focus();
            e.Handled = true;
        }

        private void OnToolbarDragMouseMove(object sender, MouseEventArgs e)
        {
            if (!_toolbarDragArmed)
                return;

            if (e.LeftButton != MouseButtonState.Pressed)
            {
                _toolbarDragArmed = false;
                return;
            }

            var position = e.GetPosition(SearchBox);
            if (
                Math.Abs(position.X - _toolbarDragOrigin.X) >= SystemParameters.MinimumHorizontalDragDistance
                || Math.Abs(position.Y - _toolbarDragOrigin.Y) >= SystemParameters.MinimumVerticalDragDistance
            )
            {
                _toolbarDragArmed = false;
                if (WindowState == WindowState.Normal)
                    DragMove();
            }
        }

        private void OnToolbarDragMouseUp(object sender, MouseButtonEventArgs e) => _toolbarDragArmed = false;

        /// <summary>True when the press came from a button (quick toggles, clear button), which keep their own behaviour.</summary>
        private static bool IsOverButton(DependencyObject? source)
        {
            while (source is not null)
            {
                if (source is System.Windows.Controls.Primitives.ButtonBase)
                    return true;

                source = source is System.Windows.Media.Visual or System.Windows.Media.Media3D.Visual3D
                    ? System.Windows.Media.VisualTreeHelper.GetParent(source)
                    : LogicalTreeHelper.GetParent(source);
            }

            return false;
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            var modifiers = Keyboard.Modifiers;

            // Menu bar (UI-014): pressing Alt brings a hidden menu bar back.
            if (e.SystemKey == Key.LeftAlt && MainMenuBar.Visibility != Visibility.Visible)
            {
                MainMenuBar.Visibility = Visibility.Visible;
                MenuBarMenuItem.IsChecked = true;
            }

            if (TryHandleNewWindowShortcut(e.Key, modifiers))
            {
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Escape)
            {
                // While an export is running, Esc cancels it instead of closing the window.
                if (_exportCts is not null)
                {
                    _exportCts.Cancel();
                    e.Handled = true;
                    return;
                }

                Close();
                e.Handled = true;
                return;
            }

            if (modifiers == ModifierKeys.Control && e.Key == Key.S)
            {
                ExportResults();
                e.Handled = true;
                return;
            }

            if (e.Key == Key.F11)
            {
                ToggleFullscreen();
                e.Handled = true;
                return;
            }

            if (modifiers == (ModifierKeys.Control | ModifierKeys.Alt) && e.Key == Key.T)
            {
                SetAlwaysOnTop(!Topmost);
                e.Handled = true;
                return;
            }

            // Refresh (RESULTS-025): window-level so it works with focus on the results list too;
            // the search-box-focused path also goes through TranslateResultsGesture below.
            if (e.Key == Key.F5 && modifiers == ModifierKeys.None)
            {
                _searchSession.Refresh();
                e.Handled = true;
                return;
            }

            // Frame focus cycling (UI-052): Ctrl+Tab walks search box → sidebar → results.
            if (modifiers == ModifierKeys.Control && e.Key == Key.Tab)
            {
                CycleFrameFocus();
                e.Handled = true;
                return;
            }

            // Frame focus cycling (UI-052): F6 and Shift+F6 are Everything's cycling keys.
            if (e.Key == Key.F6 && modifiers is ModifierKeys.None or ModifierKeys.Shift)
            {
                CycleFrameFocus(backwards: modifiers == ModifierKeys.Shift);
                e.Handled = true;
                return;
            }

            // Focus the search edit (UI-028 / UI-026): Alt+D and Ctrl+L, as in Everything.
            // WPF delivers Alt+<key> with e.Key == Key.System and the actual key in e.SystemKey.
            var key = e.Key == Key.System ? e.SystemKey : e.Key;
            if ((modifiers == ModifierKeys.Alt && key == Key.D) || (modifiers == ModifierKeys.Control && key == Key.L))
            {
                FocusSearchBox();
                e.Handled = true;
                return;
            }

            // Everything Help (UI-025): F1 opens the documentation.
            if (e.Key == Key.F1 && modifiers == ModifierKeys.None)
            {
                OpenEverythingHelp();
                e.Handled = true;
                return;
            }

            // Window sizes (UI-006): Alt+1..3 are Everything's own sizes.
            if (modifiers == ModifierKeys.Alt && key is >= Key.D1 and <= Key.D3)
            {
                ApplyWindowSizeShortcut((int)key - (int)Key.D1 + 1);
                e.Handled = true;
                return;
            }

            // Zoom (UI-007): Ctrl+= in, Ctrl+- out, Ctrl+0 reset, as in Everything.
            if (modifiers == ModifierKeys.Control && (e.Key == Key.Add || e.Key == Key.OemPlus))
            {
                SetZoom(App.Search.ZoomLevel.ZoomIn(_settings.ZoomPercent));
                e.Handled = true;
                return;
            }

            if (modifiers == ModifierKeys.Control && (e.Key == Key.Subtract || e.Key == Key.OemMinus))
            {
                SetZoom(App.Search.ZoomLevel.ZoomOut(_settings.ZoomPercent));
                e.Handled = true;
                return;
            }

            if (modifiers == ModifierKeys.Control && (e.Key == Key.D0 || e.Key == Key.NumPad0))
            {
                SetZoom(App.Search.ZoomLevel.DefaultPercent);
                e.Handled = true;
                return;
            }

            // Findbar (SEARCH-048): Ctrl+Alt+F shows the find bar.
            if (modifiers == (ModifierKeys.Control | ModifierKeys.Alt) && e.Key == Key.F)
            {
                ShowFindBar();
                e.Handled = true;
                return;
            }

            // Menu bar (UI-014): Ctrl+M toggles the menu row; Alt shows it again.
            if (modifiers == ModifierKeys.Control && e.Key == Key.M)
            {
                MainMenuBar.Visibility =
                    MainMenuBar.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
                MenuBarMenuItem.IsChecked = MainMenuBar.Visibility == Visibility.Visible;
                e.Handled = true;
                return;
            }

            if (modifiers == ModifierKeys.Control && e.Key == Key.F)
            {
                FocusSearchBox();
                e.Handled = true;
                return;
            }

            // Find and Select (RESULTS-017): window-level so it works from the results list too.
            if (modifiers == (ModifierKeys.Control | ModifierKeys.Shift) && e.Key == Key.F)
            {
                FindAndSelectFromDialog();
                e.Handled = true;
                return;
            }

            // Find Next (RESULTS-026): F3 repeats the last find from just past the selection.
            if (e.Key == Key.F3 && modifiers == ModifierKeys.None)
            {
                FindNextResult();
                e.Handled = true;
                return;
            }

            if (modifiers == ModifierKeys.Control && e.Key == Key.B)
            {
                ToggleFolderSidebar();
                e.Handled = true;
                return;
            }

            if (modifiers == ModifierKeys.Control && e.Key == Key.P)
            {
                TogglePreview();
                e.Handled = true;
                return;
            }

            if (modifiers == ModifierKeys.Control && e.Key == Key.D)
            {
                AddBookmark();
                e.Handled = true;
                return;
            }

            if (modifiers == ModifierKeys.Control && e.Key == Key.T)
            {
                _tabManager.NewTab();
                e.Handled = true;
                return;
            }

            if (modifiers == ModifierKeys.Control && e.Key == Key.W)
            {
                CloseActiveTab();
                e.Handled = true;
                return;
            }

            if (modifiers == ModifierKeys.Control && e.Key == Key.Tab)
            {
                _tabManager.CycleNext();
                e.Handled = true;
                return;
            }

            if (modifiers == (ModifierKeys.Control | ModifierKeys.Shift) && e.Key == Key.Tab)
            {
                _tabManager.CyclePrevious();
                e.Handled = true;
                return;
            }

            if (modifiers == (ModifierKeys.Control | ModifierKeys.Shift) && e.Key == Key.E)
            {
                _controller.ToggleExpanded();
                e.Handled = true;
                return;
            }

            if (modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
            {
                switch (e.Key)
                {
                    case Key.A:
                        ShowAdvancedSearch();
                        e.Handled = true;
                        return;
                    case Key.W:
                        _searchState.IsMatchWholeWord = !_searchState.IsMatchWholeWord;
                        e.Handled = true;
                        return;
                    case Key.U:
                        _searchState.IsMatchPath = !_searchState.IsMatchPath;
                        e.Handled = true;
                        return;
                    case Key.R:
                        _searchState.IsRegExEnabled = !_searchState.IsRegExEnabled;
                        e.Handled = true;
                        return;
                }
            }

            // Edit-menu file operations (Everything semantics: Ctrl+C copies the selected files;
            // copy path is Ctrl+Shift+C). The data view skips text-editing keys while the search
            // box has focus, so text editing keeps its native behaviour.
            if (ResultsView.TryHandleEditGesture(e))
            {
                e.Handled = true;
                return;
            }

            if (
                SearchBox.IsKeyboardFocusWithin
                && _commands.TranslateResultsGesture(e.Key, e.SystemKey, modifiers, fromSearchBox: true)
            )
                e.Handled = true;
        }

        private void TogglePreview()
        {
            PreviewPane.Visibility =
                PreviewPane.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
            PreviewSplitter.Visibility = PreviewPane.Visibility;
        }

        private void OnEditSubmenuOpened(object sender, RoutedEventArgs e)
        {
            // Recomputed on every open so enablement always reflects the live selection and
            // clipboard (Everything re-evaluates the same way).
            var selection = ResultsView.GetSelectedResults();
            var canAct = _editOperations.CanActOnSelection(selection);
            EditSelectAllMenuItem.IsEnabled = _searchSession.TotalCount > 0;
            EditSelectSpecialMenuItem.IsEnabled = _searchSession.TotalCount > 0;
            EditCutMenuItem.IsEnabled = canAct;
            EditCopyMenuItem.IsEnabled = canAct;
            EditCopyNameMenuItem.IsEnabled = canAct;
            EditCopyPathMenuItem.IsEnabled = canAct;
            EditDeleteMenuItem.IsEnabled = canAct;
            EditDeletePermanentlyMenuItem.IsEnabled = canAct;
            EditPasteMenuItem.IsEnabled = _editOperations.GetPastePlan(selection).CanPaste;
            EditCopyToMenuItem.IsEnabled = canAct;
            EditMoveToMenuItem.IsEnabled = canAct;
        }

        private void OnEditCutClick(object sender, RoutedEventArgs e)
        {
            _editOperations.Cut(ResultsView.GetSelectedResults());
        }

        private void OnEditSelectAllClick(object sender, RoutedEventArgs e)
        {
            ResultsView.SelectAllResults();
        }

        private void OnEditFindClick(object sender, RoutedEventArgs e)
        {
            FindAndSelectFromDialog();
        }

        private void OnEditFindNextClick(object sender, RoutedEventArgs e)
        {
            FindNextResult();
        }

        private void OnEditInvertSelectionClick(object sender, RoutedEventArgs e)
        {
            ResultsView.InvertSelection();
        }

        /// <summary>
        /// Select special result (RESULTS-018): top, bottom, most-run, last-run or random from
        /// Edit > Select Special. The kind travels in the menu item's Tag.
        /// </summary>
        private void OnEditSelectSpecialClick(object sender, RoutedEventArgs e)
        {
            if (
                sender is not MenuItem { Tag: string kindName }
                || !Enum.TryParse(kindName, ignoreCase: false, out App.Search.SpecialResultKind kind)
                || !Enum.IsDefined(kind)
            )
                return;

            ResultsView.SelectSpecialResult(kind);
        }

        /// <summary>
        /// Find and Select (RESULTS-017): asks for a file-name pattern and selects the first
        /// matching result. The query is remembered so Find Next (RESULTS-026, F3) continues
        /// from the selection. Materialized-file-name lookups are capped so a huge result set
        /// cannot be fully forced through the virtualizing collection.
        /// </summary>
        private void FindAndSelectFromDialog()
        {
            var dialog = new App.FindDialog { Owner = this };
            if (dialog.ShowDialog() != true)
                return;

            var query = dialog.QueryText;
            if (string.IsNullOrEmpty(query))
                return;

            _lastFindQuery = query;
            ApplyFindAndSelect(query, startIndex: 0);
        }

        private string? _lastFindQuery;

        /// <summary>Find Next (RESULTS-026): re-applies the last find from just past the selection; without one, opens the find dialog.</summary>
        private void FindNextResult()
        {
            if (string.IsNullOrEmpty(_lastFindQuery))
            {
                FindAndSelectFromDialog();
                return;
            }

            ApplyFindAndSelect(_lastFindQuery, _searchSession.SelectedIndex + 1);
        }

        /// <summary>Findbar (SEARCH-048): Edit > Find Bar and Ctrl+Alt+F show the bar.</summary>
        private void OnFindBarClick(object sender, RoutedEventArgs e) => ShowFindBar();

        private void ShowFindBar()
        {
            FindBarBox.Visibility = Visibility.Visible;
            FindBarBox.Text = _lastFindQuery ?? string.Empty;
            FindBarBox.Focus();
            FindBarBox.CaretIndex = FindBarBox.Text.Length;
        }

        private void OnFindBarTextChanged(object sender, TextChangedEventArgs e)
        {
            _findBarTimer.Stop();
            _findBarTimer.Start();
        }

        /// <summary>Typing in the bar selects the first matching result after a short pause.</summary>
        private void ApplyFindBarQuery()
        {
            _lastFindQuery = FindBarBox.Text;
            if (string.IsNullOrEmpty(_lastFindQuery))
                return;

            ApplyFindAndSelect(_lastFindQuery, startIndex: 0);
            FindBarBox.Focus();
            FindBarBox.CaretIndex = FindBarBox.Text.Length;
        }

        /// <summary>Enter steps to the next match, Shift+Enter to the previous one, Escape hides the bar.</summary>
        private void OnFindBarKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                FindBarBox.Visibility = Visibility.Collapsed;
                _findBarTimer.Stop();
                FocusSearchBox();
                e.Handled = true;
                return;
            }

            if (e.Key != Key.Enter || string.IsNullOrEmpty(FindBarBox.Text))
                return;

            _findBarTimer.Stop();
            _lastFindQuery = FindBarBox.Text;
            if (Keyboard.Modifiers == ModifierKeys.Shift)
                ApplyFindAndSelectPrevious();
            else
                FindNextResult();

            e.Handled = true;
            FindBarBox.Focus();
            FindBarBox.CaretIndex = FindBarBox.Text.Length;
        }

        /// <summary>Selects the last match before the current selection.</summary>
        private void ApplyFindAndSelectPrevious()
        {
            var end = Math.Min(_searchSession.SelectedIndex, _searchSession.Results.Count);
            if (end <= 0)
                return;

            var names = new List<string>(end);
            for (var i = 0; i < end; i++)
                names.Add(_searchSession.Results[i] is Core.Data.SearchResult result ? result.FileName : string.Empty);

            var index = App.Search.FindAndSelectResolver.FindLastIndexBefore(names, _lastFindQuery, end);
            if (index >= 0)
                ResultsView.SelectResultAt(index);
        }

        private void ApplyFindAndSelect(string query, int startIndex)
        {
            const int MaxMaterializedNames = 10000;
            var count = Math.Min(
                _searchSession.TotalCount,
                Math.Min(_searchSession.Results.Count, MaxMaterializedNames)
            );
            if (startIndex >= count)
                return;

            var names = new List<string>(count - startIndex);
            for (var i = startIndex; i < count; i++)
                names.Add(_searchSession.Results[i] is Core.Data.SearchResult result ? result.FileName : string.Empty);

            var index = App.Search.FindAndSelectResolver.FindIndex(names, query) + startIndex;
            if (index >= startIndex)
                ResultsView.SelectResultAt(index);
        }

        private void OnEditCopyClick(object sender, RoutedEventArgs e)
        {
            _editOperations.Copy(ResultsView.GetSelectedResults());
        }

        /// <summary>Edit > Copy Full Path with Quotes (ACTION-006).</summary>
        private void OnEditCopyQuotedFullPathClick(object sender, RoutedEventArgs e)
        {
            _editOperations.CopyQuotedFullPaths(ResultsView.GetSelectedResults());
        }

        private void OnEditCopyNameClick(object sender, RoutedEventArgs e)
        {
            _editOperations.CopyNames(ResultsView.GetSelectedResults());
        }

        private void OnEditCopyPathClick(object sender, RoutedEventArgs e)
        {
            _editOperations.CopyPaths(ResultsView.GetSelectedResults());
        }

        private void OnEditPasteClick(object sender, RoutedEventArgs e)
        {
            _editOperations.Paste(ResultsView.GetSelectedResults());
        }

        /// <summary>Edit > Copy To… / Move To… (ACTION-009): pick a folder, then transfer the selection into it.</summary>
        private void OnEditCopyToClick(object sender, RoutedEventArgs e)
        {
            _editOperations.CopyToFolder(ResultsView.GetSelectedResults(), this);
        }

        private void OnEditMoveToClick(object sender, RoutedEventArgs e)
        {
            _editOperations.MoveToFolder(ResultsView.GetSelectedResults(), this);
        }

        private void OnEditDeleteClick(object sender, RoutedEventArgs e)
        {
            _editOperations.Delete(ResultsView.GetSelectedResults());
        }

        /// <summary>Shift+Delete / Edit > Delete Permanently (ACTION-008): the shell asks for confirmation.</summary>
        private void OnEditDeletePermanentlyClick(object sender, RoutedEventArgs e)
        {
            _editOperations.DeletePermanently(ResultsView.GetSelectedResults());
        }

        private void OnSortBySubmenuOpened(object sender, RoutedEventArgs e)
        {
            // Rebuild on every open (same pattern as the Bookmarks/Sessions menus) so the
            // checkmarks always reflect the current effective sort, which can also change
            // from result-list header clicks. ResetSort stays internal to header cycling;
            // there is intentionally no "default" reset item here.
            var currentSortBy = _searchState.EffectiveSortBy;
            var currentDescending = _searchState.EffectiveIsSortDescending;

            SortByMenu.Items.Clear();
            foreach (var (sortBy, displayName) in SortMenuItems.Items)
            {
                var item = new MenuItem
                {
                    Header = displayName,
                    IsCheckable = true,
                    IsChecked = sortBy == currentSortBy,
                    Tag = sortBy,
                };
                item.Click += OnSortByItemClick;
                SortByMenu.Items.Add(item);
            }

            SortByMenu.Items.Add(new Separator());
            SortByMenu.Items.Add(
                new MenuItem
                {
                    Header = "Ascending",
                    IsCheckable = true,
                    IsChecked = !currentDescending,
                    Tag = false,
                }
            );
            SortByMenu.Items.Add(
                new MenuItem
                {
                    Header = "Descending",
                    IsCheckable = true,
                    IsChecked = currentDescending,
                    Tag = true,
                }
            );

            // Sort order options (RESULTS-008), SDK3-only: Mix files and folders plus
            // the Folders First mode. Persisted in the ini; SearchState mirrors them and
            // the search rebuilds through the settings-change notifications.
            if (_searchState.SupportsSortOrderOptions)
            {
                SortByMenu.Items.Add(new Separator());
                SortByMenu.Items.Add(
                    new MenuItem
                    {
                        Header = "Mix Files and Folders",
                        IsCheckable = true,
                        IsChecked = _settings.IsSortMixFilesAndFolders,
                        Tag = "MixFilesAndFolders",
                    }
                );

                var foldersFirstMenu = new MenuItem { Header = "Folders First" };
                var foldersFirstModes = new (int Mode, string Name)[]
                {
                    (0, "When Sorting Ascending"),
                    (1, "Always"),
                    (2, "Never"),
                    (3, "When Sorting Descending"),
                };
                foreach (var (mode, name) in foldersFirstModes)
                {
                    var modeItem = new MenuItem
                    {
                        Header = name,
                        IsCheckable = true,
                        IsChecked = _settings.SortFoldersFirst == mode,
                        Tag = $"FoldersFirst:{mode}",
                    };
                    modeItem.Click += OnSortOptionItemClick;
                    foldersFirstMenu.Items.Add(modeItem);
                }

                SortByMenu.Items.Add(foldersFirstMenu);
            }

            // Sort By Other... (RESULTS-006): pick any built-in property through the
            // catalogue picker and sort by it (SDK3 pipe only; the SDK2 path cannot
            // express property sorts).
            if (_searchState.SupportsPropertySort)
            {
                SortByMenu.Items.Add(new Separator());
                var otherItem = new MenuItem { Header = "Other..." };
                otherItem.Click += OnSortByOtherItemClick;
                SortByMenu.Items.Add(otherItem);
            }

            // Everything 1.5 multi-sort: secondary and tertiary sorts are applied after the
            // primary. The state is session-only; the header glyph and header-click cycling
            // remain primary-only.
            var secondarySorts = _searchState.SecondarySorts;
            AddSecondarySortSection("Secondary Sort", 0, secondarySorts);
            AddSecondarySortSection("Tertiary Sort", 1, secondarySorts);

            SortByMenu.Items.Add(new Separator());
            var clearItem = new MenuItem { Header = "Clear Additional Sorts" };
            clearItem.Click += OnClearSecondarySortsClick;
            SortByMenu.Items.Add(clearItem);

            SortByMenu.Items.Add(new Separator());
            var groupingMenu = new MenuItem { Header = Properties.Resources.SearchGroupByMenuHeader };
            var requestedGrouping = _searchState.GroupBy;
            var noGroupingItem = new MenuItem
            {
                Header = Properties.Resources.SearchGroupByNone,
                IsCheckable = true,
                IsChecked = requestedGrouping == SearchGroupBy.None,
                Tag = SearchGroupBy.None,
            };
            noGroupingItem.Click += OnGroupByItemClick;
            groupingMenu.Items.Add(noGroupingItem);

            var extensionGroupingItem = new MenuItem
            {
                Header = Properties.Resources.SearchGroupByExtension,
                IsCheckable = true,
                // Keep a checked, disabled saved choice visible when the current backend, sort
                // limit, or result view cannot apply it. The tooltip explains why it is inactive.
                IsChecked = requestedGrouping == SearchGroupBy.Extension,
                IsEnabled = _searchState.CanGroupByExtension,
                ToolTip = _searchState.GroupingUnavailableReason,
                Tag = SearchGroupBy.Extension,
            };
            ToolTipService.SetShowOnDisabled(extensionGroupingItem, true);
            extensionGroupingItem.Click += OnGroupByItemClick;
            groupingMenu.Items.Add(extensionGroupingItem);
            SortByMenu.Items.Add(groupingMenu);
        }

        private void AddSecondarySortSection(
            string header,
            int slot,
            IReadOnlyList<(SortBy SortBy, bool Descending)>? secondarySorts
        )
        {
            SortByMenu.Items.Add(new MenuItem { Header = header, IsEnabled = false });

            var hasSlot = secondarySorts is not null && slot < secondarySorts.Count;
            var currentSortBy = hasSlot ? secondarySorts[slot].SortBy : (SortBy?)null;
            var currentDescending = hasSlot && secondarySorts[slot].Descending;

            foreach (var (sortBy, displayName) in SortMenuItems.Items)
            {
                var item = new MenuItem
                {
                    Header = displayName,
                    IsCheckable = true,
                    IsChecked = sortBy == currentSortBy,
                };
                item.Click += (_, _) => _searchState.SetSecondarySort(slot, sortBy, currentDescending);
                SortByMenu.Items.Add(item);
            }

            SortByMenu.Items.Add(new Separator());
            var directionItems = new[] { (Descending: false, Label: "Ascending"), (true, "Descending") };
            foreach (var (descending, label) in directionItems)
            {
                var item = new MenuItem
                {
                    Header = label,
                    IsCheckable = true,
                    IsChecked = hasSlot && currentDescending == descending,
                };
                item.Click += (_, _) =>
                    _searchState.SetSecondarySort(slot, currentSortBy ?? _searchState.EffectiveSortBy, descending);
                SortByMenu.Items.Add(item);
            }
            SortByMenu.Items.Add(new Separator());
        }

        private void OnClearSecondarySortsClick(object sender, RoutedEventArgs e)
        {
            _searchState.ClearSecondarySorts();
        }

        private void OnGroupByItemClick(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem { Tag: SearchGroupBy groupBy })
                return;

            if (groupBy == SearchGroupBy.Extension && !_searchState.CanGroupByExtension)
                return;

            _searchState.GroupBy = groupBy;
        }

        private void OnSortByOtherItemClick(object sender, RoutedEventArgs e)
        {
            var dialog = new PropertyPickerDialog([], allowMultiple: false) { Owner = this };
            if (dialog.ShowDialog() != true)
                return;

            var selectedIds = dialog.SelectedIds;
            if (selectedIds.Count == 1)
                _searchState.SetPropertySort(selectedIds[0], descending: false);
        }

        private void OnSortOptionItemClick(object sender, RoutedEventArgs e)
        {
            switch ((sender as FrameworkElement)?.Tag as string)
            {
                case "MixFilesAndFolders":
                    _settings.IsSortMixFilesAndFolders = !_settings.IsSortMixFilesAndFolders;
                    break;
                case { } foldersFirst when foldersFirst.StartsWith("FoldersFirst:", StringComparison.Ordinal):
                    if (int.TryParse(foldersFirst["FoldersFirst:".Length..], out var mode))
                        _settings.SortFoldersFirst = mode;
                    break;
            }
        }

        private void OnSortByItemClick(object sender, RoutedEventArgs e)
        {
            // Tag carries either the SortBy field (sort items) or the descending flag
            // (Ascending/Descending items); the other dimension is kept at its current value.
            switch ((sender as FrameworkElement)?.Tag)
            {
                case SortBy sortBy:
                    _searchState.SetSort(sortBy, _searchState.EffectiveIsSortDescending);
                    break;
                case bool descending:
                    _searchState.SetSort(_searchState.EffectiveSortBy, descending);
                    break;
            }
        }

        private void OnToolsSubmenuOpened(object sender, RoutedEventArgs e)
        {
            // Recomputed on every open (same pattern as the Edit menu) so the rename item always
            // reflects the live selection.
            ToolsBatchRenameMenuItem.IsEnabled = ResultsView.GetSelectedResults().Count > 0;
            ToolsAdvancedRenameMenuItem.IsEnabled = ResultsView.GetSelectedResults().Count > 0;
            ToolsPlayMenuItem.IsEnabled = ResultsView.GetSelectedResults().Count > 0;
            ToolsPrintMenuItem.IsEnabled = ResultsView.GetSelectedResults().Count > 0;
        }

        private void OnEverythingClick(object sender, RoutedEventArgs e)
        {
            // No arguments: opens/activates Everything's own main search window.
            _everythingLauncher.Launch();
        }

        /// <summary>Tools > Play / Print (ACTION-027): shell verbs on the current result.</summary>
        private void OnPlayClick(object sender, RoutedEventArgs e)
        {
            _commands.PlaySelected();
        }

        private void OnPrintClick(object sender, RoutedEventArgs e)
        {
            _commands.PrintSelected();
        }

        private void OnOpenFileListClick(object sender, RoutedEventArgs e)
        {
            var path = PickImportFile("Open Everything File List", "Everything file lists (*.efu)|*.efu");
            if (path is null)
                return;

            // EFU parsing and file-list management remain native Everything functionality.
            _everythingLauncher.Launch(App.Search.EverythingLauncherArguments.BuildFileListArguments(path));
        }

        /// <summary>Set File Time (ACTION-013): applies the dialog's choices to every selected item.</summary>
        private void OnSetFileTimeClick(object sender, RoutedEventArgs e)
        {
            var paths = ResultsView
                .GetSelectedResults()
                .Where(result => result is not null)
                .Select(result => result!.FullPathAndFileName)
                .ToList();
            if (paths.Count == 0)
                return;

            var dialog = new SetFileTimeDialog { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() != true)
                return;

            var failed = 0;
            foreach (var path in paths)
            {
                if (FileTimeResolver.Apply(path, dialog.Plan) is not null)
                    failed++;
            }

            if (failed > 0)
            {
                _ = Controls
                    .FluentMessageBox.CreateError(
                        $"The file time could not be set for {failed} of {paths.Count} items.",
                        "Set File Time"
                    )
                    .ShowDialogAsync();
            }
        }

        private void OnBatchRenameClick(object sender, RoutedEventArgs e)
        {
            var paths = ResultsView
                .GetSelectedResults()
                .Where(result => result is not null)
                .Select(result => result!.FullPathAndFileName)
                .ToList();
            if (paths.Count == 0)
                return;

            var dialog = new App.BatchRenameDialog(paths) { Owner = Window.GetWindow(this) };
            dialog.ShowDialog();
        }

        private void OnAdvancedRenameClick(object sender, RoutedEventArgs e)
        {
            var paths = ResultsView
                .GetSelectedResults()
                .Where(result => result is not null)
                .Select(result => result!.FullPathAndFileName)
                .ToList();
            if (paths.Count == 0)
                return;

            _everythingLauncher.Launch(
                new[] { "-rename" }.Concat(App.Search.EverythingLauncherArguments.BuildRenameArguments(paths)).ToList()
            );
        }

        private void OnFindDuplicateNamesClick(object sender, RoutedEventArgs e)
        {
            // Bare "dupe:" is Everything's documented duplicate-name query (Tools > Find
            // Duplicate Names equivalent); the SearchTerm setter rebuilds the session.
            _searchState.SearchTerm = App.Search.EverythingLauncherArguments.DuplicateNamesSearchTerm;
            FocusSearchBox();
        }

        private void OnAdvancedSearchClick(object sender, RoutedEventArgs e)
        {
            ShowAdvancedSearch();
        }

        private void ShowAdvancedSearch()
        {
            var dialog = new App.AdvancedSearchDialog(_searchState, _settings) { Owner = Window.GetWindow(this) };
            dialog.ShowDialog();
            FocusSearchBox();
        }

        private void OnNewTabClick(object sender, RoutedEventArgs e)
        {
            _tabManager.NewTab();
        }

        private void OnNewWindowClick(object sender, RoutedEventArgs e)
        {
            _controller.OpenNewExpandedWindow();
        }

        /// <summary>Window menu (UI-024): F6 / Shift+F6 walk the window's focusable frames.</summary>
        private void OnNextFrameClick(object sender, RoutedEventArgs e) => CycleFrameFocus();

        private void OnPreviousFrameClick(object sender, RoutedEventArgs e) => CycleFrameFocus(backwards: true);

        private void OnCloseWindowClick(object sender, RoutedEventArgs e) => Close();

        /// <summary>Tools > Options (UI-023) and Help > About (UI-025): both open the settings window.</summary>
        private void OnOptionsClick(object sender, RoutedEventArgs e) => new Settings.SettingsWindow().Show();

        public const string EverythingHelpUrl = "https://www.voidtools.com/support/everything/";

        private static void OpenEverythingHelp() =>
            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo(EverythingHelpUrl) { UseShellExecute = true }
            );

        private void OnEverythingHelpClick(object sender, RoutedEventArgs e) => OpenEverythingHelp();

        /// <summary>Alt+1..3 (UI-006): Everything's own window sizes, applied like the View > Window Size presets.</summary>
        private void ApplyWindowSizeShortcut(int number)
        {
            if (App.Search.WindowSizePreset.FromShortcut(number) is not { } preset)
                return;

            if (WindowState != WindowState.Normal)
                WindowState = WindowState.Normal;

            WindowStyle = WindowStyle.SingleBorderWindow;
            _preFullscreenChrome = null;
            ResizeMode = ResizeMode.CanResize;

            Width = preset.Width;
            Height = preset.Height;
            ApplyViewMenuChecks();
        }

        internal bool TryHandleNewWindowShortcut(Key key, ModifierKeys modifiers)
        {
            if (modifiers != ModifierKeys.Control || key != Key.N)
                return false;

            _controller.OpenNewExpandedWindow();
            return true;
        }

        private void OnCloseTabClick(object sender, RoutedEventArgs e)
        {
            CloseActiveTab();
        }

        private void CloseActiveTab()
        {
            _tabManager.CloseTab(_tabManager.ActiveIndex);
        }

        private void OnTabHeaderMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement { DataContext: App.Search.SearchTab tab })
                _tabManager.SwitchTo(_tabManager.Tabs.IndexOf(tab));
        }

        private void OnTabStripMouseDown(object sender, MouseButtonEventArgs e)
        {
            // Double-click on empty strip background opens a new tab (clicks on tab headers are
            // handled by OnTabHeaderMouseDown and never reach the ItemsControl background).
            if (ReferenceEquals(e.OriginalSource, TabHeaders) && e.ClickCount == 2)
                _tabManager.NewTab();
        }

        private void OnTabCloseClick(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { Tag: App.Search.SearchTab tab })
                _tabManager.CloseTab(_tabManager.Tabs.IndexOf(tab));
        }

        private void OnCloseClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void OnTogglePreviewClick(object sender, RoutedEventArgs e)
        {
            TogglePreview();
        }

        private void OnToggleStatusBarClick(object sender, RoutedEventArgs e)
        {
            StatusBar.Visibility =
                StatusBar.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
        }

        // WPF checkable MenuItems are not grouped, so keep the five result views mutually exclusive here.
        private void OnResultViewClick(object sender, RoutedEventArgs e)
        {
            if (
                sender is not MenuItem { Tag: string modeName }
                || !Enum.TryParse(modeName, ignoreCase: true, out App.SearchResultsViewMode mode)
                || !Enum.IsDefined(mode)
            )
                return;

            App.ResultViewModeSettings.SetMode(_settings, mode);
            ApplyViewMenuChecks();
        }

        private void ApplyViewMenuChecks()
        {
            var selected = App.ResultViewModeSettings.GetMode(_settings);
            DetailsViewMenuItem.IsChecked = selected == App.SearchResultsViewMode.Details;
            ListViewMenuItem.IsChecked = selected == App.SearchResultsViewMode.List;
            SmallIconsViewMenuItem.IsChecked = selected == App.SearchResultsViewMode.SmallIcons;
            LargeIconsViewMenuItem.IsChecked = selected == App.SearchResultsViewMode.LargeIcons;
            ThumbnailsViewMenuItem.IsChecked = selected == App.SearchResultsViewMode.Thumbnails;
            AlwaysOnTopMenuItem.IsChecked = Topmost;
            FullscreenMenuItem.IsChecked = App.Search.WindowFullscreenLogic.IsFullscreen(WindowStyle, WindowState);
        }

        private void OnToggleFolderSidebarClick(object sender, RoutedEventArgs e)
        {
            ToggleFolderSidebar();
        }

        private void OnRefreshClick(object sender, RoutedEventArgs e)
        {
            _searchSession.Refresh();
        }

        /// <summary>
        /// Index menu (UI-024): rescan and rebuild are delegated to Everything's own command-line
        /// switches — the index belongs to Everything and is never modified from the toolbar.
        /// </summary>
        private void OnForceRescanClick(object sender, RoutedEventArgs e)
        {
            _everythingLauncher.Launch(new[] { "-rescan" });
        }

        private void OnReindexClick(object sender, RoutedEventArgs e)
        {
            _everythingLauncher.Launch(new[] { "-reindex" });
        }

        /// <summary>Hideable menu bar (UI-014): Ctrl+M or the View item toggles the menu row.</summary>
        private void OnToggleMenuBarClick(object sender, RoutedEventArgs e)
        {
            MainMenuBar.Visibility =
                MainMenuBar.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
            MenuBarMenuItem.IsChecked = MainMenuBar.Visibility == Visibility.Visible;
        }

        /// <summary>Always on top (UI-010): persisted in settings, applied to this window immediately.</summary>
        private void OnToggleAlwaysOnTopClick(object sender, RoutedEventArgs e)
        {
            SetAlwaysOnTop(!Topmost);
        }

        private void SetAlwaysOnTop(bool enabled)
        {
            _settings.IsAlwaysOnTopEnabled = enabled;
            Topmost = enabled;
            ApplyViewMenuChecks();
        }

        /// <summary>Fullscreen (UI-009): chromeless maximized; leaving restores the pre-fullscreen chrome.</summary>
        private void OnToggleFullscreenClick(object sender, RoutedEventArgs e)
        {
            ToggleFullscreen();
        }

        private WindowChromeSnapshot? _preFullscreenChrome;

        private void ToggleFullscreen()
        {
            if (App.Search.WindowFullscreenLogic.IsFullscreen(WindowStyle, WindowState))
            {
                var snapshot =
                    _preFullscreenChrome
                    ?? new WindowChromeSnapshot(
                        WindowStyle.SingleBorderWindow,
                        ResizeMode.CanResize,
                        WindowState.Normal
                    );
                WindowStyle = snapshot.Style;
                ResizeMode = snapshot.Resize;
                WindowState = snapshot.State;
                _preFullscreenChrome = null;
            }
            else
            {
                _preFullscreenChrome = new WindowChromeSnapshot(WindowStyle, ResizeMode, WindowState);
                WindowStyle = WindowStyle.None;
                ResizeMode = ResizeMode.NoResize;
                WindowState = WindowState.Maximized;
            }
            ApplyViewMenuChecks();
        }

        private void ToggleFolderSidebar()
        {
            _settings.IsFolderSidebarEnabled = !_settings.IsFolderSidebarEnabled;
            ApplyFolderSidebarVisibility(_settings.IsFolderSidebarEnabled);
        }

        private void ApplyFolderSidebarVisibility(bool visible)
        {
            NavigationSidebar.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
            SidebarSplitter.Visibility = NavigationSidebar.Visibility;
            SidebarColumn.Width = visible ? new GridLength(240) : new GridLength(0);
            FolderSidebarMenuItem.IsChecked = visible;
        }

        private void OnToggleBookmarkBarClick(object sender, RoutedEventArgs e)
        {
            _settings.IsBookmarkBarEnabled = !_settings.IsBookmarkBarEnabled;
            ApplyBookmarkBarVisibility();
        }

        private void ApplyBookmarkBarVisibility()
        {
            // The bar is only shown when enabled AND non-empty (an empty bar would be dead
            // chrome); the pure rule lives in BookmarkBarInfo.IsBarVisible for unit testing.
            BookmarkBar.Visibility = App.Search.BookmarkBarInfo.IsBarVisible(
                _settings.IsBookmarkBarEnabled,
                _bookmarkStore.Bookmarks.Count
            )
                ? Visibility.Visible
                : Visibility.Collapsed;
            BookmarkBarMenuItem.IsChecked = _settings.IsBookmarkBarEnabled;
        }

        private void OnBookmarksCollectionChanged(
            object? sender,
            System.Collections.Specialized.NotifyCollectionChangedEventArgs e
        )
        {
            // The bar binds directly to the store's ObservableCollection, so item changes refresh
            // it automatically; only the empty/non-empty collapse needs a manual pass.
            ApplyBookmarkBarVisibility();
        }

        private void OnBookmarkBarButtonClick(object sender, RoutedEventArgs e)
        {
            // Same run path as the Bookmarks menu items (shared RunBookmark below).
            if (sender is FrameworkElement { DataContext: App.Search.SearchBookmark bookmark })
                RunBookmark(bookmark);
        }

        private void OnBookmarkBarButtonToolTipOpening(object sender, ToolTipEventArgs e)
        {
            // Computed lazily on open via the pure helper (query text + filter).
            if (sender is FrameworkElement { DataContext: App.Search.SearchBookmark bookmark })
            {
                var element = (FrameworkElement)sender;
                element.ToolTip = App.Search.BookmarkBarInfo.BuildTooltip(bookmark);
            }
        }

        private void OnBookmarkBarRemoveClick(object sender, RoutedEventArgs e)
        {
            // ContextMenu items inherit the placement target's DataContext, which is the bookmark.
            if (sender is FrameworkElement { DataContext: App.Search.SearchBookmark bookmark })
                _bookmarkStore.Remove(bookmark.Name);
        }

        private void OnBookmarkBarRenameClick(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement { DataContext: App.Search.SearchBookmark bookmark })
                return;

            var dialog = new App.BookmarkNameDialog(bookmark.Name) { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() != true)
                return;

            if (!_bookmarkStore.Rename(bookmark.Name, dialog.BookmarkName))
                MessageBox.Show(
                    this,
                    "The bookmark could not be renamed. Use a name that is not already in use.",
                    "Rename Bookmark",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
        }

        private void OnToggleMatchCaseClick(object sender, RoutedEventArgs e)
        {
            _searchState.IsMatchCase = !_searchState.IsMatchCase;
        }

        private void OnToggleMatchWholeWordClick(object sender, RoutedEventArgs e)
        {
            _searchState.IsMatchWholeWord = !_searchState.IsMatchWholeWord;
        }

        private void OnToggleMatchPathClick(object sender, RoutedEventArgs e)
        {
            _searchState.IsMatchPath = !_searchState.IsMatchPath;
        }

        private void OnToggleRegexClick(object sender, RoutedEventArgs e)
        {
            _searchState.IsRegExEnabled = !_searchState.IsRegExEnabled;
        }

        private void OnBookmarksSubmenuOpened(object sender, RoutedEventArgs e)
        {
            // Rebuild on every open so bookmarks added/removed elsewhere (or in another window)
            // are always current; the store is the single source of truth.
            RebuildBookmarksMenu();
        }

        private void RebuildBookmarksMenu()
        {
            BookmarksMenu.Items.Clear();

            var addItem = new MenuItem { Header = "Add Bookmark…", InputGestureText = "Ctrl+D" };
            addItem.Click += OnAddBookmarkClick;
            BookmarksMenu.Items.Add(addItem);
            BookmarksMenu.Items.Add(new Separator());

            var bookmarks = _bookmarkStore.Bookmarks;
            if (bookmarks.Count == 0)
            {
                BookmarksMenu.Items.Add(new MenuItem { Header = "(no bookmarks)", IsEnabled = false });
            }
            else
            {
                foreach (var bookmark in bookmarks)
                {
                    var item = new MenuItem { Header = bookmark.Name, Tag = bookmark };
                    item.Click += OnBookmarkClick;
                    BookmarksMenu.Items.Add(item);
                }
            }

            BookmarksMenu.Items.Add(new Separator());

            // Remove UX choice: a "Remove…" submenu listing bookmark names (alphabetical, like
            // the run items) instead of right-click context menus on menu items.
            var removeItem = new MenuItem { Header = "Remove…" };
            foreach (var bookmark in bookmarks)
            {
                var entry = new MenuItem { Header = bookmark.Name, Tag = bookmark };
                entry.Click += OnRemoveBookmarkClick;
                removeItem.Items.Add(entry);
            }
            removeItem.IsEnabled = bookmarks.Count > 0;
            BookmarksMenu.Items.Add(removeItem);
        }

        private void OnAddBookmarkClick(object sender, RoutedEventArgs e)
        {
            AddBookmark();
        }

        private void AddBookmark()
        {
            var dialog = new App.BookmarkNameDialog(_searchState.SearchTerm) { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() != true)
                return;

            _bookmarkStore.AddFromCurrentState(dialog.BookmarkName, _searchState);
        }

        private void OnBookmarkClick(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement { Tag: App.Search.SearchBookmark bookmark })
                return;

            RunBookmark(bookmark);
        }

        private void RunBookmark(App.Search.SearchBookmark bookmark)
        {
            // Older bookmarks leave local flags untouched; new ones restore their captured
            // options. A missing filter falls back to the default filter.
            _searchState.SearchTerm = bookmark.SearchTerm;
            if (bookmark.ApplyFilter != false)
            {
                _searchState.Filter =
                    _filterProvider.Filters.FirstOrDefault(f => f.Name == bookmark.FilterName)
                    ?? _filterProvider.Filters[0];
            }
            if (bookmark.ApplySort != false)
                _searchState.SetSort(bookmark.SortBy, bookmark.IsSortDescending);
            bookmark.ApplyOptionsTo(_searchState);

            FocusSearchBox();
        }

        private void OnRemoveBookmarkClick(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement { Tag: App.Search.SearchBookmark bookmark })
                return;

            _bookmarkStore.Remove(bookmark.Name);
        }

        private void OnSessionsSubmenuOpened(object sender, RoutedEventArgs e)
        {
            // Rebuild on every open (same pattern as the Bookmarks menu) so sessions saved or
            // deleted elsewhere are always current; the store is the single source of truth.
            RebuildSessionsMenu();
        }

        private void OnHistorySubmenuOpened(object sender, RoutedEventArgs e)
        {
            RebuildHistoryMenu();
        }

        private void RebuildHistoryMenu()
        {
            HistoryMenu.Items.Clear();

            var history = _searchHistory.GetRecentItems();
            if (history.Count == 0)
            {
                HistoryMenu.Items.Add(new MenuItem { Header = "(no history)", IsEnabled = false });
            }
            else
            {
                foreach (var searchTerm in history)
                {
                    // A TextBlock header bypasses WPF access-key parsing, so underscores in a
                    // query stay visible while Tag preserves the exact term for selection.
                    var item = new MenuItem
                    {
                        Header = new TextBlock { Text = searchTerm },
                        Tag = searchTerm,
                    };
                    item.Click += OnHistoryItemClick;
                    HistoryMenu.Items.Add(item);
                }
            }

            HistoryMenu.Items.Add(new Separator());
            var clearHistory = new MenuItem { Header = "Clear History", IsEnabled = history.Count > 0 };
            clearHistory.Click += OnClearHistoryClick;
            HistoryMenu.Items.Add(clearHistory);
        }

        private void OnHistoryItemClick(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement { Tag: string searchTerm })
                return;

            _searchState.SearchTerm = searchTerm;
            FocusSearchBox();
        }

        private void OnClearHistoryClick(object sender, RoutedEventArgs e)
        {
            _searchState.ClearHistory();
        }

        private void RebuildSessionsMenu()
        {
            SessionsMenu.Items.Clear();

            var saveItem = new MenuItem { Header = "Save Session…" };
            saveItem.Click += OnSaveSessionClick;
            SessionsMenu.Items.Add(saveItem);
            SessionsMenu.Items.Add(new Separator());

            var sessions = _sessionStore.Sessions;
            if (sessions.Count == 0)
            {
                SessionsMenu.Items.Add(new MenuItem { Header = "(no sessions)", IsEnabled = false });
            }
            else
            {
                foreach (var session in sessions)
                {
                    var item = new MenuItem { Header = session.Name, Tag = session };
                    item.Click += OnSessionClick;
                    SessionsMenu.Items.Add(item);
                }
            }

            SessionsMenu.Items.Add(new Separator());

            // Delete UX mirrors the Bookmarks menu: a "Delete Session…" submenu listing session
            // names, no confirmation (Everything doesn't confirm either).
            var deleteItem = new MenuItem { Header = "Delete Session…" };
            foreach (var session in sessions)
            {
                var entry = new MenuItem { Header = session.Name, Tag = session };
                entry.Click += OnDeleteSessionClick;
                deleteItem.Items.Add(entry);
            }
            deleteItem.IsEnabled = sessions.Count > 0;
            SessionsMenu.Items.Add(deleteItem);
        }

        private void OnSaveSessionClick(object sender, RoutedEventArgs e)
        {
            // Capture the active tab's live SearchState first so the current query/filter/flags
            // are part of the saved set, then snapshot the whole tab set (the snapshot deep-copies).
            if (_tabManager.ActiveIndex >= 0 && _tabManager.ActiveIndex < _tabManager.Tabs.Count)
                _searchState.CaptureSnapshotInto(_tabManager.Tabs[_tabManager.ActiveIndex]);

            var dialog = new App.BookmarkNameDialog("") { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() != true)
                return;

            _sessionStore.Save(
                dialog.BookmarkName,
                new App.Search.SearchSessionSnapshot(dialog.BookmarkName, _tabManager.Tabs, _tabManager.ActiveIndex)
            );
        }

        private void OnSessionClick(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement { Tag: App.Search.SearchSessionSnapshot session })
                return;

            RestoreSession(session);
        }

        private void RestoreSession(App.Search.SearchSessionSnapshot session)
        {
            // Destructive by design (v1, no confirm): the current tab set is replaced by the
            // session's deep-copied tabs. Only the primary window persists tabs.json. The passed tabs
            // are fresh copies, so the stored session is never aliased by the manager.
            _tabManager.ReplaceAll(session.CreateRestoreTabs(), session.ActiveIndex);
            _tabManager.Save(persistToDisk: _persistTabsSnapshot);
        }

        private void OnDeleteSessionClick(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement { Tag: App.Search.SearchSessionSnapshot session })
                return;

            _sessionStore.Delete(session.Name);
        }

        private void OnExportClick(object sender, RoutedEventArgs e)
        {
            ExportResults();
        }

        private void OnImportEverythingSessionClick(object sender, RoutedEventArgs e)
        {
            ImportEverythingSession();
        }

        private void OnImportEverythingHistoryClick(object sender, RoutedEventArgs e)
        {
            ImportEverythingHistory();
        }

        private void OnImportEverythingBookmarksClick(object sender, RoutedEventArgs e)
        {
            ImportEverythingBookmarks();
        }

        private string? PickImportFile(string title, string filter)
        {
            // Everything keeps its own data in %APPDATA%\Everything; fall back to Documents.
            var everythingDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Everything"
            );
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = title,
                Filter = filter,
                InitialDirectory = Directory.Exists(everythingDir)
                    ? everythingDir
                    : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            };

            return dialog.ShowDialog(this) == true ? dialog.FileName : null;
        }

        private void ImportEverythingSession()
        {
            var path = PickImportFile(
                "Import Everything Session",
                "Everything Session JSON (*.json)|*.json|All files (*.*)|*.*"
            );
            if (path is null)
                return;

            try
            {
                if (
                    !App.Search.EverythingImporter.TryParseSessions(
                        File.ReadAllText(path),
                        _filterProvider,
                        out var import,
                        out var error
                    )
                )
                {
                    Logger.Error("Everything session import from {0} failed: {1}", path, error);
                    SetExportStatus("Import failed");
                    ScheduleExportStatusClear();
                    return;
                }

                foreach (var imported in import.Sessions)
                    _sessionStore.Save(imported.Snapshot.Name, imported.Snapshot);

                SetExportStatus(
                    $"Imported {import.Sessions.Sum(s => s.TabCount)} tabs from {import.Sessions.Count} windows"
                );
                ScheduleExportStatusClear();
            }
            catch (Exception exception)
            {
                Logger.Error(exception, "Failed to import Everything session from {0}.", path);
                SetExportStatus("Import failed");
                ScheduleExportStatusClear();
            }
        }

        private void ImportEverythingHistory()
        {
            var path = PickImportFile(
                "Import Everything Search History",
                "CSV files (*.csv)|*.csv|All files (*.*)|*.*"
            );
            if (path is null)
                return;

            try
            {
                var searches = App.Search.EverythingImporter.ParseSearchHistory(File.ReadAllText(path));
                var imported = _searchHistory.Import(searches);
                SetExportStatus($"Imported {imported} searches");
                ScheduleExportStatusClear();
            }
            catch (Exception exception)
            {
                Logger.Error(exception, "Failed to import Everything search history from {0}.", path);
                SetExportStatus("Import failed");
                ScheduleExportStatusClear();
            }
        }

        private void ImportEverythingBookmarks()
        {
            var path = PickImportFile(
                "Import Everything Bookmarks",
                "Everything bookmarks CSV (*.csv)|*.csv|All files (*.*)|*.*"
            );
            if (path is null)
                return;

            try
            {
                if (
                    !_bookmarkStore.TryImportEverythingBookmarksCsv(
                        File.ReadAllText(path),
                        ResolveNativeBookmarkFilter,
                        out var import,
                        out var error
                    )
                )
                {
                    Logger.Error("Everything bookmark import from {0} failed: {1}", path, error);
                    SetExportStatus("Bookmark import failed");
                    ScheduleExportStatusClear();
                    MessageBox.Show(
                        this,
                        error,
                        "Import Everything Bookmarks",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                RebuildBookmarksMenu();
                SetExportStatus($"Imported {import.ImportedCount} bookmarks; skipped {import.Issues.Count}");
                ScheduleExportStatusClear();

                if (import.Issues.Count > 0)
                {
                    const int maxDisplayedIssues = 20;
                    var details = import
                        .Issues.Take(maxDisplayedIssues)
                        .Select(issue =>
                            issue.Name.Length == 0
                                ? $"Row {issue.Row}: {issue.Reason}"
                                : $"Row {issue.Row} ({issue.Name}): {issue.Reason}"
                        );
                    var report =
                        $"Imported {import.ImportedCount} bookmark(s). Skipped {import.Issues.Count} row(s):\n\n"
                        + string.Join("\n", details);
                    if (import.Issues.Count > maxDisplayedIssues)
                        report += $"\n\nAnd {import.Issues.Count - maxDisplayedIssues} more skipped row(s).";

                    MessageBox.Show(
                        this,
                        report,
                        "Import Everything Bookmarks",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                }
            }
            catch (Exception exception)
            {
                Logger.Error(exception, "Failed to import Everything bookmarks from {0}.", path);
                SetExportStatus("Bookmark import failed");
                ScheduleExportStatusClear();
                MessageBox.Show(
                    this,
                    exception.Message,
                    "Import Everything Bookmarks",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
            }
        }

        private string? ResolveNativeBookmarkFilter(string nativeName)
        {
            var localizedName = nativeName.Trim().ToUpperInvariant() switch
            {
                "EVERYTHING" or "ALL" => _filterNames.All,
                "FILE" => _filterNames.File,
                "FOLDER" => _filterNames.Folder,
                "AUDIO" => _filterNames.Audio,
                "COMPRESSED" => _filterNames.Compressed,
                "DOCUMENT" => _filterNames.Document,
                "EXECUTABLE" => _filterNames.Executable,
                "PICTURE" or "IMAGE" => _filterNames.Picture,
                "VIDEO" => _filterNames.Video,
                _ => nativeName.Trim(),
            };

            return _filterProvider
                .Filters.FirstOrDefault(filter =>
                    string.Equals(filter.Name, localizedName, StringComparison.OrdinalIgnoreCase)
                )
                ?.Name;
        }

        private async void ExportResults()
        {
            // One export at a time; the menu item is disabled while running anyway.
            if (_exportCts is not null)
                return;

            // The Export dialog picks format + CSV columns first; the SaveFileDialog only asks
            // where to put the already-decided format.
            var session = _searchSession;
            var exportDialog = new App.ExportDialog(session.TotalCount) { Owner = this };
            if (exportDialog.ShowDialog() != true)
                return;

            var format = exportDialog.SelectedFormat;
            var csvColumns = exportDialog.SelectedColumns;

            var searchTerm = _searchState.SearchTerm;
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Title = "Export Search Results",
                Filter =
                    "CSV file (*.csv)|*.csv|Text file (*.txt)|*.txt|EFU file list (*.efu)|*.efu|TSV file (*.tsv)|*.tsv|M3U playlist (*.m3u)|*.m3u|JSON file (*.json)|*.json",
                FilterIndex = format switch
                {
                    ExportFormat.Txt => 2,
                    ExportFormat.Efu => 3,
                    ExportFormat.Tsv => 4,
                    ExportFormat.M3u => 5,
                    ExportFormat.Json => 6,
                    _ => 1,
                },
                DefaultExt = ".csv",
                FileName = SanitizeFileName(searchTerm),
            };

            if (dialog.ShowDialog(this) != true)
                return;

            var expectedExtension = format switch
            {
                ExportFormat.Txt => ".txt",
                ExportFormat.Efu => ".efu",
                ExportFormat.Tsv => ".tsv",
                ExportFormat.M3u => ".m3u",
                ExportFormat.Json => ".json",
                _ => ".csv",
            };
            if (!Path.HasExtension(dialog.FileName))
                dialog.FileName += expectedExtension;

            // Build the query on the UI thread so it captures exactly the displayed state
            // (including the typo-fallback behaviour) before any background work starts.
            var query = _searchState.BuildSearchQuery();
            var destinationPath = dialog.FileName;
            var destinationName = Path.GetFileName(destinationPath);

            _exportCts = new CancellationTokenSource();
            ExportMenuItem.IsEnabled = false;
            SetExportStatus("Exporting…");
            var progress = new Progress<int>(count => SetExportStatus($"Exporting {count}…"));
            var cancellationToken = _exportCts.Token;

            try
            {
                var exported = await Task.Run(async () =>
                {
                    using var stream = new FileStream(
                        destinationPath,
                        FileMode.Create,
                        FileAccess.Write,
                        FileShare.None
                    );
                    return await _exportService.ExportAsync(
                        query,
                        stream,
                        format,
                        csvColumns,
                        progress,
                        cancellationToken
                    );
                });

                if (cancellationToken.IsCancellationRequested)
                {
                    SetExportStatus("Export canceled");
                    ScheduleExportStatusClear();
                }
                else
                {
                    SetExportStatus($"Exported {exported} to {destinationName}");
                    ScheduleExportStatusClear();
                }
            }
            catch (Exception exception)
            {
                Logger.Error(exception, "Failed to export search results to {0}.", destinationPath);
                SetExportStatus("Export failed");
                ScheduleExportStatusClear();
            }
            finally
            {
                _exportCts.Dispose();
                _exportCts = null;
                ExportMenuItem.IsEnabled = true;
            }
        }

        private void SetExportStatus(string text)
        {
            ExportStatusText.Text = text;
        }

        private static string SanitizeFileName(string searchTerm)
        {
            var name = string.IsNullOrWhiteSpace(searchTerm) ? "Search Results" : searchTerm.Trim();
            foreach (var invalidChar in Path.GetInvalidFileNameChars())
                name = name.Replace(invalidChar, '_');
            return name;
        }

        private void ScheduleExportStatusClear()
        {
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            timer.Tick += (sender, _) =>
            {
                ((DispatcherTimer)sender).Stop();
                ExportStatusText.Text = string.Empty;
            };
            timer.Start();
        }

        private void OnAboutClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(this, $"EverythingToolbar\n{RepoUrl}", "About EverythingToolbar");
        }
    }
}
