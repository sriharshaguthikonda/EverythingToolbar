using System.Collections.Generic;
using EverythingToolbar.Core.Data;

namespace EverythingToolbar.Core.Search
{
    public sealed record SearchQuery(
        string SearchText,
        SortBy SortBy,
        bool SortDescending,
        bool MatchCase,
        bool MatchPath,
        bool MatchWholeWord,
        bool UseRegex,
        bool HideResultOmissions = false,
        // Everything 1.5 multi-sort: secondary/tertiary sorts applied after the primary
        // SortBy/SortDescending. Null when absent. List identity participates in record
        // equality (the list is compared by reference, not element-wise).
        IReadOnlyList<(SortBy SortBy, bool Descending)>? SecondarySorts = null,
        // Non-collapsible group boundaries are only meaningful when the client has ordered the
        // complete result set by the same key before paging.
        SearchGroupBy GroupBy = SearchGroupBy.None,
        // Dynamic property columns (C01): extra property ids to request for this query.
        // Null when absent. List identity participates in record equality, like
        // SecondarySorts (the list is compared by reference, not element-wise).
        IReadOnlyList<uint>? ExtraPropertyIds = null
    );
}
