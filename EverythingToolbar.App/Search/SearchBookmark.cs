using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Search;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// A single saved search bookmark: name, query text, optional filter name (null = no filter),
    /// and the sort that was effective when the bookmark was created. Immutable by design: the
    /// bookmarks menu rebinds whenever the store replaces collection contents, so INPC live-update
    /// support is unnecessary (replacing an instance refreshes the UI via the ObservableCollection).
    /// </summary>
    public sealed record SearchBookmark(
        string Name,
        string SearchTerm,
        string? FilterName,
        SortBy SortBy,
        bool IsSortDescending,
        SearchBookmarkOptions? Options = null,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? ApplyFilter = null,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? ApplySort = null
    )
    {
        /// <summary>
        /// Applies captured match flags and secondary/tertiary sorts. Legacy bookmarks have no
        /// options, so applying them leaves current local flags and extra sorts untouched.
        /// </summary>
        public void ApplyOptionsTo(SearchState searchState) => Options?.ApplyTo(searchState);
    }

    /// <summary>
    /// The local search options captured by a new bookmark. A missing options object means the
    /// bookmark predates full-state capture. Nullable flags preserve Everything's native
    /// (No Change) values; absent nullable properties in legacy version-one JSON retain the
    /// original behavior because non-null stored values still apply and a missing sort marker
    /// still clears sorts as before.
    /// </summary>
    public sealed class SearchBookmarkOptions
    {
        public bool? IsMatchCase { get; }
        public bool? IsMatchPath { get; }
        public bool? IsMatchWholeWord { get; }
        public bool? IsMatchDiacritics { get; }
        public bool? IsMatchPrefix { get; }
        public bool? IsMatchSuffix { get; }
        public bool? IsIgnorePunctuation { get; }
        public bool? IsIgnoreWhitespace { get; }
        public bool? IsRegExEnabled { get; }
        public bool? IsHideResultOmissions { get; }
        public IReadOnlyList<SearchBookmarkSort> SecondarySorts { get; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? ApplySecondarySorts { get; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public SearchGroupBy? GroupBy { get; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? ApplyGrouping { get; }

        [JsonConstructor]
        public SearchBookmarkOptions(
            bool? isMatchCase = false,
            bool? isMatchPath = false,
            bool? isMatchWholeWord = false,
            bool? isMatchDiacritics = false,
            bool? isMatchPrefix = false,
            bool? isMatchSuffix = false,
            bool? isIgnorePunctuation = false,
            bool? isIgnoreWhitespace = false,
            bool? isRegExEnabled = false,
            bool? isHideResultOmissions = false,
            IReadOnlyList<SearchBookmarkSort>? secondarySorts = null,
            bool? applySecondarySorts = null,
            SearchGroupBy? groupBy = null,
            bool? applyGrouping = null
        )
        {
            IsMatchCase = isMatchCase;
            IsMatchPath = isMatchPath;
            IsMatchWholeWord = isMatchWholeWord;
            IsMatchDiacritics = isMatchDiacritics;
            IsMatchPrefix = isMatchPrefix;
            IsMatchSuffix = isMatchSuffix;
            IsIgnorePunctuation = isIgnorePunctuation;
            IsIgnoreWhitespace = isIgnoreWhitespace;
            IsRegExEnabled = isRegExEnabled;
            IsHideResultOmissions = isHideResultOmissions;
            ApplySecondarySorts = applySecondarySorts;
            GroupBy = groupBy;
            ApplyGrouping = applyGrouping;
            SecondarySorts = Array.AsReadOnly(
                (secondarySorts ?? Array.Empty<SearchBookmarkSort>())
                    .Where(sort => sort is not null)
                    .Take(SearchState.MaxSecondarySorts)
                    .Select(sort => new SearchBookmarkSort(sort.SortBy, sort.Descending))
                    .ToArray()
            );
        }

        internal static SearchBookmarkOptions Capture(SearchTab snapshot) =>
            new(
                snapshot.IsMatchCase,
                snapshot.IsMatchPath,
                snapshot.IsMatchWholeWord,
                snapshot.IsMatchDiacritics,
                snapshot.IsMatchPrefix,
                snapshot.IsMatchSuffix,
                snapshot.IsIgnorePunctuation,
                snapshot.IsIgnoreWhitespace,
                snapshot.IsRegExEnabled,
                snapshot.IsHideResultOmissions,
                snapshot.SecondarySorts?.Select(sort => new SearchBookmarkSort(sort.SortBy, sort.Descending)).ToArray(),
                applySecondarySorts: true,
                groupBy: SearchTabStore.NormalizeGroupBy(snapshot.GroupBy),
                applyGrouping: true
            );

        internal void ApplyTo(SearchState searchState)
        {
            if (IsMatchCase.HasValue)
                searchState.IsMatchCase = IsMatchCase.Value;
            if (IsMatchPath.HasValue)
                searchState.IsMatchPath = IsMatchPath.Value;
            if (IsMatchWholeWord.HasValue)
                searchState.IsMatchWholeWord = IsMatchWholeWord.Value;
            if (IsMatchDiacritics.HasValue)
                searchState.IsMatchDiacritics = IsMatchDiacritics.Value;
            if (IsMatchPrefix.HasValue)
                searchState.IsMatchPrefix = IsMatchPrefix.Value;
            if (IsMatchSuffix.HasValue)
                searchState.IsMatchSuffix = IsMatchSuffix.Value;
            if (IsIgnorePunctuation.HasValue)
                searchState.IsIgnorePunctuation = IsIgnorePunctuation.Value;
            if (IsIgnoreWhitespace.HasValue)
                searchState.IsIgnoreWhitespace = IsIgnoreWhitespace.Value;
            if (IsRegExEnabled.HasValue)
                searchState.IsRegExEnabled = IsRegExEnabled.Value;
            if (IsHideResultOmissions.HasValue)
                searchState.IsHideResultOmissions = IsHideResultOmissions.Value;

            if (ApplySecondarySorts != false)
            {
                searchState.ClearSecondarySorts();
                for (var slot = 0; slot < SecondarySorts.Count; slot++)
                {
                    var sort = SecondarySorts[slot];
                    searchState.SetSecondarySort(slot, sort.SortBy, sort.Descending);
                }
            }

            if (ApplyGrouping == true)
            {
                searchState.GroupBy = SearchTabStore.NormalizeGroupBy(GroupBy ?? SearchGroupBy.None);
            }
            else if (ApplyGrouping != false && GroupBy.HasValue)
            {
                // A pre-marker bookmark with no GroupBy property is legacy and leaves the
                // current mode untouched. If the property is present, honor it safely.
                searchState.GroupBy = SearchTabStore.NormalizeGroupBy(GroupBy.Value);
            }
        }
    }

    /// <summary>An ordered secondary or tertiary sort captured with a bookmark.</summary>
    public sealed record SearchBookmarkSort(SortBy SortBy, bool Descending);
}
