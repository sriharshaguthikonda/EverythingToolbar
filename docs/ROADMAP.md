# ROADMAP: Everything 1.5 parity inside EverythingToolbar

Mission: a near-complete, modern front-end for Everything 1.5 inside the fork, keeping the compact taskbar toolbar, the expanded search window and the typo-tolerant search.

This roadmap is derived from the feature registry (`docs/everything-1.5-feature-registry.json`) and was rendered on 2026-11-27 for commit `403d6c92bd4f` by `Research/parity-audit-2026-11-24/tooling/render_roadmap.py`. Feature lists and counts are computed; the phase narratives are fixed text. Status detail per feature: `docs/everything-1.5-parity-matrix.md`.

## Where the fork stands

Parity with Everything 1.5.0.1424b Beta, measured on 308 applicable features (fork enhancements and justified exclusions are not counted): FULL 42, PARTIAL 103, MISSING 46, BACKEND_SUPPORTED 74, DELEGATED 43, BLOCKED 0, UNKNOWN 0. 145 features are FULL or PARTIAL by source inspection and wait for a live run (phase 9). 224 features need implementation work and are assigned to phases 1 to 8 below.

What exists today: search pass-through for every documented operator, function and modifier (the typed text goes to Everything), match option toggles, the advanced search dialog, filters, the compact popup and the expanded window with tabs, folder, filter and bookmark navigation, a bookmark bar, history and session menus, a twelve-column details view with List, icon and thumbnails modes, column hide/show and reorder with saved layout, export to CSV, TXT and EFU, batch rename, the shell context menu, cut, copy, paste, delete, rename, drag out, the preview pane, themes and a settings window.

## Rules that do not change

- Everything is the only search and index engine. No second index, no copy of its index format, no query path beside `SearchState` and `IEverythingClient`.
- SDK3 (named pipe) is preferred; the SDK2 window-message client stays as the fallback and must not lose the common columns.
- Backend-owned behaviour (indexing, property stores, Everything's options and tools) is delegated with documented limits or left in Everything. Nothing is rebuilt for visual parity.
- File operations stay with the Windows shell (`IFileOperation`): its confirmation, progress and recycle-bin behaviour are kept.
- The compact toolbar, the expanded window and the typo-tolerant search are kept; configuration stays backwards compatible.
- The fork enhancements (STABILITY and EXTRA families) are tracked separately from parity and are re-checked in phase 9.

## Phases

A feature appears in a phase when its status needs work. **MISSING** = not implemented; **PARTIAL** = some behaviour exists; **BACKEND_SUPPORTED** = Everything offers it and the toolbar does not use it yet. Each phase ends with its own acceptance gate; a phase is done only when its gate is met and recorded here.

### Phase 0: Baseline and documentation reconciliation

**Completion status:** DONE (2026-11-27)

**Objective.** One registry with stable IDs for every documented Everything 1.5 feature, a snapshot of the official documentation with a coverage ledger, deterministic inventories of source, SDK, commands and tests, two independent audit passes and a supervisor decision for every disagreement.

**Existing implementation.** Registry with 349 features and 6,027 documented items; 211 official documents captured and audited (202 carry features or item tables, 12 are lookup tables, landing pages or support notes); 4,320 extracted documentation rows mapped; 604 Everything commands reconciled with the toolbar's commands; 534 tests inventoried; SDK3 (171 functions, 39 used) and SDK2 (87 functions, 24 used) mapped.

**Dependencies.** None.

**Recommended architecture.** `docs/everything-1.5-feature-registry.json` is the canonical record; the parity matrix, the phase lists in this roadmap and the coverage figures are rendered from it. Worker findings are kept as research documents, never edited by hand into the registry.

**Prior-art reuse.** Not applicable (documentation work).

**Risks.** Coverage is relative to the discovered documentation: undocumented Everything behaviour can be missing. Everything 1.5 is a beta and its documentation changes; forum topics can move. Worker findings were corrected by a second pass and by reading the source, but a live run (phase 9) is the only proof of behaviour.

**Required tests.** Registry validation: unique IDs, valid statuses and enums, evidence for FULL and PARTIAL, justification for NOT_APPLICABLE and UNKNOWN, resolvable dependencies and duplicates, no FULL or DELEGATED feature listing missing functionality, acceptance criteria for every feature that needs work.

**Acceptance gate.** Zero validation errors; registry counts equal the counts in the parity matrix and in this roadmap; every documentation page audited or listed with a reason; no application source, test or backend configuration changed by the audit.

### Phase 1: Search correctness

**Completion status:** NOT STARTED

**Objective.** Every documented search behaviour returns what Everything 1.5 returns for the same text, on both surfaces, and the typo-tolerant layer never changes the results of an exact match.

**Feature IDs (5):** SEARCH-009, SEARCH-037, SEARCH-047, SEARCH-054, SEARCH-055

**Existing implementation** (49 features of the same families are FULL or DELEGATED): SEARCH-001; SEARCH-002; SEARCH-003; SEARCH-004; SEARCH-005; SEARCH-006; SEARCH-007; SEARCH-008; SEARCH-010; SEARCH-011; SEARCH-012; SEARCH-013; SEARCH-014; SEARCH-015; SEARCH-016; SEARCH-017; SEARCH-018; SEARCH-019; SEARCH-020; SEARCH-021; SEARCH-022; SEARCH-023; SEARCH-024; SEARCH-025; SEARCH-026; SEARCH-027; SEARCH-028; SEARCH-029; SEARCH-030; SEARCH-031; SEARCH-032; SEARCH-034; SEARCH-036; SEARCH-038; SEARCH-039; SEARCH-040; SEARCH-041; SEARCH-042; SEARCH-044; SEARCH-046; SEARCH-050; SEARCH-051; SEARCH-053; SEARCH-058; SEARCH-059; SEARCH-060; SEARCH-061; SEARCH-062; SEARCH-064

**Remaining work.**

- *Missing (2)*
  - SEARCH-047 Insert Function dialog (P3, M): A browsable/searchable list of search functions with insert into the search box.
  - SEARCH-055 Organize result omissions (P3, M): Any dialog or menu entry to view, add, or remove result omissions (equivalent of Everything's Index > Organize Result Omissions).
- *Partial (3)*
  - SEARCH-009 Search macros and /define (P2, M): No frontend handling of 1.5 /define, /undef or Macros.csv storage; these are passed through to the backend unchanged.
  - SEARCH-037 Search modifiers reference (P3, M): No UI for the non-flag modifiers; 1.5-only modifiers are silently skipped on Everything 1.4 (BuildSearchTerm@376-397 gates on GetEverythingVersion).
  - SEARCH-054 Temporary result omissions (P3, M): UI to omit a result temporarily and to clear temporary omissions.

**Dependencies.** Phase 2 for SDK calls; phase 4 for the commands that start from a column header; phase 3 for completion and the Insert Function dialog.

**Recommended architecture.** Keep one pipeline: search box text, macro and global-modifier rewriting in SearchState (EverythingToolbar.App/Search/SearchState.cs), then IEverythingClient with the TypoFallbackClient decorator. Every new search feature is a text transformation or a dialog that produces text; nothing may open a second query path. The typo fallback stays restricted to a zero-result raw query with regex off.

**Prior-art reuse.** Lertaro (MIT, WPF) for its query building and sort handling; Flow Launcher Everything plugin (MIT) for the SDK sort map; voidtools/es (MIT) as the reference for command-line semantics.

**Risks.** Text rewriting can change meaning inside quoted strings, after regex:, or in a modifier followed by an angle group. Completion queries add load while typing. Filters and macros imported from Everything depend on file formats owned by Everything.

**Required tests.** Unit tests for every transformation (quotes, regex, groups, modifiers with angle groups); tests that the fallback never fires on a non-empty raw result; live tests that compare result counts with ES for a fixture corpus.

**Acceptance gate.** Every SEARCH feature is FULL, DELEGATED or an accepted exclusion; the typo-fallback regression suite passes; a live comparison shows identical result counts for exact searches before and after the phase.

### Phase 2: Core SDK capabilities

**Completion status:** NOT STARTED

**Objective.** Use the SDK3 surface the toolbar already ships for capabilities it lacks or does only on the 1.4 path, and keep the SDK2 fallback useful.

**Feature IDs (19):** SDK-002, SDK-012, SDK-013, RESULTS-009, SDK-003, SDK-004, SDK-005, SDK-006, SDK-007, SDK-008, SDK-009, SDK-010, SDK-011, SDK-014, SDK-015, SDK-017, SDK-018, SDK-021, SDK-023

**Existing implementation** (1 features of the same families are FULL or DELEGATED): SDK-001

**Remaining work.**

- *Partial (10)*
  - SDK-002 SDK2 window-message transport (P2, M): No unit test for the router's selection/fallback logic; the live test needs a running Everything 1.4/1.5.
  - SDK-012 Everything command line: searching (P2, S): No CLI delegation of filter/bookmark selection or explore paths (bookmarks are imported in-process via EverythingBookmarkImport).
  - SDK-013 Everything command line: results (P2, S): No -sort-mix, no column selection switches, no result-omission toggles, no select-most-run/top/bottom/random.
  - RESULTS-009 Fast property sort (P3, M): Fast sort is enabled per property in Everything's own Options dialog; the toolbar shows only a 'Fast sorting not enabled' message.
  - SDK-005 SDK3 run history and folder size calls (P3, S): Folder-size queries (Everything3_GetFolderSizeFromFilename*) are absent.
  - SDK-010 ES command line: export options (P3, M): JSON/M3U/M3U8/TSV writers; UTF-8 BOM and header-suppression options.
  - SDK-014 Everything command line: window (P3, S): No window geometry, zoom or interface-toggle control of the Everything window.
  - SDK-015 Everything command line: general (P3, S): No CLI-driven session restore, language switch, service configuration or command-ID invocation.
  - SDK-017 Everything command line: file lists (P3, S): File List Editor (-edit, -filelist-editor) and file list creation switches (-create-file-list and its filters)
  - SDK-018 Everything command line: advanced rename, copy and move (P3, S): -copyto, -moveto, -rename-list, -copy-to-list, -move-to-list.
- *Backend-supported, not used by the toolbar (9)*
  - SDK-003 SDK3 property discovery (P3, S): Everything3_FindPropertyW/UTF8/A, Everything3_GetPropertyName*, Everything3_GetPropertyCanonicalName*, and default-width lookups are not imported; custom/dynamic property columns are impossible.
  - SDK-004 SDK3 live result monitoring (P3, S): Push-based live result updates; the toolbar deliberately polls on query.
  - SDK-006 ES command line: search options (P3, S): No es.exe integration surface exists; by design.
  - SDK-007 ES command line: sort options (P3, S): No es.exe sort integration; by design.
  - SDK-008 ES command line: display options (P3, S): No es.exe-driven display integration; by design.
  - SDK-009 ES command line: journal options (P3, S): No index-journal browsing surface and no es.exe invocation path.
  - SDK-011 ES command line: general options and exit codes (P3, S): Timeout-while-db-loads, run-count setters/getters beyond increment, result/total-size counts, save-db/reindex triggers.
  - SDK-021 Everything command IDs (P3, M): Optional integration: sending WM_COMMAND/UI_ID_* messages (or -command <id>) to Everything's window.
  - SDK-023 ES command line: notes, advanced usage and 1.5 changes (P3, S): 0 items used; this is meta-documentation for the external es.exe tool. Equivalent capabilities (query, sort, run-count, export) are implemented natively via SDK1.4/SDK3, so es.exe itself is not needed.

**Dependencies.** None. Phases 1, 3 and 4 consume the capability flags this phase adds.

**Recommended architecture.** All SDK calls stay behind IEverythingClient with the pipe client first and the window-message client as fallback (EverythingToolbar.Platform/Search/EverythingClientRouter.cs). New capabilities are announced with Supports flags so the interface layer can hide them on the 1.4 path. No P/Invoke outside the Platform project.

**Prior-art reuse.** voidtools/everything_sdk3 samples (MIT), Lertaro (MIT) and voidtools/es (MIT) for SDK3 usage patterns.

**Risks.** SDK3 is shipped with a beta and its ABI can change. The from-disk reads of the system replacement functions are not documented in detail and must be verified live before use.

**Required tests.** One contract test suite over IEverythingClient run against both clients with the live-gated fixtures; unit tests with the fake transport for every new call.

**Acceptance gate.** Both clients pass the same contract tests for the shared columns; capability flags are confirmed live on Everything 1.5.0.1424b and 1.4.1.1032.

### Phase 3: Full application UI

**Completion status:** NOT STARTED (expanded window exists; see the feature list for the gaps)

**Objective.** The expanded window and the compact popup expose the documented commands, windows, sidebars, menus and shortcuts. Compact and expanded are compared separately: a feature may be complete on one and absent on the other.

**Feature IDs (54):** ACTION-015, ACTION-027, ACTION-028, SEARCH-045, UI-003, UI-012, UI-015, UI-016, UI-023, UI-028, UI-030, UI-043, UI-047, UI-048, UI-052, UI-054, UI-056, ACTION-014, ACTION-017, UI-001, UI-004, UI-005, UI-006, UI-007, UI-008, UI-009, UI-010, UI-011, UI-013, UI-014, UI-017, UI-018, UI-019, UI-021, UI-022, UI-024, UI-025, UI-026, UI-029, UI-031, UI-032, UI-034, UI-036, UI-038, UI-039, UI-040, UI-041, UI-042, UI-044, UI-045, UI-046, UI-050, UI-053, UI-055

**Existing implementation** (4 features of the same families are FULL or DELEGATED): UI-002; UI-033; UI-035; UI-037

**Remaining work.**

- *Missing (17)*
  - UI-043 Search box clear button (P2, S): An X button at the right of the search box that clears the current search.
  - UI-052 Frame focus cycling (P2, S): F6/Shift+F6 focus cycling between search box, result list and sidebars is absent from both surfaces.
  - UI-056 Complete Word (search box autocomplete) (P2, L): Complete Word on Ctrl+Space for indexed paths, search functions, modifiers, commands, settings and the user's filter and bookmark macros
  - ACTION-017 Do not select extension when renaming (P3, S): Stem-only initial selection in the rename edit box (and optionally a toolbar setting mirroring Everything's option).
  - UI-004 Tab title format (P3, M): Customizable tab caption format ($s, $a, $d, $v, $i, $t, $$ tokens with ?{...} conditional syntax).
  - UI-005 Window title format (P3, S): /window_title_format equivalent with $search/$s, $a, $d, $version/$v, $instance/$i, $t, $$ tokens on both surfaces.
  - UI-006 Window size presets and auto fit (P3, M): Alt+1..4 keyboard shortcuts switching between named size presets and an auto-fit-to-content mode.
  - UI-007 Zoom (P3, M): Ctrl+plus / Ctrl+minus / Ctrl+0 UI zoom on both surfaces.
  - UI-008 UI scale option (P3, M): A View-menu-style UI scale option (global percent applied to all windows and controls).
  - UI-009 Fullscreen mode (P3, S): F11 fullscreen toggle and a View > Fullscreen menu option are absent from both the compact popup and the expanded window.
  - UI-010 Always on top (P3, S): No always-on-top setting or menu toggle exists for either surface; expanded window is a normal Z-order window.
  - UI-011 Window frame styles (P3, M): Everything 1.5 View-menu window frame options (no caption / thin frame / no frame) are not exposed; the expanded window always uses the OS chrome.
  - UI-013 Move window from toolbar drag (P3, S): The expanded window (and expanded toolbar area) cannot be moved by dragging blank toolbar space; no Window.DragMove call exists anywhere.
  - UI-014 Hide menu bar (P3, S): No way to hide the menu bar and no right-click-the-caption fallback to reach menu commands.
  - UI-024 Window menu commands (P3, S): Next Frame / Previous Frame commands and shortcuts
  - UI-032 Status bar format (P3, M): statusbar_format; statusbar_selected_item_format; statusbar_selection_format; $result-count-style placeholder support
  - UI-044 Drag and drop onto the search box (P3, S): Drop handler on the search box that turns a dropped file into a query (full path, or basename to mirror /hdrop_file_format=1).
- *Partial (37)*
  - ACTION-015 Result list context menu (P2, M): Toolbar commands on the expanded window's result context menu (Show in Everything, Copy Name, Copy Path, Open Path); Everything's parent-folder submenu for acting on the containing folder
  - ACTION-027 Play, print and run as administrator (P2, M): Dedicated Play and Print menu items (toolbar does not invoke the shell verbs directly; users must open the full Windows context menu).
  - ACTION-028 Open most-run, last-run or path in Everything (P2, S): Open most-run and last-run result commands; 'explore path in Everything' as a distinct action.
  - SEARCH-045 Search completion and suggestions (P2, M): Ctrl+Space list of search suggestions; down-arrow suggestion dropdown while typing.
  - UI-003 Tabs (P2, M): Tab context menu commands; drag a tab into a new window; open a bookmark in a new tab
  - UI-012 Window placement persistence (P2, S): Compact popup persists size but not position; only the expanded surface matches the documented remember-position-and-size behaviour.
  - UI-015 Menu bar and menus (P2, M): Top-level Index, History and Window menus are absent.
  - UI-016 File menu commands (P2, M): No File-menu Exit command, no permanent-delete variant, no File-menu Open File List entry.
  - UI-023 Tools menu commands (P2, S): Run History... dialog and Debug Console; Options... entry inside the expanded Tools menu
  - UI-028 Global window keyboard shortcuts (P2, M): F1 help; F3 focus search; F5 reload; F11 fullscreen; Alt+1/2/3 resize presets; Ctrl+W close window
  - UI-030 Global hotkeys (P2, M): separate 'New window' hotkey; separate 'Show window' (never-hide) hotkey
  - UI-047 Context menu customization (P2, M): Per-command show/hide/shift-only customization of the results context menu; adding custom properties to the column header menu.
  - UI-048 Custom open commands (P2, M): Custom actions in the expanded window's results menu; keyboard shortcut assignment to custom actions.
  - UI-054 Accessibility: automation names and keyboard reachability (P2, M): Keyboard gestures or access keys for every menu command; automation names on the search box, result list and column headers; a live UI Automation review
  - ACTION-014 Drag and drop (P3, S): Right-click drag onto the path column (an Everything 1.5 result-list feature) is absent; only standard outbound drag to other windows exists.
  - UI-001 Search window (P3, M): Menu bar and status bar on the compact surface.
  - UI-017 Edit menu commands (P3, M): Undo/Redo/Undo History, Select All, Find/Find Next/Find Previous, Go To, Find and Select, Focus Next/Previous Selected
  - UI-018 View menu commands (P3, M): Thumbnail size variants and thumbnail size increase/decrease, window size presets, zoom, refresh, fullscreen
  - UI-019 Search menu commands (P3, S): Organize Filters and Select Filter dialog commands, Next/Previous Filter menu items with shortcuts in the expanded window
  - UI-021 History menu commands (P3, M): Back, Forward, Home commands and a query navigation history per tab; automatic restore of previous session at startup
  - UI-022 Bookmarks menu commands (P3, M): A dedicated Organize Bookmarks dialog (reorder, bulk edit, delete)
  - UI-025 Help menu commands (P3, S): Everything Help menu item (opens Everything help / about:keys)
  - UI-026 Search edit commands (P3, M): Alt+D/Ctrl+E/Ctrl+L focus shortcuts; Ctrl+Backspace delete previous word; Ctrl+Space auto-complete; Ctrl+Shift+V show all search history; paste without punctuation; paste literal space
  - UI-029 Keyboard shortcut customization (P3, L): per-command shortcut assignment; location scoping (Global / Search Edit / Result List); conflict/current-assignment display
  - UI-031 Status bar (P3, M): selection-count part; active-filter part; index/rescanning state part; right-click part context menu; compact-surface status bar
  - UI-034 Folder sidebar (treeview) (P3, M): Multi-folder selection (Ctrl toggle, Shift range), draggable pane, active-folder statusbar display
  - UI-036 Bookmark sidebar (P3, M): Bookmark sidebar search box and its assignable keyboard shortcut (docs: View / Show Bookmarks shortcut)
  - UI-038 Themes (P3, M): In-app accent colour selection and ready-made theme packs.
  - UI-039 Fonts and colors options (P3, L): Per-item font family/size/style, accent color picker, per-item-state foreground/background colors (normal/hover/selected etc.)
  - UI-040 High contrast and Windows 11 appearance (P3, S): User-selectable corner preference (Round / Round Small / Do Not Round)
  - UI-041 Icon customization (P3, S): Loading a custom user icon from %APPDATA%/exe-path Everything.ico (including instance-named variants); icon choice is limited to Dark/Light/Medium.
  - UI-042 Localization (P3, S): No 'download more languages' link/button to the translation project.
  - UI-045 Search edit focus and selection options (P3, S): Toggleable Select search on mouse click and Focus search on activate settings.
  - UI-046 System tray icon and background run (P3, M): Single-click tray action; explicit run-in-background option.
  - UI-050 About dialog and help (P3, S): Everything's search commands (about:*, /command, /debug, /verbose) are neither implemented in the search box nor explicitly delegated with a documented outcome; help access beyond the About box is absent.
  - UI-053 Custom application, tray and taskbar icons (P3, M): No way to point the app, tray or taskbar icon at an arbitrary user-provided icon file; tray and window icons ignore the chosen preset when it conflicts with the system theme.
  - UI-055 DPI scaling and multiple monitors (P3, M): User interface scale or zoom setting; choice of the monitor for the expanded window

**Dependencies.** Phase 2 for anything that needs a new SDK call; phase 4 for result-list commands.

**Recommended architecture.** One command table (identifier, label, gesture, handler, surfaces) drives the menu bar, the context menus, shortcut customisation, access keys and the command reconciliation, and maps each entry to its Everything command ID. Custom controls set automation names. Window modes are settings applied by the window classes of both surfaces.

**Prior-art reuse.** WPF-UI (MIT, already a dependency) for controls and theming; Lertaro (MIT, WPF) for menus and columns; Flow Launcher (MIT) for launcher window modes; NHotkey (MIT) for shortcut registration. Wox is GPL-3.0 and reference only.

**Risks.** The compact popup must stay lightweight. Several toolbar gestures differ from the Everything defaults (Ctrl+B, Ctrl+F, Ctrl+Shift+E, Ctrl+P), so an Everything-defaults shortcut pack is needed before customisation makes sense. Interface scale on the taskbar-docked window interacts with the DPI placement code.

**Required tests.** A UI-automation test per menu command on each surface; a test that detects gesture conflicts; a live pass with Accessibility Insights; DPI checks at 100, 150 and 200 percent.

**Acceptance gate.** Every command of the menus in scope is reachable from the keyboard; the command reconciliation lists no absent command for those menus without an accepted exclusion; accessibility and DPI checks pass live on the elevated launcher.

### Phase 4: Results and properties

**Completion status:** NOT STARTED (fixed twelve-column details view exists; see the feature list)

**Objective.** The result list matches Everything 1.5: any property as a column, the documented sort options, selection and find commands, export formats and thumbnail sizes.

**Feature IDs (52):** PROPERTY-012, PROPERTY-014, PROPERTY-021, PROPERTY-028, RESULTS-002, RESULTS-003, RESULTS-007, RESULTS-010, RESULTS-014, RESULTS-016, RESULTS-019, RESULTS-020, RESULTS-025, RESULTS-026, RESULTS-028, RESULTS-030, UI-027, UI-051, PROPERTY-011, PROPERTY-015, PROPERTY-016, PROPERTY-017, PROPERTY-018, PROPERTY-020, PROPERTY-022, PROPERTY-023, PROPERTY-024, PROPERTY-025, PROPERTY-026, PROPERTY-027, RESULTS-004, RESULTS-006, RESULTS-008, RESULTS-011, RESULTS-012, RESULTS-013, RESULTS-015, RESULTS-017, RESULTS-018, RESULTS-022, RESULTS-023, RESULTS-024, RESULTS-027, RESULTS-029, RESULTS-033, RESULTS-034, RESULTS-035, RESULTS-036, SEARCH-033, SEARCH-048, SEARCH-052, SEARCH-063

**Existing implementation** (16 features of the same families are FULL or DELEGATED): RESULTS-001; RESULTS-005; RESULTS-021; RESULTS-031; PROPERTY-001; PROPERTY-002; PROPERTY-003; PROPERTY-004; PROPERTY-005; PROPERTY-006; PROPERTY-007; PROPERTY-008; PROPERTY-009; PROPERTY-010; PROPERTY-013; PROPERTY-019

**Remaining work.**

- *Missing (15)*
  - PROPERTY-012 Property system (add any property column) (P2, XL): Property picker and dynamic property columns for any Windows or Everything property
  - RESULTS-020 Read extended information (P2, M): Optionally, on-disk fallback for extended info when the backend does not return it.
  - RESULTS-025 Refresh (P2, S): No F5 (or any) refresh command re-issues the current search or refetches properties in either surface.
  - RESULTS-026 Find, find next and go to (P2, L): No findbar at the bottom of the result list, no find next/previous (F3/Shift+F3), no match highlighting or go-to-item.
  - UI-051 Jump to item by typing (P2, M): Typing characters while the result list has focus neither selects the first matching item nor shows a jump-to indicator in the status bar, on either the compact popup or the expanded window.
  - RESULTS-008 Sort order options (P3, L): Mix files and folders; Folders first; Randomize; settings for natural sort and improved Unicode sort
  - RESULTS-011 Alternate row color (P3, S): Odd/even alternating row background; Alternate row color setting
  - RESULTS-015 Underline icon titles (P3, S): Underline icon titles option (always/only on hover) for icon and thumbnail views
  - RESULTS-017 Find and Select (P3, M): No Find and Select / Select Filter dialog that selects existing results matching a partial filename (or path-containing) pattern on the expanded window.
  - RESULTS-018 Select special result (P3, S): No way to select the most-run, last-run, top, bottom or random result; only a Run Count column/sort exists.
  - RESULTS-023 Open path by double-clicking the path column (P3, S): Double-clicking a cell in the path column does not open that folder; it opens the file like any other column.
  - RESULTS-027 Focus next and previous selected (P3, S): No F4/Shift+F4 shortcuts to move keyboard focus between selected items.
  - RESULTS-033 Landscape widescreen thumbnails (P3, M): Thumbnail aspect-ratio setting (for example 16:9) for the Thumbnails view
  - RESULTS-035 Thumbnail header, path ellipsis and layout options (P3, M): Thumbnail-view column header; header context menu property list; path ellipsis in the middle
  - SEARCH-048 Findbar (P3, L): In-result find bar with next/previous match navigation and highlight-all.
- *Partial (27)*
  - PROPERTY-014 Sort by property (P2, L): Header-click sort for arbitrary properties and the View > Sort By submenu only covers the same fixed set (EverythingToolbar.Core/Data/SortMenuItems.cs:11-25).
  - PROPERTY-021 Everything built-in properties (P2, M): No column or sort for remaining built-in families such as Dimensions (id 15), Length (18), Title (25), File List Name (12).
  - PROPERTY-028 Property catalogue (P2, XL): No property picker, no prop: search-function support, no per-property gathering settings passthrough to Everything's own Options.
  - RESULTS-002 Thumbnails view (P2, M): Medium / Large / Extra Large Thumbnails view sizes; Ctrl+mouse-wheel switching between Details and Extra Large Thumbnails
  - RESULTS-003 Add, remove and reorder columns (P2, L): Add Column... / Add Columns... picker for arbitrary Everything properties; Show advanced properties in the column picker
  - RESULTS-007 Advanced sort (primary, secondary, tertiary) (P2, M): Advanced Sort... dialog with secondary/tertiary order selection; Shift-click column header to set secondary sort
  - RESULTS-010 Highlighted search terms (P2, M): Configurable highlight color per Fonts and colors; Show highlighted search terms on/off option
  - RESULTS-014 Single click open (P2, M): Single-click open in the expanded window; Hover-selects-item behavior in single-click mode
  - RESULTS-016 Selection management (P2, M): Keep selection across search changes (Clear selection on search = off); Select all command
  - RESULTS-019 Status bar selection and size info (P2, M): Show selected item text (statusbar_selected_item_format equivalent) and total selection/total size in the status bar, on both surfaces.
  - RESULTS-028 Export results (P2, M): M3U, TSV and JSON export formats documented for Everything are absent; export-selection-only is not offered.
  - RESULTS-030 Column header context menu (P2, L): No 'Add column' from an arbitrary property list, no search-for-property and no find-duplicated-properties entries in the header context menu.
  - UI-027 Result list keyboard navigation (P2, M): Shift-extend selection; focus-only navigation mode; keyboard column sizing; horizontal scroll keys; select/toggle focus selection
  - PROPERTY-011 File list filename property (P3, M): File List Filename display column; filelist: search syntax.
  - PROPERTY-015 Find duplicated property values (P3, M): Per-property duplicate command in the header context menu and status-bar DUPE chip with click-to-restore.
  - RESULTS-004 Column width persistence and auto size (P3, S): Auto size all columns to fit (Alt+2 equivalent)
  - RESULTS-006 Sort By submenu (P3, M): Sort By > Other... picker for arbitrary advanced properties
  - RESULTS-012 Row mouseover highlight (P3, S): Toggle for row mouseover highlight; Configurable mouseover row color
  - RESULTS-013 Full row select (P3, S): Full row select on/off setting
  - RESULTS-022 Close window on execute (P3, S): A 'Close window on execute' option that lets the user keep the window open after opening an item.
  - RESULTS-024 Automatically scroll view (P3, M): Drag-outside auto-scroll with an enable/disable option as described by the Everything option.
  - RESULTS-029 Size standard and size format (P3, M): No user-facing options for size standard (JEDEC/IEC/Metric) or size format (Auto/Bytes/KB/MB); behaviour is fixed to 1024-based auto units.
  - RESULTS-034 Custom date and time format (P3, S): No setting to customize date/time display format (Everything's customizing#formatting feature is absent); the compact popup never displays dates.
  - RESULTS-036 Medium, large and extra-large icon view modes (P3, M): Medium/extra-large icon view modes and the documented shortcuts (including Ctrl plus mouse wheel between details and thumbnails) are absent.
  - SEARCH-033 Column header search (P3, M): Column-header-triggered property search that appends the column's search function to the current search.
  - SEARCH-052 Find property duplicates from column header (P3, M): Column-header right-click command to filter duplicates of a chosen property, and the DUPE status-bar restore affordance.
  - SEARCH-063 Search for property from column header (P3, M): A 'Search for Property' item in BuildHeaderContextMenu (SearchResultsDataView.xaml.cs:296) that pre-fills the advanced search with e.g. a size/date property constraint.
- *Backend-supported, not used by the toolbar (10)*
  - PROPERTY-016 Property indexing (P3, S): -
  - PROPERTY-017 Update indexed properties (P3, S): -
  - PROPERTY-018 Property gathering methods (P3, S): -
  - PROPERTY-020 Windows Property System integration (P3, L): Property picker for Windows Property System properties and dynamic columns for them
  - PROPERTY-022 Alternate data stream properties (P3, M): No UI to request, sort by or display Alternate Data Stream properties in either surface.
  - PROPERTY-023 Summary information properties (P3, M): No Author/Title/Subject columns or prop: search support in the toolbar UI.
  - PROPERTY-024 Desktop.ini and user values (P3, S): -
  - PROPERTY-025 .metadata.efu property sidecar (P3, S): Do not confuse the export-as-efu feature with the .metadata.efu sidecar property store; the latter is owned by Everything.
  - PROPERTY-026 Media and document metadata properties (P3, L): No metadata columns, no prop: search-function entry points in the query builder.
  - PROPERTY-027 Link type and link target properties (P3, M): Link-type and link-target properties are neither requested (EverythingPipeClient.cs:309-321) nor rendered.

**Dependencies.** Phase 2 (property discovery, typed property readers, total size); phase 3 for the find bar and jump-to.

**Recommended architecture.** Replace the fixed column enum with a column model of property IDs stored by canonical property name, with versioned layout persistence by property name. Read values through the typed SDK readers or the formatted-text calls so dates, sizes and types render as in Everything. Keep virtualization and paging.

**Prior-art reuse.** Lertaro ResultsControlColumns (MIT, WPF GridView dynamic columns); Files column definitions and property system (MIT, WinUI 3, reference); PropertyTools (MIT); AvalonEdit SearchPanel (MIT) for the find bar; WPF TextSearch (built in) for jump-to; CsvHelper or Sylvan.Data.Csv (MIT) for export; Humanizer and ByteSize (MIT) for formats.

**Risks.** Many columns raise the query cost on large result sets. Properties that are not indexed come back empty and need a visible hint. The exact semantics of formatted property text must be confirmed live.

**Required tests.** Layout persistence round-trips per property; reader mapping tests per value type; golden-file tests for each export format; selection and find tests over a fixture of one million results.

**Acceptance gate.** Any documented property can be added as a column and used as a sort key on SDK3; export in CSV, TXT, EFU, M3U, TSV and JSON matches the ES output for a fixture; scrolling one million results stays within the latency budget set in phase 8.

### Phase 5: Bookmarks, sessions and history

**Completion status:** NOT STARTED (bookmarks, a bookmark bar, filters, search history and sessions exist; see the feature list)

**Objective.** Bookmarks, filters, search and run history and sessions behave as documented and stay compatible with Everything's own files.

**Feature IDs (17):** BOOKMARK-003, BOOKMARK-007, BOOKMARK-017, SEARCH-056, BOOKMARK-004, BOOKMARK-005, BOOKMARK-006, BOOKMARK-009, BOOKMARK-012, BOOKMARK-013, BOOKMARK-014, BOOKMARK-015, BOOKMARK-016, BOOKMARK-018, BOOKMARK-019, BOOKMARK-020, BOOKMARK-021

**Existing implementation** (4 features of the same families are FULL or DELEGATED): BOOKMARK-001; BOOKMARK-002; BOOKMARK-008; BOOKMARK-010

**Remaining work.**

- *Missing (2)*
  - BOOKMARK-003 Organize bookmarks into folders (P2, M): Bookmark folders and an Organize Bookmarks dialog (create, rename, move, delete, reorder)
  - BOOKMARK-005 Multiple searches in one bookmark (P3, M): Several searches in one bookmark, run in order or shown as combined results
- *Partial (13)*
  - BOOKMARK-007 Organize filters (P2, M): No in-toolbar Organize Filters dialog: filters cannot be created, edited, copied or deleted inside the toolbar; only reordering of built-in or imported filters is possible.
  - BOOKMARK-017 Sessions (P2, M): Named-session save/restore works but is narrower than Everything's full-window session (no window geometry/sidebar/theme capture).
  - SEARCH-056 Filters (P2, M): 1.5 filter-defined columns and view settings are not applied (filter-defined sort is); no active-filter indicator in the status bar. The filter sidebar itself exists: the navigation sidebar has Folders, Filters…
  - BOOKMARK-004 Bookmark captures columns, sort and view (P3, S): Capture and restore the column layout and the result view mode
  - BOOKMARK-006 Bookmark import and export (P3, M): No export of the toolbar's own bookmarks.json; only import from Everything's Bookmarks.csv is supported.
  - BOOKMARK-009 Filter import and export (P3, M): Import from Everything Filters.csv works; the toolbar has no filter export and no create/edit/organize UI.
  - BOOKMARK-012 Browse search history and back/forward (P3, M): No full 'Show All History' browse/edit grid; only recent items in the expanded menu plus Ctrl+Up/Ctrl+Down back/forward.
  - BOOKMARK-013 Search history retention options (P3, S): Configurable history size; option to always show suggestions; sort order of the history list
  - BOOKMARK-014 Search history import and export (P3, M): Import from Everything Search History.csv works; the toolbar has no history export.
  - BOOKMARK-015 Run history (P3, S): Open the most-run result from the search box (or an option for it)
  - BOOKMARK-018 Restore previous session (P3, M): No automatic 'restore previous session' on start for named sessions.
  - BOOKMARK-019 Per-tab state (P3, S): Result view mode per tab
  - BOOKMARK-020 Tab and window state persistence (P3, M): Per-window layout state and restoring additional windows
- *Backend-supported, not used by the toolbar (2)*
  - BOOKMARK-016 Run history dialog, import and export (P3, M): No run-history dialog, import or export in the toolbar.
  - BOOKMARK-021 Macros file (P3, S): Macros are an Everything concept (Macros.csv); the toolbar surfaces them only via default and imported filters.

**Dependencies.** Phase 1 for filter and macro handling; phase 3 for the sidebar and menu commands.

**Recommended architecture.** Keep the toolbar's own stores as the source of truth for toolbar state and treat Everything's files as import and export formats owned by Everything. Persist per tab and per window with versioned files and a disk guard.

**Prior-art reuse.** Lertaro search history store (MIT, C#): one versioned JSON file per store with a migration function. ueli favorite manager (MIT, TypeScript) is the minimal flat-list model. Files Community multitasking sessions (MIT, per-file headers) are the behaviour reference for per-tab and per-window state. Everything's Bookmarks.csv, Filters.csv and Search History.csv stay the interchange format.

**Risks.** Two sources of truth (toolbar and Everything) for bookmarks and filters; format drift when Everything changes its CSV files.

**Required tests.** Store round-trip and migration tests for every persisted file; import tests against Everything's CSV fixtures; live export and re-import.

**Acceptance gate.** Every BOOKMARK feature is FULL, DELEGATED or an accepted exclusion; a bookmark created in the toolbar opens in Everything after export and the reverse import works.

### Phase 6: File operations and tools

**Completion status:** NOT STARTED (open, path, properties, clipboard, cut, copy, paste, delete, rename and batch rename exist; see the feature list)

**Objective.** File operations that are at least as safe as Explorer's: visible progress, cancellation, confirmation where it matters and undo, plus the documented tools.

**Feature IDs (11):** ACTION-008, ACTION-009, ACTION-025, ACTION-006, ACTION-012, ACTION-013, ACTION-016, ACTION-018, ACTION-020, ACTION-021, ACTION-024

**Existing implementation** (10 features of the same families are FULL or DELEGATED): ACTION-001; ACTION-002; ACTION-003; ACTION-004; ACTION-005; ACTION-007; ACTION-010; ACTION-011; ACTION-019; ACTION-026

**Remaining work.**

- *Missing (4)*
  - ACTION-009 Copy to and move to dialogs (P2, M): Everything's Copy to / Move to browse dialogs (choose a destination folder to copy or move the selection) are absent; only paste-into-selected-folder exists.
  - ACTION-012 Undo, redo and undo history (P3, L): Everything 1.5's Undo System: undo previous operation, redo, view undo history, undo multiple operations — none implemented.
  - ACTION-013 Set file time (P3, M): Everything 1.5's Set File Time dialog (set created/modified/accessed timestamps of selected items) is absent.
  - ACTION-016 External file manager (P3, S): Setting for an external file manager used by Open Path
- *Partial (5)*
  - ACTION-008 Delete and permanent delete (P2, M): Shift+Delete permanent (non-recycle-bin) delete is not implemented; no gesture, menu item, or IFileOperation flag path exists for it.
  - ACTION-025 Operation progress, confirmation and cancellation (P2, L): Toolbar-owned progress reporting with per-item completion (IFileOperation.Advise is declared at EverythingToolbar.Platform/Shell/FileOperationsService.cs:844 and never called). Undo and redo are counted under A…
  - ACTION-006 Copy path and copy full path (P3, S): Everything's 'Copy Full Path and Name (with quotes)' variant is not implemented on either surface; the compact popup lacks a separate 'Copy Path (folder only)' item.
  - ACTION-018 Run count tracking on open (P3, S): Set Run Count dialog
  - ACTION-021 Create file list from folder or results (P3, M): Folder-based EFU creation (e.g. a context-menu action delegating to Everything's folder-to-file-list command).
- *Backend-supported, not used by the toolbar (2)*
  - ACTION-020 Everything File List Editor (P3, S): Optional menu entry delegating to the Everything File List Editor.
  - ACTION-024 Tagging without modifying files (P3, L): Tag display in results and any tag-set/tag-edit action.

**Dependencies.** Phase 3 for menu and context-menu entries.

**Recommended architecture.** All operations go through FileOperationsService over IFileOperation. Add a progress sink (IFileOperation.Advise) that feeds a toolbar progress window, an operation journal that backs undo and redo, a destination folder picker for copy to and move to, and a permanent-delete path that always confirms.

**Prior-art reuse.** dahall/Vanara (MIT) for IFileOperation wrappers; Files ShellFilesystemOperations (MIT, WinUI 3, adapt); PowerRename in PowerToys (MIT); ManagedShell (Apache-2.0). Double Commander and Explorer++ are GPL and reference only.

**Risks.** Permanent deletion is irreversible. Undo of a partially completed operation cannot be exact; the outcome must be reported honestly. Elevation differences between the toolbar and Explorer change what the shell allows.

**Required tests.** Planner tests for every gesture; a fake IFileOperation for progress, cancel and failure paths; live tests on a disposable folder for delete, rename, copy, move, undo and redo.

**Acceptance gate.** No operation bypasses the recycle bin without a confirmation; undo and redo are verified live; cancelling mid-operation reports the partial outcome without claiming a rollback.

### Phase 7: Settings and backend integration

**Completion status:** TO BE CONFIRMED by the settings slice

**Objective.** The settings window exposes the toolbar settings that correspond to Everything's options, and backend-owned options are reached deliberately: either opened in Everything with a documented route or listed as not applicable.

**Feature IDs (64):** SETTINGS-023, SETTINGS-053, SEARCH-043, SEARCH-057, SETTINGS-001, SETTINGS-002, SETTINGS-003, SETTINGS-004, SETTINGS-005, SETTINGS-006, SETTINGS-007, SETTINGS-008, SETTINGS-009, SETTINGS-010, SETTINGS-011, SETTINGS-012, SETTINGS-013, SETTINGS-014, SETTINGS-015, SETTINGS-016, SETTINGS-017, SETTINGS-018, SETTINGS-019, SETTINGS-020, SETTINGS-021, SETTINGS-022, SETTINGS-024, SETTINGS-025, SETTINGS-027, SETTINGS-028, SETTINGS-029, SETTINGS-030, SETTINGS-031, SETTINGS-032, SETTINGS-033, SETTINGS-034, SETTINGS-035, SETTINGS-036, SETTINGS-037, SETTINGS-038, SETTINGS-039, SETTINGS-040, SETTINGS-041, SETTINGS-042, SETTINGS-043, SETTINGS-044, SETTINGS-045, SETTINGS-046, SETTINGS-047, SETTINGS-048, SETTINGS-049, SETTINGS-050, SETTINGS-051, SETTINGS-052, SETTINGS-054, SETTINGS-055, SETTINGS-056, SETTINGS-057, SETTINGS-058, SETTINGS-060, SETTINGS-061, SETTINGS-064, UI-020, UI-049

**Existing implementation** (1 features of the same families are FULL or DELEGATED): SETTINGS-026

**Remaining work.**

- *Missing (6)*
  - SETTINGS-023 Import and Export Settings wizard (P2, S): Export, import and reset for the toolbar's own settings
  - SETTINGS-027 Edit all settings in Notepad with reload (P3, S): Open settings in editor and reload on file change for the toolbar's settings
  - SETTINGS-028 Settings and data backup (P3, S): Backup and restore of the toolbar's settings and store files
  - SETTINGS-029 Restore default settings (P3, S): Reset the toolbar's settings to their defaults
  - SETTINGS-030 Custom settings filename (P3, S): Custom settings filename or location for the toolbar
  - UI-020 Index menu commands (P3, L): Entire Index menu: Index Journal, rescan/reindex, pause/resume updates, omit results
- *Partial (7)*
  - SEARCH-057 Home search (P3, M): A configurable saved home search (query, columns, view) applied when a window/tab opens; only default filter and default sort are restored from settings.
  - SETTINGS-002 UI options tab (P3, S): The toolbar exposes equivalents for a minority of the tab's options; see the owning feature IDs for the gaps.
  - SETTINGS-004 Search options tab (P3, S): Only search-as-you-type has a toolbar equivalent; see the owning feature IDs.
  - SETTINGS-005 Results options tab (P3, S): Only hide-empty-results has a toolbar equivalent; see the owning feature IDs.
  - SETTINGS-009 Keyboard options tab (P3, S): Toolbar shortcut page covers the window hotkey and a few gestures only; see UI-029.
  - SETTINGS-010 History options tab (P3, S): Only the enable toggle has a toolbar equivalent; see BOOKMARK-013 for the retention gaps.
  - SETTINGS-061 Update notification (P3, S): Update check against the fork's own release feed; setting to disable the check
- *Backend-supported, not used by the toolbar (51)*
  - SETTINGS-053 Multiple instances (P2, S): -
  - SEARCH-043 Search delay (P3, S): No toolbar setting or UI to configure a search delay.
  - SETTINGS-001 General options tab (P3, S): -
  - SETTINGS-003 Home options tab (P3, S): -
  - SETTINGS-006 View options tab (P3, S): -
  - SETTINGS-007 Context Menu options tab (P3, S): -
  - SETTINGS-008 Fonts and Colors options tab (P3, S): -
  - SETTINGS-011 Indexes options tab (P3, S): -
  - SETTINGS-012 FAT options tab (P3, S): -
  - SETTINGS-013 NTFS options tab (P3, S): -
  - SETTINGS-014 ReFS options tab (P3, S): -
  - SETTINGS-015 Network Drives options tab (P3, S): -
  - SETTINGS-016 Folders options tab (P3, S): -
  - SETTINGS-017 File Lists options tab (P3, S): -
  - SETTINGS-018 Network Indexes options tab (P3, S): -
  - SETTINGS-019 Properties options tab (P3, S): -
  - SETTINGS-020 Exclude options tab (P3, S): -
  - SETTINGS-021 Plugins options tab (P3, S): -
  - SETTINGS-022 Advanced options tab (P3, S): -
  - SETTINGS-024 INI settings reference (1.4 keys) (P3, S): -
  - SETTINGS-025 INI settings new in 1.5 (P3, S): -
  - SETTINGS-031 User.ini (P3, S): -
  - SETTINGS-032 Group policies and Policy.ini (P3, S): -
  - SETTINGS-033 NTFS volume indexing (P3, S): -
  - SETTINGS-034 ReFS volume indexing (P3, S): -
  - SETTINGS-035 FAT, FAT32 and exFAT indexing (P3, S): -
  - SETTINGS-036 Network drive indexing (P3, S): -
  - SETTINGS-037 Folder indexing (P3, S): -
  - SETTINGS-038 File list indexing (P3, S): -
  - SETTINGS-039 Remote Everything indexes (P3, S): -
  - SETTINGS-040 Property indexing (P3, S): -
  - SETTINGS-041 Content indexing (P3, S): -
  - SETTINGS-042 Exclude files and folders from the index (P3, S): -
  - SETTINGS-043 Database location, autosave and rebuild (P3, S): -
  - SETTINGS-044 Index journal and recent changes (P3, S): -
  - SETTINGS-045 Background index updates (P3, S): -
  - SETTINGS-046 File change monitoring methods (P3, S): -
  - SETTINGS-047 Everything service and indexing as administrator (P3, S): -
  - SETTINGS-048 Offline volume handling (P3, S): -
  - SETTINGS-049 Size, dates and attributes indexing (P3, S): -
  - SETTINGS-050 Folder size indexing (P3, S): -
  - SETTINGS-051 Fast sorting (P3, S): -
  - SETTINGS-052 Memory footprint optimization (P3, S): -
  - SETTINGS-054 ETP and FTP server (P3, S): -
  - SETTINGS-055 HTTP server (P3, S): -
  - SETTINGS-056 Everything Server (P3, S): -
  - SETTINGS-057 Plugins (P3, S): -
  - SETTINGS-058 Plugin SDK (P3, S): -
  - SETTINGS-060 Database statistics (P3, S): -
  - SETTINGS-064 Virtual folder indexing (P3, S): -
  - UI-049 Debug tools (P3, M): No Debug submenu on either surface; no UI to enable debug logging, verbose output, show a debug console, or view index statistics.

**Dependencies.** Phases 3 and 4 for the settings they introduce.

**Recommended architecture.** Settings stay in the Config.Net settings file with defaults for missing keys so older configuration files keep working. Everything's own options are never written directly: no database, registry or INI edits without a documented and safe method.

**Prior-art reuse.** To be completed from the prior-art record after the slice is audited.

**Risks.** Undocumented manipulation of Everything's configuration can corrupt its settings; settings added by new features must not break older files.

**Required tests.** Persistence tests for every setting, including defaults for a file that lacks the key; a settings-search test for every new page.

**Acceptance gate.** Every SETTINGS feature is FULL, DELEGATED, BACKEND_SUPPORTED with a documented reason or an accepted exclusion; an old configuration file loads without data loss.

### Phase 8: Stability and performance

**Completion status:** IN PROGRESS (fork requirement, tracked separately from parity): 14 of 15 stability requirements and all 14 enhancements are FULL by source inspection and wait for live acceptance; one requirement (STABILITY-001) is PARTIAL

**Objective.** The fork-specific stability and performance requirements hold after the parity phases: cancellation, typing latency, large result sets, memory of the spelling index, reconnect and restart recovery.

**Feature IDs (2):** STABILITY-001, SEARCH-035

**Existing implementation** (28 features of the same families are FULL or DELEGATED): STABILITY-002; STABILITY-003; STABILITY-004; STABILITY-005; STABILITY-006; STABILITY-007; STABILITY-008; STABILITY-009; STABILITY-010; STABILITY-011; STABILITY-012; STABILITY-013; STABILITY-014; STABILITY-015; EXTRA-001; EXTRA-002; EXTRA-003; EXTRA-004; EXTRA-005; EXTRA-006; EXTRA-007; EXTRA-008; EXTRA-009; EXTRA-010; EXTRA-011; EXTRA-012; EXTRA-013; EXTRA-014

**Test debt** (16 FULL fork features without a named test, to be covered in this phase): STABILITY-006 Backend disconnect and reconnect; STABILITY-007 Sleep and hibernation recovery; STABILITY-008 Backend restart recovery; STABILITY-009 Error handling and logging; STABILITY-010 Compact and expanded window consistency; STABILITY-011 Compatibility with Everything 1.4 and 1.5; STABILITY-012 Windows 10 and Windows 11 support; STABILITY-013 Shutdown and launch race safety; STABILITY-014 Background vocabulary build responsiveness; STABILITY-015 Typo fallback correctness guards; EXTRA-001 Typo-tolerant search fallback; EXTRA-007 Settings search box; EXTRA-008 Standalone window mode; EXTRA-011 Custom actions; EXTRA-012 Taskbar deskband and launcher integration; EXTRA-014 Setup assistant and autostart

**Remaining work.**

- *Partial (2)*
  - STABILITY-001 Search cancellation and stale-result prevention (P1, S): Drop placeholders of the previous query when the provider is replaced; unit tests for cancellation and stale-result prevention
  - SEARCH-035 Slow query handling (P3, M): Progress bar in the status bar for long-running searches; explicit double-click cancel.

**Dependencies.** Follows phases 1 to 7; re-measured after each of them.

**Recommended architecture.** Keep the search lane shared by both surfaces, the cancellation tokens and the TypoFallbackClient decorator. Measure before changing anything.

**Prior-art reuse.** Everything SDK3 client source (MIT): Everything3_WaitForResultListChange blocks until the result list changes and is cancelled by Everything3_ShutdownClient. Lertaro pipe disconnect watcher (MIT, C#) is the pattern for early disconnect detection. PowerEverything3 (MIT, PowerShell) shows the C# DllImport signatures for the SDK.

**Risks.** New features (completion queries, many columns, live monitoring) add load on the same lane. Several requirements have no test at all (resume recovery, reconnect, deskband hosting, setup assistant).

**Required tests.** The existing stability suite plus latency and memory budgets measured on the production index.

**Acceptance gate.** Budgets met on the production machine; sleep, hibernation and backend-restart recovery verified live.

### Phase 9: Acceptance and release readiness

**Completion status:** NOT STARTED

**Objective.** Live acceptance of every FULL and PARTIAL feature on an elevated launcher, then release: version bump, installer and CI.

**Feature IDs (145 awaiting a live run):** SEARCH-008, SEARCH-009, SEARCH-016, SEARCH-017, SEARCH-018, SEARCH-019, SEARCH-020, SEARCH-021, SEARCH-022, SEARCH-023, SEARCH-033, SEARCH-035, SEARCH-037, SEARCH-044, SEARCH-045, SEARCH-046, SEARCH-052, SEARCH-053, SEARCH-054, SEARCH-056, SEARCH-057, SEARCH-063, UI-001, UI-002, UI-003, UI-012, UI-015, UI-016, UI-017, UI-018, UI-019, UI-021, UI-022, UI-023, UI-025, UI-026, UI-027, UI-028, UI-029, UI-030, UI-031, UI-033, UI-034, UI-035, UI-036, UI-037, UI-038, UI-039, UI-040, UI-041, UI-042, UI-045, UI-046, UI-047, UI-048, UI-050, UI-053, UI-054, UI-055, RESULTS-001, RESULTS-002, RESULTS-003, RESULTS-004, RESULTS-005, RESULTS-006, RESULTS-007, RESULTS-009, RESULTS-010, RESULTS-012, RESULTS-013, RESULTS-014, RESULTS-016, RESULTS-019, RESULTS-021, RESULTS-022, RESULTS-024, RESULTS-028, RESULTS-029, RESULTS-030, RESULTS-034, RESULTS-036, PROPERTY-001, PROPERTY-002, PROPERTY-003, PROPERTY-004, PROPERTY-005, PROPERTY-006, PROPERTY-007, PROPERTY-008, PROPERTY-009, PROPERTY-010, PROPERTY-011, PROPERTY-014, PROPERTY-015, PROPERTY-021, PROPERTY-028, ACTION-001, ACTION-002, ACTION-003, ACTION-004, ACTION-005, ACTION-006, ACTION-007, ACTION-008, ACTION-010, ACTION-011, ACTION-014, ACTION-015, ACTION-018, ACTION-021, ACTION-025, ACTION-027, ACTION-028, SETTINGS-002, SETTINGS-004, SETTINGS-005, SETTINGS-009, SETTINGS-010, SETTINGS-061, BOOKMARK-001, BOOKMARK-002, BOOKMARK-004, BOOKMARK-006, BOOKMARK-007, BOOKMARK-008, BOOKMARK-009, BOOKMARK-010, BOOKMARK-012, BOOKMARK-013, BOOKMARK-014, BOOKMARK-015, BOOKMARK-017, BOOKMARK-018, BOOKMARK-019, BOOKMARK-020, SDK-001, SDK-002, SDK-005, SDK-010, SDK-012, SDK-013, SDK-014, SDK-015, SDK-017, SDK-018

**Existing implementation** (85 features of the same families are FULL or DELEGATED): SEARCH-001; SEARCH-002; SEARCH-003; SEARCH-004; SEARCH-005; SEARCH-006; SEARCH-007; SEARCH-008; SEARCH-010; SEARCH-011; SEARCH-012; SEARCH-013; SEARCH-014; SEARCH-015; SEARCH-016; SEARCH-017; SEARCH-018; SEARCH-019; SEARCH-020; SEARCH-021; SEARCH-022; SEARCH-023; SEARCH-024; SEARCH-025; SEARCH-026; SEARCH-027; SEARCH-028; SEARCH-029; SEARCH-030; SEARCH-031; SEARCH-032; SEARCH-034; SEARCH-036; SEARCH-038; SEARCH-039; SEARCH-040; SEARCH-041; SEARCH-042; SEARCH-044; SEARCH-046; SEARCH-050; SEARCH-051; SEARCH-053; SEARCH-058; SEARCH-059; SEARCH-060; SEARCH-061; SEARCH-062; SEARCH-064; UI-002; UI-033; UI-035; UI-037; RESULTS-001; RESULTS-005; RESULTS-021; RESULTS-031; PROPERTY-001; PROPERTY-002; PROPERTY-003; PROPERTY-004; PROPERTY-005; PROPERTY-006; PROPERTY-007; PROPERTY-008; PROPERTY-009; PROPERTY-010; PROPERTY-013; PROPERTY-019; ACTION-001; ACTION-002; ACTION-003; ACTION-004; ACTION-005; ACTION-007; ACTION-010; ACTION-011; ACTION-019; ACTION-026; SETTINGS-026; BOOKMARK-001; BOOKMARK-002; BOOKMARK-008; BOOKMARK-010; SDK-001

**Dependencies.** The feature phases that produce the FULL and PARTIAL features.

**Recommended architecture.** Acceptance runs per feature ID and records the observation in the registry (`runtime_observation`); only then is the verification level raised to live. Fork enhancements are checked in the same run so parity work has not regressed them.

**Prior-art reuse.** Not applicable.

**Risks.** UIPI blocks synthetic input and UI Automation against the elevated process, so some checks need the owner at the keyboard.

**Required tests.** The full unit suite, the live-gated integration tests and the manual acceptance checklist.

**Acceptance gate.** Every feature in the live-acceptance queue has a recorded observation; zero validation errors; the owner's privacy review of the diff before any push.

## Recommended next phase

Start with phase 1 (search correctness) together with the two phase 2 items that other phases depend on (property discovery and the SDK2 fallback columns). They are small, they are covered by unit tests, and they remove the search-side gaps that every later phase builds on. Phase 3's command table is the next structural step because it unlocks menu, shortcut and accessibility parity in one design.

## History: phases A to H (2026-10-25 to 2026-11-12)

The first roadmap used lettered phases. They are kept as history; the table below is the text of 2026-11-12.

| Phase | Scope | Status (as recorded) |
|---|---|---|
| A Preflight | repo audit, skills (T-REX + REA), baseline build/tests | DONE: REA MCP live after restart; T-REX invoked (trace in `.investigations/toolbar-search-pipeline/`) |
| B Inventory | Everything feature inventory + parity matrix | DONE and maintained per commit; superseded by the feature registry of 2026-11-27 |
| C Prior-art | inspect Lertaro, SearchLight, Flow.Launcher, Files, QuickLook, PowerToys | DONE: `docs/Research/prior-art-expanded-ui.md` (licence conflicts flagged: QuickLook GPL, Files MIT/MPL split, SearchLight no LICENSE) |
| D Expanded UI | menu bar, virtualized result table, property columns, tabs, sidebars, preview, keyboard, context menu | 5 features landed in session 2 (255/255 tests): native shell context menu (a818812), tabs (f37149b), folder sidebar (f186153), details table and expanded window (e9938d6, 1b40717). Live elevated acceptance was still pending |
| E Advanced features | bookmarks, sessions, export, batch rename, file ops, advanced search UI | bookmarks (f88866b), export (d5879e7), sessions (bfa5ae5), Edit-menu file ops (c578ef8), advanced search dialog (e180861) with drafts (cededd3), bookmark import (1372f84), history menu (7fa109a), extension grouping (9d4e1a8), Tools file-list entry (3d2ca3d). Remaining then: group-by beyond extension, bookmark export, index-journal launch item |
| F Stability | IPC recovery, sleep/hibernation (issue #4), DPI, perf budgets | shutdown-race hardening (4a27fae), detach crash fix (6053b8b), thumbnail extraction bound (bcca150), shell-op reporting (af22a84); sleep/wake and Explorer-restart live proof still open |
| G Settings and defaults (owner 2026-11-12) | expose unexposed feature settings; `DefaultToWindowMode` | CORE DONE: d60f8e2 (visible columns), e3a58f0 (search window layout), e0dda2f (`DefaultToWindowMode`, 699/699). Remaining: default-sort exposure, taskbar-window options |
| H Acceptance and release | elevated reinstall, computer-use GUI acceptance, privacy-safe push decision | 3.5.1.0 and 3.5.2.0 INSTALLED; `DefaultToWindowMode=true` set as the owner's end state; shortcut opens the expanded window, live-verified. UIPI blocked synthesized input and UI Automation against the elevated process |

## Updates

- 2026-11-04: Milestone 1 standalone window landed (615a94b, local-only): `--window` launch with single-instance forwarding, placement persistence, GridSplitters, tray Open Search Window; 527/527 tests; live-verified.
- 2026-11-05: theme gate closed (5d77532): black-on-black fixed in the expanded window; dark and light live-verified on a 9.1M-object index. 532/532 tests.
- 2026-11-06: five virtualized result modes, folders, filters and bookmarks navigation, per-window scopes, validated column layout persistence, saved-session disk guard; IFileOperation vtable mismatch repaired after a real fixture crashed.
- 2026-11-12: settings exposure (d60f8e2, e3a58f0) and `DefaultToWindowMode` (e0dda2f) landed; 699/699 tests; 3.5.2.0 built (54895cd) and installed; elevated launcher relaunched; shortcut opens the expanded window end-to-end.
- 2026-11-27: exhaustive parity audit against the official Everything 1.5 documentation. Feature registry with 349 stable IDs, documentation coverage ledger, command reconciliation, SDK capability matrix, test inventory and prior-art record added under `docs/` and `docs/Research/parity-audit-2026-11-24/`. No application code, test or backend configuration changed. PR #2 is merged into `main` (the earlier note that it was unmerged is superseded).
- 2026-11-27 (feature push): 18 parity features landed commit-by-commit on feat/standalone-window (86efd1c..de006cb), all pushed. Covers prior-art groups C04 (find bar: find and select, find next), C05 (jump to item by typing), C09 (window modes: always on top, fullscreen, size presets, hideable menu bar), C11 (selection commands: select all, invert, focus next/previous selected), C12 (export: TSV, M3U and JSON), C13 (status bar selection summary) plus alternate row colors, the search box clear button, refresh (F5), path-column double-click open, rename name-only selection and search by dropping files or text on the search box. Suite grew from 699 to 756 tests, all green; CSharpier and XamlStyler gates green after a one-commit formatting repair (b50403e + a9edc68). The results list now shades alternate rows, and the rename box preselects the file name only (Everything parity).

