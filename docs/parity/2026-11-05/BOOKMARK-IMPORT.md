# Native bookmark import research

Status: research only, 2026-11-06. No importer or native file writes are implemented by this record.

The native developer's [clipboard-format example](https://www.voidtools.com/forum/viewtopic.php?t=12303) and [CSV example](https://www.voidtools.com/forum/viewtopic.php?t=17143) establish this 25-field header:

```text
Name,Type,Folder,Case,Whole Word,Path,Diacritic,Prefix,Suffix,Ignore Punctuation,Ignore Whitespace,Regex,Search,Filter,Columns,Sort,Descending,View,Index,File List,Host,Link Type,Macro,Key,Icon
```

The developer also documents [filter-to-bookmark import](https://www.voidtools.com/forum/viewtopic.php?t=16662), including search options, search, columns, sort and view. These examples do not establish every field's empty-value semantics. Public advisory B4 suggests blank/0/1 flags represent no-change/false/true, but this needs a native fixture or authoritative field contract. Whether quoted empty strings differ from unquoted empty strings for Search/Filter remains unverified. Do not default unknown or absent flags to false.

Current captured bookmark options contain concrete booleans and an effective primary sort. They represent the current search, but cannot express partial native overrides. Import needs explicit no-change semantics and roundtrip coverage before UI wiring. Imported keys, icons, index/host changes and native commands must not be activated as a side effect of parsing. Retain unsupported-field diagnostics; do not silently claim a full native import.

## Parser reuse decision

Five verified candidates are recorded under `native_bookmark_csv_20261106` in landscape.yaml. Existing EverythingFilterProvider already uses the installed Microsoft.VisualBasic TextFieldParser. Its reference implementation was inspected: ReadFields returns strings; ParseDelimitedLine handles quoted/multiline fields but drops quote provenance. NReco's reader was also inspected: it tracks a private quoted flag and buffer positions, exposes processed strings, uses a default 32 KiB line buffer, and tolerates an unclosed quote at EOF. Neither public processed-string API alone preserves empty-cell quotedness.

Prefer the existing parser if native empty semantics permit it. Adding another CSV package does not resolve the native contract. KBCsv and TinyCsvParser are alternatives without demonstrated benefit for this small import; Sep targets fast parsing, which is not the current gap. No new parser is justified yet. No machine-run import decision is closed.

Ornith A6 located the existing pure EverythingImporter entry points and its first-field RFC 4180 reader. Root checked ParseSearchHistory, ParseRecord, ParseField and SkipRemainingFields against the live source. That reader deliberately discards all but the first column and loses quotedness; it cannot be reused unchanged for the 25-field bookmark contract. The existing pure text-in/result-out importer shape remains suitable. A6 completed successfully (20 seconds, two turns); this is source-location/reuse analysis, not an implemented importer.

Searches used `csv parser dotnet streaming` (empty; broadened) and `csv parser language:C#` (multiple implementations), plus streaming read-fields and platform parser source vocabulary. The latter round added the SIMD parser class but no native bookmark semantic adapter. Two stale CsvHelper source URLs returned 404 and were discarded. All retained candidate/source URLs returned HTTP 200 on 2026-11-06.

Public advisory B5 (20261106T125133Z_5df409d05f380337) likewise found no authoritative quoted-empty Search/Filter contract. Its header-count correction was independently verified by counting the actual developer header: 25 fields. This supersedes the earlier 26-field description; the displayed header text itself was unchanged.
