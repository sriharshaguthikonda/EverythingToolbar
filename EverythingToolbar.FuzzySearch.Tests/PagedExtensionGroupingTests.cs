using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using EverythingToolbar.App;
using EverythingToolbar.App.Search;
using EverythingToolbar.App.Services;
using EverythingToolbar.Converters;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Platform;
using EverythingToolbar.Core.Search;
using EverythingToolbar.Core.Services;
using EverythingToolbar.FuzzySearch.Tests.Support;
using EverythingToolbar.FuzzySearch;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    public class PagedExtensionGroupingTests
    {
        [Fact]
        public async Task GroupedPageUsesPredecessorAndReturnsOnlyRequestedRows()
        {
            var client = new FakeEverythingClient
            {
                Results = new List<SearchResult>
                {
                    Result(@"C:\a.doc", "doc"),
                    Result(@"C:\b.txt", "txt"),
                    Result(@"C:\c.TXT", "TXT"),
                    Result(@"C:\d.zip", "zip"),
                },
            };
            var query = new SearchQuery(
                "",
                SortBy.Extension,
                false,
                false,
                false,
                false,
                false,
                GroupBy: SearchGroupBy.Extension
            );
            var provider = new EverythingItemsProvider(client, query);

            var page = await provider.FetchRange(2, 2, isAsync: false, CancellationToken.None);

            Assert.Equal(2, page.Count);
            Assert.Equal(@"C:\c.TXT", page[0].FullPathAndFileName);
            Assert.False(page[0].IsGroupStart);
            Assert.True(page[1].IsGroupStart);
            Assert.Equal("zip", page[1].GroupHeader);
            Assert.Equal(1, client.LastRangeStartIndex);
            Assert.Equal(3, client.LastRangePageSize);
        }

        [Fact]
        public async Task FirstGroupedPageMarksFirstRowAndKeepsEmptyExtensionGroup()
        {
            var client = new FakeEverythingClient
            {
                Results = new List<SearchResult> { Result(@"C:\README", null), Result(@"C:\a.txt", "txt") },
            };
            var query = new SearchQuery(
                "",
                SortBy.Extension,
                false,
                false,
                false,
                false,
                false,
                GroupBy: SearchGroupBy.Extension
            );
            var provider = new EverythingItemsProvider(client, query);

            var page = await provider.FetchRange(0, 2, isAsync: false, CancellationToken.None);

            Assert.Equal(2, page.Count);
            Assert.True(page[0].IsGroupStart);
            Assert.Null(page[0].GroupHeader);
            Assert.True(page[1].IsGroupStart);
            Assert.Equal("txt", page[1].GroupHeader);
        }

        [Fact]
        public async Task ExtensionKeyPreservesNativeTextWithoutTrimming()
        {
            var client = new FakeEverythingClient
            {
                Results = new List<SearchResult> { Result(@"C:\a.txt", "txt"), Result(@"C:\b.txt", " txt") },
            };
            var query = new SearchQuery(
                "",
                SortBy.Extension,
                false,
                false,
                false,
                false,
                false,
                GroupBy: SearchGroupBy.Extension
            );
            var provider = new EverythingItemsProvider(client, query);

            var page = await provider.FetchRange(0, 2, isAsync: false, CancellationToken.None);

            Assert.True(page[1].IsGroupStart);
            Assert.Equal(" txt", page[1].GroupHeader);
        }

        [Fact]
        public void GroupingIsUnavailableWhenBackendDoesNotExposeExtensionSortKey()
        {
            var client = new FakeEverythingClient { MaxSortCount = 3, SupportsExtensionGrouping = false };
            var (state, _, _) = CreateSearchState(client);
            state.GroupBy = SearchGroupBy.Extension;

            var query = state.BuildSearchQuery();

            Assert.Equal(SearchGroupBy.None, query.GroupBy);
            Assert.False(state.CanGroupByExtension);
            Assert.False(string.IsNullOrWhiteSpace(state.GroupingUnavailableReason));
        }

        [Fact]
        public void CapabilityToggleInvalidatesCachedGroupingPlanWhenSortLimitIsUnchanged()
        {
            var client = new FakeEverythingClient { MaxSortCount = 3, SupportsExtensionGrouping = true };
            var (state, _, _) = CreateSearchState(client);
            state.GroupBy = SearchGroupBy.Extension;

            Assert.Equal(SearchGroupBy.Extension, state.BuildSearchQuery().GroupBy);

            client.SupportsExtensionGrouping = false;

            Assert.Equal(SearchGroupBy.None, state.BuildSearchQuery().GroupBy);
            Assert.False(state.CanGroupByExtension);
        }

        [Fact]
        public async Task UnknownPersistedGroupingValueFallsBackToOrdinaryPaging()
        {
            var client = new FakeEverythingClient
            {
                Results = new List<SearchResult> { Result(@"C:\a.txt", "txt"), Result(@"C:\b.zip", "zip") },
            };
            var query = new SearchQuery(
                "",
                SortBy.Name,
                false,
                false,
                false,
                false,
                false,
                GroupBy: (SearchGroupBy)999
            );
            var provider = new EverythingItemsProvider(client, query);

            var page = await provider.FetchRange(1, 1, isAsync: false, CancellationToken.None);

            Assert.Single(page);
            Assert.Equal(1, client.LastRangeStartIndex);
            Assert.Equal(1, client.LastRangePageSize);
            Assert.False(page[0].IsGroupStart);
        }

        [Fact]
        public void GroupingPreservesUserSortsAfterExtensionAndSnapshotsRequestedMode()
        {
            var client = new FakeEverythingClient { MaxSortCount = 3 };
            var (state, _, _) = CreateSearchState(client);
            state.SetSort(SortBy.Name, descending: true);
            state.SetSecondarySort(0, SortBy.Size, descending: false);
            state.GroupBy = SearchGroupBy.Extension;

            var query = state.BuildSearchQuery();

            Assert.Equal(SearchGroupBy.Extension, query.GroupBy);
            Assert.Equal(SortBy.Extension, query.SortBy);
            Assert.False(query.SortDescending);
            Assert.Equal(new[] { (SortBy.Name, true), (SortBy.Size, false) }, query.SecondarySorts);
            Assert.Equal(SortBy.Name, state.EffectiveSortBy);

            var snapshot = state.CaptureSnapshot();
            state.GroupBy = SearchGroupBy.None;
            state.RestoreSnapshot(snapshot);

            Assert.Equal(SearchGroupBy.Extension, state.GroupBy);
            Assert.Equal(SearchGroupBy.Extension, state.BuildSearchQuery().GroupBy);
        }

        [Fact]
        public void GroupingIsUnavailableWhenItWouldDropARequestedSort()
        {
            var client = new FakeEverythingClient { MaxSortCount = 3 };
            var (state, _, _) = CreateSearchState(client);
            state.SetSort(SortBy.Name, descending: false);
            state.SetSecondarySort(0, SortBy.Size, descending: true);
            state.SetSecondarySort(1, SortBy.DateModified, descending: false);
            state.GroupBy = SearchGroupBy.Extension;

            var query = state.BuildSearchQuery();

            Assert.Equal(SearchGroupBy.None, query.GroupBy);
            Assert.Equal(SortBy.Name, query.SortBy);
            Assert.Equal(new[] { (SortBy.Size, true), (SortBy.DateModified, false) }, query.SecondarySorts);
            Assert.False(string.IsNullOrWhiteSpace(state.GroupingUnavailableReason));
        }

        [Fact]
        public void GroupingIsUnavailableOutsideDetailsAndListAndReactivatesWhenReturning()
        {
            var client = new FakeEverythingClient { MaxSortCount = 3, SupportsExtensionGrouping = true };
            var (state, _, settings) = CreateSearchState(client);
            state.GroupBy = SearchGroupBy.Extension;

            settings.ResultViewMode = SearchResultsViewMode.SmallIcons.ToString();

            Assert.Equal(SearchGroupBy.Extension, state.GroupBy);
            Assert.Equal(SearchGroupBy.None, state.BuildSearchQuery().GroupBy);
            Assert.False(state.CanGroupByExtension);
            Assert.Contains("Details and List", state.GroupingUnavailableReason);

            settings.ResultViewMode = SearchResultsViewMode.Details.ToString();

            Assert.Equal(SearchGroupBy.Extension, state.BuildSearchQuery().GroupBy);
            Assert.True(state.CanGroupByExtension);
        }

        [Fact]
        public async Task AlreadyCancelledGroupedFetchDoesNotQueryOrMaterializeResults()
        {
            var client = new FakeEverythingClient { Results = new List<SearchResult> { Result(@"C:\a.txt", "txt") } };
            var materialized = false;
            var query = new SearchQuery(
                "",
                SortBy.Extension,
                false,
                false,
                false,
                false,
                false,
                GroupBy: SearchGroupBy.Extension
            );
            var provider = new EverythingItemsProvider(client, query, _ => materialized = true);
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            var page = await provider.FetchRange(0, 1, isAsync: false, cts.Token);

            Assert.Empty(page);
            Assert.Equal(0, client.RangeQueries);
            Assert.False(materialized);
        }

        [Fact]
        public async Task TurningGroupingOffDoesNotFetchPredecessorOrDecorateRows()
        {
            var client = new FakeEverythingClient
            {
                Results = new List<SearchResult> { Result(@"C:\a.txt", "txt"), Result(@"C:\b.zip", "zip") },
            };
            var query = new SearchQuery("", SortBy.Name, false, false, false, false, false);
            var provider = new EverythingItemsProvider(client, query);

            var page = await provider.FetchRange(1, 1, isAsync: false, CancellationToken.None);

            Assert.Single(page);
            Assert.False(page[0].IsGroupStart);
            Assert.Null(page[0].GroupHeader);
            Assert.Equal(1, client.LastRangeStartIndex);
            Assert.Equal(1, client.LastRangePageSize);
        }

        [Fact]
        public void GroupHeaderConverterDisplaysDotAndLocalizedEmptyExtensionLabel()
        {
            var converter = new SearchExtensionGroupHeaderConverter();

            Assert.Equal(".txt", converter.Convert("txt", typeof(string), null, CultureInfo.InvariantCulture));
            Assert.Equal(".txt", converter.Convert(".txt", typeof(string), null, CultureInfo.InvariantCulture));
            Assert.Equal(
                EverythingToolbar.Properties.Resources.SearchResultsGroupNoExtension,
                converter.Convert(null, typeof(string), null, CultureInfo.InvariantCulture)
            );
        }

        [Fact]
        public void ViewModeSwitchRefreshesEffectiveOrderingOnceAndClearsIndexSelection()
        {
            var client = new FakeEverythingClient
            {
                PathCorpus = new[] { @"C:\alpha\pick-a.txt", @"C:\beta\pick-b.zip" },
            };
            var (state, _, settings) = CreateSearchState(client);
            state.SearchTerm = "pick";
            state.GroupBy = SearchGroupBy.Extension;
            var vocabulary = new TokenVocabulary();
            var candidates = new SymSpellCandidateProvider(vocabulary);
            using var refresher = new VocabularyRefresher(
                client,
                vocabulary,
                candidates,
                settings,
                Path.Combine(Path.GetTempPath(), "etb-group-view-" + Guid.NewGuid().ToString("N"))
            );
            var typoClient = new TypoFallbackClient(client, new FallbackQueryPlanner(), settings);
            using var session = new SearchSession(state, client, settings, refresher, typoClient);

            session.Start();
            Assert.Equal(SearchGroupBy.Extension, client.LastQuery!.GroupBy);
            Assert.Equal(1, client.CorpusCountQueries);

            session.SelectedIndex = 1;
            ResultViewModeSettings.SetMode(settings, SearchResultsViewMode.SmallIcons);

            Assert.Equal(SearchGroupBy.None, client.LastQuery!.GroupBy);
            Assert.Equal(-1, session.SelectedIndex);
            Assert.Equal(2, client.CorpusCountQueries);

            session.SelectedIndex = 1;
            ResultViewModeSettings.SetMode(settings, SearchResultsViewMode.List);

            Assert.Equal(SearchGroupBy.Extension, client.LastQuery!.GroupBy);
            Assert.Equal(-1, session.SelectedIndex);
            Assert.Equal(3, client.CorpusCountQueries);
        }

        private static SearchResult Result(string fullPath, string? extension) =>
            new(
                fullPath,
                System.IO.Path.GetFileName(fullPath),
                fullPath,
                IsFile: true,
                FileSize: 0,
                default,
                Extension: extension
            );

        private static (SearchState State, FilterProvider Filters, ISettings Settings) CreateSearchState(
            FakeEverythingClient client
        )
        {
            var settings = TestSettingsFactory.Create(typoTolerantSearchEnabled: false);
            var names = new StubFilterNames();
            var defaultProvider = new DefaultFilterProvider(names, settings);
            var everythingProvider = new EverythingFilterProvider(
                names,
                new StubNotifier(),
                new StubShellDialogs(),
                settings
            );
            var filters = new FilterProvider(defaultProvider, everythingProvider, settings);
            var history = new SearchHistory(settings);
            return (new SearchState(history, filters, settings, client), filters, settings);
        }

        private sealed class StubFilterNames : IFilterNames
        {
            public string All => "All";
            public string File => "File";
            public string Folder => "Folder";
            public string Audio => "Audio";
            public string Compressed => "Compressed";
            public string Document => "Document";
            public string Executable => "Executable";
            public string Picture => "Picture";
            public string Video => "Video";
        }

        private sealed class StubNotifier : INotifier
        {
            public void ShowError(string messageResourceKey, string? detail = null) { }

            public void ShowInformation(string messageResourceKey) { }
        }

        private sealed class StubShellDialogs : IShellDialogs
        {
            public void OpenWith(string filePath) { }

            public void OpenParentFolderAndSelect(string filePath) { }

            public void ShowFileProperties(string filePath) { }

            public void ShowWindowsContextMenu(string filePath) { }

            public string? BrowseForFile(string filterLabel, string filterPattern, string? initialDirectory) => null;
        }
    }
}
