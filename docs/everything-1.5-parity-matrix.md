# Everything 1.5 parity matrix

Audited 2026-11-24 to 2026-11-27 against commit `403d6c92bd4f` on branch `feat/standalone-window` (fork version 3.5.2.0). Reference Everything: **1.5.0.1424b Beta** (installed build is identical), stable line 1.4.1.1032, ES 1.1.1.40. Upstream `srwi/EverythingToolbar` develop `1260a08 (2026-11-01)`; the fork is 133 commits ahead of merge-base `4752441` and 7 behind.

Canonical data: [feature registry](everything-1.5-feature-registry.json) (one entry per stable ID), [documented item tables](everything-1.5-feature-items.json), [documentation coverage ledger](Research/parity-audit-2026-11-24/doc-coverage-ledger.md). Every count and status below is generated from the registry by `Research/parity-audit-2026-11-24/tooling/render_docs.py`. Companion documents: [command reconciliation](Research/parity-audit-2026-11-24/ui-command-reconciliation.md), [SDK capability matrix](Research/parity-audit-2026-11-24/sdk-capability-matrix.md), [test inventory](Research/parity-audit-2026-11-24/test-inventory.md), [prior-art recommendations](Research/parity-audit-2026-11-24/prior-art-recommendations.md), [audit summary](Research/parity-audit-2026-11-24/SUMMARY.md).

## How to read this matrix

**Implementation status** (implementation and verification are separate dimensions):

- **FULL**: all relevant behaviour is implemented.
- **PARTIAL**: some behaviour is implemented, gaps remain.
- **MISSING**: required behaviour is not implemented.
- **BACKEND_SUPPORTED**: Everything or its SDK offers it, the toolbar does not use it.
- **DELEGATED**: reachable through a deliberate hand-off: the raw query is passed to Everything unchanged, a task is started in Everything with documented switches, or the Windows shell owns the step.
- **BLOCKED**: a verified interface or technical limitation prevents it.
- **NOT_APPLICABLE**: justified exclusion (reason recorded in the registry; excluded from the parity denominator).
- **UNKNOWN**: evidence is insufficient.

**Verification** is listed per feature: `src` source read, `unit` a named unit test exists, `int` integration test, `live` live Windows run with recorded observation, `regr` regression test, `doc` documentation only. A feature can be FULL by source inspection and still await live acceptance. Nothing is marked live in this audit: no application was run.

**Coverage is measured against the discovered documentation inventory (211 official documents, see the ledger), not proof that every undocumented Everything behaviour was found.**

## Coverage

Parity counts exclude the fork's own requirements and enhancements (29 features tracked separately at the end) and justified NOT_APPLICABLE exclusions (12). Blocked and unknown features stay in the denominator.

| Measure | Count | Percent of 308 applicable features |
| --- | ---: | ---: |
| Fully implemented natively (FULL) | 42 | 13.6% |
| Implemented natively in whole or part (FULL + PARTIAL) | 145 | 47.1% |
| Accessible from the toolbar, native or by deliberate hand-off (FULL + PARTIAL + DELEGATED) | 188 | 61.0% |
| Not accessible (MISSING + BACKEND_SUPPORTED + BLOCKED + UNKNOWN) | 120 | 39.0% |
| Awaiting live Windows acceptance (FULL or PARTIAL without a live run) | 145 | 47.1% |
| With at least one named unit test | 73 | 23.7% |

Status counts: **FULL** 42, **PARTIAL** 103, **MISSING** 46, **BACKEND_SUPPORTED** 74, **DELEGATED** 43, **BLOCKED** 0, **UNKNOWN** 0.

### Coverage by category

| Category | Applicable | FULL | PARTIAL | MISSING | BACKEND_SUPPORTED | DELEGATED | BLOCKED | UNKNOWN | Native full | Native any | Accessible |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Search | 63 | 12 | 10 | 3 | 1 | 37 | 0 | 0 | 19.0% | 34.9% | 93.7% |
| Results and sorting | 35 | 3 | 19 | 12 | 0 | 1 | 0 | 0 | 8.6% | 62.9% | 65.7% |
| Properties | 28 | 10 | 5 | 1 | 10 | 2 | 0 | 0 | 35.7% | 53.6% | 60.7% |
| File operations | 26 | 8 | 9 | 5 | 2 | 2 | 0 | 0 | 30.8% | 65.4% | 73.1% |
| User interface | 56 | 4 | 33 | 18 | 1 | 0 | 0 | 0 | 7.1% | 66.1% | 66.1% |
| Settings, indexing and backend | 61 | 0 | 6 | 5 | 49 | 1 | 0 | 0 | 0.0% | 9.8% | 11.5% |
| Bookmarks, filters, sessions and history | 20 | 4 | 12 | 2 | 2 | 0 | 0 | 0 | 20.0% | 80.0% | 80.0% |
| SDK, IPC and command line | 19 | 1 | 9 | 0 | 9 | 0 | 0 | 0 | 5.3% | 52.6% | 52.6% |
| **Total** | **308** | **42** | **103** | **46** | **74** | **43** | **0** | **0** | **13.6%** | **47.1%** | **61.0%** |

### Coverage by surface

Compact is the toolbar popup; expanded is the standalone search window. Each feature is counted once per surface it is expected on. A feature can be complete on the expanded window and absent on the compact popup.

| Surface | Expected | FULL | PARTIAL | MISSING | BACKEND_SUPPORTED | DELEGATED | BLOCKED | UNKNOWN | Native full | Native any | Accessible | Implemented on the surface |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| compact | 117 | 25 | 44 | 9 | 3 | 36 | 0 | 0 | 21.4% | 59.0% | 89.7% | 103 |
| expanded | 223 | 41 | 88 | 41 | 13 | 40 | 0 | 0 | 18.4% | 57.8% | 75.8% | 189 |

### Documented item tables

Features that stand for a family of documented items carry the item count; the items themselves are in the item tables.

| Table | Documented items | Registry features |
| --- | ---: | --- |
| `search_syntax` | 290 | SEARCH-024, SEARCH-025, SEARCH-026, SEARCH-027, SEARCH-036 |
| `search_modifiers` | 161 | SEARCH-037 |
| `search_commands_15` | 249 | SEARCH-039 |
| `search_commands_14` | 26 | SEARCH-040 |
| `preprocessor` | 231 | SEARCH-041 |
| `keyboard_shortcuts_15` | 115 | UI-016, UI-017, UI-018, UI-019, UI-020, UI-021, UI-022, UI-023, UI-024, UI-025, UI-026, UI-027 |
| `options_controls` | 143 | UI-039, SETTINGS-001, SETTINGS-002, SETTINGS-003, SETTINGS-004, SETTINGS-005, SETTINGS-006, SETTINGS-007, SETTINGS-009, SETTINGS-010, SETTINGS-011, SETTINGS-012, SETTINGS-013, SETTINGS-014, SETTINGS-015, SETTINGS-016, SETTINGS-017, SETTINGS-018, SETTINGS-019, SETTINGS-020, SETTINGS-021, SETTINGS-022, BOOKMARK-013 |
| `property_catalogue` | 408 | PROPERTY-028 |
| `ini_keys` | 2078 | SETTINGS-024, SETTINGS-025 |
| `sdk3_functions` | 171 | SDK-001 |
| `sdk2_functions` | 87 | SDK-002 |
| `cli_es_options` | 218 | SDK-006, SDK-007, SDK-008, SDK-009, SDK-010, SDK-011, SDK-023 |
| `cli_everything_options` | 442 | SDK-012, SDK-013, SDK-014, SDK-015, SDK-016, SDK-017, SDK-018, SDK-019, SDK-020 |
| `command_ids` | 1408 | SDK-021 |

### Documentation coverage

211 official documents: changelog 8, feature-rows-extracted 117, landing 3, reference-table 3, sdk-reference 77, support-notes 3. 389 community threads with developer replies are indexed as secondary evidence only; 4320 feature rows were extracted from the official text.

## Features by category

### Search

| ID | Feature | Ver | Status | Backend | Frontend | Owner | Checks | Source evidence | Missing or limited | Phase |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | ---: |
| SEARCH-001 | Simple keyword search (implicit AND) | 1.4+1.5 | DELEGATED | NATIVE | FULL | Shared | src | `SearchState.cs:427-445` `EverythingPipeClient.cs:279-295` | - | - |
| SEARCH-002 | OR operator (vertical bar) | 1.4+1.5 | DELEGATED | NATIVE | FULL | Shared | src | `EverythingPipeClient.cs:279-295` | - | - |
| SEARCH-003 | NOT operator (exclamation mark) | 1.4+1.5 | DELEGATED | NATIVE | FULL | Shared | src, unit | `EverythingPipeClient.cs:279-295` `SafeLiteralClassifier.cs:57-65` | - | - |
| SEARCH-004 | Grouping with angle brackets | 1.5 | DELEGATED | NATIVE | FULL | Shared | src | `EverythingPipeClient.cs:279-295` | Requires an Everything 1.5 connection (grouping is 1.5 syntax). | - |
| SEARCH-005 | Quoted text | 1.4+1.5 | DELEGATED | NATIVE | FULL | Shared | src, unit | `EverythingPipeClient.cs:279-295` `AdvancedSearchQuery.cs:134-138` | - | - |
| SEARCH-006 | Wildcards star and question mark | 1.4+1.5 | DELEGATED | NATIVE | FULL | Shared | src, unit | `EverythingPipeClient.cs:279-295` `SafeLiteralClassifier.cs:20-23` | - | - |
| SEARCH-007 | Wildcard double star and sets | 1.5 | DELEGATED | NATIVE | FULL | Shared | src | `EverythingPipeClient.cs:279-295` | Requires Everything 1.5; ** matching is not available on 1.4. | - |
| SEARCH-008 | Regular expressions | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src, unit | `SearchState.cs:89-93` `EverythingPipeClient.cs:279-295` | - | - |
| SEARCH-009 | Search macros and /define | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src | `SearchState.cs:350-374` `DefaultFilterProvider.cs:46-89` | No frontend handling of 1.5 /define, /undef or Macros.csv storage; these are passed through to the backend unchanged. | 8 |
| SEARCH-010 | Character entities | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs:279-291` `SearchState.cs:362-371` | quot: is one of the SDK-unsupported defaults (SearchState.cs:364), so that one entity is rewritten nowhere. | - |
| SEARCH-011 | Environment variable expansion | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs:279-291` | - | - |
| SEARCH-012 | Group expansion | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src, unit | `EverythingPipeClient.cs:279-291` `FallbackQueryPlanner.cs:38-80` | - | - |
| SEARCH-013 | Filename part matching | 1.4+1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src, unit | `EverythingPipeClient.cs:279-291` `AdvancedSearchQuery.cs:38-70` | - | - |
| SEARCH-014 | Start and end of filename anchors | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs:279-291` | Typed pass-through. The caret anchor settings of Everything itself (for example match_start_of_filename_with_caret) are configured in Everything's own… | - |
| SEARCH-015 | Folder-only search with trailing backslash | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src, unit | `EverythingPipeClient.cs:279-291` `FolderQueryFactory.cs:46-58` | - | - |
| SEARCH-016 | Match case | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src, unit | `SearchState.cs:41-45` `EverythingPipeClient.cs:291` | - | - |
| SEARCH-017 | Match whole word | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src, unit | `SearchState.cs:53-58` `EverythingPipeClient.cs:293` | - | - |
| SEARCH-018 | Match path | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src, unit | `SearchState.cs:47-52` `EverythingPipeClient.cs:292` | - | - |
| SEARCH-019 | Match diacritics and decomposition | 1.4+1.5 | FULL | NATIVE | PARTIAL | Shared | src | `SearchState.cs:59-64` `SearchState.cs:399-419` | No quick-toggle keyboard shortcut in EverythingToolbar/Search/SearchCommands.cs; reachable via settings and filter flags only. Decomposition searching… | - |
| SEARCH-020 | Match prefix | 1.4+1.5 | FULL | PARTIAL | FULL | Shared | src | `SearchState.cs:65-70` `SearchState.cs:409-412` | The prefix: modifier does not exist in Everything 1.4; the toolbar correctly gates emission behind version >= 1.5, so the toggle is inert on 1.4 conne… | - |
| SEARCH-021 | Match suffix | 1.4+1.5 | FULL | PARTIAL | FULL | Shared | src | `SearchState.cs:71-76` `SearchState.cs:409-419` | suffix: is a 1.5-only modifier; toggle is inert on 1.4 connections by design. No dedicated unit test. | - |
| SEARCH-022 | Ignore punctuation | 1.4+1.5 | FULL | PARTIAL | FULL | Shared | src | `SearchState.cs:77-82` `SearchState.cs:409-419` | ignore-punctuation: is a 1.5-only modifier despite the slice listing 1.4+1.5; inert on 1.4 connections by design. Ctrl+Shift+V paste-without-punctuati… | - |
| SEARCH-023 | Ignore white-space | 1.4+1.5 | FULL | PARTIAL | FULL | Shared | src | `SearchState.cs:83-88` `SearchState.cs:409-419` | ignore-whitespace: is a 1.5-only modifier; inert on 1.4 connections by design. No dedicated unit test. | - |
| SEARCH-024 | Function value syntax | 1.4+1.5 | DELEGATED | NATIVE | FULL | Everything backe… | src, unit | `EverythingPipeClient.cs:290` `AdvancedSearchQuery.cs:38-70` | The toolbar only composes ext: and size: itself; all other function:value syntax relies on the user typing Everything syntax, which is delegated uncha… | - |
| SEARCH-025 | Boolean and grouping operators reference | 1.4+1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src, unit | `EverythingPipeClient.cs:279-296` `SafeLiteralClassifier.cs:57-65` | No in-app reference/help UI listing the operators; users must know the syntax. | - |
| SEARCH-026 | Date syntax | 1.4+1.5 | DELEGATED | NATIVE | DELEGATED | Shared | src, unit | `AdvancedSearchQuery.cs:114-127` `EverythingPipeClient.cs:279-296` | The advanced dialog only produces date-only yyyy-MM-dd values (time-of-day ignored per the record doc comment at AdvancedSearchQuery.cs:11-12); no UI … | - |
| SEARCH-027 | Duration syntax | 1.4+1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs:279-296` `AdvancedSearchQuery.cs:38-69` | - | - |
| SEARCH-028 | Attribute syntax | 1.4+1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src, unit | `AdvancedSearchQuery.cs:65-66` `EverythingPipeClient.cs:279-296` | - | - |
| SEARCH-029 | Sub-expressions | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs:279-296` `SafeLiteralClassifier.cs:32-49` | Everything 1.5 feature; on 1.4 backends the syntax is not expanded. | - |
| SEARCH-030 | Lists | 1.4+1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs:279-296` | - | - |
| SEARCH-031 | Substitution | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs:279-296` | Everything 1.5 only. | - |
| SEARCH-032 | Multi-string values | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs:279-296` | Everything 1.5 property features; behaviour depends on the indexed property set. | - |
| SEARCH-033 | Column header search | 1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src, unit | `AdvancedSearchQuery.cs:38-70` `SearchResultsDataView.xaml.cs:296-316` | Column-header-triggered property search that appends the column's search function to the current search. | 4 |
| SEARCH-034 | Search weights | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs:279-333` | - | - |
| SEARCH-035 | Slow query handling | 1.5 | PARTIAL | PARTIAL | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml:520-554` `VirtualizingCollection.cs:37-92` | Progress bar in the status bar for long-running searches; explicit double-click cancel. | 4 |
| SEARCH-036 | Search functions reference | 1.4+1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src, unit | `EverythingPipeClient.cs:279-333` `AdvancedSearchQuery.cs:38-70` | - | - |
| SEARCH-037 | Search modifiers reference | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src | `Filter.cs:34-78` `SearchState.cs:399-425` | No UI for the non-flag modifiers; 1.5-only modifiers are silently skipped on Everything 1.4 (BuildSearchTerm@376-397 gates on GetEverythingVersion). | 1 |
| SEARCH-038 | Global search modifiers | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs:279-333` | Typed pass-through. There is no toolbar control for the :: global modifier syntax; the toolbar's own match toggles are applied through GetGlobalModifi… | - |
| SEARCH-039 | Search commands (1.5) | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs:279-333` | Commands that drive Everything's own UI/about dialogs execute in the Everything process, not the toolbar. | - |
| SEARCH-040 | Search commands (1.4) | 1.4 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs:279-333` | - | - |
| SEARCH-041 | Search preprocessor functions | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `SearchState.cs:376-396` `EverythingPipeClient.cs:279-285` | - | - |
| SEARCH-042 | Search reordering | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs:279-285` | - | - |
| SEARCH-043 | Search delay | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `EverythingPipeClient.cs:279-285` | No toolbar setting or UI to configure a search delay. | 7 |
| SEARCH-044 | Search as you type | 1.4+1.5 | FULL | NATIVE | FULL | Frontend | src | `SearchBox.xaml.cs:147-156` `SearchBox.xaml.cs:175-185` | No debounce delay is applied while typing. | - |
| SEARCH-045 | Search completion and suggestions | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src | `SearchBox.xaml.cs:163-174` `SearchState.cs:247-249` | Ctrl+Space list of search suggestions; down-arrow suggestion dropdown while typing. | 3 |
| SEARCH-046 | Advanced Search dialog | 1.4+1.5 | FULL | NATIVE | FULL | Frontend | src, unit | `AdvancedSearchQuery.cs:38-69` `AdvancedSearchQuery.cs:101-107` | - | - |
| SEARCH-047 | Insert Function dialog | 1.5 | MISSING | NATIVE | NONE | Frontend | src | `SearchCommands.cs:35-120` | A browsable/searchable list of search functions with insert into the search box. | 3 |
| SEARCH-048 | Findbar | 1.5 | MISSING | NATIVE | NONE | Frontend | src | `SearchWindow.xaml.cs:55-75` | In-result find bar with next/previous match navigation and highlight-all. | 3 |
| SEARCH-049 | Search builder | 1.5 | NOT_APPLICABLE | UNKNOWN | NONE | Everything backe… | src | `AdvancedSearchQuery.cs` | No search-builder UI exists in the toolbar; the documented Everything 1.5 search builder is still 'In development' upstream, so there is nothing to ex… | - |
| SEARCH-050 | Content search | 1.4+1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs` | No toolbar UI (menu item, quick filter) specifically for content search; users must type content: manually. IFilter-based extraction is entirely Every… | - |
| SEARCH-051 | Duplicate detection functions | 1.4+1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs` `EverythingLauncherArguments.cs` | The F5 refresh-when-duplicate note is backend behaviour; the toolbar session refreshes through its own Rebuild path. | - |
| SEARCH-052 | Find property duplicates from column header | 1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src | `ExpandedSearchWindow.xaml` `ExpandedSearchWindow.xaml:238` | Column-header right-click command to filter duplicates of a chosen property, and the DUPE status-bar restore affordance. | 4 |
| SEARCH-053 | Result omissions | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src | `ToolbarSettings.cs` `SearchState.cs` | The toolbar flag is a global request-level flag (also captured per tab/bookmark via SearchTab.cs:59 and SearchBookmark.cs:52), not Everything's Index-… | - |
| SEARCH-054 | Temporary result omissions | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src | `EverythingPipeClient.cs` `EverythingPipeClient.cs` | UI to omit a result temporarily and to clear temporary omissions. | 3 |
| SEARCH-055 | Organize result omissions | 1.4+1.5 | MISSING | NATIVE | NONE | Shared | src | `Search.xaml:190-203` `ToolbarSettings.cs` | Any dialog or menu entry to view, add, or remove result omissions (equivalent of Everything's Index > Organize Result Omissions). | 3 |
| SEARCH-056 | Filters | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src | `DefaultFilterProvider.cs` `EverythingFilterProvider.cs` | 1.5 filter-defined columns and view settings are not applied (filter-defined sort is); no active-filter indicator in the status bar. The filter sideba… | 3 |
| SEARCH-057 | Home search | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `SearchState.cs` `FilterProvider.cs` | A configurable saved home search (query, columns, view) applied when a window/tab opens; only default filter and default sort are restored from settin… | 3 |
| SEARCH-058 | File list slots | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src, unit | `EverythingPipeClient.cs` `ExpandedSearchWindow.xaml:224` | - | - |
| SEARCH-059 | Synonym lists | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs` `SettingsSearchIndex.cs:11` | Synonym lists (Synonyms.txt) must be configured in Everything itself; no toolbar UI to create or toggle them. | - |
| SEARCH-060 | Combining multiple searches | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs` | - | - |
| SEARCH-061 | Pinyin search modifiers | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs` | The pinyin: modifier and the global pinyin advanced setting exist only in Everything 1.5; the toolbar offers no setting to toggle it. | - |
| SEARCH-062 | Multi-threaded property and content search | 1.5 | DELEGATED | NATIVE | N/A | Everything backe… | src | `EverythingPipeClient.cs` | The /no_incur_seek_penalty_multithreaded=1 command must be typed directly in Everything; the toolbar provides no equivalent. | - |
| SEARCH-063 | Search for property from column header | 1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src, unit | `SearchResultsDataView.xaml` `AdvancedSearchQuery.cs` | A 'Search for Property' item in BuildHeaderContextMenu (SearchResultsDataView.xaml.cs:296) that pre-fills the advanced search with e.g. a size/date pr… | 3 |
| SEARCH-064 | Formulas | 1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `EverythingPipeClient.cs` | - | - |

### Results and sorting

| ID | Feature | Ver | Status | Backend | Frontend | Owner | Checks | Source evidence | Missing or limited | Phase |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | ---: |
| RESULTS-001 | Details view | 1.4+1.5 | FULL | N/A | FULL | Frontend | src, unit | `SearchResultsDataView.xaml:175-256` `SearchResultsDataView.xaml.cs:150-194` | Compact popup (SearchWindow.xaml / Controls/SearchResultsView.xaml) only has the flat list presentation; details view is expanded-window only, matchin… | - |
| RESULTS-002 | Thumbnails view | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Shared | src, unit | `SearchResultsDataView.xaml.cs:176-180` `ThumbnailResults.xaml:107-113` | Medium / Large / Extra Large Thumbnails view sizes; Ctrl+mouse-wheel switching between Details and Extra Large Thumbnails | 3 |
| RESULTS-003 | Add, remove and reorder columns | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `SearchResultsDataView.xaml.cs:296-328` `SearchResultsDataView.xaml.cs:412-565` | Add Column... / Add Columns... picker for arbitrary Everything properties; Show advanced properties in the column picker | 3 |
| RESULTS-004 | Column width persistence and auto size | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `SearchResultsDataView.xaml.cs:515-565` `ColumnLayoutPersistence.cs:75-104` | Auto size all columns to fit (Alt+2 equivalent) | 3 |
| RESULTS-005 | Sort by column header click | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src, unit | `SearchResultsDataView.xaml.cs:271-289, 620-635` `EverythingIpcClient.cs:260` | Click cycle is not sorted, ascending, descending, back to default. Only the 13 fixed sort keys can be chosen by header click. | - |
| RESULTS-006 | Sort By submenu | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml.cs:368-523` `SortMenuItems.cs:15-30` | Sort By > Other... picker for arbitrary advanced properties | 3 |
| RESULTS-007 | Advanced sort (primary, secondary, tertiary) | 1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src, unit | `ExpandedSearchWindow.xaml.cs:414-497` `EverythingPipeClient.cs:296-306` | Advanced Sort... dialog with secondary/tertiary order selection; Shift-click column header to set secondary sort | 3 |
| RESULTS-008 | Sort order options | 1.5 | MISSING | NATIVE | NONE | Frontend | src | `ExpandedSearchWindow.xaml.cs:368-452` `EverythingPipeClient.cs:537-541` | Mix files and folders; Folders first; Randomize; settings for natural sort and improved Unicode sort | 3 |
| RESULTS-009 | Fast property sort | 1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src | `SettingsControlViewModel.cs:32-43` | Fast sort is enabled per property in Everything's own Options dialog; the toolbar shows only a 'Fast sorting not enabled' message. | 2 |
| RESULTS-010 | Highlighted search terms | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src | `HighlightedText.cs:26-61` `SearchResultsDataView.xaml:94,109` | Configurable highlight color per Fonts and colors; Show highlighted search terms on/off option | 4 |
| RESULTS-011 | Alternate row color | 1.4+1.5 | MISSING | N/A | NONE | Frontend | src | `SearchResultsDataView.xaml:34-73` `SearchResultsView.xaml:62-124` | Odd/even alternating row background; Alternate row color setting | 4 |
| RESULTS-012 | Row mouseover highlight | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `SearchResultsDataView.xaml:57-59` `SearchResultsView.xaml:90-96` | Toggle for row mouseover highlight; Configurable mouseover row color | 4 |
| RESULTS-013 | Full row select | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `SearchResultsDataView.xaml:34-62` `SearchResultsView.xaml:75-110` | Full row select on/off setting | 4 |
| RESULTS-014 | Single click open | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `SearchResultsView.xaml.cs:330-343` `SearchResultsDataView.xaml.cs:643-646` | Single-click open in the expanded window; Hover-selects-item behavior in single-click mode | 4 |
| RESULTS-015 | Underline icon titles | 1.4+1.5 | MISSING | N/A | NONE | Frontend | src | `ThumbnailResults.xaml:34-122` `SearchResultsDataView.xaml.cs:150-194` | Underline icon titles option (always/only on hover) for icon and thumbnail views | 4 |
| RESULTS-016 | Selection management | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `SearchResultsDataView.xaml.cs:637-643, 862-875` `SearchSession.cs:75-81` | Keep selection across search changes (Clear selection on search = off); Select all command | 4 |
| RESULTS-017 | Find and Select | 1.5 | MISSING | N/A | NONE | Frontend | src | `SearchState.cs:264-272` | No Find and Select / Select Filter dialog that selects existing results matching a partial filename (or path-containing) pattern on the expanded windo… | 3 |
| RESULTS-018 | Select special result | 1.5 | MISSING | N/A | NONE | Frontend | src | `SortBy.cs:31-54` | No way to select the most-run, last-run, top, bottom or random result; only a Run Count column/sort exists. | 3 |
| RESULTS-019 | Status bar selection and size info | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml:513-560` | Show selected item text (statusbar_selected_item_format equivalent) and total selection/total size in the status bar, on both surfaces. | 3 |
| RESULTS-020 | Read extended information | 1.5 | MISSING | PARTIAL | NONE | Shared | src, unit | `SearchResult.cs:17-60` `Everything3.h:286-288` | Optionally, on-disk fallback for extended info when the backend does not return it. | 3 |
| RESULTS-021 | Hide results when the search is empty | 1.4+1.5 | FULL | N/A | FULL | Frontend | src, unit | `SearchSession.cs:182-188` | - | - |
| RESULTS-022 | Close window on execute | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `SearchCommands.cs:148-195` | A 'Close window on execute' option that lets the user keep the window open after opening an item. | 3 |
| RESULTS-023 | Open path by double-clicking the path column | 1.5 | MISSING | N/A | NONE | Frontend | src | `SearchResultsDataView.xaml.cs:643-646` | Double-clicking a cell in the path column does not open that folder; it opens the file like any other column. | 3 |
| RESULTS-024 | Automatically scroll view | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `SearchResultsView.xaml.cs:151-172` | Drag-outside auto-scroll with an enable/disable option as described by the Everything option. | 3 |
| RESULTS-025 | Refresh | 1.4+1.5 | MISSING | N/A | NONE | Frontend | src | `ExpandedSearchWindow.xaml.cs:190-240` | No F5 (or any) refresh command re-issues the current search or refetches properties in either surface. | 4 |
| RESULTS-026 | Find, find next and go to | 1.5 | MISSING | N/A | NONE | Frontend | src | `ExpandedSearchWindow.xaml.cs:214-221` | No findbar at the bottom of the result list, no find next/previous (F3/Shift+F3), no match highlighting or go-to-item. | 4 |
| RESULTS-027 | Focus next and previous selected | 1.5 | MISSING | N/A | NONE | Frontend | src | `SearchResultsDataView.xaml.cs:648-691` | No F4/Shift+F4 shortcuts to move keyboard focus between selected items. | 4 |
| RESULTS-028 | Export results | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml:78-82` `ResultExporter.cs:10-15` | M3U, TSV and JSON export formats documented for Everything are absent; export-selection-only is not offered. | 4 |
| RESULTS-029 | Size standard and size format | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `FileSizeFormatter.cs:5-28` | No user-facing options for size standard (JEDEC/IEC/Metric) or size format (Auto/Bytes/KB/MB); behaviour is fixed to 1024-based auto units. | 4 |
| RESULTS-030 | Column header context menu | 1.5 | PARTIAL | PARTIAL | PARTIAL | Shared | src, unit | `SearchResultsDataView.xaml.cs:296-317` | No 'Add column' from an arbitrary property list, no search-for-property and no find-duplicated-properties entries in the header context menu. | 4 |
| RESULTS-031 | Thumbnails and icons for file list items | 1.4+1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src, unit | `ExpandedSearchWindow.xaml.cs:539-546` | Thumbnails for real files come from the Windows shell and are shown in the expanded window only. File list (EFU) results are never rendered by the too… | - |
| RESULTS-032 | Windows 11 round corners preference | 1.5 | NOT_APPLICABLE | N/A | N/A | Frontend | src | `AcrylicWindow.cs:268-268` | Not applicable: the documented preference governs Everything 1.5's own window/result-list corners; the toolbar renders its own items with fixed theme … | - |
| RESULTS-033 | Landscape widescreen thumbnails | 1.5 | MISSING | N/A | NONE | Frontend | src | `ThumbnailResults.xaml:18-111` | Thumbnail aspect-ratio setting (for example 16:9) for the Thumbnails view | 4 |
| RESULTS-034 | Custom date and time format | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `SearchResult.cs:48-58` `ResultExporter.cs:240-241` | No setting to customize date/time display format (Everything's customizing#formatting feature is absent); the compact popup never displays dates. | 4 |
| RESULTS-035 | Thumbnail header, path ellipsis and layout options | 1.5 | MISSING | N/A | NONE | Frontend | src, unit | `SearchResultsDataView.xaml.cs:296-360` `SearchResultsDataView.xaml:106-113` | Thumbnail-view column header; header context menu property list; path ellipsis in the middle | 4 |
| RESULTS-036 | Medium, large and extra-large icon view modes | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `ToolbarSettings.cs:253-287` `ExpandedSearchWindow.xaml:151-181` | Medium/extra-large icon view modes and the documented shortcuts (including Ctrl plus mouse wheel between details and thumbnails) are absent. | 3 |

### Properties

| ID | Feature | Ver | Status | Backend | Frontend | Owner | Checks | Source evidence | Missing or limited | Phase |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | ---: |
| PROPERTY-001 | Name property | 1.4+1.5 | FULL | NATIVE | FULL | Frontend | src | `SearchResultsDataView.xaml:74-102, 179-183` `SearchResult.cs:16-17, 9` | - | - |
| PROPERTY-002 | Path property | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src, unit | `SearchResultsDataView.xaml:106-113, 185-187` `SearchResult.cs:16` | The path is shown only with the detailed item templates; the plain Compact and Normal templates show name and date modified only. | - |
| PROPERTY-003 | Extension property | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src, unit | `SearchResultsDataView.xaml:132-136, 205-208` `SearchResult.cs:13` | Compact popup shows no extension; column can be hidden via the header context menu like other columns. | - |
| PROPERTY-004 | Type property | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src | `SearchResultsDataView.xaml:138-142, 210-213` `SearchResultsDataView.xaml.cs:567-618` | Compact popup shows no file-type description. | - |
| PROPERTY-005 | Size property and folder sizes | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src, unit | `SearchResult.cs:30-42` `EverythingPipeClient.cs:311` | EverythingIpcClient.ReadResultsFromResultListLocked (EverythingToolbar.Platform/Search/EverythingIpcClient.cs lines 329-364) only fetches size and dat… | - |
| PROPERTY-006 | Date modified property | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src, unit | `SearchResult.cs:44-51` `EverythingPipeClient.cs:312, 389` | - | - |
| PROPERTY-007 | Date created property | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src, unit | `SearchResult.cs:55` `EverythingPipeClient.cs:313, 395` | - | - |
| PROPERTY-008 | Date accessed property | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src, unit | `SearchResult.cs:56` `EverythingPipeClient.cs:314, 397` | Not shown in compact popup; not searchable through the toolbar's own advanced-search term builder (only dm:/dc:/size:/attrib: are generated) — everyth… | - |
| PROPERTY-009 | Attributes property | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src, unit | `SearchResult.cs:59-60` `EverythingPipeClient.cs:315, 396, 474-480` | Compact popup shows no attributes; attribute display string is the .NET FileAttributes enum text, not Everything's attribute letter string (e.g. 'RHS'… | - |
| PROPERTY-010 | Run count and date run properties | 1.4+1.5 | FULL | NATIVE | FULL | Shared | src, unit | `SearchResult.cs:20-21, 58` `EverythingPipeClient.cs:316-318, 398-402` | Columns only; run-count behaviours are tracked under ACTION-018, ACTION-028 and BOOKMARK-015. | - |
| PROPERTY-011 | File list filename property | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src, unit | `SortBy.cs:13, 33, 53` `EverythingPipeClient.cs:493` | File List Filename display column; filelist: search syntax. | 3 |
| PROPERTY-012 | Property system (add any property column) | 1.5 | MISSING | NATIVE | NONE | Frontend | src, unit | `EverythingPipeClient.cs:308-318` `SearchResultsDataView.xaml.cs:76-115` | Property picker and dynamic property columns for any Windows or Everything property | 3 |
| PROPERTY-013 | Search by property | 1.5 | DELEGATED | NATIVE | DELEGATED | Shared | src | `SearchResultsDataView.xaml.cs:296-319` | Works only when typed; no property picker builds the search. | - |
| PROPERTY-014 | Sort by property | 1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src, unit | `SearchResultsDataView.xaml.cs:271-289` `EverythingIpcClient.cs:461-464` | Header-click sort for arbitrary properties and the View > Sort By submenu only covers the same fixed set (EverythingToolbar.Core/Data/SortMenuItems.cs… | 4 |
| PROPERTY-015 | Find duplicated property values | 1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src, unit | `ExpandedSearchWindow.xaml.cs:578-585` `EverythingLauncherArguments.cs:12-15` | Per-property duplicate command in the header context menu and status-bar DUPE chip with click-to-restore. | 3 |
| PROPERTY-016 | Property indexing | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `EverythingIpcClient.cs:461-464` | - | 2 |
| PROPERTY-017 | Update indexed properties | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `EverythingSearchLauncher.cs:1-60` | - | 2 |
| PROPERTY-018 | Property gathering methods | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `Everything3.h:115-123` | - | 2 |
| PROPERTY-019 | Setting property values | 1.5 | DELEGATED | N/A | DELEGATED | Windows Shell | src | `SearchResultsView.xaml.cs:372-376` `SearchResultsView.xaml:1-40` | Values are edited in the Windows Properties dialog (Details tab), which is the method the Everything documentation describes for Windows Property Syst… | - |
| PROPERTY-020 | Windows Property System integration | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `Everything3.h:123` `SearchResultsView.xaml.cs:377-381` | Property picker for Windows Property System properties and dynamic columns for them | 2 |
| PROPERTY-021 | Everything built-in properties | 1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src, unit | `EverythingPipeClient.cs:29-41, 309-321` `SearchResultsDataView.xaml:179-263` | No column or sort for remaining built-in families such as Dimensions (id 15), Length (18), Title (25), File List Name (12). | 4 |
| PROPERTY-022 | Alternate data stream properties | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `Everything3.h:296-299, 439-444` `EverythingPipeClient.cs:29-41` | No UI to request, sort by or display Alternate Data Stream properties in either surface. | 4 |
| PROPERTY-023 | Summary information properties | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `Everything3.h:154-155` `EverythingPipeClient.cs:309-321` | No Author/Title/Subject columns or prop: search support in the toolbar UI. | 4 |
| PROPERTY-024 | Desktop.ini and user values | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `EverythingPipeClient.cs:29-41` | - | 2 |
| PROPERTY-025 | .metadata.efu property sidecar | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src, unit | `ResultExporter.cs:181-206, 91` | Do not confuse the export-as-efu feature with the .metadata.efu sidecar property store; the latter is owned by Everything. | 2 |
| PROPERTY-026 | Media and document metadata properties | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `Everything3.h:142-155` `EverythingPipeClient.cs:29-41, 309-321` | No metadata columns, no prop: search-function entry points in the query builder. | 4 |
| PROPERTY-027 | Link type and link target properties | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `Everything3.h:134, 293, 335` `EverythingImporter.cs:262, 354-355` | Link-type and link-target properties are neither requested (EverythingPipeClient.cs:309-321) nor rendered. | 4 |
| PROPERTY-028 | Property catalogue | 1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src, unit | `Everything3.h:129-444` `EverythingPipeClient.cs:29-41, 309-321` | No property picker, no prop: search-function support, no per-property gathering settings passthrough to Everything's own Options. | 4 |

### File operations

| ID | Feature | Ver | Status | Backend | Frontend | Owner | Checks | Source evidence | Missing or limited | Phase |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | ---: |
| ACTION-001 | Open item | 1.4+1.5 | FULL | N/A | FULL | Shared | src | `SearchResultActions.cs:23-35` `SearchCommands.cs:35-47,148-149,181-185` | Opening is delegated to the shell/default program; no confirmation or undo applies by nature. Failures reach the user via notifier.ShowError('MessageB… | - |
| ACTION-002 | Open path (containing folder) | 1.4+1.5 | FULL | N/A | FULL | Windows Shell | src | `SearchResultActions.cs:55-67` `SearchCommands.cs:48-52,151-152` | Folder opening and item selection are DELEGATED to Explorer (IShellDialogs.OpenParentFolderAndSelect). No confirmation/undo is applicable. Failures su… | - |
| ACTION-003 | Open with (shell verbs) | 1.4+1.5 | FULL | N/A | FULL | Windows Shell | src, unit | `SearchResultActions.cs:69-80` `SearchResultsView.xaml.cs:315-318,382-435` | Verb execution is DELEGATED to the Windows shell (IContextMenu.InvokeCommand); no confirmation or undo applies. 'Open With' dialog failures reach the … | - |
| ACTION-004 | File properties dialog | 1.4+1.5 | FULL | N/A | FULL | Windows Shell | src | `SearchResultActions.cs:121-124` `SearchCommands.cs:63-67,157-158` | Property sheet is DELEGATED to the Windows shell (ShellExecute 'properties' verb); the toolbar adds no confirmation, undo or cancellation, which is co… | - |
| ACTION-005 | Copy name | 1.4+1.5 | FULL | N/A | FULL | Frontend | src, unit | `SearchResultActions.cs:108-119` `EditOperationsController.cs:76-77` | Confirmation and undo are not applicable to a text copy. Compact surface reports failures via notifier.ShowError('MessageBoxFailedToCopyFileName'); th… | - |
| ACTION-006 | Copy path and copy full path | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `SearchResultActions.cs:95-106` `EditOperationsController.cs:80-85` | Everything's 'Copy Full Path and Name (with quotes)' variant is not implemented on either surface; the compact popup lacks a separate 'Copy Path (fold… | 6 |
| ACTION-007 | Cut, copy and paste files | 1.4+1.5 | FULL | N/A | FULL | Shared | src, unit | `EditOperationsController.cs:29-73` `EditOperationPlanner.cs:34-46,79-99,107-129` | Confirmation: the shell's own conflict/progress dialogs are left enabled (no FOF_SILENT, FileOperationsService.cs:736 sets only FOF_ALLOWUNDO/FOF_NOCO… | - |
| ACTION-008 | Delete and permanent delete | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Windows Shell | src, unit | `EditOperationsController.cs:104-112` `FileOperationsService.cs:234-236,253-254,736` | Shift+Delete permanent (non-recycle-bin) delete is not implemented; no gesture, menu item, or IFileOperation flag path exists for it. | 6 |
| ACTION-009 | Copy to and move to dialogs | 1.4+1.5 | MISSING | NATIVE | NONE | Frontend | src | `FileOperationsService.cs:257-264` | Everything's Copy to / Move to browse dialogs (choose a destination folder to copy or move the selection) are absent; only paste-into-selected-folder … | 6 |
| ACTION-010 | Rename | 1.4+1.5 | FULL | N/A | FULL | Frontend | src | `EditOperationsController.cs:120-136` `SearchResultsDataView.xaml.cs:687-693` | F2 renames one item at a time; a multi-selection is ignored. The rename box selects the whole name including the extension (see ACTION-017). Undo is a… | - |
| ACTION-011 | Advanced Rename (multi-file rename) | 1.5 | FULL | NATIVE | FULL | Shared | src | `ExpandedSearchWindow.xaml.cs:568-577` `ExpandedSearchWindow.xaml.cs:549-558` | Confirmation: batch rename shows no confirm step; dialog closes after possible changes to prevent stale retries (FileOperationOutcomeTests.BatchDialog… | - |
| ACTION-012 | Undo, redo and undo history | 1.5 | MISSING | N/A | NONE | Frontend | src | `FileOperationsService.cs:234-236` `EditOperationsController.cs:29-136` | Everything 1.5's Undo System: undo previous operation, redo, view undo history, undo multiple operations — none implemented. | 6 |
| ACTION-013 | Set file time | 1.5 | MISSING | PARTIAL | NONE | Frontend | src | - | Everything 1.5's Set File Time dialog (set created/modified/accessed timestamps of selected items) is absent. | 6 |
| ACTION-014 | Drag and drop | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `SearchResultsView.xaml.cs:437-487` `SearchResultsDataView.xaml.cs:790` | Right-click drag onto the path column (an Everything 1.5 result-list feature) is absent; only standard outbound drag to other windows exists. | 3 |
| ACTION-015 | Result list context menu | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src | `SearchResultsDataView.xaml.cs:652-859` `SearchResultsView.xaml.cs:377-503` | Toolbar commands on the expanded window's result context menu (Show in Everything, Copy Name, Copy Path, Open Path); Everything's parent-folder submen… | 3 |
| ACTION-016 | External file manager | 1.4+1.5 | MISSING | N/A | NONE | Frontend | src | `SearchResultActions.cs:55-65` `IShellDialogs.cs:6` | Setting for an external file manager used by Open Path | 6 |
| ACTION-017 | Do not select extension when renaming | 1.4+1.5 | MISSING | N/A | NONE | Frontend | src | `RenameDialog.xaml.cs:24-31` | Stem-only initial selection in the rename edit box (and optionally a toolbar setting mirroring Everything's option). | 3 |
| ACTION-018 | Run count tracking on open | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src | `SearchResultActions.cs:23-36` `SearchResultActions.cs:23-29` | Set Run Count dialog | 6 |
| ACTION-019 | Open file list | 1.4+1.5 | DELEGATED | NATIVE | DELEGATED | Everything backe… | src | `ExpandedSearchWindow.xaml.cs:539-547` `EverythingLauncherArguments.cs:38-45` | Only the expanded window exposes the menu; the compact popup has no Open File List entry. EFU parsing, status-bar file-list name, and Close File List … | - |
| ACTION-020 | Everything File List Editor | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `ExpandedSearchWindow.xaml.cs:539-547` | Optional menu entry delegating to the Everything File List Editor. | 3 |
| ACTION-021 | Create file list from folder or results | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src | `ExpandedSearchWindow.xaml.cs:1245-1268` | Folder-based EFU creation (e.g. a context-menu action delegating to Everything's folder-to-file-list command). | 6 |
| ACTION-022 | EFU file association | 1.4+1.5 | NOT_APPLICABLE | NATIVE | N/A | Everything backe… | src | `ExpandedSearchWindow.xaml.cs:539-547` | - | - |
| ACTION-023 | Explore path command | 1.4+1.5 | NOT_APPLICABLE | N/A | N/A | Frontend | src | `SearchResultActions.cs:55-66` `EverythingLauncherArguments.cs:11-45` | The documented command-line route is unused; the toolbar achieves the same user-visible behavior (open the containing path in Explorer) by shelling ou… | - |
| ACTION-024 | Tagging without modifying files | 1.5 | BACKEND_SUPPORTED | PARTIAL | NONE | Everything backe… | src | `ExpandedSearchWindow.xaml.cs:539-547` | Tag display in results and any tag-set/tag-edit action. | 6 |
| ACTION-025 | Operation progress, confirmation and cancellation | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Windows Shell | src, unit | `FileOperationsService.cs:234-236, 736, 849-856` `EditOperationsController.cs:138-152` | Toolbar-owned progress reporting with per-item completion (IFileOperation.Advise is declared at EverythingToolbar.Platform/Shell/FileOperationsService… | 6 |
| ACTION-026 | Create shortcut | 1.5 | DELEGATED | N/A | DELEGATED | Windows Shell | src | `SearchResultActions.cs:10-141` | No toolbar command or key gesture; the user must open the Windows shell menu. Not confirmed in a live run. | - |
| ACTION-027 | Play, print and run as administrator | 1.5 | PARTIAL | N/A | PARTIAL | Shared | src | `FileLauncherAdapter.cs:19-30` `SearchResultActions.cs:37-53` | Dedicated Play and Print menu items (toolbar does not invoke the shell verbs directly; users must open the full Windows context menu). | 3 |
| ACTION-028 | Open most-run, last-run or path in Everything | 1.5 | PARTIAL | PARTIAL | DELEGATED | Shared | src | `EverythingSearchLauncher.cs:23-60` `SearchResultActions.cs:131-134` | Open most-run and last-run result commands; 'explore path in Everything' as a distinct action. | 3 |

### User interface

| ID | Feature | Ver | Status | Backend | Frontend | Owner | Checks | Source evidence | Missing or limited | Phase |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | ---: |
| UI-001 | Search window | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `ExpandedSearchWindow.xaml:44-496` `SearchWindow.xaml:1-100` | Menu bar and status bar on the compact surface. | 3 |
| UI-002 | New search window and multiple windows | 1.5 | FULL | N/A | FULL | Frontend | src, unit | `ExpandedSearchWindow.xaml.cs:603-616` `SearchWindowController.cs:361-427` | New Tab (Ctrl+T) is implemented in the expanded window rather than as a whole new window like Everything 1.5; multiple windows are supported but only … | - |
| UI-003 | Tabs | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml.cs:598-646` `ExpandedSearchWindow.xaml:429-445` | Tab context menu commands; drag a tab into a new window; open a bookmark in a new tab | 3 |
| UI-004 | Tab title format | 1.5 | MISSING | N/A | NONE | Frontend | src | `SearchTab.cs:61-61` `SearchTabManager.cs:1-100` | Customizable tab caption format ($s, $a, $d, $v, $i, $t, $$ tokens with ?{...} conditional syntax). | 3 |
| UI-005 | Window title format | 1.5 | MISSING | N/A | NONE | Frontend | src | `ExpandedSearchWindow.xaml:1-43` `SearchWindow.xaml.cs:36-57` | /window_title_format equivalent with $search/$s, $a, $d, $version/$v, $instance/$i, $t, $$ tokens on both surfaces. | 3 |
| UI-006 | Window size presets and auto fit | 1.5 | MISSING | N/A | NONE | Frontend | src, unit | `WindowPlacementStore.cs:29-86` `SearchWindowPlacement.cs:163-300` | Alt+1..4 keyboard shortcuts switching between named size presets and an auto-fit-to-content mode. | 3 |
| UI-007 | Zoom | 1.5 | MISSING | N/A | NONE | Frontend | src | `SearchBox.xaml.cs:158-197` | Ctrl+plus / Ctrl+minus / Ctrl+0 UI zoom on both surfaces. | 3 |
| UI-008 | UI scale option | 1.5 | MISSING | N/A | NONE | Frontend | src | `ThemeService.cs:115-259` | A View-menu-style UI scale option (global percent applied to all windows and controls). | 3 |
| UI-009 | Fullscreen mode | 1.5 | MISSING | N/A | NONE | Frontend | src | `ExpandedSearchWindow.xaml.cs:183-315` `AcrylicWindow.cs:123` | F11 fullscreen toggle and a View > Fullscreen menu option are absent from both the compact popup and the expanded window. | 3 |
| UI-010 | Always on top | 1.4+1.5 | MISSING | N/A | NONE | Frontend | src | `SearchWindow.xaml.cs:195-213` | No always-on-top setting or menu toggle exists for either surface; expanded window is a normal Z-order window. | 3 |
| UI-011 | Window frame styles | 1.5 | MISSING | N/A | NONE | Frontend | src | `ExpandedSearchWindow.xaml:1-34` | Everything 1.5 View-menu window frame options (no caption / thin frame / no frame) are not exposed; the expanded window always uses the OS chrome. | 3 |
| UI-012 | Window placement persistence | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml.cs:133-175` `SearchWindow.xaml.cs:131-135` | Compact popup persists size but not position; only the expanded surface matches the documented remember-position-and-size behaviour. | 3 |
| UI-013 | Move window from toolbar drag | 1.5 | MISSING | N/A | NONE | Frontend | src | `ExpandedSearchWindow.xaml:276-291` | The expanded window (and expanded toolbar area) cannot be moved by dragging blank toolbar space; no Window.DragMove call exists anywhere. | 3 |
| UI-014 | Hide menu bar | 1.5 | MISSING | N/A | NONE | Frontend | src | `ExpandedSearchWindow.xaml:37-465` | No way to hide the menu bar and no right-click-the-caption fallback to reach menu commands. | 3 |
| UI-015 | Menu bar and menus | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `ExpandedSearchWindow.xaml:37-465` | Top-level Index, History and Window menus are absent. | 3 |
| UI-016 | File menu commands | 1.4+1.5 | PARTIAL | PARTIAL | PARTIAL | Shared | src, unit | `ExpandedSearchWindow.xaml.cs:603-622, 353-366, 647-650, 1026-1029` `SearchResultsDataView.xaml.cs:691-723` | No File-menu Exit command, no permanent-delete variant, no File-menu Open File List entry. | 3 |
| UI-017 | Edit menu commands | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `ExpandedSearchWindow.xaml:89-124` `SearchBox.xaml.cs:262-275` | Undo/Redo/Undo History, Select All, Find/Find Next/Find Previous, Go To, Find and Select, Focus Next/Previous Selected | 3 |
| UI-018 | View menu commands | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml:125-180` `ExpandedSearchWindow.xaml.cs:317-323` | Thumbnail size variants and thumbnail size increase/decrease, window size presets, zoom, refresh, fullscreen | 3 |
| UI-019 | Search menu commands | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml:181-218` `ExpandedSearchWindow.xaml:413-447` | Organize Filters and Select Filter dialog commands, Next/Previous Filter menu items with shortcuts in the expanded window | 3 |
| UI-020 | Index menu commands | 1.5 | MISSING | NATIVE | NONE | Frontend | src | `ExpandedSearchWindow.xaml:44-254` `ExpandedSearchWindow.xaml.cs:525-532` | Entire Index menu: Index Journal, rescan/reindex, pause/resume updates, omit results | 3 |
| UI-021 | History menu commands | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml:63-70,207-212` `ExpandedSearchWindow.xaml.cs:904-939` | Back, Forward, Home commands and a query navigation history per tab; automatic restore of previous session at startup | 3 |
| UI-022 | Bookmarks menu commands | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml:240-250` `ExpandedSearchWindow.xaml.cs:805-843` | A dedicated Organize Bookmarks dialog (reorder, bulk edit, delete) | 3 |
| UI-023 | Tools menu commands | 1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src | `ExpandedSearchWindow.xaml:219-239` `SettingsControl.xaml.cs:30-36` | Run History... dialog and Debug Console; Options... entry inside the expanded Tools menu | 3 |
| UI-024 | Window menu commands | 1.5 | MISSING | N/A | NONE | Frontend | src | `ExpandedSearchWindow.xaml:44-254` `ExpandedSearchWindow.xaml.cs:183-316` | Next Frame / Previous Frame commands and shortcuts | 3 |
| UI-025 | Help menu commands | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `ExpandedSearchWindow.xaml:250-252` `ExpandedSearchWindow.xaml.cs:1355-1361` | Everything Help menu item (opens Everything help / about:keys) | 3 |
| UI-026 | Search edit commands | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `SearchBox.xaml.cs:158-196` `ExpandedSearchWindow.xaml.cs:215-220` | Alt+D/Ctrl+E/Ctrl+L focus shortcuts; Ctrl+Backspace delete previous word; Ctrl+Space auto-complete; Ctrl+Shift+V show all search history; paste withou… | 3 |
| UI-027 | Result list keyboard navigation | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `SearchCommands.cs:103-129` `SearchSession.cs:105-152` | Shift-extend selection; focus-only navigation mode; keyboard column sizing; horizontal scroll keys; select/toggle focus selection | 4 |
| UI-028 | Global window keyboard shortcuts | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml.cs:183-315` `SearchBox.xaml.cs:193-198` | F1 help; F3 focus search; F5 reload; F11 fullscreen; Alt+1/2/3 resize presets; Ctrl+W close window | 3 |
| UI-029 | Keyboard shortcut customization | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `Shortcuts.xaml.cs:50-85, 191-206` `GlobalShortcutListener.cs:43-66` | per-command shortcut assignment; location scoping (Global / Search Edit / Result List); conflict/current-assignment display | 8 |
| UI-030 | Global hotkeys | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `SearchHost.cs:44-45` `SearchWindowController.cs:111-128, 98-102` | separate 'New window' hotkey; separate 'Show window' (never-hide) hotkey | 3 |
| UI-031 | Status bar | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml:514-654` `StatusBarText.cs:9-14` | selection-count part; active-filter part; index/rescanning state part; right-click part context menu; compact-surface status bar | 3 |
| UI-032 | Status bar format | 1.5 | MISSING | N/A | NONE | Frontend | src, unit | `StatusBarText.cs:4-14` `SearchSession.cs:54` | statusbar_format; statusbar_selected_item_format; statusbar_selection_format; $result-count-style placeholder support | 3 |
| UI-033 | Filter bar | 1.5 | FULL | N/A | FULL | Frontend | src | `FilterSelector.xaml.cs:10-98` `SearchWindow.xaml:50-50` | Filters are shown as tabs in a selector next to the search box with a combo box for overflow; Tab and Shift+Tab cycle them and Ctrl+0 to Ctrl+9 select… | - |
| UI-034 | Folder sidebar (treeview) | 1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src | `FolderSidebarView.xaml.cs:25-172` `FolderSidebarView.xaml.cs:74-82` | Multi-folder selection (Ctrl toggle, Shift range), draggable pane, active-folder statusbar display | 4 |
| UI-035 | Filter sidebar | 1.5 | FULL | N/A | FULL | Frontend | src | `ExpandedSearchWindow.xaml:440-450` `ExpandedSearchWindow.xaml:421-436` | Filters are a tab of the navigation sidebar (ExpandedSearchWindow.xaml:429-482), shown in the same pane as Folders and Bookmarks, not a separate alway… | - |
| UI-036 | Bookmark sidebar | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml:451-476` `ExpandedSearchWindow.xaml:351-377` | Bookmark sidebar search box and its assignable keyboard shortcut (docs: View / Show Bookmarks shortcut) | 3 |
| UI-037 | Preview pane | 1.4+1.5 | FULL | N/A | FULL | Frontend | src | `SearchResultPreviewPane.xaml.cs:106-229` `ExpandedSearchWindow.xaml:504-505` | Rich content preview depends on external tools (QuickLook/Seer) or Windows native preview handlers; no divider-drag resize in the compact popup (fixed… | - |
| UI-038 | Themes | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `ThemeService.cs:138-152` `ThemeService.cs:252-278` | In-app accent colour selection and ready-made theme packs. | 3 |
| UI-039 | Fonts and colors options | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `UserInterface.xaml:84-118` `UserInterface.xaml.cs:28-100` | Per-item font family/size/style, accent color picker, per-item-state foreground/background colors (normal/hover/selected etc.) | 3 |
| UI-040 | High contrast and Windows 11 appearance | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `AcrylicWindow.cs:250-270` `ThemeService.cs:59-59` | User-selectable corner preference (Round / Round Small / Do Not Round) | 3 |
| UI-041 | Icon customization | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `TaskbarIntegration.xaml.cs:58-78` `Utils.cs:82-107` | Loading a custom user icon from %APPDATA%/exe-path Everything.ico (including instance-named variants); icon choice is limited to Dark/Light/Medium. | 3 |
| UI-042 | Localization | 1.4+1.5 | PARTIAL | N/A | FULL | Frontend | src | `UserInterface.xaml:67-73` `UserInterface.xaml.cs:112-121` | No 'download more languages' link/button to the translation project. | 3 |
| UI-043 | Search box clear button | 1.5 | MISSING | N/A | NONE | Frontend | src | `SearchBox.xaml:1-131` `SearchBox.xaml.cs:158-196` | An X button at the right of the search box that clears the current search. | 3 |
| UI-044 | Drag and drop onto the search box | 1.5 | MISSING | N/A | NONE | Frontend | src | `SearchBox.xaml:1-131` `SearchResultsView.xaml.cs:471-490` | Drop handler on the search box that turns a dropped file into a query (full path, or basename to mirror /hdrop_file_format=1). | 3 |
| UI-045 | Search edit focus and selection options | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `SearchBox.xaml.cs:238-244` `SearchBox.xaml:15` | Toggleable Select search on mouse click and Focus search on activate settings. | 3 |
| UI-046 | System tray icon and background run | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `TrayIcon.cs:14-43` `Launcher.cs:200-208` | Single-click tray action; explicit run-in-background option. | 3 |
| UI-047 | Context menu customization | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `SearchResultsDataView.xaml.cs:296-316` `SearchResultsView.xaml:(menu items per slice xaml_menus)` | Per-command show/hide/shift-only customization of the results context menu; adding custom properties to the column header menu. | 3 |
| UI-048 | Custom open commands | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `CustomActions.xaml.cs:44-76` `SearchResultsView.xaml.cs:382-425` | Custom actions in the expanded window's results menu; keyboard shortcut assignment to custom actions. | 3 |
| UI-049 | Debug tools | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `ToolbarLogger.cs:28-31` | No Debug submenu on either surface; no UI to enable debug logging, verbose output, show a debug console, or view index statistics. | 3 |
| UI-050 | About dialog and help | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src | `ExpandedSearchWindow.xaml.cs:1355-1360` `About.xaml.cs:11-53` | Everything's search commands (about:*, /command, /debug, /verbose) are neither implemented in the search box nor explicitly delegated with a documente… | 3 |
| UI-051 | Jump to item by typing | 1.4+1.5 | MISSING | N/A | NONE | Frontend | src | `SearchCommands.cs:33-125` `SearchResultsDataView.xaml:159` | Typing characters while the result list has focus neither selects the first matching item nor shows a jump-to indicator in the status bar, on either t… | 4 |
| UI-052 | Frame focus cycling | 1.5 | MISSING | N/A | NONE | Frontend | src | `ExpandedSearchWindow.xaml.cs:183-243` | F6/Shift+F6 focus cycling between search box, result list and sidebars is absent from both surfaces. | 3 |
| UI-053 | Custom application, tray and taskbar icons | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `TaskbarIntegration.xaml.cs:39-83` `TrayIcon.cs:59-71` | No way to point the app, tray or taskbar icon at an arbitrary user-provided icon file; tray and window icons ignore the chosen preset when it conflict… | 3 |
| UI-054 | Accessibility: automation names and keyboard reachability | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `ExpandedSearchWindow.xaml:44-254` `ExpandedSearchWindow.xaml` | Keyboard gestures or access keys for every menu command; automation names on the search box, result list and column headers; a live UI Automation revi… | 3 |
| UI-055 | DPI scaling and multiple monitors | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `SearchWindowPlacement.cs:66-78` `SearchWindowPlacement.cs:107-116` | User interface scale or zoom setting; choice of the monitor for the expanded window | 3 |
| UI-056 | Complete Word (search box autocomplete) | 1.5 | MISSING | PARTIAL | NONE | Frontend | src | `SearchBox.xaml` `SearchResultsView.xaml` | Complete Word on Ctrl+Space for indexed paths, search functions, modifiers, commands, settings and the user's filter and bookmark macros | 3 |

### Settings, indexing and backend

| ID | Feature | Ver | Status | Backend | Frontend | Owner | Checks | Source evidence | Missing or limited | Phase |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | ---: |
| SETTINGS-001 | General options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` `AppServices.cs:257-259` | - | 7 |
| SETTINGS-002 | UI options tab | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | doc, src, unit | `ToolbarSettings.cs:133` `ToolbarSettings.cs:7-251` | The toolbar exposes equivalents for a minority of the tab's options; see the owning feature IDs for the gaps. | 7 |
| SETTINGS-003 | Home options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src, unit | `ToolbarSettings.cs:10` `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-004 | Search options tab | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | doc, src, unit | `ToolbarSettings.cs:142` `ToolbarSettings.cs:7-251` | Only search-as-you-type has a toolbar equivalent; see the owning feature IDs. | 7 |
| SETTINGS-005 | Results options tab | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | doc, src, unit | `ToolbarSettings.cs:82` `ToolbarSettings.cs:7-251` | Only hide-empty-results has a toolbar equivalent; see the owning feature IDs. | 7 |
| SETTINGS-006 | View options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-007 | Context Menu options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:112` | - | 7 |
| SETTINGS-008 | Fonts and Colors options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-009 | Keyboard options tab | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | doc, src, unit | `Shortcuts.xaml` `ToolbarSettings.cs:7-251` | Toolbar shortcut page covers the window hotkey and a few gestures only; see UI-029. | 7 |
| SETTINGS-010 | History options tab | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | doc, src, unit | `ToolbarSettings.cs:91` `ToolbarSettings.cs:7-251` | Only the enable toggle has a toolbar equivalent; see BOOKMARK-013 for the retention gaps. | 7 |
| SETTINGS-011 | Indexes options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-012 | FAT options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-013 | NTFS options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-014 | ReFS options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-015 | Network Drives options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-016 | Folders options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-017 | File Lists options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-018 | Network Indexes options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-019 | Properties options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-020 | Exclude options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-021 | Plugins options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-022 | Advanced options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `Advanced.xaml` `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-023 | Import and Export Settings wizard | 1.5 | MISSING | N/A | NONE | Frontend | doc, src | `ToolbarSettings.cs:7-251` | Export, import and reset for the toolbar's own settings | 7 |
| SETTINGS-024 | INI settings reference (1.4 keys) | 1.4 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-025 | INI settings new in 1.5 | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-026 | Set a setting from the search box | 1.5 | DELEGATED | NATIVE | DELEGATED | Shared | doc, src | `EverythingSearchLauncher.cs:56` | Works only when typed; no toolbar UI lists or edits settings this way. | - |
| SETTINGS-027 | Edit all settings in Notepad with reload | 1.5 | MISSING | N/A | NONE | Frontend | doc, src | `ToolbarSettings.cs:7-251` | Open settings in editor and reload on file change for the toolbar's settings | 7 |
| SETTINGS-028 | Settings and data backup | 1.5 | MISSING | N/A | NONE | Frontend | doc, src | `ToolbarSettings.cs:7-251` | Backup and restore of the toolbar's settings and store files | 7 |
| SETTINGS-029 | Restore default settings | 1.4+1.5 | MISSING | N/A | NONE | Frontend | doc, src | `ToolbarSettings.cs:7-251` | Reset the toolbar's settings to their defaults | 7 |
| SETTINGS-030 | Custom settings filename | 1.4+1.5 | MISSING | N/A | NONE | Frontend | doc, src | `EverythingSearchLauncher.cs:23-59` | Custom settings filename or location for the toolbar | 7 |
| SETTINGS-031 | User.ini | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-032 | Group policies and Policy.ini | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-033 | NTFS volume indexing | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-034 | ReFS volume indexing | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-035 | FAT, FAT32 and exFAT indexing | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-036 | Network drive indexing | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-037 | Folder indexing | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-038 | File list indexing | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-039 | Remote Everything indexes | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-040 | Property indexing | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-041 | Content indexing | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-042 | Exclude files and folders from the index | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-043 | Database location, autosave and rebuild | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-044 | Index journal and recent changes | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-045 | Background index updates | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-046 | File change monitoring methods | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-047 | Everything service and indexing as administrator | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-048 | Offline volume handling | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-049 | Size, dates and attributes indexing | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-050 | Folder size indexing | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-051 | Fast sorting | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-052 | Memory footprint optimization | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-053 | Multiple instances | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | PARTIAL | Shared | doc, src, unit | `ToolbarSettings.cs:118` `EverythingSearchLauncher.cs:29-30` | - | 7 |
| SETTINGS-054 | ETP and FTP server | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `EverythingImporter.cs:337` `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-055 | HTTP server | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-056 | Everything Server | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-057 | Plugins | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-058 | Plugin SDK | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-059 | Installation and deployment | 1.4+1.5 | NOT_APPLICABLE | N/A | N/A | Frontend | doc, src | `ToolbarSettings.cs:7-251` | - | - |
| SETTINGS-060 | Database statistics | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-061 | Update notification | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | doc, src | `ToolbarSettings.cs:127` | Update check against the fork's own release feed; setting to disable the check | 7 |
| SETTINGS-062 | Everything 1.4 feature changes in 1.5 | 1.5 | NOT_APPLICABLE | N/A | N/A | Frontend | doc, src | `ToolbarSettings.cs:7-251` | - | - |
| SETTINGS-063 | Indexing engine overview | 1.5 | NOT_APPLICABLE | N/A | N/A | Frontend | doc, src | `ToolbarSettings.cs:7-251` | - | - |
| SETTINGS-064 | Virtual folder indexing | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |

### Bookmarks, filters, sessions and history

| ID | Feature | Ver | Status | Backend | Frontend | Owner | Checks | Source evidence | Missing or limited | Phase |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | ---: |
| BOOKMARK-001 | Add bookmark | 1.4+1.5 | FULL | NATIVE | FULL | Frontend | src, unit | `ExpandedSearchWindow.xaml` `SearchBookmarkStore.cs:269-280` | - | - |
| BOOKMARK-002 | Select and open bookmark | 1.4+1.5 | FULL | NATIVE | FULL | Frontend | src, unit | `ExpandedSearchWindow.xaml` `ExpandedSearchWindow.xaml` | The toolbar reuses Ctrl+B to toggle the navigation sidebar (ExpandedSearchWindow.xaml:137-138) rather than to open a bookmark; opening is reached via … | - |
| BOOKMARK-003 | Organize bookmarks into folders | 1.5 | MISSING | N/A | NONE | Frontend | src | `SearchBookmark.cs:16-25` `SearchBookmarkStore.cs:343-354` | Bookmark folders and an Organize Bookmarks dialog (create, rename, move, delete, reorder) | 5 |
| BOOKMARK-004 | Bookmark captures columns, sort and view | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `SearchBookmark.cs:41-165` `SearchBookmarkStore.cs:269-280` | Capture and restore the column layout and the result view mode | 5 |
| BOOKMARK-005 | Multiple searches in one bookmark | 1.5 | MISSING | N/A | NONE | Frontend | src | `SearchBookmark.cs:16-25` | Several searches in one bookmark, run in order or shown as combined results | 5 |
| BOOKMARK-006 | Bookmark import and export | 1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src, unit | `SearchBookmarkStore.cs:117-193` `ExpandedSearchWindow.xaml` | No export of the toolbar's own bookmarks.json; only import from Everything's Bookmarks.csv is supported. | 5 |
| BOOKMARK-007 | Organize filters | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src | `DefaultFilterProvider.cs:27-97` `EverythingFilterProvider.cs:77-143` | No in-toolbar Organize Filters dialog: filters cannot be created, edited, copied or deleted inside the toolbar; only reordering of built-in or importe… | 5 |
| BOOKMARK-008 | Select, next and previous filter | 1.4+1.5 | FULL | NATIVE | FULL | Frontend | src | `SearchCommands.cs:90-101` `SearchState.cs:253` | The toolbar uses Ctrl+D0..D9 and Tab/Shift+Tab rather than Everything's native Ctrl+K and bracket keys, but select/next/previous all work. | - |
| BOOKMARK-009 | Filter import and export | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src | `EverythingFilterProvider.cs:77-143` | Import from Everything Filters.csv works; the toolbar has no filter export and no create/edit/organize UI. | 5 |
| BOOKMARK-010 | Search history recording | 1.4+1.5 | FULL | NATIVE | FULL | Frontend | src, unit | `SearchHistory.cs:18-22` `SearchHistory.cs:127-141` | - | - |
| BOOKMARK-011 | Search history suggestions | 1.4+1.5 | NOT_APPLICABLE | N/A | N/A | Frontend | src, unit | `SearchHistory.cs:191-192` `SearchBox.xaml` | No inline typing-time search-suggestion dropdown. | - |
| BOOKMARK-012 | Browse search history and back/forward | 1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src, unit | `SearchHistory.cs:191-192` `SearchHistory.cs:194-216` | No full 'Show All History' browse/edit grid; only recent items in the expanded menu plus Ctrl+Up/Ctrl+Down back/forward. | 5 |
| BOOKMARK-013 | Search history retention options | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src | `SearchHistory.cs:26` `SearchHistory.cs:54-72` | Configurable history size; option to always show suggestions; sort order of the history list | 5 |
| BOOKMARK-014 | Search history import and export | 1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src, unit | `SearchHistory.cs:152-178` `ExpandedSearchWindow.xaml` | Import from Everything Search History.csv works; the toolbar has no history export. | 5 |
| BOOKMARK-015 | Run history | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src | `SearchResultActions.cs:28-60` `ToolbarSettings.cs:241` | Open the most-run result from the search box (or an option for it) | 5 |
| BOOKMARK-016 | Run history dialog, import and export | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `SearchResultActions.cs:28-60` `EverythingImporter.cs:564` | No run-history dialog, import or export in the toolbar. | 5 |
| BOOKMARK-017 | Sessions | 1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src, unit | `ExpandedSearchWindow.xaml:64-70` `ExpandedSearchWindow.xaml` | Named-session save/restore works but is narrower than Everything's full-window session (no window geometry/sidebar/theme capture). | 5 |
| BOOKMARK-018 | Restore previous session | 1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src, unit | `SearchTabManager.cs:158-200` `SearchSessionStore.cs:52` | No automatic 'restore previous session' on start for named sessions. | 5 |
| BOOKMARK-019 | Per-tab state | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `SearchTab.cs:16-85` `SearchTabManager.Load restores every field from tabs.json` | Result view mode per tab | 5 |
| BOOKMARK-020 | Tab and window state persistence | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | src, unit | `SearchTabManager persists tabs.json` `WindowPlacementStore.cs:53-83` | Per-window layout state and restoring additional windows | 5 |
| BOOKMARK-021 | Macros file | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | src | `DefaultFilterProvider.cs:46-96` `EverythingFilterProvider.cs:171` | Macros are an Everything concept (Macros.csv); the toolbar surfaces them only via default and imported filters. | 5 |

### SDK, IPC and command line

| ID | Feature | Ver | Status | Backend | Frontend | Owner | Checks | Source evidence | Missing or limited | Phase |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | ---: |
| SDK-001 | SDK3 named-pipe transport | 1.5 | FULL | NATIVE | FULL | Shared | src, unit | `EverythingPipeClient.cs:51-62` `EverythingPipeClient.cs:64-81` | Live-integration tests require a running Everything 1.5 instance; no unit test exercises TryConnectLocked in isolation. | - |
| SDK-002 | SDK2 window-message transport | 1.4 | PARTIAL | NATIVE | PARTIAL | Shared | src, unit | `EverythingIpcClient.cs:291-327` `EverythingIpcClient.cs:365-398` | No unit test for the router's selection/fallback logic; the live test needs a running Everything 1.4/1.5. | 8 |
| SDK-003 | SDK3 property discovery | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Shared | src | `EverythingPipeClient.cs:478-495` `EverythingPipeClient.cs:537-543` | Everything3_FindPropertyW/UTF8/A, Everything3_GetPropertyName*, Everything3_GetPropertyCanonicalName*, and default-width lookups are not imported; cus… | 8 |
| SDK-004 | SDK3 live result monitoring | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Shared | src | `EverythingPipeClient.cs:345-399` `EverythingPipeClient.cs:262-334` | Push-based live result updates; the toolbar deliberately polls on query. | 8 |
| SDK-005 | SDK3 run history and folder size calls | 1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src | `EverythingPipeClient.cs:528-535` `SearchResultActions.cs:28,42,60` | Folder-size queries (Everything3_GetFolderSizeFromFilename*) are absent. | 8 |
| SDK-006 | ES command line: search options | 1.4+1.5 | BACKEND_SUPPORTED | N/A | NONE | External integra… | src | `FileLauncherAdapter.cs:32-35` `EverythingPipeClient.cs:578-588` | No es.exe integration surface exists; by design. | 8 |
| SDK-007 | ES command line: sort options | 1.4+1.5 | BACKEND_SUPPORTED | N/A | NONE | External integra… | src, unit | `EverythingPipeClient.cs:596-597` `FileLauncherAdapter.cs:32-35` | No es.exe sort integration; by design. | 8 |
| SDK-008 | ES command line: display options | 1.4+1.5 | BACKEND_SUPPORTED | N/A | NONE | External integra… | src, unit | `FileLauncherAdapter.cs:32-35` `ColumnLayoutPersistence.cs:1-end` | No es.exe-driven display integration; by design. | 8 |
| SDK-009 | ES command line: journal options | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | External integra… | src | `EverythingPipeClient.cs:546-686` | No index-journal browsing surface and no es.exe invocation path. | 8 |
| SDK-010 | ES command line: export options | 1.5 | PARTIAL | PARTIAL | PARTIAL | Frontend | src, unit | `ResultExporter.cs:10-14` | JSON/M3U/M3U8/TSV writers; UTF-8 BOM and header-suppression options. | 3 |
| SDK-011 | ES command line: general options and exit codes | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | PARTIAL | External integra… | src | `FileLauncherAdapter.cs:32-35` `EverythingPipeClient.cs:497-543` | Timeout-while-db-loads, run-count setters/getters beyond increment, result/total-size counts, save-db/reindex triggers. | 8 |
| SDK-012 | Everything command line: searching | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src, unit | `EverythingSearchLauncher.cs:38-60` | No CLI delegation of filter/bookmark selection or explore paths (bookmarks are imported in-process via EverythingBookmarkImport). | 8 |
| SDK-013 | Everything command line: results | 1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src, unit | `EverythingSearchLauncher.cs:49-51` `EverythingLauncherArguments.cs:33-44` | No -sort-mix, no column selection switches, no result-omission toggles, no select-most-run/top/bottom/random. | 8 |
| SDK-014 | Everything command line: window | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Frontend | src, unit | `EverythingSearchLauncher.cs:23-60` | No window geometry, zoom or interface-toggle control of the Everything window. | 8 |
| SDK-015 | Everything command line: general | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src | `EverythingSearchLauncher.cs:28-32` `FileLauncherAdapter.cs:19-30` | No CLI-driven session restore, language switch, service configuration or command-ID invocation. | 8 |
| SDK-016 | Everything command line: database | 1.4+1.5 | NOT_APPLICABLE | N/A | NONE | Everything backe… | src | `EverythingSearchLauncher.cs:10-78` | Intentionally none: index/volume/database management belongs to Everything.exe or its service. | - |
| SDK-017 | Everything command line: file lists | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src, unit | `ExpandedSearchWindow.xaml.cs:539-547` `EverythingLauncherArguments.cs:24-30` | File List Editor (-edit, -filelist-editor) and file list creation switches (-create-file-list and its filters) | 8 |
| SDK-018 | Everything command line: advanced rename, copy and move | 1.4+1.5 | PARTIAL | NATIVE | PARTIAL | Shared | src, unit | `ExpandedSearchWindow.xaml.cs:563-576` `ExpandedSearchWindow.xaml.cs:549-561` | -copyto, -moveto, -rename-list, -copy-to-list, -move-to-list. | 8 |
| SDK-019 | Everything command line: ETP server | 1.4+1.5 | NOT_APPLICABLE | N/A | NONE | Everything backe… | src | `EverythingImporter.cs:337-354` | 0 of 5 documented items used. ETP/-connect is an Everything server feature; the toolbar is a local-search front-end and has no ETP client. | - |
| SDK-020 | Everything command line: installation and service | 1.4+1.5 | NOT_APPLICABLE | N/A | NONE | Everything backe… | src | `FileLauncherAdapter.cs:20-25` | 0 of 65 documented items used. Installer, service, shortcut and context-menu switches belong to the Everything installer/elevated process; per brief t… | - |
| SDK-021 | Everything command IDs | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Shared | src | `NativeMethods.cs:65-72,133-137` | Optional integration: sending WM_COMMAND/UI_ID_* messages (or -command <id>) to Everything's window. | 8 |
| SDK-022 | ES URL protocol | 1.4+1.5 | NOT_APPLICABLE | N/A | NONE | Everything backe… | src | `EverythingSearchLauncher.cs:23-60` | es: is an opt-in Everything protocol handler (disabled by default, enabled in Everything's own Options). The toolbar neither registers nor consumes es… | - |
| SDK-023 | ES command line: notes, advanced usage and 1.5 changes | 1.5 | BACKEND_SUPPORTED | N/A | NONE | External integra… | src | `EverythingPipeClient.cs:546-687` `EverythingIpcClient.cs:558-643` | 0 items used; this is meta-documentation for the external es.exe tool. Equivalent capabilities (query, sort, run-count, export) are implemented native… | 8 |

## Awaiting live Windows acceptance

These features are FULL or PARTIAL by source inspection. None was run in this audit; each needs a live check on an elevated launcher before release.

- **Search:** SEARCH-008, SEARCH-009, SEARCH-016, SEARCH-017, SEARCH-018, SEARCH-019, SEARCH-020, SEARCH-021, SEARCH-022, SEARCH-023, SEARCH-033, SEARCH-035, SEARCH-037, SEARCH-044, SEARCH-045, SEARCH-046, SEARCH-052, SEARCH-053, SEARCH-054, SEARCH-056, SEARCH-057, SEARCH-063
- **Results and sorting:** RESULTS-001, RESULTS-002, RESULTS-003, RESULTS-004, RESULTS-005, RESULTS-006, RESULTS-007, RESULTS-009, RESULTS-010, RESULTS-012, RESULTS-013, RESULTS-014, RESULTS-016, RESULTS-019, RESULTS-021, RESULTS-022, RESULTS-024, RESULTS-028, RESULTS-029, RESULTS-030, RESULTS-034, RESULTS-036
- **Properties:** PROPERTY-001, PROPERTY-002, PROPERTY-003, PROPERTY-004, PROPERTY-005, PROPERTY-006, PROPERTY-007, PROPERTY-008, PROPERTY-009, PROPERTY-010, PROPERTY-011, PROPERTY-014, PROPERTY-015, PROPERTY-021, PROPERTY-028
- **File operations:** ACTION-001, ACTION-002, ACTION-003, ACTION-004, ACTION-005, ACTION-006, ACTION-007, ACTION-008, ACTION-010, ACTION-011, ACTION-014, ACTION-015, ACTION-018, ACTION-021, ACTION-025, ACTION-027, ACTION-028
- **User interface:** UI-001, UI-002, UI-003, UI-012, UI-015, UI-016, UI-017, UI-018, UI-019, UI-021, UI-022, UI-023, UI-025, UI-026, UI-027, UI-028, UI-029, UI-030, UI-031, UI-033, UI-034, UI-035, UI-036, UI-037, UI-038, UI-039, UI-040, UI-041, UI-042, UI-045, UI-046, UI-047, UI-048, UI-050, UI-053, UI-054, UI-055
- **Settings, indexing and backend:** SETTINGS-002, SETTINGS-004, SETTINGS-005, SETTINGS-009, SETTINGS-010, SETTINGS-061
- **Bookmarks, filters, sessions and history:** BOOKMARK-001, BOOKMARK-002, BOOKMARK-004, BOOKMARK-006, BOOKMARK-007, BOOKMARK-008, BOOKMARK-009, BOOKMARK-010, BOOKMARK-012, BOOKMARK-013, BOOKMARK-014, BOOKMARK-015, BOOKMARK-017, BOOKMARK-018, BOOKMARK-019, BOOKMARK-020
- **SDK, IPC and command line:** SDK-001, SDK-002, SDK-005, SDK-010, SDK-012, SDK-013, SDK-014, SDK-015, SDK-017, SDK-018

## Backend-owned features

95 features are owned by the Everything engine. 31 of them are reached by passing the typed search to Everything (DELEGATED, counted in the search category). The rest are Everything's own options, property stores and tools: the toolbar never builds its own index and parity work must not try to reimplement them. They can be delegated with documented limits where Everything offers a command, or left in Everything's own window.

- **BACKEND_SUPPORTED (64):** SEARCH-043 Search delay; PROPERTY-016 Property indexing; PROPERTY-017 Update indexed properties; PROPERTY-018 Property gathering methods; PROPERTY-020 Windows Property System integration; PROPERTY-022 Alternate data stream properties; PROPERTY-023 Summary information properties; PROPERTY-024 Desktop.ini and user values; PROPERTY-025 .metadata.efu property sidecar; PROPERTY-026 Media and document metadata properties; PROPERTY-027 Link type and link target properties; ACTION-020 Everything File List Editor; ACTION-024 Tagging without modifying files; UI-049 Debug tools; SETTINGS-001 General options tab; SETTINGS-003 Home options tab; SETTINGS-006 View options tab; SETTINGS-007 Context Menu options tab; SETTINGS-008 Fonts and Colors options tab; SETTINGS-011 Indexes options tab; SETTINGS-012 FAT options tab; SETTINGS-013 NTFS options tab; SETTINGS-014 ReFS options tab; SETTINGS-015 Network Drives options tab; SETTINGS-016 Folders options tab; SETTINGS-017 File Lists options tab; SETTINGS-018 Network Indexes options tab; SETTINGS-019 Properties options tab; SETTINGS-020 Exclude options tab; SETTINGS-021 Plugins options tab; SETTINGS-022 Advanced options tab; SETTINGS-024 INI settings reference (1.4 keys); SETTINGS-025 INI settings new in 1.5; SETTINGS-031 User.ini; SETTINGS-032 Group policies and Policy.ini; SETTINGS-033 NTFS volume indexing; SETTINGS-034 ReFS volume indexing; SETTINGS-035 FAT, FAT32 and exFAT indexing; SETTINGS-036 Network drive indexing; SETTINGS-037 Folder indexing; SETTINGS-038 File list indexing; SETTINGS-039 Remote Everything indexes; SETTINGS-040 Property indexing; SETTINGS-041 Content indexing; SETTINGS-042 Exclude files and folders from the index; SETTINGS-043 Database location, autosave and rebuild; SETTINGS-044 Index journal and recent changes; SETTINGS-045 Background index updates; SETTINGS-046 File change monitoring methods; SETTINGS-047 Everything service and indexing as administrator; SETTINGS-048 Offline volume handling; SETTINGS-049 Size, dates and attributes indexing; SETTINGS-050 Folder size indexing; SETTINGS-051 Fast sorting; SETTINGS-052 Memory footprint optimization; SETTINGS-054 ETP and FTP server; SETTINGS-055 HTTP server; SETTINGS-056 Everything Server; SETTINGS-057 Plugins; SETTINGS-058 Plugin SDK; SETTINGS-060 Database statistics; SETTINGS-064 Virtual folder indexing; BOOKMARK-016 Run history dialog, import and export; BOOKMARK-021 Macros file


## Blocked

None. No feature was found blocked by a verified technical limitation.

## Unknown

None.

## Justified exclusions (NOT_APPLICABLE, outside the parity denominator)

- SEARCH-049 Search builder: Backend feature still in development; not applicable to the current toolbar. / Depends on: Everything 1.5 search builder release
- RESULTS-032 Windows 11 round corners preference: Pack RESULTS-032 requires a selectable Windows-11 round-corner preference; ToolbarSettings.cs exposes none and no code applies item corner rounding. / Supervisor decision 2026-11-26: duplicate of UI-040. The documented s…
- ACTION-022 EFU file association: EFU files are opened by being handed to Everything, which is consistent with the association living in Everything. Greps for 'association' and 'assoc' across EverythingToolbar, EverythingToolbar.App and the Installer dir…
- ACTION-023 Explore path command: Supervisor decision 2026-11-26: duplicate. The documented item is the Everything command-line switch -explore / -explore-path, which is held as a registry item under SDK-012; the user-facing behaviour (open the containin…
- SETTINGS-059 Installation and deployment: Installation and deployment is Everything's engine/deployment feature. The toolbar only references the configured EverythingPath (ToolbarSettings.cs:51). / Supervisor decision 2026-11-27: installer and deployment options…
- SETTINGS-062 Everything 1.4 feature changes in 1.5: Everything 1.4 feature changes in 1.5 is Everything's documentation/engine behaviour (e.g. '*' now matches any char except / or \). The toolbar applies its own search semantics via EverythingLauncherArguments. / Supervis…
- SETTINGS-063 Indexing engine overview: Indexing engine overview is Everything's engine feature. The toolbar only consumes the resulting index via the SDK router. / Supervisor decision 2026-11-27: this registry row is the indexing-engine overview page, a docum…
- BOOKMARK-011 Search history suggestions: Supervisor decision 2026-11-27: duplicate. Search history suggestions and search completion are one documented feature (the search suggestions section of the Search History page) and are counted once under SEARCH-045.
- SDK-016 Everything command line: database: Out of toolbar scope. Index/volume/database maintenance belongs to Everything.exe or its service; enabling CLI-driven DB control would be a new admin integration.
- SDK-019 Everything command line: ETP server: Out of toolbar scope. ETP is an Everything-server feature; adding it would be a new remote-connect integration.
- SDK-020 Everything command line: installation and service: Out of toolbar scope. Installer/service/context-menu operations belong to the installer or an elevated process; enabling them is out of scope.
- SDK-022 ES URL protocol: Out of toolbar scope. es: is an opt-in Everything protocol handler; consuming it would require registering a URI handler.

## Fork-specific requirements and enhancements

These are not Everything parity and are excluded from the coverage figures. They are tracked so that parity work does not regress them.

| ID | Feature | Status | Checks | Source evidence | Limitations |
| --- | --- | --- | --- | --- | --- |
| STABILITY-001 | Search cancellation and stale-result prevention | PARTIAL | src | `VirtualizingCollection.cs:70-88` `VirtualizingCollection.cs:111-136` | After a new keystroke, the items of the previous query remain visible at their positions until the first page of the new query arrives (placeholder lookups in Virtualizin… |
| STABILITY-002 | Query latency and typing responsiveness | FULL | src, unit | `TypoFallbackClient.cs:55-62` `TypoFallbackClient.cs:140-161` | Absolute latency targets are not pinned by ordinary tests: the fast-path overhead measurement (BenchmarkC_FastPathOverhead) and other benchmarks are skipped unless FUZZY_… |
| STABILITY-003 | Large result sets and UI virtualization | FULL | src, unit | `VirtualizingCollection.cs:244-291` `VirtualizingCollection.cs:315-329` | Page trimming (TrimPages, TouchPage) and container realisation have no unit test and no measurement on the production index. |
| STABILITY-004 | Memory use of the spelling index and caches | FULL | src, unit | `VocabularyRefresher.cs:306-360` `TypoFallbackClient.cs:145-146` | No memory measurement of the spelling index on the production vocabulary; the plan cache clears completely when full, which discards warm plans after a burst of distinct … |
| STABILITY-005 | Race conditions in index rebuild and plan cache | FULL | src, unit | `SymSpellCandidateProvider.cs:127-137` `SymSpellCandidateProvider.cs:139-154` | TypoFallbackClient's active-fallback state is a single slot (LastFallback/LastFallbackQuery, lines 45-53) with no lock; two concurrent zero-result queries can overwrite e… |
| STABILITY-006 | Backend disconnect and reconnect | FULL | src | `EverythingClientRouter.cs:89-113` `EverythingPipeClient.cs:231-260` | No unit test: the router has none and the reconnect path is exercised only by the live-gated tests. Until the pipe client resolves, queries go through the SDK2 client. A … |
| STABILITY-007 | Sleep and hibernation recovery | FULL | src | `ResumeRecoveryService.cs:44-74` `EverythingPipeClient.cs:188-204` | No test at all for resume recovery; the one second grace delay is not derived from the engine's state; suspend and resume were not run in this audit. |
| STABILITY-008 | Backend restart recovery | FULL | src | `EverythingPipeClient.cs:240-255` `EverythingPipeClient.cs:83-98` | No test kills and restarts Everything; only the live-gated tests touch the path. A query sent during the restart window returns no results until the user types again. |
| STABILITY-009 | Error handling and logging | FULL | src | `ToolbarLogger.cs:16-23` `SearchResultActions.cs:33-117` | - |
| STABILITY-010 | Compact and expanded window consistency | FULL | src, unit | `SearchWindow.xaml` `WindowScopeTests.cs` | - |
| STABILITY-011 | Compatibility with Everything 1.4 and 1.5 | FULL | src, unit | `EverythingClientRouter.cs:49-87` `EverythingClientRouter.cs:13-14` | - |
| STABILITY-012 | Windows 10 and Windows 11 support | FULL | src | `WindowsPolicy.cs:21-39` `SearchWindowAnimator.cs:56-58` | - |
| STABILITY-013 | Shutdown and launch race safety | FULL | src, unit | `SearchSession.cs:306-318` `VirtualizingCollection.cs:90-99` | - |
| STABILITY-014 | Background vocabulary build responsiveness | FULL | src, unit | `VocabularyRefresher.cs:306-360` `VocabularyRefresher.cs:416-433` | - |
| STABILITY-015 | Typo fallback correctness guards | FULL | src, unit | `TypoFallbackClient.cs:142` `SafeLiteralClassifier.cs:32-65` | - |
| EXTRA-001 | Typo-tolerant search fallback | FULL | src, unit | `TypoFallbackClient.cs:55-91` `SymSpellCandidateProvider.cs:82-109` | - |
| EXTRA-002 | Edit distance policy | FULL | src, unit | `EditDistancePolicy.cs:21-81` `Search.xaml.cs:134-143` | - |
| EXTRA-003 | Spelling vocabulary generation and refresh | FULL | src, unit | `VocabularyRefresher.cs:234-400` | Bootstrap samples with a stride, so on multi-million-row indexes it is a uniform sample, not a full enumeration; rare words outside the sample and outside materialized re… |
| EXTRA-004 | Spelling vocabulary cache | FULL | src, unit | `SpellingVocabularyCache.cs:17-104` | - |
| EXTRA-005 | Spelling aliases | FULL | src, unit | `AliasStore.cs:16-131` `Search.xaml.cs:120-159` | AliasStore itself has no dedicated unit test file; its behaviour is pinned indirectly through FallbackQueryPlannerTests, and the settings-page save/parse round-trip (OnSa… |
| EXTRA-006 | Typo search settings and readiness UI | FULL | src, unit | `Search.xaml.cs:84-118` `Search.xaml.cs:52-72,134-143` | The settings page wiring (refresh and rebuild buttons, status text) has no automated test. |
| EXTRA-007 | Settings search box | FULL | src | `SettingsWindow.xaml.cs:58-159` `SettingsSearchIndex.cs:15-69` | The filter has no test; the catalog is maintained by hand, so a new setting is searchable only when an entry is added. |
| EXTRA-008 | Standalone window mode | FULL | src, unit | `SearchWindowController.cs:258-268` `ToolbarSettings.cs:202` | No test pins that the setting routes the shortcut to the expanded window. |
| EXTRA-009 | Extension grouping | FULL | src, unit | `SearchState.cs:130-155` | Requires Everything 1.5 (SDK3): the legacy client reports SupportsExtensionGrouping as false. The boundary decoration and the header converter have no dedicated tests. |
| EXTRA-010 | Recent search history menu | FULL | src, unit | `ExpandedSearchWindow.xaml.cs:904-929` `SearchHistory.cs:188-203` | Menu is only in the expanded window (Search > History, ExpandedSearchWindow.xaml); compact popup has no history menu. Everything-side history import (ImportEverythingHist… |
| EXTRA-011 | Custom actions | FULL | src | `CustomActionService.cs:62-101` `SearchResultsView.xaml.cs:427-435` | No unit test for rule matching, token substitution, auto-apply conditions or the failure path. |
| EXTRA-012 | Taskbar deskband and launcher integration | FULL | src | `Server.cs:47-71` `TaskbarWindowHost.cs:42-72` | No tests: deskband activation, taskbar attachment and retry after an Explorer restart, alignment and the toggle shortcut. |
| EXTRA-013 | Named instance selection | FULL | src, unit | `ToolbarSettings.cs:117-118` `AppServices.cs:128-136` | Tests only pin the effect on the typo-tolerance vocabulary (fake client SetInstanceName is a no-op at FakeEverythingClient.cs@118); the actual pipe/IPC retargeting on ins… |
| EXTRA-014 | Setup assistant and autostart | FULL | src | `SetupAssistant.xaml.cs:225-235` `AutostartAdapter.cs:40-59` | No tests for the assistant flow, the registry autostart read and write, or the helper that hides the Windows search box; failures in the registry path are only logged. |

## Reconciliation with the 2026-11-05 and 2026-11-12 matrix

The previous matrix had 56 table rows and an 18-row addendum without stable IDs. Every row maps to the registry IDs below; the earlier evidence and history remain in this file's git history.

| Section | Previous row | Registry IDs | Note |
| --- | --- | --- | --- |
| Search | SDK3 transport | SDK-001 | split: transport, live monitoring, property discovery, run history |
| Search | SDK2 fallback | SDK-002, STABILITY-006, STABILITY-011 | - |
| Search | Instant search/cancellation | SEARCH-044, STABILITY-001 | - |
| Search | Native syntax/content functions | SEARCH-036, SEARCH-024, SEARCH-050 | expanded into 64 search features |
| Search | Typos distances 1-7 | EXTRA-001, EXTRA-002 | fork enhancement, excluded from parity |
| Search | Match flags/regex | SEARCH-016, SEARCH-017, SEARCH-018, SEARCH-008, SEARCH-019, SEARCH-020, SEARCH-021, SEARCH-022, SEARCH-023 | - |
| Search | Advanced Search | SEARCH-046 | - |
| Search | Filters/macros | SEARCH-056, SEARCH-009, BOOKMARK-007 | - |
| Search | Aliases/vocabulary | EXTRA-005, EXTRA-003 | fork enhancement |
| Search | Query history | BOOKMARK-010, EXTRA-010 | - |
| Windows | Standalone/routing | UI-001, UI-002 | - |
| Windows | Independent windows | UI-002 | - |
| Windows | Default window mode | EXTRA-008 | fork enhancement |
| Windows | Tabs | UI-003, BOOKMARK-019, BOOKMARK-020 | - |
| Windows | Placement/layout | UI-012, UI-021 | - |
| Windows | Taskbar/shortcut | EXTRA-012, UI-030 | old row was BLOCKED on shortcut delivery |
| Windows | Keyboard/accessibility | UI-027, UI-028, UI-052, UI-054 | - |
| Windows | Light/dark | UI-038, UI-039 | - |
| Windows | High contrast | UI-040, UI-039 | - |
| Windows | DPI/multiple monitors | UI-055, UI-008 | old row was BLOCKED on acceptance; no technical blocker was recorded |
| Results | Details/column chooser | RESULTS-001, RESULTS-003, RESULTS-004, RESULTS-030, SETTINGS-006 | - |
| Results | Additional properties | PROPERTY-002, PROPERTY-003, PROPERTY-004, PROPERTY-005, PROPERTY-006, PROPERTY-007, PROPERTY-008, PROPERTY-009, PROPERTY-010, PROPERTY-011 | - |
| Results | File/folder sizes | PROPERTY-005 | - |
| Results | Multi-sort | RESULTS-007 | - |
| Results | Thumbnail grid | RESULTS-002 | - |
| Results | List/small/large icons | RESULTS-036 | new registry entry for the icon view modes |
| Results | Grouping | EXTRA-009 | Everything 1.5 documents no grouping: fork enhancement, not parity |
| Results | Selection/drag | RESULTS-016, ACTION-014 | - |
| Results | Registered previews | UI-037 | - |
| Results | Count/status/timing | UI-031, RESULTS-019 | - |
| Navigation | Folder tree | UI-034 | - |
| Navigation | Filter/bookmark sidebars | UI-035, UI-036 | - |
| Navigation | Bookmarks/bar | BOOKMARK-001, BOOKMARK-004, UI-036 | - |
| Navigation | Saved sessions | BOOKMARK-017, BOOKMARK-020 | - |
| Navigation | Native session/history import | BOOKMARK-017, BOOKMARK-014, BOOKMARK-006 | - |
| Navigation | Filter/bookmark import | BOOKMARK-009, BOOKMARK-006 | - |
| Navigation | CSV/TXT/EFU export | RESULTS-028 | - |
| File operations | Open/Open With/Path/Properties | ACTION-001, ACTION-003, ACTION-002, ACTION-004 | - |
| File operations | Shell context menu | ACTION-015 | - |
| File operations | Single/batch rename | ACTION-010, ACTION-011 | the addendum row that called batch rename missing was stale |
| File operations | Copy/cut/paste/move/delete | ACTION-007, ACTION-008, ACTION-009 | - |
| File operations | Progress/errors | ACTION-025 | - |
| File operations | Undo/Recycle Bin | ACTION-012, ACTION-008 | - |
| Backend | Property/content indexing | SETTINGS-040, SETTINGS-041 | - |
| Backend | Index Journal | SETTINGS-044 | the old text said a dedicated launch needed a documented API: the SDK3 journal functions and about:journal exist |
| Backend | Virtual folders | SETTINGS-064 | new registry entry |
| Backend | Result omissions | SEARCH-053, SEARCH-054, SEARCH-055 | - |
| Backend | Duplicate detection | SEARCH-051, SEARCH-052 | - |
| Backend | Index tools/EFU editor | ACTION-020, ACTION-019, SDK-017 | - |
| Backend | Plugins/Everything Server | SETTINGS-057, SETTINGS-056, SETTINGS-054, SETTINGS-055 | - |
| Backend | NTFS/ReFS/FAT/hard links | SETTINGS-033, SETTINGS-034, SETTINGS-035, SETTINGS-063 | - |
| Reliability | Large result paging/memory | STABILITY-003, STABILITY-004 | - |
| Reliability | Backend restart/availability | STABILITY-006, STABILITY-008 | - |
| Reliability | Sleep/Explorer recovery | STABILITY-007 | - |
| Reliability | Startup/search latency | STABILITY-002, STABILITY-014 | - |
| Reliability | Instance/elevation | STABILITY-011, EXTRA-013 | - |
| Addendum 2026-11-12 | Status bar active-search option indicators | UI-031 | - |
| Addendum 2026-11-12 | Multiple hotkeys | UI-030 | - |
| Addendum 2026-11-12 | Jump-to | UI-051 | - |
| Addendum 2026-11-12 | Ctrl+mouse-wheel view switching | RESULTS-036 | - |
| Addendum 2026-11-12 | Results options | RESULTS-016, RESULTS-022, RESULTS-013, RESULTS-014, RESULTS-024, SETTINGS-005 | - |
| Addendum 2026-11-12 | View options | RESULTS-010, RESULTS-012, RESULTS-011, RESULTS-019, SETTINGS-006 | - |
| Addendum 2026-11-12 | Size standard and size format | RESULTS-029 | - |
| Addendum 2026-11-12 | History options | SETTINGS-010, BOOKMARK-013, BOOKMARK-011 | - |
| Addendum 2026-11-12 | Run history | BOOKMARK-015, BOOKMARK-016, ACTION-018 | - |
| Addendum 2026-11-12 | Multi-file rename dialog | ACTION-011 | duplicate of the batch-rename row; the toolbar has it |
| Addendum 2026-11-12 | Undo History dialog | ACTION-012 | - |
| Addendum 2026-11-12 | Filter bar | UI-033 | - |
| Addendum 2026-11-12 | Keyboard page for custom command shortcuts | UI-029, SETTINGS-009 | - |
| Addendum 2026-11-12 | Settings import/export | SETTINGS-023 | - |
| Addendum 2026-11-12 | Home defaults | SETTINGS-003, SEARCH-057 | - |
| Addendum 2026-11-12 | Search options | SEARCH-043, SETTINGS-004 | - |
| Addendum 2026-11-12 | Open path with double-click in path column | RESULTS-023 | - |
| Addendum 2026-11-12 | UI scale option | UI-008 | - |
