using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using EverythingToolbar.Core.Data;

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
        SearchBookmarkOptions? Options = null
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
    /// bookmark predates full-state capture; an empty sort list means the captured search had no
    /// secondary or tertiary sort and should clear any currently active ones when applied.
    /// </summary>
    public sealed class SearchBookmarkOptions
    {
        public bool IsMatchCase { get; }
        public bool IsMatchPath { get; }
        public bool IsMatchWholeWord { get; }
        public bool IsMatchDiacritics { get; }
        public bool IsMatchPrefix { get; }
        public bool IsMatchSuffix { get; }
        public bool IsIgnorePunctuation { get; }
        public bool IsIgnoreWhitespace { get; }
        public bool IsRegExEnabled { get; }
        public bool IsHideResultOmissions { get; }
        public IReadOnlyList<SearchBookmarkSort> SecondarySorts { get; }

        [JsonConstructor]
        public SearchBookmarkOptions(
            bool isMatchCase,
            bool isMatchPath,
            bool isMatchWholeWord,
            bool isMatchDiacritics,
            bool isMatchPrefix,
            bool isMatchSuffix,
            bool isIgnorePunctuation,
            bool isIgnoreWhitespace,
            bool isRegExEnabled,
            bool isHideResultOmissions,
            IReadOnlyList<SearchBookmarkSort>? secondarySorts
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
                snapshot.SecondarySorts?.Select(sort => new SearchBookmarkSort(sort.SortBy, sort.Descending)).ToArray()
            );

        internal void ApplyTo(SearchState searchState)
        {
            searchState.IsMatchCase = IsMatchCase;
            searchState.IsMatchPath = IsMatchPath;
            searchState.IsMatchWholeWord = IsMatchWholeWord;
            searchState.IsMatchDiacritics = IsMatchDiacritics;
            searchState.IsMatchPrefix = IsMatchPrefix;
            searchState.IsMatchSuffix = IsMatchSuffix;
            searchState.IsIgnorePunctuation = IsIgnorePunctuation;
            searchState.IsIgnoreWhitespace = IsIgnoreWhitespace;
            searchState.IsRegExEnabled = IsRegExEnabled;
            searchState.IsHideResultOmissions = IsHideResultOmissions;

            searchState.ClearSecondarySorts();
            for (var slot = 0; slot < SecondarySorts.Count; slot++)
            {
                var sort = SecondarySorts[slot];
                searchState.SetSecondarySort(slot, sort.SortBy, sort.Descending);
            }
        }
    }

    /// <summary>An ordered secondary or tertiary sort captured with a bookmark.</summary>
    public sealed record SearchBookmarkSort(SortBy SortBy, bool Descending);
}
