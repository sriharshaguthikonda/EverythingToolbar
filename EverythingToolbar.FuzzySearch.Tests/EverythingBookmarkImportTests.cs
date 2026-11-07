using System;
using System.IO;
using System.Linq;
using EverythingToolbar.App.Search;
using EverythingToolbar.Core.Data;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    public sealed class EverythingBookmarkImportTests : IDisposable
    {
        private readonly string _bookmarksPath = Path.Combine(
            Path.GetTempPath(),
            "etb-bookmark-import-" + Guid.NewGuid().ToString("N") + ".json"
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

        [Fact]
        public void TryParseBookmarksCsv_Reordered15Header_MapsQuotedSearchAndRememberedSettings()
        {
            const string csv = """"
                Search,Sort,Descending,Name,Path,Whole Word,Type,Index,Filter,Case,Diacritic,Prefix,Suffix,Ignore Punctuation,Ignore Whitespace,Regex,Folder,Columns,View,File List,Host,Link Type,Macro,Key,Icon
                "two, ""quotes""",Date Recently Changed,1," Videos, ""HD"" ",0,,0,0,EVERYTHING,1,0,,1,0,,1,,,,,,0,,,
                """";

            var parsed = EverythingImporter.TryParseBookmarksCsv(
                csv,
                ResolveNativeFilter,
                out var result,
                out var error
            );

            Assert.True(parsed, error);
            Assert.Equal("", error);
            var imported = Assert.Single(result.Bookmarks);
            Assert.Equal(2, imported.Row);
            Assert.Equal("Videos, \"HD\"", imported.Bookmark.Name);
            Assert.Equal("two, \"quotes\"", imported.Bookmark.SearchTerm);
            Assert.Equal("All", imported.Bookmark.FilterName);
            Assert.True(imported.Bookmark.ApplyFilter);
            Assert.Equal(SortBy.DateRecentlyChanged, imported.Bookmark.SortBy);
            Assert.True(imported.Bookmark.IsSortDescending);
            Assert.True(imported.Bookmark.ApplySort);

            var options = Assert.IsType<SearchBookmarkOptions>(imported.Bookmark.Options);
            Assert.True(options.IsMatchCase);
            Assert.False(options.IsMatchPath);
            Assert.Null(options.IsMatchWholeWord);
            Assert.False(options.IsMatchDiacritics);
            Assert.Null(options.IsMatchPrefix);
            Assert.True(options.IsMatchSuffix);
            Assert.False(options.IsIgnorePunctuation);
            Assert.Null(options.IsIgnoreWhitespace);
            Assert.True(options.IsRegExEnabled);
            Assert.Null(options.IsHideResultOmissions);
            Assert.Empty(options.SecondarySorts);
            Assert.False(options.ApplySecondarySorts);
            Assert.Empty(result.Issues);
        }

        [Fact]
        public void TryParseBookmarksCsv_Legacy14Header_QuotedEmptySearchIsExplicitlyEmpty()
        {
            const string csv = """
                Name,Case,Whole Word,Path,Diacritic,Regex,Sort,Descending,Filter,Search,Index,File List,Host,Link Type,Macro,Key,View
                "Default",0,0,0,0,0,"Name",0,"EVERYTHING","",0,"","",1,,,
                """;

            var parsed = EverythingImporter.TryParseBookmarksCsv(
                csv,
                ResolveNativeFilter,
                out var result,
                out var error
            );

            Assert.True(parsed, error);
            var imported = Assert.Single(result.Bookmarks).Bookmark;
            Assert.Equal("Default", imported.Name);
            Assert.Equal("", imported.SearchTerm);
            Assert.Equal("All", imported.FilterName);
            Assert.True(imported.ApplyFilter);
            Assert.Equal(SortBy.Name, imported.SortBy);
            Assert.True(imported.ApplySort);
            // The published native sample has Case=0 and Link Type=1. Link Type is inert for
            // Index=0: official ETP documentation limits it to resolving remote ETP paths.
            Assert.False(imported.Options!.IsMatchCase);
            Assert.False(imported.Options.IsMatchWholeWord);
            Assert.Null(imported.Options.IsMatchPrefix);
            Assert.False(imported.Options.ApplySecondarySorts);
            Assert.Empty(result.Issues);
        }

        [Fact]
        public void TryParseBookmarksCsv_UnquotedEmptySearchIsReportedAsAmbiguous()
        {
            const string csv = "Name,Search,Index\n\"Explicit blank\",\"\",0\nUnquoted blank,,0";

            var parsed = EverythingImporter.TryParseBookmarksCsv(csv, null, out var result, out var error);

            Assert.True(parsed, error);
            var imported = Assert.Single(result.Bookmarks);
            Assert.Equal("Explicit blank", imported.Bookmark.Name);
            Assert.Equal("", imported.Bookmark.SearchTerm);
            var issue = Assert.Single(result.Issues);
            Assert.Equal(3, issue.Row);
            Assert.Equal("Unquoted blank", issue.Name);
            Assert.Contains("Search", issue.Reason, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("ambiguous", issue.Reason, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void TryParseBookmarksCsv_SkipsEverythingSlashCommandSearches()
        {
            const string csv = "Name,Search,Index\nMenu folders,/menu_folders=1,0";

            var parsed = EverythingImporter.TryParseBookmarksCsv(csv, null, out var result, out var error);

            Assert.True(parsed, error);
            Assert.Empty(result.Bookmarks);
            var issue = Assert.Single(result.Issues);
            Assert.Equal("Menu folders", issue.Name);
            Assert.Contains("slash commands", issue.Reason, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void TryParseBookmarksCsv_SkipsRowsWhoseNativeBehaviorCannotBeRepresented()
        {
            const string header =
                "Name,Type,Folder,Search,Filter,Columns,Sort,Descending,View,Index,File List,Host,Link Type,Macro,Key,Icon";
            var csv = string.Join(
                "\n",
                header,
                CsvRow(
                    "Supported",
                    "0",
                    "",
                    "file: *.txt",
                    null,
                    null,
                    "Name",
                    "0",
                    null,
                    "0",
                    null,
                    null,
                    "0",
                    null,
                    null,
                    null
                ),
                CsvRow(
                    "Direction without sort",
                    "0",
                    "",
                    "file: *.txt",
                    null,
                    null,
                    null,
                    "1",
                    null,
                    "0",
                    null,
                    null,
                    "1",
                    null,
                    null,
                    null
                ),
                CsvRow(
                    "Folder type",
                    "1",
                    "",
                    "file: *.txt",
                    null,
                    null,
                    "Name",
                    "0",
                    null,
                    "0",
                    null,
                    null,
                    "0",
                    null,
                    null,
                    null
                ),
                CsvRow(
                    "File list index",
                    "0",
                    "",
                    "file: *.txt",
                    null,
                    null,
                    "Name",
                    "0",
                    null,
                    "1",
                    null,
                    null,
                    "0",
                    null,
                    null,
                    null
                ),
                CsvRow(
                    "Custom columns",
                    "0",
                    "",
                    "file: *.txt",
                    null,
                    "Name;Path",
                    "Name",
                    "0",
                    null,
                    "0",
                    null,
                    null,
                    "0",
                    null,
                    null,
                    null
                ),
                CsvRow(
                    "Explicit view",
                    "0",
                    "",
                    "file: *.txt",
                    null,
                    null,
                    "Name",
                    "0",
                    "0",
                    "0",
                    null,
                    null,
                    "0",
                    null,
                    null,
                    null
                )
            );

            var parsed = EverythingImporter.TryParseBookmarksCsv(csv, null, out var result, out var error);

            Assert.True(parsed, error);
            Assert.Equal("Supported", Assert.Single(result.Bookmarks).Bookmark.Name);
            Assert.Equal(5, result.Issues.Count);
            Assert.Contains(
                result.Issues,
                issue =>
                    issue.Name == "Direction without sort"
                    && issue.Reason.Contains("Descending", StringComparison.OrdinalIgnoreCase)
            );
            Assert.Contains(
                result.Issues,
                issue =>
                    issue.Name == "Folder type" && issue.Reason.Contains("Type", StringComparison.OrdinalIgnoreCase)
            );
            Assert.Contains(
                result.Issues,
                issue =>
                    issue.Name == "File list index"
                    && issue.Reason.Contains("Index", StringComparison.OrdinalIgnoreCase)
            );
            Assert.Contains(
                result.Issues,
                issue =>
                    issue.Name == "Custom columns"
                    && issue.Reason.Contains("Columns", StringComparison.OrdinalIgnoreCase)
            );
            Assert.Contains(
                result.Issues,
                issue =>
                    issue.Name == "Explicit view" && issue.Reason.Contains("View", StringComparison.OrdinalIgnoreCase)
            );
        }

        [Fact]
        public void TryParseBookmarksCsv_ConflictingDiacriticAliasesRejectTheFile()
        {
            const string csv = "Name,Diacritic,Diacritics,Search,Index\nNotes,0,1,query,0";

            var parsed = EverythingImporter.TryParseBookmarksCsv(csv, null, out var result, out var error);

            Assert.False(parsed);
            Assert.Empty(result.Bookmarks);
            Assert.Contains("Diacritic", error, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("ambiguous", error, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void TryParseBookmarksCsv_MissingSearchHeaderRejectsTheFile()
        {
            const string csv = "Name,Index\nNotes,0";

            var parsed = EverythingImporter.TryParseBookmarksCsv(csv, null, out var result, out var error);

            Assert.False(parsed);
            Assert.Empty(result.Bookmarks);
            Assert.Contains("Search", error, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void TryParseBookmarksCsv_MalformedQuotesRejectTheWholeFile()
        {
            const string csv = "Name,Search,Index\n\"Broken name,query,0";

            var parsed = EverythingImporter.TryParseBookmarksCsv(csv, null, out var result, out var error);

            Assert.False(parsed);
            Assert.Empty(result.Bookmarks);
            Assert.NotEqual("", error);
        }

        [Fact]
        public void TryImportEverythingBookmarksCsv_PreservesCollisionsAndPersistsOptionalMarkers()
        {
            var store = new SearchBookmarkStore(_bookmarksPath);
            store.Load();
            store.Add("Docs", "existing query", "Text", SortBy.Size, true);

            const string header =
                "Name,Case,Whole Word,Path,Diacritic,Prefix,Suffix,Ignore Punctuation,Ignore Whitespace,Regex,Search,Filter,Sort,Descending,Index";
            var csv = string.Join(
                "\n",
                header,
                CsvRow(
                    "DOCS",
                    "1",
                    null,
                    "0",
                    "1",
                    null,
                    "1",
                    "0",
                    null,
                    "1",
                    "must not replace",
                    "EVERYTHING",
                    "Name",
                    "0",
                    "0"
                ),
                CsvRow("New", "1", null, "0", "1", null, "1", "0", null, "1", "file: *.txt", null, null, null, "0"),
                CsvRow(
                    "new",
                    "0",
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    "duplicate row",
                    null,
                    null,
                    null,
                    "0"
                ),
                CsvRow(
                    "Applied",
                    "1",
                    null,
                    "0",
                    "1",
                    null,
                    "1",
                    "0",
                    null,
                    "1",
                    "*.jpg",
                    "EVERYTHING",
                    "Date Modified",
                    "1",
                    "0"
                )
            );

            var importedCsv = store.TryImportEverythingBookmarksCsv(
                csv,
                ResolveNativeFilter,
                out var import,
                out var error
            );

            Assert.True(importedCsv, error);
            Assert.Equal(2, import.ImportedCount);
            Assert.Equal(2, import.Issues.Count);
            Assert.Contains(import.Issues, issue => issue.Row == 2 && issue.Name == "DOCS");
            Assert.Contains(import.Issues, issue => issue.Row == 4 && issue.Name == "new");

            var existing = Assert.Single(store.Bookmarks, bookmark => bookmark.Name == "Docs");
            Assert.Equal("existing query", existing.SearchTerm);
            var newBookmark = Assert.Single(store.Bookmarks, bookmark => bookmark.Name == "New");
            Assert.Equal("file: *.txt", newBookmark.SearchTerm);
            Assert.False(newBookmark.ApplyFilter);
            Assert.False(newBookmark.ApplySort);
            Assert.False(newBookmark.Options!.ApplySecondarySorts);
            Assert.Null(newBookmark.Options.IsMatchWholeWord);
            Assert.False(newBookmark.Options.IsMatchPath);

            var applied = Assert.Single(store.Bookmarks, bookmark => bookmark.Name == "Applied");
            Assert.Equal("All", applied.FilterName);
            Assert.True(applied.ApplyFilter);
            Assert.Equal(SortBy.DateModified, applied.SortBy);
            Assert.True(applied.IsSortDescending);
            Assert.True(applied.ApplySort);
            Assert.True(applied.Options!.IsMatchCase);
            Assert.False(applied.Options.IsIgnorePunctuation);

            var reloaded = new SearchBookmarkStore(_bookmarksPath);
            reloaded.Load();
            var persistedNew = Assert.Single(reloaded.Bookmarks, bookmark => bookmark.Name == "New");
            Assert.False(persistedNew.ApplyFilter);
            Assert.False(persistedNew.ApplySort);
            Assert.False(persistedNew.Options!.ApplySecondarySorts);
            Assert.Null(persistedNew.Options.IsMatchWholeWord);
            var persistedApplied = Assert.Single(reloaded.Bookmarks, bookmark => bookmark.Name == "Applied");
            Assert.True(persistedApplied.ApplyFilter);
            Assert.True(persistedApplied.ApplySort);
            Assert.True(persistedApplied.Options!.IsMatchCase);
        }

        [Theory]
        [InlineData("{ this is not json")]
        [InlineData("{\"Version\":999,\"Bookmarks\":[]}")]
        [InlineData("{\"Version\":1,\"Bookmarks\":[],\"FutureFeature\":true}")]
        [InlineData(
            "{\"Version\":1,\"Bookmarks\":[{\"Name\":\"Existing\",\"SearchTerm\":\"q\",\"SortBy\":0,\"IsSortDescending\":false,\"FutureFeature\":true}]}"
        )]
        [InlineData("{\"Version\":1,\"Bookmarks\":[{\"SearchTerm\":\"q\",\"SortBy\":0,\"IsSortDescending\":false}]}")]
        [InlineData(
            "{\"Version\":1,\"Bookmarks\":[{\"Name\":\" Existing \",\"SearchTerm\":\"q\",\"FilterName\":null,\"SortBy\":0,\"IsSortDescending\":false}]}"
        )]
        [InlineData("{\"Version\":1,\"Bookmarks\":[null]}")]
        [InlineData(
            "{\"Version\":1,\"Bookmarks\":[{\"Name\":\"Existing\",\"SearchTerm\":\"q\",\"SortBy\":0,\"IsSortDescending\":false,\"Options\":{\"FutureFeature\":true}}]}"
        )]
        public void TryImportEverythingBookmarksCsv_DoesNotOverwriteUnreadableUnsupportedOrLossyStore(
            string invalidBookmarksJson
        )
        {
            File.WriteAllText(_bookmarksPath, invalidBookmarksJson);
            var originalJson = File.ReadAllBytes(_bookmarksPath);
            var store = new SearchBookmarkStore(_bookmarksPath);

            var imported = store.TryImportEverythingBookmarksCsv(
                "Name,Search,Index\nNew,query,0",
                null,
                out var result,
                out var error
            );

            Assert.False(imported);
            Assert.Contains("existing bookmarks file", error, StringComparison.OrdinalIgnoreCase);
            Assert.Equal(0, result.ImportedCount);
            Assert.Empty(store.Bookmarks);
            Assert.Equal(originalJson, File.ReadAllBytes(_bookmarksPath));
        }

        [Fact]
        public void TryImportEverythingBookmarksCsv_RejectsStoreChangedAfterLoad()
        {
            var store = new SearchBookmarkStore(_bookmarksPath);
            store.Load();
            store.Add("Loaded", "loaded query", null, SortBy.Name, false);

            File.WriteAllText(
                _bookmarksPath,
                """{"Version":1,"Bookmarks":[{"Name":"External","SearchTerm":"external query","FilterName":null,"SortBy":0,"IsSortDescending":false}]}"""
            );
            var externalJson = File.ReadAllBytes(_bookmarksPath);

            var imported = store.TryImportEverythingBookmarksCsv(
                "Name,Search,Index\nNew,query,0",
                null,
                out var result,
                out var error
            );

            Assert.False(imported);
            Assert.Contains("changed", error, StringComparison.OrdinalIgnoreCase);
            Assert.Equal(0, result.ImportedCount);
            Assert.Equal(externalJson, File.ReadAllBytes(_bookmarksPath));
            Assert.Equal("Loaded", Assert.Single(store.Bookmarks).Name);
        }

        [Fact]
        public void TryImportEverythingBookmarksCsv_MergesFromValidatedFileBeforeInitialLoad()
        {
            File.WriteAllText(
                _bookmarksPath,
                """{"Version":1,"Bookmarks":[{"Name":"Existing","SearchTerm":"existing query","FilterName":null,"SortBy":0,"IsSortDescending":false}]}"""
            );
            var store = new SearchBookmarkStore(_bookmarksPath);

            var imported = store.TryImportEverythingBookmarksCsv(
                "Name,Search,Index\nNew,query,0",
                null,
                out var result,
                out var error
            );

            Assert.True(imported, error);
            Assert.Equal(1, result.ImportedCount);
            Assert.Equal(["Existing", "New"], store.Bookmarks.Select(bookmark => bookmark.Name));
            var reloaded = new SearchBookmarkStore(_bookmarksPath);
            reloaded.Load();
            Assert.Equal(["Existing", "New"], reloaded.Bookmarks.Select(bookmark => bookmark.Name));
        }

        [Fact]
        public void TryImportEverythingBookmarksCsv_ParseFailureLeavesExistingJsonByteForByteUnchanged()
        {
            var store = new SearchBookmarkStore(_bookmarksPath);
            store.Load();
            store.Add("Keep", "query", null, SortBy.Name, false);
            var originalJson = File.ReadAllBytes(_bookmarksPath);

            var imported = store.TryImportEverythingBookmarksCsv(
                "Name,Index\nNotes,0",
                null,
                out var result,
                out var error
            );

            Assert.False(imported);
            Assert.NotEqual("", error);
            Assert.Equal(0, result.ImportedCount);
            Assert.Equal(originalJson, File.ReadAllBytes(_bookmarksPath));
            Assert.Single(store.Bookmarks);
            Assert.Equal("Keep", store.Bookmarks[0].Name);
        }

        private static string? ResolveNativeFilter(string nativeName) =>
            string.Equals(nativeName, "EVERYTHING", StringComparison.OrdinalIgnoreCase) ? "All" : null;

        private static string CsvRow(params string?[] values) =>
            string.Join(",", values.Select(value => value is null ? "" : "\"" + value.Replace("\"", "\"\"") + "\""));
    }
}
