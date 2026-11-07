using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using EverythingToolbar.Core.Data;

namespace EverythingToolbar.App.Search
{
    /// <summary>One imported Everything 1.5 window: the named-session snapshot plus its tab count.</summary>
    public sealed record ImportedEverythingSession(SearchSessionSnapshot Snapshot, int TabCount);

    /// <summary>A single native bookmark row accepted by the conservative bookmark CSV importer.</summary>
    public sealed record ImportedEverythingBookmark(int Row, SearchBookmark Bookmark);

    /// <summary>A native bookmark row that was skipped with a user-visible explanation.</summary>
    public sealed record EverythingBookmarkImportIssue(int Row, string Name, string Reason);

    /// <summary>Accepted native bookmarks and rows skipped because the toolbar cannot preserve them.</summary>
    public sealed record EverythingBookmarkImportResult(
        IReadOnlyList<ImportedEverythingBookmark> Bookmarks,
        IReadOnlyList<EverythingBookmarkImportIssue> Issues
    );

    /// <summary>
    /// Result of parsing an Everything 1.5 Session JSON file: the windows that mapped cleanly
    /// (windows without tabs are skipped and counted in <see cref="SkippedWindows"/>, but their
    /// array position still counts toward the "Everything &lt;n&gt;" numbering of later windows).
    /// </summary>
    public sealed record EverythingSessionImportResult(
        IReadOnlyList<ImportedEverythingSession> Sessions,
        int SkippedWindows
    );

    /// <summary>
    /// Pure importer for Everything 1.5's own files (no disk access — callers read the file text
    /// and hand it in): Session-1.5a.json (an array of window objects, each with a "tabs" array
    /// and a "tab_cursel" active-tab index) maps one window to one
    /// <see cref="SearchSessionSnapshot"/> named "Everything &lt;n&gt;", and the search history
    /// CSV (header "Search,Search Count,Last Search Date") maps to plain search strings in file
    /// order (the count/date columns are ignored). Tolerant by design: every field may be absent
    /// (defaults: empty search, all match flags off, Name sort ascending, default filter),
    /// malformed JSON reports an error with an empty result, and malformed CSV rows are skipped.
    /// </summary>
    public static class EverythingImporter
    {
        /// <summary>
        /// Parses an Everything 1.5 Session JSON text into named-session snapshots. Returns false
        /// (with empty <paramref name="result"/> and a non-empty <paramref name="error"/>) when
        /// the text is not valid JSON or its root is not an array of window objects.
        /// </summary>
        /// <param name="filterProvider">
        /// Used to resolve imported filter names to our <see cref="Filter"/> instances; null (as
        /// in tests) leaves tab filters unresolved (null), mirroring SearchSessionStore's load
        /// pattern with a missing provider.
        /// </param>
        public static bool TryParseSessions(
            string? json,
            FilterProvider? filterProvider,
            out EverythingSessionImportResult result,
            out string error
        )
        {
            var sessions = new List<ImportedEverythingSession>();
            result = new EverythingSessionImportResult(sessions, 0);
            error = "";

            JsonDocument document;
            try
            {
                document = JsonDocument.Parse(json ?? string.Empty);
            }
            catch (JsonException e)
            {
                error = $"Not valid JSON: {e.Message}";
                return false;
            }

            using (document)
            {
                if (document.RootElement.ValueKind != JsonValueKind.Array)
                {
                    error = "Expected an array of Everything window objects.";
                    return false;
                }

                var skipped = 0;
                var windowIndex = 0;
                foreach (var window in document.RootElement.EnumerateArray())
                {
                    windowIndex++;
                    if (window.ValueKind != JsonValueKind.Object)
                    {
                        skipped++;
                        continue;
                    }

                    var tabs = new List<SearchTab>();
                    if (
                        window.TryGetProperty("tabs", out var tabsElement)
                        && tabsElement.ValueKind == JsonValueKind.Array
                    )
                    {
                        foreach (var tabElement in tabsElement.EnumerateArray())
                        {
                            if (tabElement.ValueKind == JsonValueKind.Object)
                                tabs.Add(ParseTab(tabElement, filterProvider));
                        }
                    }

                    if (tabs.Count == 0)
                    {
                        skipped++;
                        continue;
                    }

                    var activeIndex = Clamp(GetInt(window, "tab_cursel", 0), 0, tabs.Count - 1);
                    var snapshot = new SearchSessionSnapshot($"Everything {windowIndex}", tabs, activeIndex);
                    sessions.Add(new ImportedEverythingSession(snapshot, tabs.Count));
                }

                result = new EverythingSessionImportResult(sessions, skipped);
                return true;
            }
        }

        /// <summary>
        /// Parses an Everything search history CSV (header "Search,Search Count,Last Search Date")
        /// into search strings in file order (file order is most-recent-first). The count and date
        /// columns are ignored; the first record is treated as the header and skipped; quoted
        /// fields (RFC 4180, including doubled quotes and embedded separators) are unwrapped;
        /// rows with an empty search string are skipped. Never fails.
        /// </summary>
        public static IReadOnlyList<string> ParseSearchHistory(string? csv)
        {
            var searches = new List<string>();
            if (string.IsNullOrEmpty(csv))
                return searches;

            var i = 0;
            var isFirstRecord = true;
            while (i < csv.Length)
            {
                var firstField = ParseRecord(csv, ref i);

                if (isFirstRecord)
                {
                    isFirstRecord = false;
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(firstField))
                    searches.Add(firstField);
            }

            return searches;
        }

        /// <summary>
        /// Parses an Everything 1.4 or 1.5 bookmark CSV. Required columns are located by header
        /// name, so native header order and version-specific optional columns do not matter. Rows
        /// whose settings or metadata cannot be represented are returned in <paramref name="result"/>
        /// as issues instead of being silently coerced. Quoted-empty Search is an explicit empty
        /// query in the published 1.4 example; an unquoted-empty Search may mean Everything's
        /// (No Change) state in 1.5, so it is skipped as ambiguous.
        /// </summary>
        /// <param name="resolveFilterName">
        /// Maps an explicitly named native filter to a local filter name. Return null when the
        /// filter is unavailable; blank filter cells are preserved as (No Change).
        /// </param>
        public static bool TryParseBookmarksCsv(
            string? csv,
            Func<string, string?>? resolveFilterName,
            out EverythingBookmarkImportResult result,
            out string error
        )
        {
            result = new EverythingBookmarkImportResult(
                Array.Empty<ImportedEverythingBookmark>(),
                Array.Empty<EverythingBookmarkImportIssue>()
            );
            error = "";

            if (string.IsNullOrEmpty(csv))
            {
                error = "The bookmark CSV is empty.";
                return false;
            }

            if (csv[0] == '\uFEFF')
                csv = csv[1..];

            if (!TryParseCsvRecords(csv, out var records, out error))
                return false;

            if (records.Count == 0)
            {
                error = "The bookmark CSV has no header row.";
                return false;
            }

            var headers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (var column = 0; column < records[0].Fields.Count; column++)
            {
                var header = records[0].Fields[column].Value.Trim();
                if (header.Length == 0)
                {
                    error = "The bookmark CSV contains an empty column name.";
                    return false;
                }

                if (!headers.TryAdd(header, column))
                {
                    error = $"The bookmark CSV contains a duplicate '{header}' column.";
                    return false;
                }
            }

            foreach (var required in new[] { "Name", "Search", "Index" })
            {
                if (!headers.ContainsKey(required))
                {
                    error = $"The bookmark CSV is missing its required '{required}' column.";
                    return false;
                }
            }

            if (headers.ContainsKey("Diacritic") && headers.ContainsKey("Diacritics"))
            {
                error =
                    "The bookmark CSV contains both 'Diacritic' and 'Diacritics' columns; their values are ambiguous.";
                return false;
            }

            var imported = new List<ImportedEverythingBookmark>();
            var issues = new List<EverythingBookmarkImportIssue>();
            var knownHeaders = new HashSet<string>(
                new[]
                {
                    "Name",
                    "Type",
                    "Folder",
                    "Case",
                    "Whole Word",
                    "Path",
                    "Diacritic",
                    "Diacritics",
                    "Prefix",
                    "Suffix",
                    "Ignore Punctuation",
                    "Ignore Whitespace",
                    "Regex",
                    "Search",
                    "Filter",
                    "Columns",
                    "Sort",
                    "Descending",
                    "View",
                    "Index",
                    "File List",
                    "Host",
                    "Link Type",
                    "Macro",
                    "Key",
                    "Icon",
                },
                StringComparer.OrdinalIgnoreCase
            );

            for (var recordIndex = 1; recordIndex < records.Count; recordIndex++)
            {
                var rowNumber = recordIndex + 1;
                var fields = records[recordIndex].Fields;
                if (fields.All(field => field.Value.Length == 0))
                    continue;

                string Get(string name) => GetCsvField(fields, headers, name).Value;
                CsvField Cell(string name) => GetCsvField(fields, headers, name);
                var name = Get("Name").Trim();

                bool Skip(string reason)
                {
                    issues.Add(new EverythingBookmarkImportIssue(rowNumber, name, reason));
                    return false;
                }

                if (fields.Count > records[0].Fields.Count)
                {
                    Skip("The row has more values than the header and was skipped.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(name))
                {
                    Skip("The bookmark name is empty.");
                    continue;
                }

                if (name.Contains('\\') || name.Contains('/'))
                {
                    Skip("Nested bookmark names are not supported.");
                    continue;
                }

                if (Get("Type") is { Length: > 0 } typeValue && typeValue.Trim() != "0")
                {
                    Skip($"Bookmark Type '{typeValue}' is not a standard search bookmark.");
                    continue;
                }

                if (headers.ContainsKey("Type") && string.IsNullOrWhiteSpace(Get("Type")))
                {
                    Skip("The bookmark Type is empty and cannot be identified safely.");
                    continue;
                }

                if (Get("Folder").Length > 0)
                {
                    Skip("Native bookmark folders are not supported.");
                    continue;
                }

                if (Get("Columns").Length > 0)
                {
                    Skip("Per-bookmark result columns are not supported.");
                    continue;
                }

                if (Get("View").Length > 0)
                {
                    Skip("Per-bookmark result views are not supported.");
                    continue;
                }

                if (Get("File List").Length > 0 || Get("Host").Length > 0)
                {
                    Skip("File-list and ETP bookmark targets are not supported.");
                    continue;
                }

                if (Get("Macro").Length > 0 || Get("Key").Length > 0 || Get("Icon").Length > 0)
                {
                    Skip("Bookmark macros, shortcuts, and custom icons are not supported.");
                    continue;
                }

                var indexValue = Get("Index").Trim();
                if (fields.Count <= headers["Index"] || indexValue != "0")
                {
                    Skip($"Index '{indexValue}' is not an explicit local database target.");
                    continue;
                }

                // Native ETP link types only affect opening/copying/previewing ETP results. Since
                // this importer requires local Index=0 and blank File List/Host above, Link Type
                // cannot alter the accepted bookmark's local database search behavior.

                if (fields.Count <= headers["Search"])
                {
                    Skip("The row has no Search value.");
                    continue;
                }

                var searchCell = Cell("Search");
                if (searchCell.Value.Length == 0 && !searchCell.WasQuoted)
                {
                    Skip("An unquoted empty Search may mean (No Change), so its behavior is ambiguous.");
                    continue;
                }

                if (searchCell.Value.Contains('\r') || searchCell.Value.Contains('\n'))
                {
                    Skip("Multi-line native searches are not supported.");
                    continue;
                }

                if (searchCell.Value.TrimStart().StartsWith("/", StringComparison.Ordinal))
                {
                    Skip("Everything slash commands are not implemented by the toolbar.");
                    continue;
                }

                if (
                    !TryReadFlag(Cell("Case"), out var matchCase)
                    || !TryReadFlag(Cell("Path"), out var matchPath)
                    || !TryReadFlag(Cell("Whole Word"), out var matchWholeWord)
                    || !TryReadFlag(
                        Cell("Diacritic").Value.Length > 0 ? Cell("Diacritic") : Cell("Diacritics"),
                        out var matchDiacritics
                    )
                    || !TryReadFlag(Cell("Prefix"), out var matchPrefix)
                    || !TryReadFlag(Cell("Suffix"), out var matchSuffix)
                    || !TryReadFlag(Cell("Ignore Punctuation"), out var ignorePunctuation)
                    || !TryReadFlag(Cell("Ignore Whitespace"), out var ignoreWhitespace)
                    || !TryReadFlag(Cell("Regex"), out var regex)
                )
                {
                    Skip("A search option contains a value other than 0, 1, or blank.");
                    continue;
                }

                string? filterName = null;
                var filterApplies = false;
                var nativeFilter = Get("Filter").Trim();
                if (nativeFilter.Length > 0)
                {
                    filterName = resolveFilterName?.Invoke(nativeFilter);
                    if (string.IsNullOrWhiteSpace(filterName))
                    {
                        Skip($"Filter '{nativeFilter}' is not available locally.");
                        continue;
                    }

                    filterName = filterName.Trim();
                    filterApplies = true;
                }

                var sortBy = SortBy.Name;
                var isSortDescending = false;
                var sortApplies = false;
                var nativeSort = Get("Sort").Trim();
                var nativeDescending = Get("Descending").Trim();
                if (nativeSort.Length == 0 && nativeDescending.Length > 0)
                {
                    Skip("Descending is specified without a remembered Sort; its effect is ambiguous.");
                    continue;
                }

                if (nativeSort.Length > 0)
                {
                    if (!TryMapNativeBookmarkSort(nativeSort, out sortBy))
                    {
                        Skip($"Sort '{nativeSort}' is not supported.");
                        continue;
                    }

                    if (nativeDescending is not ("0" or "1"))
                    {
                        Skip("A remembered Sort needs an explicit Descending value of 0 or 1.");
                        continue;
                    }

                    isSortDescending = nativeDescending == "1";
                    sortApplies = true;
                }

                var unknownValue = records[0]
                    .Fields.Select((field, column) => (Header: field.Value.Trim(), Column: column))
                    .FirstOrDefault(pair =>
                        !knownHeaders.Contains(pair.Header)
                        && pair.Column < fields.Count
                        && fields[pair.Column].Value.Length > 0
                    );
                if (unknownValue.Header is not null)
                {
                    Skip($"Native column '{unknownValue.Header}' is not supported.");
                    continue;
                }

                var options = new SearchBookmarkOptions(
                    matchCase,
                    matchPath,
                    matchWholeWord,
                    matchDiacritics,
                    matchPrefix,
                    matchSuffix,
                    ignorePunctuation,
                    ignoreWhitespace,
                    regex,
                    isHideResultOmissions: null,
                    secondarySorts: Array.Empty<SearchBookmarkSort>(),
                    applySecondarySorts: false
                );
                var bookmark = new SearchBookmark(
                    name,
                    searchCell.Value,
                    filterName,
                    sortBy,
                    isSortDescending,
                    options,
                    ApplyFilter: filterApplies,
                    ApplySort: sortApplies
                );
                imported.Add(new ImportedEverythingBookmark(rowNumber, bookmark));
            }

            result = new EverythingBookmarkImportResult(imported, issues);
            return true;
        }

        private static CsvField GetCsvField(
            IReadOnlyList<CsvField> fields,
            IReadOnlyDictionary<string, int> headers,
            string name
        )
        {
            if (!headers.TryGetValue(name, out var index) || index >= fields.Count)
                return new CsvField("", false);
            return fields[index];
        }

        private static bool TryReadFlag(CsvField field, out bool? value)
        {
            var normalized = field.Value.Trim();
            if (normalized.Length == 0)
            {
                value = null;
                return true;
            }

            if (normalized == "0")
            {
                value = false;
                return true;
            }

            if (normalized == "1")
            {
                value = true;
                return true;
            }

            value = null;
            return false;
        }

        private static bool TryMapNativeBookmarkSort(string name, out SortBy sortBy)
        {
            sortBy = SortBy.Name;
            switch (name.Trim().ToUpperInvariant())
            {
                case "NAME":
                    sortBy = SortBy.Name;
                    return true;
                case "PATH":
                    sortBy = SortBy.Path;
                    return true;
                case "SIZE":
                    sortBy = SortBy.Size;
                    return true;
                case "EXTENSION":
                    sortBy = SortBy.Extension;
                    return true;
                case "TYPE":
                case "TYPE NAME":
                    sortBy = SortBy.TypeName;
                    return true;
                case "DATE CREATED":
                    sortBy = SortBy.DateCreated;
                    return true;
                case "DATE MODIFIED":
                    sortBy = SortBy.DateModified;
                    return true;
                case "DATE ACCESSED":
                    sortBy = SortBy.DateAccessed;
                    return true;
                case "ATTRIBUTES":
                    sortBy = SortBy.Attributes;
                    return true;
                case "DATE RECENTLY CHANGED":
                    sortBy = SortBy.DateRecentlyChanged;
                    return true;
                case "RUN COUNT":
                    sortBy = SortBy.RunCount;
                    return true;
                case "DATE RUN":
                    sortBy = SortBy.DateRun;
                    return true;
                case "FILE LIST FILENAME":
                    sortBy = SortBy.FileListFilename;
                    return true;
                default:
                    return false;
            }
        }

        private sealed record CsvField(string Value, bool WasQuoted);

        private sealed record CsvRecord(IReadOnlyList<CsvField> Fields);

        private static bool TryParseCsvRecords(string csv, out List<CsvRecord> records, out string error)
        {
            records = new List<CsvRecord>();
            error = "";
            var index = 0;

            while (index < csv.Length)
            {
                var fields = new List<CsvField>();
                var recordComplete = false;

                while (!recordComplete)
                {
                    var field = new StringBuilder();
                    var wasQuoted = index < csv.Length && csv[index] == '"';

                    if (wasQuoted)
                    {
                        index++;
                        var closed = false;
                        while (index < csv.Length)
                        {
                            if (csv[index] != '"')
                            {
                                field.Append(csv[index++]);
                                continue;
                            }

                            if (index + 1 < csv.Length && csv[index + 1] == '"')
                            {
                                field.Append('"');
                                index += 2;
                                continue;
                            }

                            index++;
                            closed = true;
                            break;
                        }

                        if (!closed)
                        {
                            error = "The bookmark CSV contains an unterminated quoted field.";
                            return false;
                        }

                        if (index < csv.Length && csv[index] is not (',' or '\r' or '\n'))
                        {
                            error = "The bookmark CSV has characters after a closing quote.";
                            return false;
                        }
                    }
                    else
                    {
                        while (index < csv.Length && csv[index] is not (',' or '\r' or '\n'))
                        {
                            if (csv[index] == '"')
                            {
                                error = "The bookmark CSV contains a quote inside an unquoted field.";
                                return false;
                            }

                            field.Append(csv[index++]);
                        }
                    }

                    fields.Add(new CsvField(field.ToString(), wasQuoted));
                    if (index >= csv.Length)
                    {
                        recordComplete = true;
                    }
                    else if (csv[index] == ',')
                    {
                        index++;
                        if (index == csv.Length)
                        {
                            fields.Add(new CsvField("", false));
                            recordComplete = true;
                        }
                    }
                    else
                    {
                        if (csv[index] == '\r')
                        {
                            index++;
                            if (index < csv.Length && csv[index] == '\n')
                                index++;
                        }
                        else
                        {
                            index++;
                        }

                        recordComplete = true;
                    }
                }

                records.Add(new CsvRecord(fields));
            }

            return true;
        }

        private static SearchTab ParseTab(JsonElement tab, FilterProvider? filterProvider)
        {
            var ascending = GetInt(tab, "sort_ascending", 1) != 0;

            var secondarySorts = new List<(SortBy SortBy, bool Descending)>();
            TryAddSecondarySort(tab, "secondary_sort", "secondary_sort_ascending", secondarySorts);
            TryAddSecondarySort(tab, "tertiary_sort", "tertiary_sort_ascending", secondarySorts);

            return new SearchTab
            {
                SearchTerm = GetString(tab, "search") ?? "",
                Filter = ResolveFilter(GetString(tab, "filter"), filterProvider),
                SortBy = ParseSort(GetString(tab, "sort")),
                IsSortDescending = !ascending,
                SecondarySorts = secondarySorts.Count > 0 ? secondarySorts : null,
                IsMatchCase = GetInt(tab, "match_case", 0) != 0,
                IsMatchPath = GetInt(tab, "match_path", 0) != 0,
                IsMatchWholeWord = GetInt(tab, "match_whole_word", 0) != 0,
                IsMatchDiacritics = GetInt(tab, "match_diacritics", 0) != 0,
                IsMatchPrefix = GetInt(tab, "match_prefix", 0) != 0,
                IsMatchSuffix = GetInt(tab, "match_suffix", 0) != 0,
                IsIgnorePunctuation = GetInt(tab, "ignore_punctuation", 0) != 0,
                IsIgnoreWhitespace = GetInt(tab, "ignore_whitespace", 0) != 0,
                IsRegExEnabled = GetInt(tab, "match_regex", 0) != 0,
            };
        }

        private static void TryAddSecondarySort(
            JsonElement tab,
            string sortProperty,
            string ascendingProperty,
            List<(SortBy SortBy, bool Descending)> secondarySorts
        )
        {
            if (secondarySorts.Count >= SearchState.MaxSecondarySorts)
                return;

            var name = GetString(tab, sortProperty);
            if (TryMapSort(name, out var sortBy))
                secondarySorts.Add((sortBy, GetInt(tab, ascendingProperty, 1) == 0));
        }

        /// <summary>
        /// Maps an Everything sort display name via the SortMenuItems display names. Unknown or
        /// empty names fall back to Name ascending (an unknown name cannot carry a meaningful
        /// direction).
        /// </summary>
        private static SortBy ParseSort(string? name)
        {
            return TryMapSort(name, out var sortBy) ? sortBy : SortBy.Name;
        }

        private static bool TryMapSort(string? name, out SortBy sortBy)
        {
            sortBy = SortBy.Name;
            if (string.IsNullOrEmpty(name))
                return false;

            foreach (var item in SortMenuItems.Items)
            {
                if (string.Equals(item.DisplayName, name, StringComparison.OrdinalIgnoreCase))
                {
                    sortBy = item.SortBy;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Resolves an imported filter name the way SearchSessionStore does on load (exact name
        /// lookup in the provider), with Everything's own pseudo-filters mapped to our default
        /// (first) filter: Everything 1.5's built-in "EVERYTHING" filter and the empty/"All"
        /// names all mean "no filter".
        /// </summary>
        private static Filter? ResolveFilter(string? name, FilterProvider? filterProvider)
        {
            if (filterProvider is null)
                return null;

            var filters = filterProvider.Filters;
            if (filters.Count == 0)
                return null;

            if (
                string.IsNullOrEmpty(name)
                || string.Equals(name, "EVERYTHING", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "All", StringComparison.OrdinalIgnoreCase)
            )
            {
                return filters[0];
            }

            return filters.FirstOrDefault(f => f.Name == name) ?? filters[0];
        }

        private static string? GetString(JsonElement element, string propertyName)
        {
            if (element.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.String)
            {
                return property.GetString();
            }

            return null;
        }

        private static int GetInt(JsonElement element, string propertyName, int fallback)
        {
            if (
                element.TryGetProperty(propertyName, out var property)
                && property.ValueKind == JsonValueKind.Number
                && property.TryGetInt32(out var value)
            )
            {
                return value;
            }

            return fallback;
        }

        private static int Clamp(int value, int min, int max)
        {
            return value < min ? min
                : value > max ? max
                : value;
        }

        /// <summary>
        /// Reads one RFC 4180 record starting at <paramref name="index"/>, returning its first
        /// field and advancing the index past the record's terminating comma or newline.
        /// </summary>
        private static string ParseRecord(string csv, ref int index)
        {
            var firstField = ParseField(csv, ref index);

            if (index < csv.Length && csv[index] == ',')
            {
                index++;
                SkipRemainingFields(csv, ref index);
            }

            if (index < csv.Length && csv[index] == '\r')
                index++;
            if (index < csv.Length && csv[index] == '\n')
                index++;

            return firstField;
        }

        private static string ParseField(string csv, ref int index)
        {
            var field = new StringBuilder();

            if (index < csv.Length && csv[index] == '"')
            {
                index++;
                while (index < csv.Length)
                {
                    if (csv[index] == '"')
                    {
                        if (index + 1 < csv.Length && csv[index + 1] == '"')
                        {
                            field.Append('"');
                            index += 2;
                            continue;
                        }

                        index++;
                        break;
                    }

                    field.Append(csv[index]);
                    index++;
                }
            }
            else
            {
                while (index < csv.Length && csv[index] != ',' && csv[index] != '\n' && csv[index] != '\r')
                {
                    field.Append(csv[index]);
                    index++;
                }
            }

            return field.ToString();
        }

        private static void SkipRemainingFields(string csv, ref int index)
        {
            while (index < csv.Length && csv[index] != '\n' && csv[index] != '\r')
            {
                ParseField(csv, ref index);
                if (index < csv.Length && csv[index] == ',')
                    index++;
            }
        }
    }
}
