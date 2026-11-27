using System;
using System.Collections.Generic;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Search;

namespace EverythingToolbar.App.Search
{
    public sealed partial class SearchState : ObservableObject, IDisposable
    {
        [ObservableProperty]
        private string _searchTerm = "";

        private SortBy? _localSortBy;
        private bool? _localSortDescending;

        // Sort by a dynamic property column (PROPERTY-014): a raw Everything property id
        // that overrides the SortBy enum on the SDK3 pipe client. Mutually exclusive with
        // _localSortBy: SetSort and SetPropertySort clear each other, ResetSort clears both.
        private uint? _localSortPropertyId;
        public SortBy SortBy => _localSortBy ?? (SortBy)_settings.SortBy;
        public SortBy EffectiveSortBy => _useSettingsSortKey ? SortBy : Filter.SortBy ?? SortBy;
        public uint? EffectiveSortPropertyId => _localSortPropertyId;
        public bool SupportsSortOrderOptions => _everythingClient.SupportsSortOrderOptions;
        public bool SupportsPropertySort => _everythingClient.SupportsPropertySort;
        public bool IsSortDescending => _localSortDescending ?? _settings.IsSortDescending;
        public bool EffectiveIsSortDescending =>
            _localSortPropertyId is not null ? (_localSortDescending ?? false)
            : _useSettingsSortDirection ? IsSortDescending
            : Filter.SortBy is not null ? Filter.SortDescending
            : IsSortDescending;

        // Per-tab match flags: SearchState owns these (carried through tab snapshots). The
        // settings ini keeps defaults read at construction. Search controls update this state;
        // a settings change updates only its corresponding flag. Setters never write back to
        // settings, so toggles and tab switches
        // (RestoreSnapshot) stay side-effect-free with respect to the persisted ini.
        // Sort order options (RESULTS-008): mirrored from settings, rebuilds the search
        // when the Sort By menu writes a new value into the ini-backed proxy.
        [ObservableProperty]
        private bool _isSortMixFilesAndFolders;

        [ObservableProperty]
        private int _sortFoldersFirst;

        private bool _isMatchCase;
        private bool _isMatchPath;
        private bool _isMatchWholeWord;
        private bool _isMatchDiacritics;
        private bool _isMatchPrefix;
        private bool _isMatchSuffix;
        private bool _isIgnorePunctuation;
        private bool _isIgnoreWhitespace;
        private bool _isRegExEnabled;
        private bool _isHideResultOmissions;

        public bool IsMatchCase
        {
            get => _isMatchCase;
            set => SetProperty(ref _isMatchCase, value);
        }

        public bool IsMatchPath
        {
            get => _isMatchPath;
            set => SetProperty(ref _isMatchPath, value);
        }

        public bool IsMatchWholeWord
        {
            get => _isMatchWholeWord;
            set => SetProperty(ref _isMatchWholeWord, value);
        }

        public bool IsMatchDiacritics
        {
            get => _isMatchDiacritics;
            set => SetProperty(ref _isMatchDiacritics, value);
        }

        public bool IsMatchPrefix
        {
            get => _isMatchPrefix;
            set => SetProperty(ref _isMatchPrefix, value);
        }

        public bool IsMatchSuffix
        {
            get => _isMatchSuffix;
            set => SetProperty(ref _isMatchSuffix, value);
        }

        public bool IsIgnorePunctuation
        {
            get => _isIgnorePunctuation;
            set => SetProperty(ref _isIgnorePunctuation, value);
        }

        public bool IsIgnoreWhitespace
        {
            get => _isIgnoreWhitespace;
            set => SetProperty(ref _isIgnoreWhitespace, value);
        }

        public bool IsRegExEnabled
        {
            get => _isRegExEnabled;
            set => SetProperty(ref _isRegExEnabled, value);
        }

        public bool IsHideResultOmissions
        {
            get => _isHideResultOmissions;
            set => SetProperty(ref _isHideResultOmissions, value);
        }

        private bool _useSettingsSortKey;
        private bool _useSettingsSortDirection;

        /// <summary>Everything 1.5 caps multi-sort at a primary plus two additional sorts.</summary>
        public const int MaxSecondarySorts = 2;

        // Secondary/tertiary sorts are stored in tab snapshots and named sessions, independently
        // of the single primary-sort defaults in settings.ini.
        private List<(SortBy SortBy, bool Descending)>? _secondarySorts;

        public IReadOnlyList<(SortBy SortBy, bool Descending)>? SecondarySorts => _secondarySorts;

        private SearchGroupBy _groupBy;

        /// <summary>The requested per-tab grouping mode, retained while the backend or view cannot apply it.</summary>
        public SearchGroupBy GroupBy
        {
            get => _groupBy;
            set
            {
                if (SetProperty(ref _groupBy, value))
                {
                    OnPropertyChanged(nameof(EffectiveGroupBy));
                    OnPropertyChanged(nameof(CanGroupByExtension));
                    OnPropertyChanged(nameof(GroupingUnavailableReason));
                }
            }
        }

        /// <summary>The mode actually sent to the backend after capability, sort-limit, and view checks.</summary>
        public SearchGroupBy EffectiveGroupBy => GetGroupingSortPlan(GroupBy).EffectiveGroupBy;

        public bool CanGroupByExtension =>
            GetGroupingSortPlan(SearchGroupBy.Extension).EffectiveGroupBy == SearchGroupBy.Extension;

        /// <summary>Why extension grouping is unavailable, or null when it can be applied.</summary>
        public string? GroupingUnavailableReason => GetGroupingSortPlan(SearchGroupBy.Extension).UnavailableReason;

        private bool _groupingPlanCacheValid;
        private SearchGroupBy _groupingPlanCacheMode;
        private SortBy _groupingPlanCacheSortBy;
        private bool _groupingPlanCacheDescending;
        private IReadOnlyList<(SortBy SortBy, bool Descending)>? _groupingPlanCacheSecondarySorts;
        private int _groupingPlanCacheMaxSortCount;
        private bool _groupingPlanCacheSupportsExtensionGrouping;
        private SearchResultsViewMode _groupingPlanCacheViewMode;
        private GroupingSortPlan _groupingPlanCache;

        private readonly record struct GroupingSortPlan(
            SortBy SortBy,
            bool Descending,
            IReadOnlyList<(SortBy SortBy, bool Descending)>? SecondarySorts,
            SearchGroupBy EffectiveGroupBy,
            string? UnavailableReason
        );

        private Filter _currentFilter;
        public Filter Filter
        {
            get => _currentFilter;
            set
            {
                if (SetProperty(ref _currentFilter, value))
                {
                    _settings.LastFilter = value.Name;
                    _useSettingsSortKey = false;
                    _useSettingsSortDirection = false;
                    OnPropertyChanged(nameof(EffectiveGroupBy));
                    OnPropertyChanged(nameof(CanGroupByExtension));
                    OnPropertyChanged(nameof(GroupingUnavailableReason));
                }
            }
        }

        private readonly SearchHistory _history;
        private readonly FilterProvider _filterProvider;
        private readonly ISettings _settings;
        private readonly IEverythingClient _everythingClient;
        private int _searchTermHistoryClearGeneration;
        private bool _searchTermHistoryEnabled;
        private bool _disposed;
        private int _disposeCount;

        internal bool IsDisposed => _disposed;
        internal int DisposeCount => _disposeCount;

        public SearchState(
            SearchHistory history,
            FilterProvider filterProvider,
            ISettings settings,
            IEverythingClient everythingClient
        )
        {
            _history = history;
            _filterProvider = filterProvider;
            _settings = settings;
            _everythingClient = everythingClient;
            _searchTermHistoryClearGeneration = _history.ClearGeneration;
            _searchTermHistoryEnabled = _settings.IsEnableHistory;

            _currentFilter = _filterProvider.GetInitialFilter();

            ApplyFlagsFrom(_settings);

            _settings.PropertyChanged += OnSettingsChanged;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            _disposeCount++;
            _settings.PropertyChanged -= OnSettingsChanged;
        }

        public void Reset()
        {
            if (_settings.IsEnableHistory)
                CommitSearchHistory();
            else
                SearchTerm = "";

            Filter = _filterProvider.GetInitialFilter();
        }

        partial void OnSearchTermChanged(string value)
        {
            _searchTermHistoryClearGeneration = _history.ClearGeneration;
            _searchTermHistoryEnabled = _settings.IsEnableHistory;
        }

        /// <summary>Commits the current query at a deliberate history boundary, not on each edit.</summary>
        public void CommitSearchHistory()
        {
            if (
                !_settings.IsEnableHistory
                || !_searchTermHistoryEnabled
                || _searchTermHistoryClearGeneration != _history.ClearGeneration
            )
                return;

            _history.AddToHistory(SearchTerm);
        }

        public string GetPreviousSearchTerm() => _history.GetPreviousItem();

        public string GetNextSearchTerm() => _history.GetNextItem();

        public void ClearHistory() => _history.ClearHistory();

        public void CycleFilters(int offset = 1)
        {
            var filterCount = _filterProvider.Filters.Count;
            if (filterCount == 0)
                return;

            var currentIndex = _filterProvider.Filters.IndexOf(Filter);
            var newIndex = (currentIndex + offset + filterCount) % filterCount;
            Filter = _filterProvider.Filters[newIndex];
        }

        public void SelectFilterFromIndex(int index)
        {
            if (index < 0 || index >= _filterProvider.Filters.Count)
                return;

            Filter = _filterProvider.Filters[index];
        }

        public void UseSettingsSortKey() => _useSettingsSortKey = true;

        public void UseSettingsSortDirection() => _useSettingsSortDirection = true;

        /// <summary>
        /// Applies an explicit sort (e.g. from a results column header click) that overrides the
        /// filter defaults. Raises change notifications so the search session rebuilds.
        /// </summary>
        public void SetSort(SortBy sortBy, bool descending)
        {
            UseSettingsSortKey();
            UseSettingsSortDirection();
            _localSortBy = sortBy;
            _localSortDescending = descending;
            _localSortPropertyId = null;
            OnPropertyChanged(nameof(SortBy));
            OnPropertyChanged(nameof(IsSortDescending));
            OnPropertyChanged(nameof(EffectiveSortBy));
            OnPropertyChanged(nameof(EffectiveIsSortDescending));
            OnPropertyChanged(nameof(EffectiveGroupBy));
            OnPropertyChanged(nameof(CanGroupByExtension));
            OnPropertyChanged(nameof(GroupingUnavailableReason));
        }

        /// <summary>
        /// Sorts by a dynamic property column (PROPERTY-014), overriding the filter/settings
        /// defaults on the SDK3 pipe client. Raises the same notifications as SetSort so the
        /// search session rebuilds and the header glyphs update.
        /// </summary>
        public void SetPropertySort(uint propertyId, bool descending)
        {
            UseSettingsSortKey();
            UseSettingsSortDirection();
            _localSortBy = null;
            _localSortPropertyId = propertyId;
            _localSortDescending = descending;
            OnPropertyChanged(nameof(SortBy));
            OnPropertyChanged(nameof(IsSortDescending));
            OnPropertyChanged(nameof(EffectiveSortBy));
            OnPropertyChanged(nameof(EffectiveSortPropertyId));
            OnPropertyChanged(nameof(EffectiveIsSortDescending));
            OnPropertyChanged(nameof(EffectiveGroupBy));
            OnPropertyChanged(nameof(CanGroupByExtension));
            OnPropertyChanged(nameof(GroupingUnavailableReason));
        }

        /// <summary>Clears the explicit sort override and falls back to the filter/settings defaults.</summary>
        public void ResetSort()
        {
            _localSortBy = null;
            _localSortDescending = null;
            _localSortPropertyId = null;
            _useSettingsSortKey = false;
            _useSettingsSortDirection = false;
            OnPropertyChanged(nameof(SortBy));
            OnPropertyChanged(nameof(IsSortDescending));
            OnPropertyChanged(nameof(EffectiveSortBy));
            OnPropertyChanged(nameof(EffectiveIsSortDescending));
            OnPropertyChanged(nameof(EffectiveGroupBy));
            OnPropertyChanged(nameof(CanGroupByExtension));
            OnPropertyChanged(nameof(GroupingUnavailableReason));
        }

        /// <summary>
        /// Sets one secondary/tertiary sort slot (0 = secondary, 1 = tertiary). Slots beyond
        /// <see cref="MaxSecondarySorts"/> are ignored. Raises <see cref="SecondarySorts"/> so the
        /// search session rebuilds. Session-only; not persisted to settings.
        /// </summary>
        public void SetSecondarySort(int slot, SortBy sortBy, bool descending)
        {
            if (slot < 0 || slot >= MaxSecondarySorts)
                return;

            // Replace (never mutate) the list so unchanged queries stay record-equal across
            // rebuilds — the pipe client keys its result-set reuse on query equality.
            var updated = _secondarySorts is null
                ? new List<(SortBy SortBy, bool Descending)>(MaxSecondarySorts)
                : new List<(SortBy SortBy, bool Descending)>(_secondarySorts);
            while (updated.Count <= slot)
                updated.Add(default);

            updated[slot] = (sortBy, descending);
            _secondarySorts = updated;
            OnPropertyChanged(nameof(SecondarySorts));
            OnPropertyChanged(nameof(EffectiveGroupBy));
            OnPropertyChanged(nameof(CanGroupByExtension));
            OnPropertyChanged(nameof(GroupingUnavailableReason));
        }

        /// <summary>
        /// Applies the Shift-click secondary sort cycle (RESULTS-007) through
        /// SecondarySortShiftResolver: cycles direction on the clicked column, fills the first
        /// empty slot, or shifts the oldest entry out. No-op (no notifications) when the
        /// resolver reports no change. Session-only; not persisted to settings.
        /// </summary>
        public void ApplySecondarySortShift(SortBy clicked)
        {
            var updated = SecondarySortShiftResolver.Next(_secondarySorts, clicked);
            if (updated is null)
                return;

            _secondarySorts = new List<(SortBy SortBy, bool Descending)>(updated);
            OnPropertyChanged(nameof(SecondarySorts));
            OnPropertyChanged(nameof(EffectiveGroupBy));
            OnPropertyChanged(nameof(CanGroupByExtension));
            OnPropertyChanged(nameof(GroupingUnavailableReason));
        }

        /// <summary>Removes all secondary/tertiary sorts (session-only state).</summary>
        public void ClearSecondarySorts()
        {
            if (_secondarySorts is null)
                return;

            _secondarySorts = null;
            OnPropertyChanged(nameof(SecondarySorts));
            OnPropertyChanged(nameof(EffectiveGroupBy));
            OnPropertyChanged(nameof(CanGroupByExtension));
            OnPropertyChanged(nameof(GroupingUnavailableReason));
        }

        private string ApplyMacros(string searchTerm)
        {
            var result = searchTerm;

            foreach (var f in _filterProvider.Filters)
            {
                if (string.IsNullOrEmpty(f.Macro))
                    continue;

                result = result.Replace(f.Macro + ":", f.Search + " ");
            }

            var defaultMacros = new Dictionary<string, string>
            {
                // Macros quot:, gt: and lt: are not supported by the SDK
                { "apos:", "'" },
                { "amp:", "&" },
            };
            foreach (var defaultMacro in defaultMacros)
            {
                result = result.Replace(defaultMacro.Key, defaultMacro.Value);
            }

            return result;
        }

        public string BuildSearchTerm()
        {
            var supportsEverything15 = _everythingClient.GetEverythingVersion().Minor >= 5;
            // The filter prefix comes first so the filter's own match settings aren't overridden by
            // the global modifiers below. Its search text starts from Everything's defaults, hence
            // the false values.
            var rawSearchTerm =
                Filter.GetSearchPrefix(
                    IsMatchCase,
                    IsMatchWholeWord,
                    IsMatchPath,
                    IsRegExEnabled,
                    false,
                    false,
                    false,
                    false,
                    false,
                    supportsEverything15
                ) + GetGlobalModifierPrefix(supportsEverything15);
            var searchTermWithAppliedMacros = ApplyMacros(rawSearchTerm);
            return searchTermWithAppliedMacros;
        }

        private string GetGlobalModifierPrefix(bool supportsEverything15)
        {
            if (IsRegExEnabled)
                return SearchTerm;

            var modifiers = "";

            if (IsMatchDiacritics)
                modifiers += "diacritics:";

            if (supportsEverything15)
            {
                if (IsMatchPrefix)
                    modifiers += "prefix:";
                if (IsMatchSuffix)
                    modifiers += "suffix:";
                if (IsIgnorePunctuation)
                    modifiers += "ignore-punctuation:";
                if (IsIgnoreWhitespace)
                    modifiers += "ignore-whitespace:";
            }

            if (string.IsNullOrEmpty(modifiers) || string.IsNullOrEmpty(SearchTerm))
                return SearchTerm;

            return $"{modifiers}<{SearchTerm}>";
        }

        private IReadOnlyList<uint>? _extraPropertyIdsCache;
        private string? _extraPropertyIdsCacheSource;

        /// <summary>
        /// Dynamic property column ids from the settings (PROPERTY-012), parsed once per
        /// settings change. The returned list is replaced (never mutated) on change, so the
        /// pipe client can keep reusing result sets for unchanged queries.
        /// </summary>
        public IReadOnlyList<uint>? GetExtraPropertyIds()
        {
            var saved = _settings.DynamicPropertyColumns;
            if (!string.Equals(_extraPropertyIdsCacheSource, saved, StringComparison.Ordinal))
            {
                var parsed = DynamicPropertyColumnState.Parse(saved);
                _extraPropertyIdsCache = parsed.Count > 0 ? parsed : null;
                _extraPropertyIdsCacheSource = saved;
            }

            return _extraPropertyIdsCache;
        }

        public SearchQuery BuildSearchQuery()
        {
            var groupingPlan = _localSortPropertyId is not null
                ? new GroupingSortPlan(SortBy.Name, false, null, SearchGroupBy.None, null)
                : GetGroupingSortPlan(GroupBy);
            return new SearchQuery(
                BuildSearchTerm(),
                groupingPlan.SortBy,
                groupingPlan.Descending,
                IsMatchCase,
                IsMatchPath,
                IsMatchWholeWord,
                IsRegExEnabled,
                IsHideResultOmissions,
                // Passed by reference on purpose: the list is treated as immutable and replaced
                // (not mutated) on change, so record equality still lets the pipe client reuse
                // result sets for unchanged queries.
                SecondarySorts: groupingPlan.SecondarySorts,
                GroupBy: groupingPlan.EffectiveGroupBy,
                ExtraPropertyIds: GetExtraPropertyIds(),
                SortPropertyIdOverride: _localSortPropertyId,
                SortMixFilesAndFolders: IsSortMixFilesAndFolders,
                SortFoldersFirst: SortFoldersFirst
            );
        }

        private GroupingSortPlan GetGroupingSortPlan(SearchGroupBy mode)
        {
            var userSortBy = EffectiveSortBy;
            var userDescending = EffectiveIsSortDescending;
            var maximumSortCount = _everythingClient.MaxSortCount;
            var supportsExtensionGrouping = _everythingClient.SupportsExtensionGrouping;
            var viewMode = ResultViewModeSettings.GetMode(_settings);
            if (
                _groupingPlanCacheValid
                && _groupingPlanCacheMode == mode
                && _groupingPlanCacheSortBy == userSortBy
                && _groupingPlanCacheDescending == userDescending
                && ReferenceEquals(_groupingPlanCacheSecondarySorts, _secondarySorts)
                && _groupingPlanCacheMaxSortCount == maximumSortCount
                && _groupingPlanCacheSupportsExtensionGrouping == supportsExtensionGrouping
                && _groupingPlanCacheViewMode == viewMode
            )
            {
                return _groupingPlanCache;
            }

            GroupingSortPlan plan;
            if (mode == SearchGroupBy.None)
            {
                plan = new GroupingSortPlan(userSortBy, userDescending, _secondarySorts, SearchGroupBy.None, null);
            }
            else
            {
                if (mode != SearchGroupBy.Extension)
                {
                    plan = new GroupingSortPlan(
                        userSortBy,
                        userDescending,
                        _secondarySorts,
                        SearchGroupBy.None,
                        "The saved grouping mode is not supported."
                    );
                    goto CachePlan;
                }

                if (viewMode is not (SearchResultsViewMode.Details or SearchResultsViewMode.List))
                {
                    plan = new GroupingSortPlan(
                        userSortBy,
                        userDescending,
                        _secondarySorts,
                        SearchGroupBy.None,
                        "Extension grouping is available only in Details and List views."
                    );
                    goto CachePlan;
                }

                if (!supportsExtensionGrouping)
                {
                    plan = new GroupingSortPlan(
                        userSortBy,
                        userDescending,
                        _secondarySorts,
                        SearchGroupBy.None,
                        "The active Everything connection does not expose the extension sort key required for grouping."
                    );
                    goto CachePlan;
                }

                var requestedSorts = new List<(SortBy SortBy, bool Descending)> { (userSortBy, userDescending) };
                if (_secondarySorts is not null)
                    requestedSorts.AddRange(_secondarySorts);

                var extensionSorts = requestedSorts.FindAll(s => s.SortBy == SortBy.Extension);
                var hasConflictingExtensionDirections =
                    extensionSorts.Count > 1
                    && extensionSorts.Exists(s => s.Descending != extensionSorts[0].Descending);
                var groupDescending = extensionSorts.Count > 0 ? extensionSorts[0].Descending : false;
                var groupedSorts = new List<(SortBy SortBy, bool Descending)> { (SortBy.Extension, groupDescending) };
                groupedSorts.AddRange(requestedSorts.FindAll(s => s.SortBy != SortBy.Extension));

                if (hasConflictingExtensionDirections || groupedSorts.Count > maximumSortCount)
                {
                    plan = new GroupingSortPlan(
                        userSortBy,
                        userDescending,
                        _secondarySorts,
                        SearchGroupBy.None,
                        "Extension grouping is unavailable because it cannot preserve the requested sort order on this Everything connection."
                    );
                }
                else
                {
                    plan = new GroupingSortPlan(
                        SortBy.Extension,
                        groupDescending,
                        groupedSorts.Count > 1 ? groupedSorts.GetRange(1, groupedSorts.Count - 1) : null,
                        SearchGroupBy.Extension,
                        null
                    );
                }
            }

            CachePlan:
            _groupingPlanCacheMode = mode;
            _groupingPlanCacheSortBy = userSortBy;
            _groupingPlanCacheDescending = userDescending;
            _groupingPlanCacheSecondarySorts = _secondarySorts;
            _groupingPlanCacheMaxSortCount = maximumSortCount;
            _groupingPlanCacheSupportsExtensionGrouping = supportsExtensionGrouping;
            _groupingPlanCacheViewMode = viewMode;
            _groupingPlanCache = plan;
            _groupingPlanCacheValid = true;
            return plan;
        }

        /// <summary>
        /// Captures the full user-mutable search state (query, filter reference, effective sort,
        /// match flags) into a tab snapshot for browser-style tabs.
        /// </summary>
        public SearchTab CaptureSnapshot()
        {
            var tab = new SearchTab();
            CaptureSnapshotInto(tab);
            return tab;
        }

        /// <summary>Same as <see cref="CaptureSnapshot"/> but reuses an existing snapshot instance.</summary>
        public void CaptureSnapshotInto(SearchTab tab)
        {
            tab.SearchTerm = SearchTerm;
            tab.Filter = Filter;
            tab.SortBy = EffectiveSortBy;
            tab.IsSortDescending = EffectiveIsSortDescending;
            // Secondary sorts are session-only; carried through the snapshot (copied so the tab
            // owns its list) but never persisted to settings.
            tab.SecondarySorts = _secondarySorts is null
                ? null
                : new List<(SortBy SortBy, bool Descending)>(_secondarySorts);
            tab.GroupBy = GroupBy;
            tab.IsMatchCase = IsMatchCase;
            tab.IsMatchPath = IsMatchPath;
            tab.IsMatchWholeWord = IsMatchWholeWord;
            tab.IsMatchDiacritics = IsMatchDiacritics;
            tab.IsMatchPrefix = IsMatchPrefix;
            tab.IsMatchSuffix = IsMatchSuffix;
            tab.IsIgnorePunctuation = IsIgnorePunctuation;
            tab.IsIgnoreWhitespace = IsIgnoreWhitespace;
            tab.IsRegExEnabled = IsRegExEnabled;
            tab.IsHideResultOmissions = IsHideResultOmissions;
        }

        /// <summary>
        /// Restores a tab snapshot: sets the query and filter, forces the captured effective sort
        /// as an explicit override, and applies the captured match flags to this state's
        /// per-tab properties (settings are not touched). Raises the same property change
        /// notifications the search session listens to (an explicit pass at the end guarantees a
        /// rebuild even when individual values were unchanged).
        /// </summary>
        public void RestoreSnapshot(SearchTab tab)
        {
            SearchTerm = tab.SearchTerm ?? "";

            if (tab.Filter is not null)
                Filter = tab.Filter;

            SetSort(tab.SortBy, tab.IsSortDescending);
            GroupBy = tab.GroupBy;

            if (tab.SecondarySorts is { Count: > 0 } secondarySorts)
            {
                _secondarySorts = new List<(SortBy SortBy, bool Descending)>(secondarySorts);
                OnPropertyChanged(nameof(SecondarySorts));
            }
            else
            {
                ClearSecondarySorts();
            }

            // Match flags are SearchState-owned; setting the local properties leaves the
            // settings ini untouched (per-tab isolation).
            IsMatchCase = tab.IsMatchCase;
            IsMatchPath = tab.IsMatchPath;
            IsMatchWholeWord = tab.IsMatchWholeWord;
            IsMatchDiacritics = tab.IsMatchDiacritics;
            IsMatchPrefix = tab.IsMatchPrefix;
            IsMatchSuffix = tab.IsMatchSuffix;
            IsIgnorePunctuation = tab.IsIgnorePunctuation;
            IsIgnoreWhitespace = tab.IsIgnoreWhitespace;
            IsRegExEnabled = tab.IsRegExEnabled;
            IsHideResultOmissions = tab.IsHideResultOmissions;

            // The property setters above only raise on change; raise explicitly so the session
            // always rebuilds on switch.
            OnPropertyChanged(nameof(SearchTerm));
            OnPropertyChanged(nameof(IsMatchCase));
            OnPropertyChanged(nameof(IsMatchPath));
            OnPropertyChanged(nameof(IsMatchWholeWord));
            OnPropertyChanged(nameof(IsMatchDiacritics));
            OnPropertyChanged(nameof(IsMatchPrefix));
            OnPropertyChanged(nameof(IsMatchSuffix));
            OnPropertyChanged(nameof(IsIgnorePunctuation));
            OnPropertyChanged(nameof(IsIgnoreWhitespace));
            OnPropertyChanged(nameof(IsRegExEnabled));
            OnPropertyChanged(nameof(IsHideResultOmissions));
        }

        /// <summary>
        /// Reads the match-flag defaults from settings into this state's per-tab properties
        /// (settings remain the source for startup defaults and external changes, e.g. the
        /// compact popup or settings UI toggles). Pure with respect to settings: never writes.
        /// </summary>
        internal void ApplyFlagsFrom(ISettings settings)
        {
            IsSortMixFilesAndFolders = settings.IsSortMixFilesAndFolders;
            SortFoldersFirst = settings.SortFoldersFirst;
            IsMatchCase = settings.IsMatchCase;
            IsMatchPath = settings.IsMatchPath;
            IsMatchWholeWord = settings.IsMatchWholeWord;
            IsMatchDiacritics = settings.IsMatchDiacritics;
            IsMatchPrefix = settings.IsMatchPrefix;
            IsMatchSuffix = settings.IsMatchSuffix;
            IsIgnorePunctuation = settings.IsIgnorePunctuation;
            IsIgnoreWhitespace = settings.IsIgnoreWhitespace;
            IsRegExEnabled = settings.IsRegExEnabled;
            IsHideResultOmissions = settings.IsHideResultOmissions;
        }

        private void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(ISettings.IsMatchCase):
                    IsMatchCase = _settings.IsMatchCase;
                    break;
                case nameof(ISettings.IsMatchPath):
                    IsMatchPath = _settings.IsMatchPath;
                    break;
                case nameof(ISettings.IsMatchWholeWord):
                    IsMatchWholeWord = _settings.IsMatchWholeWord;
                    break;
                case nameof(ISettings.IsMatchDiacritics):
                    IsMatchDiacritics = _settings.IsMatchDiacritics;
                    break;
                case nameof(ISettings.IsMatchPrefix):
                    IsMatchPrefix = _settings.IsMatchPrefix;
                    break;
                case nameof(ISettings.IsMatchSuffix):
                    IsMatchSuffix = _settings.IsMatchSuffix;
                    break;
                case nameof(ISettings.IsIgnorePunctuation):
                    IsIgnorePunctuation = _settings.IsIgnorePunctuation;
                    break;
                case nameof(ISettings.IsIgnoreWhitespace):
                    IsIgnoreWhitespace = _settings.IsIgnoreWhitespace;
                    break;
                case nameof(ISettings.IsRegExEnabled):
                    IsRegExEnabled = _settings.IsRegExEnabled;
                    break;
                case nameof(ISettings.IsHideResultOmissions):
                    IsHideResultOmissions = _settings.IsHideResultOmissions;
                    break;
                case nameof(ISettings.IsSortMixFilesAndFolders):
                    IsSortMixFilesAndFolders = _settings.IsSortMixFilesAndFolders;
                    break;
                case nameof(ISettings.SortFoldersFirst):
                    SortFoldersFirst = _settings.SortFoldersFirst;
                    break;
                case nameof(ISettings.SortBy):
                    OnPropertyChanged(nameof(SortBy));
                    OnPropertyChanged(nameof(EffectiveGroupBy));
                    OnPropertyChanged(nameof(CanGroupByExtension));
                    OnPropertyChanged(nameof(GroupingUnavailableReason));
                    break;
                case nameof(ISettings.IsSortDescending):
                    OnPropertyChanged(nameof(IsSortDescending));
                    OnPropertyChanged(nameof(EffectiveGroupBy));
                    OnPropertyChanged(nameof(CanGroupByExtension));
                    OnPropertyChanged(nameof(GroupingUnavailableReason));
                    break;
                case nameof(ISettings.ResultViewMode):
                case nameof(ISettings.IsThumbnailsView):
                    OnPropertyChanged(nameof(EffectiveGroupBy));
                    OnPropertyChanged(nameof(CanGroupByExtension));
                    OnPropertyChanged(nameof(GroupingUnavailableReason));
                    break;
                case nameof(ISettings.IsHideEmptySearchResults):
                    SearchTerm = "";
                    OnPropertyChanged(nameof(SearchTerm));
                    break;
            }
        }
    }
}
