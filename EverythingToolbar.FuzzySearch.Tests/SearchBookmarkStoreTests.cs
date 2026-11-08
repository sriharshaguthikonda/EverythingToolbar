using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using EverythingToolbar.App;
using EverythingToolbar.App.Search;
using EverythingToolbar.App.Services;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Platform;
using EverythingToolbar.Core.Search;
using EverythingToolbar.Core.Services;
using EverythingToolbar.FuzzySearch.Tests.Support;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Local bookmark store: add/replace-by-name (case-insensitive dedup), remove, alphabetical
    /// (case-insensitive) ordering, bookmarks.json round-trip via an injected temp path, and
    /// corrupt files silently reading as absent — mirroring the SearchTabStore guarantees.
    /// </summary>
    public sealed class SearchBookmarkStoreTests : IDisposable
    {
        private readonly string _bookmarksPath = Path.Combine(
            Path.GetTempPath(),
            "etb-bookmarks-" + Guid.NewGuid().ToString("N") + ".json"
        );

        public void Dispose()
        {
            try
            {
                File.Delete(_bookmarksPath);
            }
            catch (IOException)
            {
                // Temp cleanup is best-effort.
            }
        }

        private SearchBookmarkStore CreateStore()
        {
            return new SearchBookmarkStore(_bookmarksPath);
        }

        private static (SearchState State, FilterProvider Filters, ISettings Settings) CreateSearchState()
        {
            var settings = TestSettingsFactory.Create(typoTolerantSearchEnabled: true);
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
            var state = new SearchState(history, filters, settings, new FakeEverythingClient());
            return (state, filters, settings);
        }

        private static (
            bool IsMatchCase,
            bool IsMatchPath,
            bool IsMatchWholeWord,
            bool IsMatchDiacritics,
            bool IsMatchPrefix,
            bool IsMatchSuffix,
            bool IsIgnorePunctuation,
            bool IsIgnoreWhitespace,
            bool IsRegExEnabled,
            bool IsHideResultOmissions,
            int SortBy,
            bool IsSortDescending
        ) CaptureSettingsDefaults(ISettings settings) =>
            (
                settings.IsMatchCase,
                settings.IsMatchPath,
                settings.IsMatchWholeWord,
                settings.IsMatchDiacritics,
                settings.IsMatchPrefix,
                settings.IsMatchSuffix,
                settings.IsIgnorePunctuation,
                settings.IsIgnoreWhitespace,
                settings.IsRegExEnabled,
                settings.IsHideResultOmissions,
                settings.SortBy,
                settings.IsSortDescending
            );

        [Fact]
        public void Add_IgnoresEmptyAndWhitespaceNames()
        {
            var store = CreateStore();

            store.Add("", "query", null, SortBy.Name, false);
            store.Add("   ", "query", null, SortBy.Name, false);

            Assert.Empty(store.Bookmarks);
        }

        [Fact]
        public void Add_TrimsName()
        {
            var store = CreateStore();

            store.Add("  notes  ", "notes ext:txt", null, SortBy.Name, false);

            var bookmark = Assert.Single(store.Bookmarks);
            Assert.Equal("notes", bookmark.Name);
        }

        [Fact]
        public void Add_ReplacesExistingNameCaseInsensitively()
        {
            var store = CreateStore();
            store.Add("Notes", "notes", "Text", SortBy.Name, false);

            store.Add("NOTES", "notes updated", null, SortBy.Size, true);

            var bookmark = Assert.Single(store.Bookmarks);
            Assert.Equal("notes updated", bookmark.SearchTerm);
            Assert.Null(bookmark.FilterName);
            Assert.Equal(SortBy.Size, bookmark.SortBy);
            Assert.True(bookmark.IsSortDescending);
        }

        [Fact]
        public void Remove_RemovesByNameCaseInsensitively_AndReturnsFalseWhenAbsent()
        {
            var store = CreateStore();
            store.Add("Notes", "notes", null, SortBy.Name, false);

            Assert.True(store.Remove("NOTES"));
            Assert.Empty(store.Bookmarks);
            Assert.False(store.Remove("Notes"));
        }

        [Fact]
        public void Bookmarks_AreSortedAlphabeticallyCaseInsensitive()
        {
            var store = CreateStore();

            store.Add("zeta", "z", null, SortBy.Name, false);
            store.Add("Alpha", "a", null, SortBy.Name, false);
            store.Add("beta", "b", null, SortBy.Name, false);
            store.Add("delta", "d", null, SortBy.Name, false);

            Assert.Equal(["Alpha", "beta", "delta", "zeta"], store.Bookmarks.Select(b => b.Name).ToList());
        }

        [Fact]
        public void RoundTrip_PreservesBookmarksAcrossInstances()
        {
            var store = CreateStore();
            store.Add("Notes", "notes ext:txt", "Text", SortBy.DateModified, true);
            store.Add("All Music", " *.mp3", null, SortBy.Name, false);

            var reloaded = CreateStore();
            reloaded.Load();

            Assert.Equal(2, reloaded.Bookmarks.Count);
            var music = reloaded.Bookmarks[0];
            Assert.Equal("All Music", music.Name);
            Assert.Null(music.FilterName);
            var notes = reloaded.Bookmarks[1];
            Assert.Equal("Notes", notes.Name);
            Assert.Equal("notes ext:txt", notes.SearchTerm);
            Assert.Equal("Text", notes.FilterName);
            Assert.Equal(SortBy.DateModified, notes.SortBy);
            Assert.True(notes.IsSortDescending);
            Assert.Null(notes.Options);
        }

        [Fact]
        public void AddFromCurrentState_CapturesAndRestoresFullState_WithoutChangingSettingsDefaults()
        {
            var (state, filters, settings) = CreateSearchState();
            var settingsDefaults = CaptureSettingsDefaults(settings);
            state.SearchTerm = "design notes";
            state.Filter = filters.Filters.First();
            state.SetSort(SortBy.DateModified, true);
            state.IsMatchCase = true;
            state.IsMatchPath = true;
            state.IsMatchWholeWord = false;
            state.IsMatchDiacritics = true;
            state.IsMatchPrefix = false;
            state.IsMatchSuffix = true;
            state.IsIgnorePunctuation = true;
            state.IsIgnoreWhitespace = false;
            state.IsRegExEnabled = true;
            state.IsHideResultOmissions = true;
            state.GroupBy = SearchGroupBy.Extension;
            state.SetSecondarySort(0, SortBy.Size, true);
            state.SetSecondarySort(1, SortBy.Path, false);

            var store = CreateStore();
            store.AddFromCurrentState("Full search", state);

            Assert.Equal(settingsDefaults, CaptureSettingsDefaults(settings));
            var captured = Assert.Single(store.Bookmarks);
            Assert.Equal("design notes", captured.SearchTerm);
            Assert.Equal(state.Filter.Name, captured.FilterName);
            Assert.Equal(SortBy.DateModified, captured.SortBy);
            Assert.True(captured.IsSortDescending);
            Assert.NotNull(captured.Options);
            Assert.Equal(SearchGroupBy.Extension, captured.Options.GroupBy);
            Assert.True(captured.Options.ApplyGrouping);
            Assert.Equal([SortBy.Size, SortBy.Path], captured.Options.SecondarySorts.Select(sort => sort.SortBy));
            Assert.Equal([true, false], captured.Options.SecondarySorts.Select(sort => sort.Descending));

            // Later state changes cannot mutate the saved option snapshot.
            state.SetSecondarySort(0, SortBy.Name, false);
            Assert.Equal(SortBy.Size, captured.Options.SecondarySorts[0].SortBy);

            var reloadedStore = CreateStore();
            reloadedStore.Load();
            var reloaded = Assert.Single(reloadedStore.Bookmarks);
            var reloadedOptions = Assert.IsType<SearchBookmarkOptions>(reloaded.Options);
            Assert.Equal(captured.Options.IsMatchCase, reloadedOptions.IsMatchCase);
            Assert.Equal(captured.Options.IsMatchPath, reloadedOptions.IsMatchPath);
            Assert.Equal(captured.Options.IsMatchWholeWord, reloadedOptions.IsMatchWholeWord);
            Assert.Equal(captured.Options.IsMatchDiacritics, reloadedOptions.IsMatchDiacritics);
            Assert.Equal(captured.Options.IsMatchPrefix, reloadedOptions.IsMatchPrefix);
            Assert.Equal(captured.Options.IsMatchSuffix, reloadedOptions.IsMatchSuffix);
            Assert.Equal(captured.Options.IsIgnorePunctuation, reloadedOptions.IsIgnorePunctuation);
            Assert.Equal(captured.Options.IsIgnoreWhitespace, reloadedOptions.IsIgnoreWhitespace);
            Assert.Equal(captured.Options.IsRegExEnabled, reloadedOptions.IsRegExEnabled);
            Assert.Equal(captured.Options.IsHideResultOmissions, reloadedOptions.IsHideResultOmissions);
            Assert.Equal(captured.Options.GroupBy, reloadedOptions.GroupBy);
            Assert.Equal(captured.Options.ApplyGrouping, reloadedOptions.ApplyGrouping);
            Assert.Equal(captured.Options.SecondarySorts.ToArray(), reloadedOptions.SecondarySorts.ToArray());

            var (restored, restoredFilters, restoredSettings) = CreateSearchState();
            var restoredDefaults = CaptureSettingsDefaults(restoredSettings);
            restored.SearchTerm = reloaded.SearchTerm;
            restored.Filter = restoredFilters.Filters.Single(filter => filter.Name == reloaded.FilterName);
            restored.SetSort(reloaded.SortBy, reloaded.IsSortDescending);
            restored.SetSecondarySort(0, SortBy.Name, false);
            reloaded.ApplyOptionsTo(restored);

            Assert.Equal("design notes", restored.SearchTerm);
            Assert.Equal(reloaded.FilterName, restored.Filter.Name);
            Assert.Equal(SortBy.DateModified, restored.EffectiveSortBy);
            Assert.True(restored.EffectiveIsSortDescending);
            Assert.True(restored.IsMatchCase);
            Assert.True(restored.IsMatchPath);
            Assert.False(restored.IsMatchWholeWord);
            Assert.True(restored.IsMatchDiacritics);
            Assert.False(restored.IsMatchPrefix);
            Assert.True(restored.IsMatchSuffix);
            Assert.True(restored.IsIgnorePunctuation);
            Assert.False(restored.IsIgnoreWhitespace);
            Assert.True(restored.IsRegExEnabled);
            Assert.True(restored.IsHideResultOmissions);
            Assert.Equal(SearchGroupBy.Extension, restored.GroupBy);
            var restoredSecondarySorts = restored.SecondarySorts!;
            Assert.Equal([SortBy.Size, SortBy.Path], restoredSecondarySorts.Select(sort => sort.SortBy));
            Assert.Equal([true, false], restoredSecondarySorts.Select(sort => sort.Descending));
            Assert.Equal(settingsDefaults, CaptureSettingsDefaults(settings));
            Assert.Equal(restoredDefaults, CaptureSettingsDefaults(restoredSettings));
        }

        [Fact]
        public void Rename_PreservesContentsAndOrderAcrossReload()
        {
            var store = CreateStore();
            store.Add("zeta", "z query", null, SortBy.Size, true);
            store.Add("Alpha", "a query", "Text", SortBy.DateModified, false);

            Assert.True(store.Rename("zeta", "beta"));

            var reloaded = CreateStore();
            reloaded.Load();

            Assert.Equal(2, reloaded.Bookmarks.Count);
            // Sorted order is preserved (Alpha, beta, delta-style) after the rename + reload.
            Assert.Equal(["Alpha", "beta"], reloaded.Bookmarks.Select(b => b.Name).ToList());

            var renamed = Assert.Single(reloaded.Bookmarks, b => b.Name == "beta");
            Assert.Equal("z query", renamed.SearchTerm);
            Assert.Null(renamed.FilterName);
            Assert.Equal(SortBy.Size, renamed.SortBy);
            Assert.True(renamed.IsSortDescending);

            var alpha = Assert.Single(reloaded.Bookmarks, b => b.Name == "Alpha");
            Assert.Equal("a query", alpha.SearchTerm);
            Assert.Equal("Text", alpha.FilterName);
            Assert.Equal(SortBy.DateModified, alpha.SortBy);
            Assert.False(alpha.IsSortDescending);
        }

        [Fact]
        public void Rename_TrimsNewNameAndSucceedsForCaseOnlyChange()
        {
            var store = CreateStore();
            store.Add("Notes", "notes ext:txt", "Text", SortBy.DateModified, true);

            Assert.True(store.Rename("notes", "  NOTES  "));

            var bookmark = Assert.Single(store.Bookmarks);
            Assert.Equal("NOTES", bookmark.Name);
            Assert.Equal("notes ext:txt", bookmark.SearchTerm);
            Assert.Equal("Text", bookmark.FilterName);
            Assert.Equal(SortBy.DateModified, bookmark.SortBy);
            Assert.True(bookmark.IsSortDescending);
        }

        [Fact]
        public void Rename_BlankTargetFailsWithoutChangingEntries()
        {
            var store = CreateStore();
            store.Add("Notes", "notes", null, SortBy.Name, false);

            Assert.False(store.Rename("Notes", ""));
            Assert.False(store.Rename("Notes", "   "));
            Assert.False(store.Rename("Notes", null));

            var bookmark = Assert.Single(store.Bookmarks);
            Assert.Equal("Notes", bookmark.Name);
            Assert.Equal("notes", bookmark.SearchTerm);
        }

        [Fact]
        public void Rename_MissingCurrentFailsWithoutChangingEntries()
        {
            var store = CreateStore();
            store.Add("Notes", "notes", null, SortBy.Name, false);

            Assert.False(store.Rename("Absent", "Renamed"));
            Assert.False(store.Rename(null, "Renamed"));

            var bookmark = Assert.Single(store.Bookmarks);
            Assert.Equal("Notes", bookmark.Name);
            Assert.Equal("notes", bookmark.SearchTerm);
        }

        [Fact]
        public void Rename_DuplicateTargetFailsWithoutChangingEntries()
        {
            var store = CreateStore();
            store.Add("Notes", "notes", null, SortBy.Name, false);
            store.Add("Music", "music", null, SortBy.Size, false);

            Assert.False(store.Rename("Notes", "MUSIC"));

            Assert.Equal(2, store.Bookmarks.Count);
            var notes = Assert.Single(store.Bookmarks, b => b.Name == "Notes");
            Assert.Equal("notes", notes.SearchTerm);
            var music = Assert.Single(store.Bookmarks, b => b.Name == "Music");
            Assert.Equal("music", music.SearchTerm);
        }

        [Fact]
        public void Rename_PreservesCapturedOptionsAfterReload()
        {
            var (state, _, _) = CreateSearchState();
            state.IsMatchCase = true;
            state.SetSecondarySort(0, SortBy.Size, true);
            var store = CreateStore();
            store.AddFromCurrentState("Original", state);

            Assert.True(store.Rename("Original", "Renamed"));

            var reloaded = CreateStore();
            reloaded.Load();
            var bookmark = Assert.Single(reloaded.Bookmarks);
            Assert.Equal("Renamed", bookmark.Name);
            Assert.True(bookmark.Options!.IsMatchCase);
            Assert.Equal(new SearchBookmarkSort(SortBy.Size, true), Assert.Single(bookmark.Options.SecondarySorts));
        }

        [Fact]
        public void AddFromCurrentState_WithNoExtraSorts_ClearsExistingExtraSortsWhenApplied()
        {
            var (source, _, _) = CreateSearchState();
            source.SearchTerm = "plain query";

            var store = CreateStore();
            store.AddFromCurrentState("No extra sorts", source);
            var bookmark = Assert.Single(store.Bookmarks);
            Assert.Empty(bookmark.Options!.SecondarySorts);

            var (target, _, _) = CreateSearchState();
            target.SetSecondarySort(0, SortBy.Size, true);
            bookmark.ApplyOptionsTo(target);

            Assert.Null(target.SecondarySorts);
        }

        [Fact]
        public void Load_LegacyVersionOneBookmarkWithoutOptions_LeavesLocalFlagsAndExtraSortsUntouched()
        {
            File.WriteAllText(
                _bookmarksPath,
                """{"Version":1,"Bookmarks":[{"Name":"Legacy","SearchTerm":"old query","FilterName":null,"SortBy":0,"IsSortDescending":false}]}"""
            );

            var store = CreateStore();
            store.Load();
            var bookmark = Assert.Single(store.Bookmarks);
            Assert.Null(bookmark.Options);

            var (state, _, _) = CreateSearchState();
            state.IsMatchCase = true;
            state.IsMatchDiacritics = true;
            state.SetSecondarySort(0, SortBy.Size, true);

            bookmark.ApplyOptionsTo(state);

            Assert.True(state.IsMatchCase);
            Assert.True(state.IsMatchDiacritics);
            Assert.Equal(SortBy.Size, Assert.Single(state.SecondarySorts!).SortBy);
        }

        [Fact]
        public void Load_LegacyOptionsWithoutApplyMarkers_RestoresFlagsAndClearsSecondarySorts()
        {
            File.WriteAllText(
                _bookmarksPath,
                """{"Version":1,"Bookmarks":[{"Name":"Legacy options","SearchTerm":"old query","FilterName":"Text","SortBy":0,"IsSortDescending":false,"Options":{"IsMatchCase":true,"IsMatchPath":false,"IsMatchWholeWord":true,"IsMatchDiacritics":false,"IsMatchPrefix":true,"IsMatchSuffix":false,"IsIgnorePunctuation":true,"IsIgnoreWhitespace":false,"IsRegExEnabled":true,"IsHideResultOmissions":false,"SecondarySorts":[]}}]}"""
            );

            var store = CreateStore();
            store.Load();
            var bookmark = Assert.Single(store.Bookmarks);
            Assert.Null(bookmark.ApplyFilter);
            Assert.Null(bookmark.ApplySort);
            Assert.Null(bookmark.Options!.ApplySecondarySorts);

            var (state, _, _) = CreateSearchState();
            state.SetSecondarySort(0, SortBy.Size, true);
            state.GroupBy = SearchGroupBy.Extension;

            bookmark.ApplyOptionsTo(state);

            Assert.True(state.IsMatchCase);
            Assert.False(state.IsMatchPath);
            Assert.True(state.IsMatchWholeWord);
            Assert.False(state.IsMatchDiacritics);
            Assert.True(state.IsMatchPrefix);
            Assert.False(state.IsMatchSuffix);
            Assert.True(state.IsIgnorePunctuation);
            Assert.False(state.IsIgnoreWhitespace);
            Assert.True(state.IsRegExEnabled);
            Assert.False(state.IsHideResultOmissions);
            Assert.Null(state.SecondarySorts);
            Assert.Equal(SearchGroupBy.Extension, state.GroupBy);
        }

        [Fact]
        public void Load_LegacyOptionsWithMissingFlags_UsesPreviousFalseDefaults()
        {
            File.WriteAllText(
                _bookmarksPath,
                """{"Version":1,"Bookmarks":[{"Name":"Partial legacy options","SearchTerm":"old query","FilterName":null,"SortBy":0,"IsSortDescending":false,"Options":{"IsMatchCase":true,"SecondarySorts":[]}}]}"""
            );

            var store = CreateStore();
            store.Load();
            var bookmark = Assert.Single(store.Bookmarks);

            Assert.True(bookmark.Options!.IsMatchCase);
            Assert.False(bookmark.Options.IsMatchPath);
            Assert.False(bookmark.Options.IsMatchWholeWord);
            Assert.False(bookmark.Options.IsMatchDiacritics);
            Assert.False(bookmark.Options.IsMatchPrefix);
            Assert.False(bookmark.Options.IsMatchSuffix);
            Assert.False(bookmark.Options.IsIgnorePunctuation);
            Assert.False(bookmark.Options.IsIgnoreWhitespace);
            Assert.False(bookmark.Options.IsRegExEnabled);
            Assert.False(bookmark.Options.IsHideResultOmissions);
        }

        [Fact]
        public void SavedFile_IsVersionedJson()
        {
            var store = CreateStore();
            store.Add("Notes", "notes", null, SortBy.Name, false);

            var json = File.ReadAllText(_bookmarksPath);
            var document = JsonDocument.Parse(json);

            Assert.Equal(1, document.RootElement.GetProperty("Version").GetInt32());
            Assert.Equal(1, document.RootElement.GetProperty("Bookmarks").GetArrayLength());
        }

        [Fact]
        public void Load_CorruptFile_IsIgnored()
        {
            File.WriteAllText(_bookmarksPath, "{ this is not json");

            var store = CreateStore();
            store.Load();

            Assert.Empty(store.Bookmarks);
        }

        [Fact]
        public void Load_WrongSchemaVersion_IsIgnored()
        {
            var store = CreateStore();
            store.Add("Notes", "notes", null, SortBy.Name, false);
            File.WriteAllText(_bookmarksPath, """{"Version":999,"Bookmarks":[]}""");

            var reloaded = CreateStore();
            reloaded.Load();

            Assert.Empty(reloaded.Bookmarks);
        }

        [Fact]
        public void Load_MissingFile_YieldsEmptyStore()
        {
            var store = CreateStore();
            store.Load();

            Assert.Empty(store.Bookmarks);
        }

        [Fact]
        public void Load_SkipsEntriesWithBlankNames()
        {
            File.WriteAllText(
                _bookmarksPath,
                """{"Version":1,"Bookmarks":[{"Name":"  ","SearchTerm":"x","FilterName":null,"SortBy":0,"IsSortDescending":false},{"Name":"Notes","SearchTerm":"notes","FilterName":null,"SortBy":0,"IsSortDescending":false}]}"""
            );

            var store = CreateStore();
            store.Load();

            var bookmark = Assert.Single(store.Bookmarks);
            Assert.Equal("Notes", bookmark.Name);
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
