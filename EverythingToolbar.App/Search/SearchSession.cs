using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Search;

namespace EverythingToolbar.App.Search
{
    public sealed partial class SearchSession : ObservableObject, IDisposable
    {
        private const int PageSize = 256;

        private readonly SearchState _searchState;
        private readonly IEverythingClient _everythingClient;
        private readonly ISettings _settings;
        private readonly VocabularyRefresher _vocabularyRefresher;
        private readonly TypoFallbackClient _typoFallbackClient;

        private VirtualizingCollection<SearchResult>? _collection;
        private bool _started;
        private bool _disposed;
        private int _disposeCount;
        private SearchQuery _lastQuery = new("", default, false, false, false, false, false);

        internal bool IsDisposed => _disposed;
        internal int DisposeCount => _disposeCount;

        public SearchSession(
            SearchState searchState,
            IEverythingClient everythingClient,
            ISettings settings,
            VocabularyRefresher vocabularyRefresher,
            TypoFallbackClient typoFallbackClient
        )
        {
            _searchState = searchState;
            _everythingClient = everythingClient;
            _settings = settings;
            _vocabularyRefresher = vocabularyRefresher;
            _typoFallbackClient = typoFallbackClient;

            _searchState.PropertyChanged += OnSearchStateChanged;
        }

        public IList? Results => _collection;

        public int TotalCount { get; private set; }

        /// <summary>Wall time in milliseconds of the count query that produced the current result set; null until the first count query completes.</summary>
        public int? LastQueryMilliseconds { get; private set; }

        /// <summary>
        /// Optional override for the status count text (UI-032): receives the total result count
        /// and the last count-query latency. Null keeps the built-in "N objects (M ms)" text.
        /// </summary>
        public Func<int, int?, string>? StatusCountFormatter { get; set; }

        public string StatusCountText =>
            StatusCountFormatter?.Invoke(TotalCount, LastQueryMilliseconds)
            ?? Core.Data.StatusBarText.CountAndLatency(TotalCount, LastQueryMilliseconds);

        /// <summary>Re-raises <see cref="StatusCountText"/> after its format changed.</summary>
        public void RefreshStatusText() => OnPropertyChanged(nameof(StatusCountText));

        public bool IsBusy => _collection is { IsBusy: true };

        public event Action? ResultsReset;

        /// <summary>Corrected terms shown in the UI when a typo fallback is active; null otherwise.</summary>
        public string? FallbackHint { get; private set; }

        [ObservableProperty]
        private int _selectedIndex = -1;

        public SearchResult? SelectedResult =>
            _collection != null && SelectedIndex >= 0 && SelectedIndex < _collection.Count
                ? _collection[SelectedIndex]
                : null;

        public int VisiblePageCount { get; set; } = 1;

        public bool KeepSearchBoxFocused => _settings.IsAutoSelectFirstResult;

        public void AutoSelect()
        {
            SelectedIndex = _settings.IsAutoSelectFirstResult && TotalCount > 0 ? 0 : -1;
        }

        public void ClearSelection() => SelectedIndex = -1;

        public void MoveDown()
        {
            if (TotalCount == 0)
                return;

            if (SelectedIndex == TotalCount - 1)
            {
                switch (_settings.ListFocusBehavior)
                {
                    case FocusBehavior.Repeat:
                        SelectedIndex = 0;
                        break;
                    case FocusBehavior.RepeatWithSearch:
                        SelectedIndex = -1;
                        break;
                }
            }
            else
            {
                SelectedIndex += 1; // from -1 â†’ 0 (select first), otherwise next
            }
        }

        public void MoveUp()
        {
            if (TotalCount == 0)
                return;

            if (SelectedIndex > 0)
            {
                SelectedIndex -= 1;
            }
            else if (SelectedIndex == 0)
            {
                switch (_settings.ListFocusBehavior)
                {
                    case FocusBehavior.Repeat:
                        SelectedIndex = TotalCount - 1; // jump to end
                        break;
                    case FocusBehavior.RepeatWithSearch:
                        SelectedIndex = -1;
                        break;
                    case FocusBehavior.Clamp:
                    default:
                        if (!_settings.IsAutoSelectFirstResult)
                            SelectedIndex = -1;
                        break;
                }
            }
            else // no selection
            {
                if (_settings.ListFocusBehavior != FocusBehavior.Clamp)
                    SelectedIndex = TotalCount - 1; // jump to end
            }
        }

        public void SelectFirst()
        {
            if (TotalCount > 0)
                SelectedIndex = 0;
        }

        public void SelectLast()
        {
            if (TotalCount > 0)
                SelectedIndex = TotalCount - 1;
        }

        public void PageDown() => SelectByOffset(VisiblePageCount);

        public void PageUp() => SelectByOffset(-VisiblePageCount);

        private void SelectByOffset(int offset)
        {
            if (TotalCount == 0)
                return;

            SelectedIndex = Math.Clamp(SelectedIndex + offset, 0, TotalCount - 1);
        }

        public bool IsAsync
        {
            set
            {
                if (_collection != null)
                    _collection.IsAsync = value;
            }
        }

        public void Start()
        {
            _started = true;
            Rebuild();
        }

        /// <summary>
        /// Refresh (RESULTS-025): re-query Everything and drop every cached result page. Rebuild
        /// swaps in a fresh provider, which invalidates the virtualizing collection's pages.
        /// </summary>
        public void Refresh() => Rebuild();

        private void Rebuild()
        {
            if (!_started)
                return;

            if (_settings.IsHideEmptySearchResults && string.IsNullOrEmpty(_searchState.SearchTerm))
            {
                ReleaseCollection();
                TotalCount = 0;
                OnPropertyChanged(nameof(Results));
                OnPropertyChanged(nameof(TotalCount));
                OnPropertyChanged(nameof(StatusCountText));
                OnPropertyChanged(nameof(IsBusy));
                return;
            }

            var nextQuery = _searchState.BuildSearchQuery();
            if (_collection is not null && !HasSameOrdering(_lastQuery, nextQuery))
                ClearSelection();

            _lastQuery = nextQuery;
            var newProvider = new EverythingItemsProvider(
                _everythingClient,
                _lastQuery,
                _vocabularyRefresher.OnResultsMaterialized,
                OnCountTimed
            );

            if (_collection == null)
            {
                _collection = new VirtualizingCollection<SearchResult>(newProvider, PageSize);
                _collection.CollectionChanged += OnCollectionChanged;
                _collection.PropertyChanged += OnCollectionPropertyChanged;
            }
            else
            {
                _collection.UpdateProvider(newProvider);
            }

            OnPropertyChanged(nameof(Results));
        }

        private static bool HasSameOrdering(SearchQuery first, SearchQuery second) =>
            first.SortBy == second.SortBy
            && first.SortDescending == second.SortDescending
            && first.GroupBy == second.GroupBy
            && HaveSameSecondarySorts(first.SecondarySorts, second.SecondarySorts);

        private static bool HaveSameSecondarySorts(
            System.Collections.Generic.IReadOnlyList<(SortBy SortBy, bool Descending)>? first,
            System.Collections.Generic.IReadOnlyList<(SortBy SortBy, bool Descending)>? second
        )
        {
            if (first is null || second is null)
                return first is null && second is null;

            if (first.Count != second.Count)
                return false;

            for (var index = 0; index < first.Count; index++)
            {
                if (first[index] != second[index])
                    return false;
            }

            return true;
        }

        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action != NotifyCollectionChangedAction.Reset)
                return;

            TotalCount = _collection?.Count ?? 0;
            var plan = _typoFallbackClient.GetActiveFallback(_lastQuery);
            FallbackHint = plan is null
                ? null
                : string.Join(", ", System.Linq.Enumerable.Select(plan.Corrections, c => c.Corrected));
            OnPropertyChanged(nameof(TotalCount));
            OnPropertyChanged(nameof(FallbackHint));
            OnPropertyChanged(nameof(StatusCountText));
            ResultsReset?.Invoke();
        }

        private void OnCountTimed(int elapsedMilliseconds)
        {
            LastQueryMilliseconds = elapsedMilliseconds;
            OnPropertyChanged(nameof(LastQueryMilliseconds));
            OnPropertyChanged(nameof(StatusCountText));
        }

        private void OnCollectionPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(VirtualizingCollection<SearchResult>.IsBusy))
                OnPropertyChanged(nameof(IsBusy));
        }

        private void OnSearchStateChanged(object? sender, PropertyChangedEventArgs e)
        {
            // These dependent properties only describe grouping availability for menu/tool-tip
            // presentation. EffectiveGroupBy remains query-affecting; skip only its duplicate
            // notification when an earlier input notification already rebuilt the same query.
            if (
                e.PropertyName
                is nameof(SearchState.CanGroupByExtension)
                    or nameof(SearchState.GroupingUnavailableReason)
            )
                return;

            if (
                e.PropertyName == nameof(SearchState.EffectiveGroupBy)
                && _collection is not null
                && _searchState.BuildSearchQuery() == _lastQuery
            )
                return;

            Rebuild();
        }

        private void ReleaseCollection()
        {
            if (_collection == null)
                return;

            _collection.CollectionChanged -= OnCollectionChanged;
            _collection.PropertyChanged -= OnCollectionPropertyChanged;
            _collection.Dispose();
            _collection = null;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            _disposeCount++;
            ReleaseCollection();
            _searchState.PropertyChanged -= OnSearchStateChanged;
        }
    }
}
