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
        IReadOnlyList<uint>? ExtraPropertyIds = null,
        // Sort by a raw Everything property id instead of the SortBy enum (PROPERTY-014,
        // dynamic property columns). Null when absent; only the SDK3 pipe client uses it,
        // and the SDK2 fallback then sorts by the unchanged SortBy value.
        uint? SortPropertyIdOverride = null,
        // Sort order options (RESULTS-008): Mix files and folders plus the Folders
        // First mode (0 = when sort ascending, 1 = always, 2 = never, 3 = when sort
        // descending; Everything's defaults). Only the SDK3 pipe client applies them;
        // the SDK2 fallback ignores them.
        bool SortMixFilesAndFolders = false,
        int SortFoldersFirst = 0
    );
}
