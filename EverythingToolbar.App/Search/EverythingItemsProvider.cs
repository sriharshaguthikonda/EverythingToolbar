using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Search;

namespace EverythingToolbar.App.Search
{
    public sealed class EverythingItemsProvider : IItemsProvider<SearchResult>
    {
        private readonly IEverythingClient _client;
        private readonly SearchQuery _query;
        private readonly Action<IList<SearchResult>>? _onResultsMaterialized;
        private readonly Action<int>? _onCountTimed;

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (_isBusy != value)
                {
                    _isBusy = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsBusy)));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public EverythingItemsProvider(
            IEverythingClient client,
            SearchQuery query,
            Action<IList<SearchResult>>? onResultsMaterialized = null,
            Action<int>? onCountTimed = null
        )
        {
            _client = client;
            _query = query;
            _onResultsMaterialized = onResultsMaterialized;
            _onCountTimed = onCountTimed;
        }

        public Task<int> FetchCount(int pageSize, bool isAsync, CancellationToken cancellationToken)
        {
            // The token cannot interrupt a query already in flight, but it does stop a superseded
            // one from ever starting. The stopwatch covers the whole count fetch (including any
            // client-side phases) — this is the wall time the user actually waited for.
            var stopwatch = _onCountTimed is null ? null : System.Diagnostics.Stopwatch.StartNew();
            if (!isAsync)
            {
                var count = _client.QueryCountSync(_query, pageSize, cancellationToken);
                ReportCountElapsed(stopwatch);
                return Task.FromResult(count);
            }

            return TrackBusyState(
                TrackCountAsync(_client.QueryCountAsync(_query, pageSize, cancellationToken), stopwatch)
            );
        }

        private async Task<int> TrackCountAsync(Task<int> task, System.Diagnostics.Stopwatch? stopwatch)
        {
            var count = await task;
            ReportCountElapsed(stopwatch);
            return count;
        }

        private void ReportCountElapsed(System.Diagnostics.Stopwatch? stopwatch)
        {
            if (stopwatch != null)
                _onCountTimed?.Invoke((int)stopwatch.ElapsedMilliseconds);
        }

        public async Task<IList<SearchResult>> FetchRange(
            int startIndex,
            int pageSize,
            bool isAsync,
            CancellationToken cancellationToken
        )
        {
            var groupedPage = _query.GroupBy == SearchGroupBy.Extension;
            if (groupedPage && cancellationToken.IsCancellationRequested)
                return Array.Empty<SearchResult>();

            var needsPredecessor = groupedPage && startIndex > 0;
            var requestStart = needsPredecessor ? startIndex - 1 : startIndex;
            var requestSize = needsPredecessor ? pageSize + 1 : pageSize;

            IList<SearchResult> data;
            if (!isAsync)
                data = _client.QueryRangeSync(_query, requestStart, requestSize, cancellationToken);
            else
                data = await TrackBusyState(
                    _client.QueryRangeAsync(_query, requestStart, requestSize, cancellationToken)
                );

            if (groupedPage)
            {
                // A query may be superseded while the backend is returning a range. Do not publish
                // boundaries or learn from rows belonging to the canceled generation.
                if (cancellationToken.IsCancellationRequested)
                    return Array.Empty<SearchResult>();

                data = DecorateExtensionBoundaries(data, pageSize, needsPredecessor);
            }

            _onResultsMaterialized?.Invoke(data);

            return data;
        }

        public bool TryFetchCachedFirstPage(out IList<SearchResult> items)
        {
            if (!_client.TryReadCachedFirstPage(_query, out items))
                return false;

            if (_query.GroupBy == SearchGroupBy.Extension)
                items = DecorateExtensionBoundaries(items, items.Count, hasPredecessor: false);

            return true;
        }

        private static IList<SearchResult> DecorateExtensionBoundaries(
            IList<SearchResult> fetched,
            int pageSize,
            bool hasPredecessor
        )
        {
            var offset = hasPredecessor && fetched.Count > 0 ? 1 : 0;
            var resultCount = Math.Min(pageSize, Math.Max(0, fetched.Count - offset));
            var decorated = new List<SearchResult>(resultCount);
            string? previousExtension = offset == 1 ? NormalizeExtension(fetched[0].Extension) : null;
            var hasPrevious = offset == 1;

            for (var i = 0; i < resultCount; i++)
            {
                var item = fetched[offset + i];
                var extension = NormalizeExtension(item.Extension);
                var isGroupStart =
                    !hasPrevious || !StringComparer.OrdinalIgnoreCase.Equals(previousExtension, extension);
                decorated.Add(item with { IsGroupStart = isGroupStart, GroupHeader = isGroupStart ? extension : null });
                previousExtension = extension;
                hasPrevious = true;
            }

            return decorated;
        }

        private static string? NormalizeExtension(string? extension) =>
            string.IsNullOrEmpty(extension) ? null : extension;

        private async Task<T> TrackBusyState<T>(Task<T> task)
        {
            if (task.IsCompleted)
                return await task;

            IsBusy = true;
            try
            {
                return await task;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
