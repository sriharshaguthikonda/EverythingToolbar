using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Markup;
using EverythingToolbar.Platform.Shell;
using EverythingToolbar.Search;
using Microsoft.Extensions.DependencyInjection;

namespace EverythingToolbar.Controls
{
    public partial class SearchResultsDataView
    {
        public static readonly DependencyProperty SelectedResultProperty = DependencyProperty.Register(
            nameof(SelectedResult),
            typeof(SearchResult),
            typeof(SearchResultsDataView),
            new PropertyMetadata(null)
        );

        public SearchResult? SelectedResult
        {
            get => (SearchResult?)GetValue(SelectedResultProperty);
            set => SetValue(SelectedResultProperty, value);
        }

        /// <summary>Drives the alternate-row style trigger (RESULTS-011).</summary>
        public static readonly DependencyProperty AlternateRowsActiveProperty = DependencyProperty.Register(
            nameof(AlternateRowsActive),
            typeof(bool),
            typeof(SearchResultsDataView),
            new PropertyMetadata(false)
        );

        public bool AlternateRowsActive
        {
            get => (bool)GetValue(AlternateRowsActiveProperty);
            set => SetValue(AlternateRowsActiveProperty, value);
        }

        /// <summary>Drives the row-mouseover highlight trigger (RESULTS-012).</summary>
        public static readonly DependencyProperty HoverHighlightActiveProperty = DependencyProperty.Register(
            nameof(HoverHighlightActive),
            typeof(bool),
            typeof(SearchResultsDataView),
            new PropertyMetadata(true)
        );

        public bool HoverHighlightActive
        {
            get => (bool)GetValue(HoverHighlightActiveProperty);
            set => SetValue(HoverHighlightActiveProperty, value);
        }

        private SearchSession _session = null!;
        private SearchState _searchState = null!;
        private SearchCommands _commands = null!;
        private ShellContextMenuService _shellContextMenu = null!;
        private Search.EditOperationsController _editOperations = null!;
        private ISettings _settings = null!;
        private SearchWindowController _controller = null!;
        private Action? _focusSelectedItem;
        private Window? _registeredOwner;

        /// <summary>
        /// Hideable columns with their width-collapse state, seeded with the designed widths from
        /// the XAML (reused by "Reset Columns"). The Name column is never hideable.
        /// </summary>
        private readonly Dictionary<GridViewColumn, ColumnVisibilityState> _columnVisibility;

        /// <summary>Designed widths from the XAML, reused by "Reset Columns".</summary>
        private readonly Dictionary<GridViewColumn, double> _defaultColumnWidths = new();
        private readonly GridViewColumn[] _defaultColumnOrder;

        /// <summary>Stable keys for persisted Details column order and widths.</summary>
        private readonly Dictionary<GridViewColumn, string> _columnKeys;

        private readonly HashSet<GridViewColumn> _trackedColumnWidths = new();

        /// <summary>Dynamic property columns (PROPERTY-012) keyed by their property id.</summary>
        private readonly Dictionary<uint, GridViewColumn> _dynamicColumns = new();
        private readonly DependencyPropertyDescriptor? _columnWidthDescriptor =
            DependencyPropertyDescriptor.FromProperty(GridViewColumn.WidthProperty, typeof(GridViewColumn));
        private readonly DispatcherTimer _columnLayoutSaveTimer;
        private GridView? _trackedGridView;
        private bool _isRestoringColumnLayout;

        /// <summary>Press point of an in-progress left-button drag gesture.</summary>
        private Point? _dragStartPoint;

        /// <summary>Type-ahead jump (UI-051) buffer and its idle reset timer.</summary>
        private string _typeAheadBuffer = string.Empty;
        private readonly DispatcherTimer _typeAheadResetTimer = new();

        public SearchResultsDataView()
        {
            InitializeComponent();

            _typeAheadResetTimer.Interval = TimeSpan.FromSeconds(1);
            _typeAheadResetTimer.Tick += (_, _) =>
            {
                _typeAheadBuffer = string.Empty;
                _typeAheadResetTimer.Stop();
            };

            _defaultColumnOrder = ResultsListView.View is GridView defaultGridView
                ? defaultGridView.Columns.ToArray()
                : Array.Empty<GridViewColumn>();

            _columnSortMap = new Dictionary<GridViewColumn, SortBy>
            {
                [ColumnName] = SortBy.Name,
                [ColumnPath] = SortBy.Path,
                [ColumnSize] = SortBy.Size,
                [ColumnDateModified] = SortBy.DateModified,
                [ColumnDateCreated] = SortBy.DateCreated,
                [ColumnExtension] = SortBy.Extension,
                [ColumnTypeName] = SortBy.TypeName,
                [ColumnAttributes] = SortBy.Attributes,
                [ColumnDateAccessed] = SortBy.DateAccessed,
                [ColumnDateRecentlyChanged] = SortBy.DateRecentlyChanged,
                [ColumnDateRun] = SortBy.DateRun,
                [ColumnRunCount] = SortBy.RunCount,
            };

            _columnKeys = new Dictionary<GridViewColumn, string>
            {
                [ColumnName] = "Name",
                [ColumnPath] = "Path",
                [ColumnSize] = "Size",
                [ColumnDateModified] = "DateModified",
                [ColumnDateCreated] = "DateCreated",
                [ColumnExtension] = "Extension",
                [ColumnTypeName] = "TypeName",
                [ColumnAttributes] = "Attributes",
                [ColumnDateAccessed] = "DateAccessed",
                [ColumnDateRecentlyChanged] = "DateRecentlyChanged",
                [ColumnDateRun] = "DateRun",
                [ColumnRunCount] = "RunCount",
            };

            _columnLayoutSaveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(350) };

            ResultsListView.AddHandler(GridViewColumnHeader.ClickEvent, new RoutedEventHandler(OnColumnHeaderClick));
            ResultsListView.SelectionChanged += OnSelectionChanged;
            ResultsListView.PreviewMouseLeftButtonDown += OnResultsListPreviewMouseLeftButtonDown;
            ResultsListView.MouseMove += OnResultsListMouseMove;
            ResultsListView.PreviewMouseLeftButtonUp += OnResultsListPreviewMouseLeftButtonUp;

            _columnVisibility = new Dictionary<GridViewColumn, ColumnVisibilityState>
            {
                [ColumnPath] = new ColumnVisibilityState("Path", savedWidth: ColumnPath.Width),
                [ColumnSize] = new ColumnVisibilityState("Size", savedWidth: ColumnSize.Width),
                [ColumnDateModified] = new ColumnVisibilityState("Date Modified", savedWidth: ColumnDateModified.Width),
                [ColumnDateCreated] = new ColumnVisibilityState("Date Created", savedWidth: ColumnDateCreated.Width),
                [ColumnExtension] = new ColumnVisibilityState("Ext", savedWidth: ColumnExtension.Width),
                [ColumnTypeName] = new ColumnVisibilityState("Type", savedWidth: ColumnTypeName.Width),
                [ColumnAttributes] = new ColumnVisibilityState("Attributes", savedWidth: ColumnAttributes.Width),
                [ColumnDateAccessed] = new ColumnVisibilityState("Date Accessed", savedWidth: ColumnDateAccessed.Width),
                [ColumnDateRecentlyChanged] = new ColumnVisibilityState(
                    "Date Recently Changed",
                    savedWidth: ColumnDateRecentlyChanged.Width
                ),
                [ColumnDateRun] = new ColumnVisibilityState("Date Run", savedWidth: ColumnDateRun.Width),
                [ColumnRunCount] = new ColumnVisibilityState("Run Count", savedWidth: ColumnRunCount.Width),
            };

            foreach (var column in _defaultColumnOrder)
                _defaultColumnWidths[column] = column.Width;

            _detailsView = ResultsListView.View;
            _detailsPanel = ResultsListView.ItemsPanel;
            _detailsItemTemplate = ResultsListView.ItemTemplate;
        }

        /// <summary>The Details (full GridView) presentation, restored after a non-details view.</summary>
        private ViewBase? _detailsView;
        private readonly ItemsPanelTemplate _detailsPanel;
        private readonly DataTemplate? _detailsItemTemplate;

        /// <summary>
        /// View mode only changes presentation: selection, sort state, context menu, drag and edit
        /// gestures all live on the shared ListView and keep working across the swap.
        /// </summary>
        private void ApplyViewMode()
        {
            // Retain the same selector and handlers; only the layout and item template change.
            var mode = ResultViewModeSettings.GetMode(_settings);
            switch (mode)
            {
                case SearchResultsViewMode.Details:
                    ResultsListView.ItemsPanel = _detailsPanel;
                    ResultsListView.ItemTemplate = _detailsItemTemplate;
                    ResultsListView.View = _detailsView;
                    ApplyDynamicPropertyColumns();
                    break;
                case SearchResultsViewMode.List:
                    ResultsListView.View = null;
                    ResultsListView.ItemsPanel = _detailsPanel;
                    ResultsListView.ItemTemplate = (DataTemplate)FindResource("ListItemTemplate");
                    break;
                case SearchResultsViewMode.SmallIcons:
                    ResultsListView.View = null;
                    ResultsListView.ItemTemplate = (DataTemplate)FindResource("SmallIconItemTemplate");
                    ResultsListView.ItemsPanel = (ItemsPanelTemplate)FindResource("SmallIconsItemsPanel");
                    break;
                case SearchResultsViewMode.LargeIcons:
                    ResultsListView.View = null;
                    ResultsListView.ItemTemplate = (DataTemplate)FindResource("LargeIconItemTemplate");
                    ResultsListView.ItemsPanel = (ItemsPanelTemplate)FindResource("LargeIconsItemsPanel");
                    break;
                case SearchResultsViewMode.Thumbnails:
                    ResultsListView.View = null;
                    ResultsListView.ItemTemplate = (DataTemplate)FindResource("ThumbnailTileCellTemplate");
                    ResultsListView.ItemsPanel = (ItemsPanelTemplate)FindResource("ThumbnailItemsPanel");
                    break;
            }

            var usesWrapPanel =
                mode
                is SearchResultsViewMode.SmallIcons
                    or SearchResultsViewMode.LargeIcons
                    or SearchResultsViewMode.Thumbnails;
            ScrollViewer.SetHorizontalScrollBarVisibility(
                ResultsListView,
                usesWrapPanel ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto
            );
            if (ResultsListView.SelectedItem != null)
                ResultsListView.ScrollIntoView(ResultsListView.SelectedItem);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DetachColumnLayoutTracking(flushPending: true);
            var services = WindowServiceContext.GetRequiredProvider(this);
            _session = services.GetRequiredService<SearchSession>();
            _searchState = services.GetRequiredService<SearchState>();
            _commands = services.GetRequiredService<SearchCommands>();
            _shellContextMenu = services.GetRequiredService<ShellContextMenuService>();
            _editOperations = services.GetRequiredService<Search.EditOperationsController>();
            _settings = services.GetRequiredService<ISettings>();
            _controller = services.GetRequiredService<SearchWindowController>();
            DataContext = _session;

            if (ResultsListView.View is GridView gridView)
                gridView.ColumnHeaderContextMenu = BuildHeaderContextMenu();

            _searchState.PropertyChanged -= OnSearchStateChanged;
            _settings.PropertyChanged -= OnSettingsPropertyChanged;
            _searchState.PropertyChanged += OnSearchStateChanged;
            _settings.PropertyChanged += OnSettingsPropertyChanged;
            _focusSelectedItem ??= FocusSelectedItem;
            _registeredOwner = Window.GetWindow(this);
            if (_registeredOwner != null)
                _controller.RegisterResultsList(_registeredOwner, _focusSelectedItem);
            _session.Start();
            ApplyDynamicPropertyColumns();
            RestoreColumnLayoutFromSettings();
            ApplyColumnVisibilityFromSettings();
            AttachColumnLayoutTracking();
            ApplyViewMode();
            ApplyAlternateRowsSetting();
            ApplyHoverHighlightSetting();
            UpdateSortGlyphs();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (_searchState == null || _settings == null)
                return;

            DetachColumnLayoutTracking(flushPending: true);
            if (_focusSelectedItem != null && _registeredOwner != null)
                _controller.UnregisterResultsList(_registeredOwner, _focusSelectedItem);
            _registeredOwner = null;
            _searchState.PropertyChanged -= OnSearchStateChanged;
            _settings.PropertyChanged -= OnSettingsPropertyChanged;
        }

        /// <summary>
        /// Moves the keyboard focus to the next or previous selected row, wrapping around, and
        /// scrolls it into view; the selection itself is left untouched (RESULTS-027).
        /// </summary>
        public void FocusAdjacentSelected(bool forward)
        {
            var indices = new List<int>(ResultsListView.SelectedItems.Count);
            foreach (var item in ResultsListView.SelectedItems)
                indices.Add(ResultsListView.Items.IndexOf(item));

            var index = App.Search.SelectedFocusHop.FindIndex(indices, ResultsListView.SelectedIndex, forward);
            if (index < 0 || index >= ResultsListView.Items.Count)
                return;

            ResultsListView.ScrollIntoView(ResultsListView.Items[index]);
            Dispatcher.BeginInvoke(
                new Action(() =>
                {
                    if (ResultsListView.ItemContainerGenerator.ContainerFromIndex(index) is ListViewItem container)
                        Keyboard.Focus(container);
                }),
                DispatcherPriority.Input
            );
        }

        private void FocusSelectedItem()
        {
            Dispatcher.BeginInvoke(
                new Action(() =>
                {
                    var index = ResultsListView.SelectedIndex;
                    if (
                        index >= 0
                        && ResultsListView.ItemContainerGenerator.ContainerFromIndex(index) is ListViewItem container
                    )
                        Keyboard.Focus(container);
                }),
                DispatcherPriority.Input
            );
        }

        /// <summary>
        /// Frame focus cycling (UI-052): move keyboard focus into the results frame — the selected
        /// row when one exists, otherwise the list itself.
        /// </summary>
        public void FocusResultsFrame()
        {
            if (ResultsListView.Items.Count > 0 && ResultsListView.SelectedIndex >= 0)
            {
                FocusSelectedItem();
                return;
            }

            ResultsListView.Focus();
        }

        /// <summary>
        /// Focus next/previous selected (RESULTS-027): moves keyboard focus (not the selection)
        /// to the neighbouring selected row, wrapping; keeps the multi-selection intact.
        /// </summary>
        private void FocusNeighborSelected(List<int> sortedIndices, bool backwards)
        {
            var current = ResultsListView.SelectedIndex;
            var next = backwards
                ? sortedIndices.LastOrDefault(i => i < current, sortedIndices[^1])
                : sortedIndices.FirstOrDefault(i => i > current, sortedIndices[0]);

            if (
                next == current
                || ResultsListView.ItemContainerGenerator.ContainerFromIndex(next) is not ListViewItem container
            )
                return;

            container.BringIntoView();
            Keyboard.Focus(container);
        }

        private void OnSettingsPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(ISettings.ResultViewMode) or nameof(ISettings.IsThumbnailsView))
                ApplyViewMode();
            if (e.PropertyName is nameof(ISettings.IsAlternateRowColorEnabled))
                ApplyAlternateRowsSetting();
            if (e.PropertyName is nameof(ISettings.IsHighlightRowOnMouseover))
                ApplyHoverHighlightSetting();
            if (e.PropertyName is nameof(ISettings.DynamicPropertyColumns))
                ApplyDynamicPropertyColumns();
        }

        private void ApplyAlternateRowsSetting()
        {
            AlternateRowsActive = _settings.IsAlternateRowColorEnabled;
        }

        private void ApplyHoverHighlightSetting()
        {
            HoverHighlightActive = _settings.IsHighlightRowOnMouseover;
        }

        private void OnSearchStateChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(SearchState.EffectiveSortBy) or nameof(SearchState.EffectiveIsSortDescending))
                UpdateSortGlyphs();
        }

        private readonly Dictionary<GridViewColumn, SortBy> _columnSortMap;

        private void OnColumnHeaderClick(object sender, RoutedEventArgs e)
        {
            // GridViewColumnHeader.Click only fires for the left button; guard anyway so a
            // right-click (the header context menu) can never trigger a sort change.
            if (Mouse.RightButton == MouseButtonState.Pressed)
                return;

            if (e.OriginalSource is not GridViewColumnHeader header || header.Column == null)
                return;

            var dynamicPair = _dynamicColumns.FirstOrDefault(pair => pair.Value == header.Column);
            if (dynamicPair.Value is not null)
            {
                var nextProperty = SortCycle.NextProperty(
                    _searchState.EffectiveSortPropertyId,
                    dynamicPair.Key,
                    _searchState.EffectiveIsSortDescending
                );
                if (nextProperty is { } propertySort)
                    _searchState.SetPropertySort(propertySort.PropertyId, propertySort.Descending);
                else
                    _searchState.ResetSort();
                return;
            }

            if (!_columnSortMap.TryGetValue(header.Column, out var clicked))
                return;

            // Shift-click sets the secondary/tertiary sorts (RESULTS-007); dynamic property
            // columns cannot express a SortBy secondary and stay primary-only.
            if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
            {
                _searchState.ApplySecondarySortShift(clicked);
                return;
            }

            var next = SortCycle.Next(_searchState.EffectiveSortBy, clicked, _searchState.EffectiveIsSortDescending);
            if (next is { } sort)
                _searchState.SetSort(sort.SortBy, sort.Descending);
            else
                _searchState.ResetSort();
        }

        /// <summary>
        /// Builds the right-click context menu shown on the results column headers: one checkable
        /// entry per hideable column plus a "Reset Columns" entry. The Name column is not listed
        /// (Everything does not allow hiding the first column).
        /// </summary>
        private ContextMenu BuildHeaderContextMenu()
        {
            var menu = new ContextMenu();
            foreach (var pair in _columnVisibility)
            {
                var item = new MenuItem
                {
                    Header = pair.Value.ColumnName,
                    IsCheckable = true,
                    Tag = pair.Key,
                };
                item.IsChecked = IsColumnVisible(pair.Key);
                item.Click += OnColumnVisibilityMenuItemClick;
                menu.Items.Add(item);
            }

            var reset = new MenuItem { Header = "Reset Columns" };
            reset.Click += OnResetColumnsClick;
            menu.Items.Add(reset);

            var duplicates = BuildFindDuplicatesMenu();
            if (duplicates is not null)
            {
                menu.Items.Add(new Separator());
                menu.Items.Add(duplicates);
            }

            var searchFor = BuildSearchForMenu();
            if (searchFor is not null)
            {
                menu.Items.Add(new Separator());
                menu.Items.Add(searchFor);
            }

            if (_dynamicColumns.Count > 0)
            {
                menu.Items.Add(new Separator());
                foreach (var pair in _dynamicColumns)
                {
                    var remove = new MenuItem
                    {
                        Header = string.Format("Remove {0}", pair.Value.Header),
                        Tag = pair.Value,
                    };
                    remove.Click += OnRemoveDynamicColumnClick;
                    menu.Items.Add(remove);
                }
            }

            menu.Items.Add(new Separator());
            var addProperty = new MenuItem { Header = "Add Property Column..." };
            addProperty.Click += OnAddPropertyColumnClick;
            menu.Items.Add(addProperty);
            return menu;
        }

        private void OnColumnVisibilityMenuItemClick(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem item || item.Tag is not GridViewColumn column)
                return;
            if (!_columnVisibility.TryGetValue(column, out var state))
                return;

            var visible = !IsColumnVisible(column);
            SetColumnVisible(column, visible);
            column.Width = state.SetVisible(visible, column.Width);
        }

        private void OnResetColumnsClick(object sender, RoutedEventArgs e)
        {
            var wasRestoring = _isRestoringColumnLayout;
            _isRestoringColumnLayout = true;
            try
            {
                RestoreDefaultColumnOrder();
                foreach (var column in _defaultColumnOrder)
                {
                    if (_columnVisibility.TryGetValue(column, out var state))
                    {
                        SetColumnVisible(column, true);
                        column.Width = state.ResetTo(_defaultColumnWidths[column]);
                    }
                    else
                    {
                        column.Width = _defaultColumnWidths[column];
                    }
                }

                RefreshHeaderContextMenuCheckedStates();
            }
            finally
            {
                _isRestoringColumnLayout = wasRestoring;
            }

            if (!wasRestoring)
                ScheduleColumnLayoutSave();
        }

        private void RestoreDefaultColumnOrder()
        {
            if (_detailsView is not GridView gridView)
                return;

            var currentColumns = gridView.Columns.ToArray();
            var defaultColumns = new HashSet<GridViewColumn>(_defaultColumnOrder);
            var restoredColumns = _defaultColumnOrder
                .Where(currentColumns.Contains)
                .Concat(currentColumns.Where(column => !defaultColumns.Contains(column)))
                .ToArray();

            for (var targetIndex = 0; targetIndex < restoredColumns.Length; targetIndex++)
            {
                var currentIndex = gridView.Columns.IndexOf(restoredColumns[targetIndex]);
                if (currentIndex >= 0 && currentIndex != targetIndex)
                    gridView.Columns.Move(currentIndex, targetIndex);
            }
        }

        /// <summary>
        /// Syncs the dynamic property columns (PROPERTY-012) with the persisted id list:
        /// removes columns whose id is no longer enabled and creates missing ones, then
        /// rebuilds the header context menu. Idempotent; safe on every settings change.
        /// </summary>
        private void ApplyDynamicPropertyColumns()
        {
            if (_settings == null)
                return;

            var enabledIds = DynamicPropertyColumnState.Parse(_settings.DynamicPropertyColumns);
            var enabledSet = new HashSet<uint>(enabledIds);

            if (ResultsListView.View is GridView gridView)
            {
                foreach (var id in _dynamicColumns.Keys.Where(id => !enabledSet.Contains(id)).ToList())
                {
                    if (_dynamicColumns.Remove(id, out var removed))
                    {
                        gridView.Columns.Remove(removed);
                        _columnKeys.Remove(removed);
                    }
                }

                foreach (var id in enabledIds.Where(id => !_dynamicColumns.ContainsKey(id)))
                    AddDynamicPropertyColumn(gridView, id);
            }

            RebuildHeaderContextMenu();
        }

        private void AddDynamicPropertyColumn(GridView gridView, uint propertyId)
        {
            // Display name from the generated built-in catalogue; ids outside it
            // (property-system ids) fall back to a numbered header. The SDK default-
            // width value is not trusted as a pixel width; columns start at 120 and
            // are user-resizable, with the width persisted through the shared
            // column-layout settings.
            var seed = EverythingBuiltInProperties.ById(propertyId);
            var header = seed?.DisplayName ?? string.Format("Property {0}", propertyId);

            var textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
            var cellBinding = new MultiBinding
            {
                Converter = DynamicPropertyTextConverter.Instance,
                ConverterParameter = propertyId,
            };
            cellBinding.Bindings.Add(new Binding("."));
            textBlockFactory.SetBinding(TextBlock.TextProperty, cellBinding);
            textBlockFactory.SetValue(TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis);
            textBlockFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(0, 0, 6, 0));

            var column = new GridViewColumn
            {
                Header = header,
                Width = 120,
                CellTemplate = new DataTemplate { VisualTree = textBlockFactory },
            };

            gridView.Columns.Add(column);
            _dynamicColumns[propertyId] = column;
            _columnKeys[column] = DynamicPropertyColumnState.ColumnKey(propertyId);
        }

        private void OnRemoveDynamicColumnClick(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem item || item.Tag is not GridViewColumn column)
                return;

            var pair = _dynamicColumns.FirstOrDefault(p => p.Value == column);
            if (pair.Value == null)
                return;

            _settings.DynamicPropertyColumns = DynamicPropertyColumnState.Remove(
                _settings.DynamicPropertyColumns,
                pair.Key
            );
            ApplyDynamicPropertyColumns();
            ScheduleColumnLayoutSave();
        }

        private void OnAddPropertyColumnClick(object sender, RoutedEventArgs e)
        {
            var owner = Window.GetWindow(this);
            var enabledIds = DynamicPropertyColumnState.Parse(_settings.DynamicPropertyColumns);
            var dialog = new PropertyPickerDialog(enabledIds) { Owner = owner };
            if (dialog.ShowDialog() != true)
                return;

            var merged = DynamicPropertyColumnState.Merge(_settings.DynamicPropertyColumns, dialog.SelectedIds);
            if (string.Equals(_settings.DynamicPropertyColumns, merged, StringComparison.Ordinal))
                return;

            _settings.DynamicPropertyColumns = merged;
            ApplyDynamicPropertyColumns();
            ScheduleColumnLayoutSave();
        }

        /// <summary>
        /// Search For submenu (SEARCH-063): one entry per current column that starts a
        /// search restricted to that column's property, omitted entirely when none do.
        /// </summary>
        private MenuItem? BuildSearchForMenu()
        {
            if (ResultsListView.View is not GridView gridView)
                return null;

            var searchFor = new MenuItem { Header = "Search For" };
            foreach (var column in gridView.Columns)
            {
                if (!_columnKeys.TryGetValue(column, out var key))
                    continue;
                if (ColumnPropertySearchResolver.TryBuildPropertySearchTerm(key) is null)
                    continue;

                var item = new MenuItem { Header = column.Header?.ToString() ?? key, Tag = column };
                item.Click += OnSearchForPropertyClick;
                searchFor.Items.Add(item);
            }

            return searchFor.Items.Count > 0 ? searchFor : null;
        }

        private void OnSearchForPropertyClick(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem item || item.Tag is not GridViewColumn column)
                return;
            if (_searchState == null || !_columnKeys.TryGetValue(column, out var key))
                return;
            if (ColumnPropertySearchResolver.TryBuildPropertySearchTerm(key) is not { } searchTerm)
                return;

            _searchState.SearchTerm = searchTerm;
        }

        /// <summary>
        /// Find Duplicates submenu (SEARCH-052): one entry per current column that
        /// resolves to a dupe:&lt;property&gt; search, omitted entirely when none do.
        /// </summary>
        private MenuItem? BuildFindDuplicatesMenu()
        {
            if (ResultsListView.View is not GridView gridView)
                return null;

            var duplicates = new MenuItem { Header = "Find Duplicates" };
            foreach (var column in gridView.Columns)
            {
                if (!_columnKeys.TryGetValue(column, out var key))
                    continue;
                if (ColumnPropertySearchResolver.TryBuildDuplicatesTerm(key) is null)
                    continue;

                var item = new MenuItem { Header = column.Header?.ToString() ?? key, Tag = column };
                item.Click += OnFindDuplicatesClick;
                duplicates.Items.Add(item);
            }

            return duplicates.Items.Count > 0 ? duplicates : null;
        }

        private void OnFindDuplicatesClick(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem item || item.Tag is not GridViewColumn column)
                return;
            if (_searchState == null || !_columnKeys.TryGetValue(column, out var key))
                return;
            if (ColumnPropertySearchResolver.TryBuildDuplicatesTerm(key) is not { } searchTerm)
                return;

            _searchState.SearchTerm = searchTerm;
        }

        private void RebuildHeaderContextMenu()
        {
            if (ResultsListView.View is GridView gridView)
                gridView.ColumnHeaderContextMenu = BuildHeaderContextMenu();
        }

        private void RefreshHeaderContextMenuCheckedStates()
        {
            if (ResultsListView.View is not GridView gridView || gridView.ColumnHeaderContextMenu == null)
                return;

            foreach (var item in gridView.ColumnHeaderContextMenu.Items.OfType<MenuItem>())
            {
                if (item.Tag is GridViewColumn column)
                    item.IsChecked = IsColumnVisible(column);
            }
        }

        private void ApplyColumnVisibilityFromSettings()
        {
            foreach (var pair in _columnVisibility)
            {
                var width = pair.Key.Width;
                if (!ColumnLayoutPersistence.IsValidWidth(width))
                {
                    width = ColumnLayoutPersistence.IsValidWidth(pair.Value.SavedWidth)
                        ? pair.Value.SavedWidth
                        : _defaultColumnWidths[pair.Key];
                }

                pair.Value.ResetTo(width);
                pair.Key.Width = width;
                var visible = IsColumnVisible(pair.Key);
                pair.Key.Width = pair.Value.SetVisible(visible, pair.Key.Width);
            }
        }

        private void RestoreColumnLayoutFromSettings()
        {
            if (_detailsView is not GridView gridView)
                return;

            _isRestoringColumnLayout = true;
            try
            {
                var currentColumns = gridView.Columns.ToArray();
                var knownColumns = currentColumns.Where(_columnKeys.ContainsKey).ToArray();
                var knownKeys = knownColumns.Select(column => _columnKeys[column]).ToArray();
                var restoredKeys = ColumnLayoutPersistence.RestoreOrder(knownKeys, _settings.ResultColumnOrder);
                var columnsByKey = knownColumns.ToDictionary(
                    column => _columnKeys[column],
                    column => column,
                    StringComparer.Ordinal
                );
                var restoredColumns = restoredKeys
                    .Select(key => columnsByKey[key])
                    .Concat(currentColumns.Where(column => !_columnKeys.ContainsKey(column)))
                    .ToArray();

                for (var targetIndex = 0; targetIndex < restoredColumns.Length; targetIndex++)
                {
                    var currentIndex = gridView.Columns.IndexOf(restoredColumns[targetIndex]);
                    if (currentIndex >= 0 && currentIndex != targetIndex)
                        gridView.Columns.Move(currentIndex, targetIndex);
                }

                var widths = ColumnLayoutPersistence.ParseWidths(_settings.ResultColumnWidths, knownKeys);
                foreach (var column in gridView.Columns)
                {
                    if (_columnKeys.TryGetValue(column, out var key) && widths.TryGetValue(key, out var width))
                        column.Width = width;
                }
            }
            finally
            {
                _isRestoringColumnLayout = false;
            }
        }

        private void AttachColumnLayoutTracking()
        {
            if (_detailsView is not GridView gridView)
                return;

            _trackedGridView = gridView;
            _trackedGridView.Columns.CollectionChanged += OnGridViewColumnsChanged;
            _columnLayoutSaveTimer.Tick += OnColumnLayoutSaveTimerTick;
            RefreshTrackedColumnWidthSubscriptions();
        }

        private void DetachColumnLayoutTracking(bool flushPending)
        {
            var hasPendingSave = _columnLayoutSaveTimer.IsEnabled;
            _columnLayoutSaveTimer.Stop();
            if (flushPending && hasPendingSave)
                PersistColumnLayout();

            if (_trackedGridView != null)
                _trackedGridView.Columns.CollectionChanged -= OnGridViewColumnsChanged;

            if (_columnWidthDescriptor != null)
            {
                foreach (var column in _trackedColumnWidths)
                    _columnWidthDescriptor.RemoveValueChanged(column, OnColumnWidthChanged);
            }
            _trackedColumnWidths.Clear();
            _trackedGridView = null;
            _columnLayoutSaveTimer.Tick -= OnColumnLayoutSaveTimerTick;
        }

        private void RefreshTrackedColumnWidthSubscriptions()
        {
            if (_columnWidthDescriptor == null)
                return;

            foreach (var column in _trackedColumnWidths)
                _columnWidthDescriptor.RemoveValueChanged(column, OnColumnWidthChanged);
            _trackedColumnWidths.Clear();

            if (_trackedGridView == null)
                return;

            foreach (var column in _trackedGridView.Columns)
            {
                _columnWidthDescriptor.AddValueChanged(column, OnColumnWidthChanged);
                _trackedColumnWidths.Add(column);
            }
        }

        private void OnGridViewColumnsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            RefreshTrackedColumnWidthSubscriptions();
            ScheduleColumnLayoutSave();
        }

        private void OnColumnWidthChanged(object? sender, EventArgs e)
        {
            ScheduleColumnLayoutSave();
        }

        private void ScheduleColumnLayoutSave()
        {
            if (_isRestoringColumnLayout || _trackedGridView == null)
                return;

            _columnLayoutSaveTimer.Stop();
            _columnLayoutSaveTimer.Start();
        }

        private void OnColumnLayoutSaveTimerTick(object? sender, EventArgs e)
        {
            _columnLayoutSaveTimer.Stop();
            PersistColumnLayout();
        }

        private void PersistColumnLayout()
        {
            if (_isRestoringColumnLayout || _trackedGridView == null)
                return;

            var orderedKeys = _trackedGridView
                .Columns.Where(_columnKeys.ContainsKey)
                .Select(column => _columnKeys[column]);
            var widths = new List<KeyValuePair<string, double>>();
            foreach (var column in _trackedGridView.Columns)
            {
                if (!_columnKeys.TryGetValue(column, out var key))
                    continue;

                var width = column.Width;
                if (_columnVisibility.TryGetValue(column, out var state))
                {
                    if (!IsColumnVisible(column))
                        width = state.SavedWidth;
                    else if (
                        !ColumnLayoutPersistence.IsValidWidth(width)
                        && ColumnLayoutPersistence.IsValidWidth(state.SavedWidth)
                    )
                        width = state.SavedWidth;
                }

                widths.Add(new KeyValuePair<string, double>(key, width));
            }

            var orderValue = ColumnLayoutPersistence.SerializeOrder(orderedKeys);
            var widthsValue = ColumnLayoutPersistence.SerializeWidths(widths);
            if (!string.Equals(_settings.ResultColumnOrder, orderValue, StringComparison.Ordinal))
                _settings.ResultColumnOrder = orderValue;
            if (!string.Equals(_settings.ResultColumnWidths, widthsValue, StringComparison.Ordinal))
                _settings.ResultColumnWidths = widthsValue;
        }

        private bool IsColumnVisible(GridViewColumn column)
        {
            if (column == ColumnPath)
                return _settings.IsPathColumnVisible;
            if (column == ColumnSize)
                return _settings.IsSizeColumnVisible;
            if (column == ColumnDateModified)
                return _settings.IsDateModifiedColumnVisible;
            if (column == ColumnDateCreated)
                return _settings.IsDateCreatedColumnVisible;
            if (column == ColumnExtension)
                return _settings.IsExtensionColumnVisible;
            if (column == ColumnTypeName)
                return _settings.IsTypeNameColumnVisible;
            if (column == ColumnAttributes)
                return _settings.IsAttributesColumnVisible;
            if (column == ColumnDateAccessed)
                return _settings.IsDateAccessedColumnVisible;
            if (column == ColumnDateRecentlyChanged)
                return _settings.IsDateRecentlyChangedColumnVisible;
            if (column == ColumnDateRun)
                return _settings.IsDateRunColumnVisible;
            if (column == ColumnRunCount)
                return _settings.IsRunCountColumnVisible;
            return true;
        }

        private void SetColumnVisible(GridViewColumn column, bool value)
        {
            if (column == ColumnPath)
                _settings.IsPathColumnVisible = value;
            else if (column == ColumnSize)
                _settings.IsSizeColumnVisible = value;
            else if (column == ColumnDateModified)
                _settings.IsDateModifiedColumnVisible = value;
            else if (column == ColumnDateCreated)
                _settings.IsDateCreatedColumnVisible = value;
            else if (column == ColumnExtension)
                _settings.IsExtensionColumnVisible = value;
            else if (column == ColumnTypeName)
                _settings.IsTypeNameColumnVisible = value;
            else if (column == ColumnAttributes)
                _settings.IsAttributesColumnVisible = value;
            else if (column == ColumnDateAccessed)
                _settings.IsDateAccessedColumnVisible = value;
            else if (column == ColumnDateRecentlyChanged)
                _settings.IsDateRecentlyChangedColumnVisible = value;
            else if (column == ColumnDateRun)
                _settings.IsDateRunColumnVisible = value;
            else if (column == ColumnRunCount)
                _settings.IsRunCountColumnVisible = value;
        }

        private void UpdateSortGlyphs()
        {
            foreach (var pair in _columnSortMap)
            {
                var column = pair.Key;
                var sortBy = pair.Value;
                if (column.Header is not string header)
                    continue;

                var baseHeader = header.TrimEnd(' ', '▲', '▼');
                // Dynamic property sorts (PROPERTY-014) carry no built-in glyph; any glyph
                // left from a previous built-in sort is stripped while they are active.
                column.Header =
                    _searchState.EffectiveSortPropertyId is null && sortBy == _searchState.EffectiveSortBy
                        ? baseHeader + (_searchState.EffectiveIsSortDescending ? " ▼" : " ▲")
                        : baseHeader;
            }
        }

        /// <summary>Raised after any selection change so hosts can show selection summaries.</summary>
        public event EventHandler? SelectionSummaryChanged;

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ResultsListView.SelectedItem != null)
                ResultsListView.ScrollIntoView(ResultsListView.SelectedItem);

            SelectionSummaryChanged?.Invoke(this, EventArgs.Empty);
        }

        private void OnListDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ExecuteResultClick(SelectedResult, e.OriginalSource as DependencyObject, isDoubleClickEvent: true);
        }

        private void OnResultsListPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_dragStartPoint is null)
                return;

            _dragStartPoint = null;
            // The second click of a double-click must not open the item a second time.
            if (_settings == null || _settings.IsDoubleClickToOpen || e.ClickCount != 1)
                return;

            var item = FindListViewItem(e.OriginalSource as DependencyObject);
            if (item?.DataContext is not SearchResult result)
                return;

            ExecuteResultClick(result, e.OriginalSource as DependencyObject, isDoubleClickEvent: false);
        }

        private void ExecuteResultClick(SearchResult? result, DependencyObject? source, bool isDoubleClickEvent)
        {
            if (result == null || _settings == null)
                return;

            var modifiers = Keyboard.Modifiers;
            var action = App.Search.ResultClickPolicy.ResolveClickAction(
                isDoubleClickToOpen: _settings.IsDoubleClickToOpen,
                isDoubleClickEvent: isDoubleClickEvent,
                isPathColumn: IsPathColumnCell(source),
                altHeld: modifiers == ModifierKeys.Alt,
                ctrlHeld: modifiers == ModifierKeys.Control,
                shiftHeld: modifiers == ModifierKeys.Shift
            );

            switch (action)
            {
                case App.Search.ResultOpenAction.ShowProperties:
                    _commands.ShowSelectedProperties(result);
                    break;
                case App.Search.ResultOpenAction.OpenPath:
                    _commands.OpenSelectedPath(result);
                    break;
                case App.Search.ResultOpenAction.ShowInEverything:
                    _commands.ShowSelectedInEverything(result);
                    break;
                case App.Search.ResultOpenAction.Open:
                    _commands.OpenSelected(result);
                    break;
            }
        }

        private static bool IsPathColumnCell(DependencyObject? source)
        {
            while (source != null)
            {
                if (source is TextBlock { Tag: "PathColumn" })
                    return true;

                source = source is System.Windows.Media.Visual visual
                    ? System.Windows.Media.VisualTreeHelper.GetParent(visual)
                    : null;
            }

            return false;
        }

        private void OnListKeyDown(object sender, KeyEventArgs e)
        {
            // Focus next and previous selected (RESULTS-027): F4 / Shift+F4 hop between the selected rows.
            if (e.Key == Key.F4)
            {
                FocusAdjacentSelected(forward: Keyboard.Modifiers != ModifierKeys.Shift);
                e.Handled = true;
                return;
            }

            if (IsContextMenuKey(e) && Keyboard.Modifiers is ModifierKeys.None or ModifierKeys.Shift)
            {
                ShowShellContextMenuAtSelectedResult();
                e.Handled = true;
                return;
            }

            if (TryHandleEditGesture(e))
                return;

            if (TryHandleTypeAhead(e))
                return;

            // Focus next/previous selected (RESULTS-027): with multiple rows selected, Tab walks
            // the selected items; the filter cycle keeps working for single/no selection.
            if (e.Key == Key.Tab && Keyboard.Modifiers is ModifierKeys.None or ModifierKeys.Shift)
            {
                var indices = ResultsListView
                    .SelectedItems.Cast<object>()
                    .Select(item => ResultsListView.Items.IndexOf(item))
                    .OrderBy(i => i)
                    .ToList();
                if (indices.Count > 1)
                {
                    FocusNeighborSelected(indices, backwards: Keyboard.Modifiers == ModifierKeys.Shift);
                    e.Handled = true;
                    return;
                }
            }

            // ListView's spatial navigation understands the wrap panel and extended selection.
            // The shared search-box commands move by one result, which is wrong for grid rows.
            var isGridView =
                ResultViewModeSettings.GetMode(_settings)
                is SearchResultsViewMode.SmallIcons
                    or SearchResultsViewMode.LargeIcons
                    or SearchResultsViewMode.Thumbnails;
            if (
                isGridView
                && e.Key
                    is Key.Up
                        or Key.Down
                        or Key.Left
                        or Key.Right
                        or Key.PageUp
                        or Key.PageDown
                        or Key.Home
                        or Key.End
            )
                return;

            if (_commands.TranslateResultsGesture(e.Key, e.SystemKey, Keyboard.Modifiers, fromSearchBox: false))
                e.Handled = true;
        }

        /// <summary>
        /// Handles the Edit-menu gestures (Everything semantics): Ctrl+X cut, Ctrl+C copy files,
        /// Ctrl+V paste, Delete recycle-delete, F2 rename, Ctrl+Shift+C copy full name and path.
        /// Skipped when a text box has keyboard focus so text editing keeps its native behaviour
        /// (F2, like Cut/Copy/Paste, acts on files and is blocked while a text box is focused).
        /// </summary>
        public bool TryHandleEditGesture(KeyEventArgs e)
        {
            var action = EditOperationPlanner.MapGesture(e.Key, Keyboard.Modifiers);
            if (action == EditFileAction.None)
                return false;

            // Ctrl+X/C/V and Delete keep their native text-editing behaviour while a text box
            // (the search box) has focus; the Ctrl+Shift+ C/N/P text-copy gestures are not
            // text-editing gestures.
            if (
                action is not (EditFileAction.CopyFullPath or EditFileAction.CopyName or EditFileAction.CopyPath)
                && Keyboard.FocusedElement is System.Windows.Controls.Primitives.TextBoxBase
            )
                return false;

            var selection = GetSelectedResults();
            switch (action)
            {
                case EditFileAction.SelectAll:
                    ResultsListView.SelectAll();
                    break;
                case EditFileAction.Cut:
                    _editOperations.Cut(selection);
                    break;
                case EditFileAction.Copy:
                    _editOperations.Copy(selection);
                    break;
                case EditFileAction.Paste:
                    _editOperations.Paste(selection);
                    break;
                case EditFileAction.Rename:
                    _editOperations.Rename(selection, Window.GetWindow(this));
                    break;
                case EditFileAction.Delete:
                    _editOperations.Delete(selection);
                    break;
                case EditFileAction.DeletePermanent:
                    _editOperations.DeletePermanently(selection);
                    break;
                case EditFileAction.CopyFullPath:
                    _commands.CopySelectedPath();
                    break;
                case EditFileAction.CopyPath:
                    _editOperations.CopyPaths(selection);
                    break;
                case EditFileAction.CopyName:
                    _editOperations.CopyNames(selection);
                    break;
            }

            e.Handled = true;
            return true;
        }

        /// <summary>Select All (RESULTS-016): selects every loaded result in the details view.</summary>
        public void SelectAllResults() => ResultsListView.SelectAll();

        /// <summary>
        /// Invert selection (RESULTS-018): toggles selection for every materialized item, capped
        /// like Find and Select so a huge result set is not fully forced through the collection.
        /// </summary>
        public void InvertSelection()
        {
            const int MaxMaterializedItems = 10000;
            var count = Math.Min(ResultsListView.Items.Count, MaxMaterializedItems);
            for (var i = 0; i < count; i++)
            {
                if (ResultsListView.Items[i] is not object item)
                    continue;

                if (ResultsListView.SelectedItems.Contains(item))
                    ResultsListView.SelectedItems.Remove(item);
                else
                    ResultsListView.SelectedItems.Add(item);
            }
        }

        /// <summary>
        /// Select special result (RESULTS-018): top, bottom, most-run, last-run or random. Most-run
        /// and last-run look at the first 10,000 results only, capped like Find and Select so a
        /// huge result set is not fully forced through the collection.
        /// </summary>
        public void SelectSpecialResult(App.Search.SpecialResultKind kind)
        {
            var count = ResultsListView.Items.Count;
            if (count <= 0)
                return;

            IReadOnlyList<App.Search.SpecialResultCandidate> scanned = kind
                is App.Search.SpecialResultKind.MostRun
                    or App.Search.SpecialResultKind.LastRun
                ? ScanSpecialResultCandidates()
                : Array.Empty<App.Search.SpecialResultCandidate>();

            var index = App.Search.SpecialResultSelector.Pick(kind, count, scanned);
            if (index >= 0)
                SelectResultAt(index);
        }

        private List<App.Search.SpecialResultCandidate> ScanSpecialResultCandidates()
        {
            const int MaxScannedResults = 10000;
            var count = Math.Min(ResultsListView.Items.Count, MaxScannedResults);
            var candidates = new List<App.Search.SpecialResultCandidate>(count);
            for (var i = 0; i < count; i++)
            {
                if (ResultsListView.Items[i] is SearchResult result)
                    candidates.Add(new App.Search.SpecialResultCandidate(i, result.RunCount ?? 0, result.DateRun));
            }

            return candidates;
        }

        private static bool IsTypeAheadKey(Key key) =>
            key is (>= Key.A and <= Key.Z) or (>= Key.D0 and <= Key.D9) or Key.Space;

        /// <summary>
        /// Jump to item by typing (UI-051): printable keys accumulate into a buffer that resets
        /// after one idle second; the first name matching the buffer prefix (searched forward
        /// from the selection and wrapped) becomes the selection. Names are capped like Find
        /// and Select so a huge result set is not fully materialized per keystroke.
        /// </summary>
        private bool TryHandleTypeAhead(KeyEventArgs e)
        {
            if (!IsTypeAheadKey(e.Key))
                return false;
            if (Keyboard.Modifiers is not (ModifierKeys.None or ModifierKeys.Shift))
                return false;

            var ch = e.Key switch
            {
                >= Key.D0 and <= Key.D9 => (char)('0' + (e.Key - Key.D0)),
                Key.Space => ' ',
                _ => (char)('a' + (e.Key - Key.A)),
            };

            _typeAheadBuffer += ch;
            _typeAheadResetTimer.Stop();
            _typeAheadResetTimer.Start();

            const int MaxMaterializedNames = 10000;
            var count = Math.Min(_session.TotalCount, Math.Min(ResultsListView.Items.Count, MaxMaterializedNames));
            var names = new List<string>(count);
            for (var i = 0; i < count; i++)
                names.Add(ResultsListView.Items[i] is SearchResult result ? result.FileName : string.Empty);

            var index = App.Search.TypeAheadResolver.FindIndex(names, _typeAheadBuffer, ResultsListView.SelectedIndex);
            if (index >= 0)
                SelectResultAt(index);
            return true;
        }

        /// <summary>Find and Select (RESULTS-017): selects and scrolls to one result by index.</summary>
        public void SelectResultAt(int index)
        {
            if (index < 0 || index >= ResultsListView.Items.Count)
                return;

            ResultsListView.SelectedIndex = index;
            if (ResultsListView.ItemContainerGenerator.ContainerFromIndex(index) is ListViewItem container)
                container.BringIntoView();
            else
                ResultsListView.ScrollIntoView(ResultsListView.Items[index]);
            FocusSelectedItem();
        }

        /// <summary>
        /// Records the press point so a subsequent move beyond the drag thresholds can start a
        /// file drag of the selected results. Drags are never started from a press on the column
        /// headers or on empty space below the rows.
        /// </summary>
        private void OnResultsListPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _dragStartPoint = null;

            if (IsColumnHeader(e.OriginalSource as DependencyObject))
                return;

            var item = FindListViewItem(e.OriginalSource as DependencyObject);
            if (item == null)
                return;

            _dragStartPoint = e.GetPosition(ResultsListView);
        }

        private void OnResultsListMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed)
            {
                _dragStartPoint = null;
                // Single-click mode (RESULTS-014): hovering over a row selects it.
                if (_settings is { IsDoubleClickToOpen: false })
                {
                    var hovered = FindListViewItem(e.OriginalSource as DependencyObject);
                    if (
                        hovered?.DataContext is SearchResult hoveredResult
                        && !ReferenceEquals(ResultsListView.SelectedItem, hoveredResult)
                    )
                        ResultsListView.SelectedItem = hoveredResult;
                }
                return;
            }

            if (_dragStartPoint is not Point start || ResultsListView.SelectedItems.Count == 0)
                return;

            var current = e.GetPosition(ResultsListView);
            if (
                !DragSelectionBuilder.ShouldStartDrag(
                    start.X,
                    start.Y,
                    current.X,
                    current.Y,
                    SystemParameters.MinimumHorizontalDragDistance,
                    SystemParameters.MinimumVerticalDragDistance
                )
            )
                return;

            var paths = DragSelectionBuilder.BuildFilePaths(SelectedResults());
            if (paths.Length == 0)
                return;

            _dragStartPoint = null;

            var data = new DataObject(DataFormats.FileDrop, paths);
            data.SetData(DataFormats.Text, paths[0]);
            DragDrop.DoDragDrop(ResultsListView, data, DragDropEffects.All);
        }

        private static bool IsColumnHeader(DependencyObject? source)
        {
            while (source != null && source is not ListView)
            {
                if (source is GridViewColumnHeader)
                    return true;
                source = source is Visual ? VisualTreeHelper.GetParent(source) : LogicalTreeHelper.GetParent(source);
            }

            return false;
        }

        private void OnListRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (Keyboard.Modifiers != ModifierKeys.None)
                return;

            var item = FindListViewItem(e.OriginalSource as DependencyObject);
            if (item == null)
                return;

            var clicked = ResultsListView.ItemContainerGenerator.ItemFromContainer(item) as SearchResult;
            var clickedIsSelected = clicked != null && ResultsListView.SelectedItems.Contains(clicked);
            if (
                ShellContextMenuSelection.ShouldReselectOnRightClick(
                    clickedIsSelected,
                    ResultsListView.SelectedItems.Count
                )
            )
            {
                ResultsListView.UnselectAll();
                if (clicked != null)
                    ResultsListView.SelectedItems.Add(clicked);
            }

            var screenPoint = ResultsListView.PointToScreen(e.GetPosition(ResultsListView));
            ShowShellContextMenu(screenPoint);
            e.Handled = true;
        }

        private static bool IsContextMenuKey(KeyEventArgs e) =>
            e.Key == Key.Apps || (e.Key == Key.System && e.SystemKey == Key.F10);

        private void ShowShellContextMenuAtSelectedResult()
        {
            if (ResultsListView.SelectedItem == null)
                return;

            if (
                ResultsListView.ItemContainerGenerator.ContainerFromItem(ResultsListView.SelectedItem)
                is FrameworkElement container
            )
            {
                var center = new Point(container.ActualWidth / 2, container.ActualHeight / 2);
                ShowShellContextMenu(container.PointToScreen(center));
            }
        }

        private void ShowShellContextMenu(Point screenPoint)
        {
            var paths = ShellContextMenuSelection.BuildPathList(SelectedResults());
            if (paths.Count == 0)
                return;

            var window = Window.GetWindow(this);
            var handle = window == null ? IntPtr.Zero : new WindowInteropHelper(window).Handle;
            _shellContextMenu.ShowMenu(handle, paths, (int)screenPoint.X, (int)screenPoint.Y);
        }

        private IEnumerable<SearchResult?> SelectedResults()
        {
            foreach (var item in ResultsListView.SelectedItems)
                yield return item as SearchResult;
        }

        /// <summary>The currently selected results, for the Edit-menu operations.</summary>
        public IReadOnlyList<SearchResult?> GetSelectedResults()
        {
            var results = new List<SearchResult?>(ResultsListView.SelectedItems.Count);
            foreach (var item in ResultsListView.SelectedItems)
                results.Add(item as SearchResult);
            return results;
        }

        private static ListViewItem? FindListViewItem(DependencyObject? source)
        {
            while (source != null && source is not ListViewItem)
                source = source is Visual ? VisualTreeHelper.GetParent(source) : LogicalTreeHelper.GetParent(source);
            return source as ListViewItem;
        }
    }
}
