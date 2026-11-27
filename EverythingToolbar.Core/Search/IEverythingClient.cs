using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EverythingToolbar.Core.Data;

namespace EverythingToolbar.Core.Search
{
    public interface IEverythingClient
    {
        /// <summary>Maximum number of ordered sort keys supported by the active backend.</summary>
        int MaxSortCount => 1;

        /// <summary>Whether this backend sorts and returns the extension property needed for grouping.</summary>
        bool SupportsExtensionGrouping => false;

        /// <summary>Whether this backend can discover properties by canonical name (SDK3 pipe only).</summary>
        bool SupportsPropertyDiscovery => false;

        /// <summary>Whether this backend applies the sort order options (mix files and folders, folders first).</summary>
        bool SupportsSortOrderOptions => false;

        /// <summary>Whether this backend can sort by a raw property id (SDK3 pipe only).</summary>
        bool SupportsPropertySort => false;

        /// <summary>
        /// Resolve a canonical property name (for example "date-modified") to its property info.
        /// Returns false when the backend does not support discovery or the name is unknown.
        /// </summary>
        bool TryFindProperty(string canonicalName, out EverythingPropertyInfo property)
        {
            property = default;
            return false;
        }

        /// <summary>
        /// Describe a known property id (display name, canonical name, type, indexed, default width).
        /// Returns false when the backend does not support discovery or the id is unknown.
        /// </summary>
        bool TryGetPropertyInfo(uint propertyId, out EverythingPropertyInfo property)
        {
            property = default;
            return false;
        }

        Task<int> QueryCountAsync(SearchQuery query, int pageSize, CancellationToken cancellationToken);

        // Canceling means the query was superseded: it returns 0 rather than throwing, and callers
        // are expected to discard the result once they notice the token is canceled.
        int QueryCountSync(SearchQuery query, int pageSize, CancellationToken cancellationToken);

        Task<IList<SearchResult>> QueryRangeAsync(
            SearchQuery query,
            int startIndex,
            int pageSize,
            CancellationToken cancellationToken
        );

        IList<SearchResult> QueryRangeSync(
            SearchQuery query,
            int startIndex,
            int pageSize,
            CancellationToken cancellationToken
        );

        bool TryReadCachedFirstPage(SearchQuery query, out IList<SearchResult> results);

        Version GetEverythingVersion();

        void SetInstanceName(string name);

        void IncrementRunCount(string path);

        bool GetIsFastSort(SortBy sortBy, bool descending);
    }
}
