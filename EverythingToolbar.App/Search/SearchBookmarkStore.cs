using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using EverythingToolbar.App.Helpers;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Search;

namespace EverythingToolbar.App.Search
{
    /// <summary>The outcome of importing native Everything bookmark rows into the local store.</summary>
    public sealed record SearchBookmarkImportResult(
        int ImportedCount,
        IReadOnlyList<EverythingBookmarkImportIssue> Issues
    );

    /// <summary>
    /// Local search bookmarks backing the expanded window's Bookmarks menu (the Everything 3 SDK
    /// has no bookmark API, so the store is fully local). Persistence goes to
    /// %APPDATA%\EverythingToolbar\bookmarks.json and mirrors SearchTabStore exactly: versioned
    /// JSON, atomic tmp+move writes, corrupt/absent/wrong-version files silently read as empty,
    /// and an injectable file path for tests. Bookmarks are kept sorted alphabetically
    /// (case-insensitive); Add replaces an existing bookmark with the same name
    /// (case-insensitive) instead of duplicating it.
    /// </summary>
    public sealed class SearchBookmarkStore
    {
        public const int SchemaVersion = 1;

        private readonly string _filePath;
        private bool _loaded;

        public ObservableCollection<SearchBookmark> Bookmarks { get; } = new();

        public SearchBookmarkStore()
            : this(Path.Combine(ConfigPaths.GetConfigDirectory(), "bookmarks.json")) { }

        public SearchBookmarkStore(string filePath)
        {
            _filePath = filePath;
        }

        /// <summary>
        /// Loads bookmarks.json once per app run (first expanded-window show). Missing, corrupt or
        /// schema-incompatible files yield an empty bookmark list.
        /// </summary>
        public void Load()
        {
            if (_loaded)
                return;
            _loaded = true;

            LoadBookmarks(SearchBookmarkFile.Load(_filePath));
        }

        private void LoadBookmarks(SearchBookmarkFile.BookmarksFileDto? dto)
        {
            if (dto?.Bookmarks is null)
                return;

            foreach (var bookmarkDto in dto.Bookmarks)
            {
                if (bookmarkDto is null || string.IsNullOrWhiteSpace(bookmarkDto.Name))
                    continue;

                InsertSorted(
                    new SearchBookmark(
                        bookmarkDto.Name.Trim(),
                        bookmarkDto.SearchTerm ?? "",
                        bookmarkDto.FilterName,
                        bookmarkDto.SortBy,
                        bookmarkDto.IsSortDescending,
                        bookmarkDto.Options,
                        bookmarkDto.ApplyFilter,
                        bookmarkDto.ApplySort
                    )
                );
            }
        }

        /// <summary>Persists bookmarks.json atomically.</summary>
        public void Save()
        {
            Save(Bookmarks);
        }

        private void Save(IEnumerable<SearchBookmark> bookmarks)
        {
            SearchBookmarkFile.Save(
                _filePath,
                new SearchBookmarkFile.BookmarksFileDto(
                    SchemaVersion,
                    bookmarks
                        .Select(b => new SearchBookmarkFile.BookmarkDto(
                            b.Name,
                            b.SearchTerm,
                            b.FilterName,
                            b.SortBy,
                            b.IsSortDescending,
                            b.Options,
                            b.ApplyFilter,
                            b.ApplySort
                        ))
                        .ToList()
                )
            );
        }

        /// <summary>
        /// Imports supported native bookmark rows. Parsing finishes before the existing collection
        /// or file is changed; existing names and duplicate names within the import are reported
        /// and preserved. The JSON file is saved once, atomically, only when rows were added.
        /// </summary>
        public bool TryImportEverythingBookmarksCsv(
            string? csv,
            Func<string, string?>? resolveFilterName,
            out SearchBookmarkImportResult result,
            out string error
        )
        {
            if (!EverythingImporter.TryParseBookmarksCsv(csv, resolveFilterName, out var parsed, out error))
            {
                result = new SearchBookmarkImportResult(0, Array.Empty<EverythingBookmarkImportIssue>());
                return false;
            }

            if (!SearchBookmarkFile.TryLoad(_filePath, out var existingFile, out var existingFileError))
            {
                error =
                    $"The existing bookmarks file cannot be loaded safely; import was cancelled. {existingFileError}";
                result = new SearchBookmarkImportResult(0, parsed.Issues);
                return false;
            }

            if (_loaded)
            {
                if (!MatchesPersistedBookmarks(existingFile))
                {
                    error =
                        "The existing bookmarks file changed after this store was loaded; import was cancelled to preserve both versions.";
                    result = new SearchBookmarkImportResult(0, parsed.Issues);
                    return false;
                }
            }
            else
            {
                _loaded = true;
                LoadBookmarks(existingFile);
            }

            var issues = parsed.Issues.ToList();
            var knownNames = new HashSet<string>(
                Bookmarks.Select(bookmark => bookmark.Name),
                StringComparer.OrdinalIgnoreCase
            );
            var toAdd = new List<SearchBookmark>();
            foreach (var imported in parsed.Bookmarks)
            {
                if (!knownNames.Add(imported.Bookmark.Name))
                {
                    issues.Add(
                        new EverythingBookmarkImportIssue(
                            imported.Row,
                            imported.Bookmark.Name,
                            "A bookmark with this name already exists; the existing bookmark was preserved."
                        )
                    );
                    continue;
                }

                toAdd.Add(imported.Bookmark);
            }

            if (toAdd.Count > 0)
            {
                var updated = Bookmarks
                    .Concat(toAdd)
                    .OrderBy(bookmark => bookmark.Name, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                Save(updated);

                Bookmarks.Clear();
                foreach (var bookmark in updated)
                    Bookmarks.Add(bookmark);
            }

            result = new SearchBookmarkImportResult(toAdd.Count, issues);
            return true;
        }

        private bool MatchesPersistedBookmarks(SearchBookmarkFile.BookmarksFileDto? dto)
        {
            if (dto?.Bookmarks is null)
                return Bookmarks.Count == 0;

            if (dto.Bookmarks.Count != Bookmarks.Count)
                return false;

            var remaining = Bookmarks.ToList();
            foreach (var persisted in dto.Bookmarks)
            {
                if (persisted is null)
                    return false;

                var index = remaining.FindIndex(bookmark => MatchesPersistedBookmark(bookmark, persisted));
                if (index < 0)
                    return false;
                remaining.RemoveAt(index);
            }

            return remaining.Count == 0;
        }

        private static bool MatchesPersistedBookmark(SearchBookmark bookmark, SearchBookmarkFile.BookmarkDto persisted)
        {
            if (
                !string.Equals(bookmark.Name, persisted.Name, StringComparison.Ordinal)
                || !string.Equals(bookmark.SearchTerm, persisted.SearchTerm ?? "", StringComparison.Ordinal)
                || !string.Equals(bookmark.FilterName, persisted.FilterName, StringComparison.Ordinal)
                || bookmark.SortBy != persisted.SortBy
                || bookmark.IsSortDescending != persisted.IsSortDescending
                || bookmark.ApplyFilter != persisted.ApplyFilter
                || bookmark.ApplySort != persisted.ApplySort
            )
            {
                return false;
            }

            var options = bookmark.Options;
            var persistedOptions = persisted.Options;
            if (options is null || persistedOptions is null)
                return options is null && persistedOptions is null;

            return options.IsMatchCase == persistedOptions.IsMatchCase
                && options.IsMatchPath == persistedOptions.IsMatchPath
                && options.IsMatchWholeWord == persistedOptions.IsMatchWholeWord
                && options.IsMatchDiacritics == persistedOptions.IsMatchDiacritics
                && options.IsMatchPrefix == persistedOptions.IsMatchPrefix
                && options.IsMatchSuffix == persistedOptions.IsMatchSuffix
                && options.IsIgnorePunctuation == persistedOptions.IsIgnorePunctuation
                && options.IsIgnoreWhitespace == persistedOptions.IsIgnoreWhitespace
                && options.IsRegExEnabled == persistedOptions.IsRegExEnabled
                && options.IsHideResultOmissions == persistedOptions.IsHideResultOmissions
                && options.ApplySecondarySorts == persistedOptions.ApplySecondarySorts
                && options.GroupBy == persistedOptions.GroupBy
                && options.ApplyGrouping == persistedOptions.ApplyGrouping
                && options.SecondarySorts.SequenceEqual(persistedOptions.SecondarySorts);
        }

        /// <summary>
        /// Adds a bookmark (name must be non-empty after trimming). An existing bookmark with the
        /// same name (case-insensitive) is replaced. The collection stays alphabetically sorted
        /// and the store is saved.
        /// </summary>
        public void Add(string name, string searchTerm, string? filterName, SortBy sortBy, bool isSortDescending)
        {
            Add(name, searchTerm, filterName, sortBy, isSortDescending, options: null);
        }

        /// <summary>
        /// Captures a bookmark from the current SearchState, including its effective sort, local
        /// match flags, and secondary/tertiary sorts. The state and its settings defaults are not
        /// modified.
        /// </summary>
        public void AddFromCurrentState(string name, SearchState searchState)
        {
            var snapshot = searchState.CaptureSnapshot();
            Add(
                name,
                snapshot.SearchTerm,
                snapshot.Filter?.Name,
                snapshot.SortBy,
                snapshot.IsSortDescending,
                SearchBookmarkOptions.Capture(snapshot)
            );
        }

        private void Add(
            string name,
            string searchTerm,
            string? filterName,
            SortBy sortBy,
            bool isSortDescending,
            SearchBookmarkOptions? options
        )
        {
            var trimmedName = (name ?? "").Trim();
            if (trimmedName.Length == 0)
                return;

            var existing = Find(trimmedName);
            if (existing is not null)
                Bookmarks.Remove(existing);

            InsertSorted(
                new SearchBookmark(trimmedName, searchTerm ?? "", filterName, sortBy, isSortDescending, options)
            );
            Save();
        }

        /// <summary>
        /// Renames a bookmark by its current name (case-insensitive), preserving its query, filter and
        /// sort contents. The new name is trimmed; blank targets fail. A different existing bookmark
        /// already using the target name (case-insensitive) fails without changing anything. On success
        /// the collection stays alphabetically sorted and the store is saved.
        /// </summary>
        public bool Rename(string? currentName, string? newName)
        {
            var trimmedName = (newName ?? "").Trim();
            var existing = Find((currentName ?? "").Trim());
            if (trimmedName.Length == 0 || existing is null)
                return false;

            var collision = Find(trimmedName);
            if (collision is not null && !ReferenceEquals(collision, existing))
                return false;

            Bookmarks.Remove(existing);
            InsertSorted(existing with { Name = trimmedName });
            Save();
            return true;
        }

        /// <summary>Removes the bookmark with the given name (case-insensitive). False if absent.</summary>
        public bool Remove(string name)
        {
            var existing = Find((name ?? "").Trim());
            if (existing is null)
                return false;

            Bookmarks.Remove(existing);
            Save();
            return true;
        }

        private SearchBookmark? Find(string name) =>
            Bookmarks.FirstOrDefault(b => string.Equals(b.Name, name, StringComparison.OrdinalIgnoreCase));

        private void InsertSorted(SearchBookmark bookmark)
        {
            var index = 0;
            while (
                index < Bookmarks.Count
                && string.Compare(Bookmarks[index].Name, bookmark.Name, StringComparison.OrdinalIgnoreCase) < 0
            )
            {
                index++;
            }
            Bookmarks.Insert(index, bookmark);
        }
    }

    /// <summary>Versioned bookmarks.json layout with atomic tmp+move writes.</summary>
    public static class SearchBookmarkFile
    {
        public sealed record BookmarksFileDto(int Version, List<BookmarkDto> Bookmarks);

        public sealed record BookmarkDto(
            string Name,
            string SearchTerm,
            string? FilterName,
            SortBy SortBy,
            bool IsSortDescending,
            [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
                SearchBookmarkOptions? Options = null,
            [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? ApplyFilter = null,
            [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? ApplySort = null
        );

        /// <summary>Null when the file is absent, unreadable, corrupt or schema-incompatible.</summary>
        public static BookmarksFileDto? Load(string path)
        {
            try
            {
                if (!File.Exists(path))
                    return null;

                var dto = JsonSerializer.Deserialize<BookmarksFileDto>(File.ReadAllText(path));
                if (dto is null || dto.Version != SearchBookmarkStore.SchemaVersion || dto.Bookmarks is null)
                    return null;

                return dto;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Reads a valid version-one file, treating a missing file as an empty store. Returns
        /// false for an existing unreadable, malformed, or unsupported file so import callers can
        /// avoid replacing data they cannot understand.
        /// </summary>
        public static bool TryLoad(string path, out BookmarksFileDto? dto, out string error)
        {
            dto = null;
            error = "";
            try
            {
                if (!File.Exists(path))
                    return true;

                var json = File.ReadAllText(path);
                using var document = JsonDocument.Parse(json);
                if (!TryValidateImportableJson(document.RootElement, out error))
                    return false;

                var loaded = JsonSerializer.Deserialize<BookmarksFileDto>(json);
                if (loaded is null)
                {
                    error = "The existing bookmarks file is empty or invalid JSON.";
                    return false;
                }

                if (loaded.Version != SearchBookmarkStore.SchemaVersion)
                {
                    error = $"The existing bookmarks file uses unsupported schema version {loaded.Version}.";
                    return false;
                }

                if (loaded.Bookmarks is null)
                {
                    error = "The existing bookmarks file has no bookmark list.";
                    return false;
                }

                dto = loaded;
                return true;
            }
            catch (Exception exception)
            {
                error = $"The existing bookmarks file could not be read: {exception.Message}";
                return false;
            }
        }

        private static bool TryValidateImportableJson(JsonElement root, out string error)
        {
            error = "";
            if (root.ValueKind != JsonValueKind.Object)
            {
                error = "The existing bookmarks file root is not an object.";
                return false;
            }

            if (!HasOnlyKnownProperties(root, "bookmarks file", ["Version", "Bookmarks"], out error))
                return false;
            if (
                !root.TryGetProperty("Version", out var version)
                || version.ValueKind != JsonValueKind.Number
                || !version.TryGetInt32(out _)
            )
            {
                error = "The existing bookmarks file has no valid schema version.";
                return false;
            }
            if (!root.TryGetProperty("Bookmarks", out var bookmarks) || bookmarks.ValueKind != JsonValueKind.Array)
            {
                error = "The existing bookmarks file has no valid bookmark list.";
                return false;
            }

            var bookmarkProperties = new[]
            {
                "Name",
                "SearchTerm",
                "FilterName",
                "SortBy",
                "IsSortDescending",
                "Options",
                "ApplyFilter",
                "ApplySort",
            };
            for (var index = 0; index < bookmarks.GetArrayLength(); index++)
            {
                var bookmark = bookmarks[index];
                if (bookmark.ValueKind != JsonValueKind.Object)
                {
                    error = $"Existing bookmark entry {index + 1} is not an object.";
                    return false;
                }

                if (!HasOnlyKnownProperties(bookmark, $"bookmark entry {index + 1}", bookmarkProperties, out error))
                    return false;

                if (
                    !bookmark.TryGetProperty("Name", out var name)
                    || name.ValueKind != JsonValueKind.String
                    || string.IsNullOrWhiteSpace(name.GetString())
                    || !string.Equals(name.GetString(), name.GetString()!.Trim(), StringComparison.Ordinal)
                )
                {
                    error = $"Existing bookmark entry {index + 1} has no usable name or would be renamed when loaded.";
                    return false;
                }
                if (!HasPropertyOfKind(bookmark, "SearchTerm", JsonValueKind.String))
                {
                    error = $"Existing bookmark '{name.GetString()}' has no valid search text.";
                    return false;
                }
                if (
                    !bookmark.TryGetProperty("SortBy", out var sortBy)
                    || sortBy.ValueKind != JsonValueKind.Number
                    || !sortBy.TryGetInt32(out _)
                )
                {
                    error = $"Existing bookmark '{name.GetString()}' has no valid sort value.";
                    return false;
                }
                if (!HasPropertyOfKind(bookmark, "IsSortDescending", JsonValueKind.True, JsonValueKind.False))
                {
                    error = $"Existing bookmark '{name.GetString()}' has no valid sort direction.";
                    return false;
                }

                if (bookmark.TryGetProperty("Options", out var options) && options.ValueKind != JsonValueKind.Null)
                {
                    if (options.ValueKind != JsonValueKind.Object)
                    {
                        error = $"Existing bookmark '{name.GetString()}' has invalid options.";
                        return false;
                    }

                    var optionProperties = new[]
                    {
                        "IsMatchCase",
                        "IsMatchPath",
                        "IsMatchWholeWord",
                        "IsMatchDiacritics",
                        "IsMatchPrefix",
                        "IsMatchSuffix",
                        "IsIgnorePunctuation",
                        "IsIgnoreWhitespace",
                        "IsRegExEnabled",
                        "IsHideResultOmissions",
                        "SecondarySorts",
                        "ApplySecondarySorts",
                        "GroupBy",
                        "ApplyGrouping",
                    };
                    if (
                        !HasOnlyKnownProperties(
                            options,
                            $"options for bookmark '{name.GetString()}'",
                            optionProperties,
                            out error
                        )
                    )
                        return false;

                    if (
                        options.TryGetProperty("SecondarySorts", out var secondarySorts)
                        && secondarySorts.ValueKind != JsonValueKind.Null
                    )
                    {
                        if (
                            secondarySorts.ValueKind != JsonValueKind.Array
                            || secondarySorts.GetArrayLength() > SearchState.MaxSecondarySorts
                        )
                        {
                            error = $"Existing bookmark '{name.GetString()}' has unsupported secondary sorts.";
                            return false;
                        }

                        for (var sortIndex = 0; sortIndex < secondarySorts.GetArrayLength(); sortIndex++)
                        {
                            var secondarySort = secondarySorts[sortIndex];
                            if (
                                secondarySort.ValueKind != JsonValueKind.Object
                                || !HasOnlyKnownProperties(
                                    secondarySort,
                                    "secondary sort",
                                    ["SortBy", "Descending"],
                                    out error
                                )
                                || !secondarySort.TryGetProperty("SortBy", out var secondarySortBy)
                                || secondarySortBy.ValueKind != JsonValueKind.Number
                                || !secondarySortBy.TryGetInt32(out _)
                                || !HasPropertyOfKind(
                                    secondarySort,
                                    "Descending",
                                    JsonValueKind.True,
                                    JsonValueKind.False
                                )
                            )
                            {
                                if (string.IsNullOrEmpty(error))
                                    error = $"Existing bookmark '{name.GetString()}' has an invalid secondary sort.";
                                return false;
                            }
                        }
                    }

                    if (
                        options.TryGetProperty("GroupBy", out var groupBy)
                        && groupBy.ValueKind != JsonValueKind.Null
                        && (
                            groupBy.ValueKind != JsonValueKind.Number
                            || !groupBy.TryGetInt32(out var groupByValue)
                            || !Enum.IsDefined((SearchGroupBy)groupByValue)
                        )
                    )
                    {
                        error = $"Existing bookmark '{name.GetString()}' has an unsupported grouping mode.";
                        return false;
                    }

                    if (
                        options.TryGetProperty("ApplyGrouping", out var applyGrouping)
                        && applyGrouping.ValueKind != JsonValueKind.Null
                        && applyGrouping.ValueKind is not JsonValueKind.True and not JsonValueKind.False
                    )
                    {
                        error = $"Existing bookmark '{name.GetString()}' has an invalid grouping marker.";
                        return false;
                    }
                }
            }

            return true;
        }

        private static bool HasOnlyKnownProperties(
            JsonElement element,
            string description,
            IEnumerable<string> allowedProperties,
            out string error
        )
        {
            var allowed = new HashSet<string>(allowedProperties, StringComparer.Ordinal);
            var found = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!found.Add(property.Name))
                {
                    error = $"The existing {description} contains duplicate '{property.Name}' fields.";
                    return false;
                }
                if (!allowed.Contains(property.Name))
                {
                    error = $"The existing {description} contains unsupported '{property.Name}' data.";
                    return false;
                }
            }

            error = "";
            return true;
        }

        private static bool HasPropertyOfKind(JsonElement element, string name, params JsonValueKind[] kinds)
        {
            return element.TryGetProperty(name, out var value) && kinds.Contains(value.ValueKind);
        }

        public static void Save(string path, BookmarksFileDto dto)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var tmp = path + ".tmp";
            try
            {
                File.WriteAllText(tmp, JsonSerializer.Serialize(dto));
                File.Move(tmp, path, overwrite: true);
            }
            finally
            {
                try
                {
                    if (File.Exists(tmp))
                        File.Delete(tmp);
                }
                catch (Exception)
                {
                    // Best-effort temp cleanup; the write itself has already resolved.
                }
            }
        }
    }
}
