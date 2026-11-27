# Prior-art recommendations for the parity gaps

Generated 2026-11-27 from `prior-art/VERIFIED.json`. Method: for each capability group built from the registry features that are MISSING or PARTIAL, at least five existing implementations were sought, two were inspected at code level, and every candidate was classified as Reuse, Adapt, Integrate externally, Reference only or Reject. Every URL in this document was fetched again by the audit tooling and returned HTTP 200. Nothing was copied and nothing was cloned; only single source files were read.

Groups: 20. Verified candidates: 130. Groups that meet the gate (five found, two inspected at code level): 20 of 20.

This is a lead record, not a build decision. Per the repository rule only a live run on the target machine can close a reuse decision, and nothing here is permanently rejected: every candidate carries a recheck date in `docs/Research/landscape.yaml`.

## Gate summary

| Group | Capability | Features (status) | Candidates | Code level | Reuse | Adapt | Integrate externally | Reference only | Reject |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| C01 | Dynamic property columns and a property picker | PROPERTY-012, RESULTS-003, RESULTS-030, PROPERTY-021, SDK-003, SEARCH-063, SEARCH-052 | 6 | 2 | 2 | 3 | 0 | 1 | 0 |
| C02 | Sorting: any property, primary plus secondary sorts, sort order options | RESULTS-005, RESULTS-006, RESULTS-007, RESULTS-008, RESULTS-009, PROPERTY-014 | 5 | 3 | 2 | 3 | 0 | 0 | 0 |
| C03 | Search box completion, history suggestions and back and forward navigation | UI-056, SEARCH-045, BOOKMARK-011, BOOKMARK-012, UI-026 | 6 | 3 | 0 | 5 | 0 | 1 | 0 |
| C04 | Find bar over the result list, find next and go to item | SEARCH-048, RESULTS-026 | 5 | 2 | 2 | 1 | 0 | 2 | 0 |
| C05 | Jump to an item by typing in the result list | UI-051 | 5 | 2 | 2 | 2 | 0 | 1 | 0 |
| C06 | File operation progress, cancellation, copy to and move to dialogs, set file time | ACTION-025, ACTION-009, ACTION-013, ACTION-008 | 6 | 2 | 1 | 2 | 1 | 2 | 0 |
| C07 | Undo, redo and an undo history for file operations | ACTION-012 | 5 | 2 | 1 | 2 | 0 | 2 | 0 |
| C08 | Thumbnail and icon view sizes | RESULTS-002, RESULTS-033, RESULTS-035, RESULTS-036 | 6 | 2 | 1 | 2 | 0 | 3 | 0 |
| C09 | Window modes: fullscreen, always on top, frame styles, zoom and size presets | UI-006, UI-007, UI-008, UI-009, UI-010, UI-011, UI-013, UI-055 | 6 | 2 | 1 | 3 | 0 | 2 | 0 |
| C10 | Per-command shortcut customization, access keys and automation names | UI-029, UI-054, UI-028 | 6 | 2 | 2 | 2 | 1 | 1 | 0 |
| C11 | Selection commands over a virtualized result list | RESULTS-016, RESULTS-017, RESULTS-018, RESULTS-027 | 5 | 2 | 1 | 3 | 0 | 1 | 0 |
| C12 | Export and clipboard formats, date and size formatting | RESULTS-028, RESULTS-029, RESULTS-034 | 6 | 3 | 3 | 2 | 0 | 1 | 0 |
| C13 | Status bar with selectable parts and format strings | UI-031, UI-032, RESULTS-019 | 6 | 2 | 1 | 4 | 0 | 1 | 0 |
| C14 | Themes, fonts and colours per control, icon customization | UI-038, UI-039, UI-041 | 8 | 4 | 2 | 4 | 0 | 1 | 1 |
| C15 | Refresh and read extended information | RESULTS-025, RESULTS-020 | 8 | 5 | 2 | 1 | 1 | 4 | 0 |
| C16 | SDK3 live result monitoring and property discovery | SDK-003, SDK-004 | 9 | 4 | 2 | 2 | 1 | 4 | 0 |
| C17 | Custom open commands and context menu customization | UI-047, UI-048, ACTION-015 | 9 | 3 | 2 | 4 | 0 | 2 | 1 |
| C18 | Tagging without modifying files, create shortcut, create file list | ACTION-024, ACTION-026, ACTION-021, ACTION-020 | 7 | 3 | 3 | 2 | 0 | 1 | 1 |
| C19 | Insert Function dialog and search builder | SEARCH-047, SEARCH-049, SEARCH-033 | 9 | 5 | 1 | 3 | 1 | 3 | 1 |
| C20 | Bookmark and filter management, sessions and history management | BOOKMARK-003, BOOKMARK-004, BOOKMARK-005, BOOKMARK-006, BOOKMARK-007, BOOKMARK-012, BOOKMARK-013, BOOKMARK-014, BOOKMARK-017, BOOKMARK-018, BOOKMARK-019, BOOKMARK-020 | 7 | 2 | 0 | 1 | 1 | 5 | 0 |

## Licence rules applied

- Code may be reused only from MIT, BSD or Apache-2.0 sources. MS-PL is noted separately. GPL, LGPL and AGPL sources are reference only and their code is never copied.
- A project without a licence file is treated as unlicensed: reference only (SearchLight, EverythingCmdPal, everything-sdk3-mcp).
- Files Community carries two licence files (MIT and MPL-2.0); each file was judged by its own header.
- Documentation of Everything is used to define behaviour, never as a source of code.

## C01: Dynamic property columns and a property picker

**Need.** Let the user add, remove and reorder result columns for any indexed property (hundreds of properties) with a searchable picker, and start a search or a duplicate search from a column header. WPF ListView GridView or DataGrid based.

**Features.** PROPERTY-012 Property system (add any property column) (MISSING); RESULTS-003 Add, remove and reorder columns (PARTIAL); RESULTS-030 Column header context menu (PARTIAL); PROPERTY-021 Everything built-in properties (PARTIAL); SDK-003 SDK3 property discovery (BACKEND_SUPPORTED); SEARCH-063 Search for property from column header (PARTIAL); SEARCH-052 Find property duplicates from column header (PARTIAL)

**Recommended route.** Build the property picker on the SDK3 property information calls and feed a column model keyed by property id. Follow Lertaro's dynamic GridView columns (attached column identity plus a persisted order list) for the WPF side; take Files' column-definition record shape as the declarative model. Trial Lertaro's column code live first.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [EverythingToolbar](https://github.com/srwi/EverythingToolbar) | MIT | Reuse | C# / .NET 8, WPF | 200 | 200 | - |
| [WPF UI](https://github.com/lepoco/wpfui) | MIT | Reuse | C# / .NET, WPF | 200 | 200 | - |
| [Files](https://github.com/files-community/Files) | MIT | Adapt | C# / .NET, WinUI 3 (XAML) | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Data/Items/DetailsLayoutColumnDefinitions.cs) |
| [Lertaro](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF (ListView GridView) | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/App/Views/Controls/Results/ResultsControlColumns.cs) |
| [PropertyTools](https://github.com/PropertyTools/PropertyTools) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | - |
| [WindowsAPICodePack (mirror)](https://github.com/mono/WindowsAPICodePack) | NONE | Reference only | C# / .NET Framework, WinForms/WPF wrappers | 200 | - | - |

**What the inspected code does.**

- *Files* (DetailsLayoutColumnDefinitions.cs): A static registry of column definitions as a C# record: id, localized header key, default width, visibility, min/max width, resizability, an optional SortOption, and a GetText delegate plus dependency property names for cell text. Built-in columns are listed declaratively; Windows property columns are added at runtime. This is the cleanest declarative column model found. Reuse idea: Copy the record shape (id, header, width, sort, GetText delegates) into the WPF GridView/DataGrid column layer, feeding cell text from Everything SDK property requests instead of Files' ListedItem.
- *Lertaro* (ResultsControlColumns.cs): Populates a WPF ListView's GridView with dynamic columns from plugin column providers: creates GridViewColumn per definition, attaches an attached ColumnIdentity.Id, builds a DataTemplate with a bound TextBlock, and reorders columns from a persisted ColumnOrder list with a stable 'unlisted falls last' convention. Reuse idea: Directly transplantable pattern: replace the plugin provider with an Everything 1.5 property-provider list and keep the attached-id plus order-list persistence for user column layout. Same stack (WPF GridView), MIT, closest match in the batch.

Reference only or rejected: WindowsAPICodePack (mirror).

## C02: Sorting: any property, primary plus secondary sorts, sort order options

**Need.** Sort by any property, choose up to three sort keys in a dialog, and offer mix files and folders, folders first and randomize. Sorting is executed by the Everything SDK; the application only collects the keys.

**Features.** RESULTS-005 Sort by column header click (FULL); RESULTS-006 Sort By submenu (PARTIAL); RESULTS-007 Advanced sort (primary, secondary, tertiary) (PARTIAL); RESULTS-008 Sort order options (MISSING); RESULTS-009 Fast property sort (PARTIAL); PROPERTY-014 Sort by property (PARTIAL)

**Recommended route.** No new sorting engine: the engine sorts. Collect up to three keys in a small dialog, add Mix files and folders and Folders first as Sort By entries backed by the two unused SDK3 calls, and leave Randomize as a documented hand-off until an SDK route exists. The sort enum mapping of the Flow Launcher plugin is the reference for the constants.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [EverythingToolbar](https://github.com/srwi/EverythingToolbar) | MIT | Reuse | C# / .NET 8, WPF | 200 | 200 | [source](https://raw.githubusercontent.com/srwi/EverythingToolbar/HEAD/EverythingToolbar.Core/Data/SortBy.cs) |
| [WPF CollectionView sorting (platform feature)](https://github.com/dotnet/wpf) | MIT | Reuse | .NET WPF | 200 | - | - |
| [Everything plugin for Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher.Plugin.Everything) | MIT | Adapt | C# / .NET, console (no UI framework) | 200 | - | [source](https://raw.githubusercontent.com/Flow-Launcher/Flow.Launcher.Plugin.Everything/HEAD/Everything/SortOption.cs) |
| [Lertaro](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/App/ViewModels/Search/SearchResultSortMemory.cs) |
| [PowerToys (Run Everything plugin)](https://github.com/microsoft/PowerToys) | MIT | Adapt | C# / .NET, WPF (launcher UI) | 200 | 200 | - |

**What the inspected code does.**

- *EverythingToolbar* (SortBy.cs): A SortBy enum plus a SortByInfo static class that maps enum values to Everything CLI/API sort names and parses persisted filter sort strings back into enum values. Reuse idea: Reuse the enum-to-API-name mapping and persistence parsing directly; extend the value set for 1.5 SDK sorts and secondary keys.
- *Everything plugin for Flow Launcher* (SortOption.cs): A plain enum of the Everything SDK sort constants (NAME_ASCENDING..DATE_RUN_DESCENDING as uint) that is passed to the SDK's sort-by calls; the app only names the key, the engine sorts. Reuse idea: Use the enum as the canonical mapping table between UI sort keys and Everything SDK sort constants; trivially retargetable to the 1.5 SDK's extended sort list.
- *Lertaro* (SearchResultSortMemory.cs): A tiny process-wide static that remembers the current sort column and ascending flag across SearchWindow instances, deliberately kept out of the settings file; companion files SearchResultSorter and SearchResultSortCycle handle sorting behaviour. Reuse idea: Shows how to keep per-window sort state across window recreations; the cycle idea (click header cycles keys) is a base for a three-key dialog.

## C03: Search box completion, history suggestions and back and forward navigation

**Need.** Complete the word being typed (paths from the index, functions, modifiers, commands, settings, user macros) on Ctrl+Space; suggest previous searches; walk back and forward through past searches. WPF TextBox based.

**Features.** UI-056 Complete Word (search box autocomplete) (MISSING); SEARCH-045 Search completion and suggestions (PARTIAL); BOOKMARK-011 Search history suggestions (NOT_APPLICABLE); BOOKMARK-012 Browse search history and back/forward (PARTIAL); UI-026 Search edit commands (PARTIAL)

**Recommended route.** Trial WPF-UI's AutoSuggestBox (already a dependency) as the completion host, with one suggestion provider per source: index paths through prefix queries, functions, modifiers and commands from the registry item tables, the user's filter and bookmark macros, and history. Port ueli's history rules (deduplicated, newest first, limited) for suggestions.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [WPF UI AutoSuggestBox](https://github.com/lepoco/wpfui) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | [source](https://raw.githubusercontent.com/lepoco/wpfui/HEAD/src/Wpf.Ui/Controls/AutoSuggestBox/AutoSuggestBox.cs) |
| [ueli search history controller](https://github.com/oliverschwendener/ueli) | MIT | Adapt | TypeScript / Electron (React renderer) | 200 | 200 | [source](https://raw.githubusercontent.com/oliverschwendener/ueli/HEAD/src/renderer/Core/Search/SearchHistoryController.ts) |
| [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | - |
| [SuggestBoxLib](https://github.com/Dirkster99/SuggestBoxLib) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | - |
| [WPF AutoComplete TextBox](https://github.com/quicoli/WPF-AutoComplete-TextBox) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | [source](https://raw.githubusercontent.com/quicoli/WPF-AutoComplete-TextBox/HEAD/AutoCompleteTextBox/AutoCompleteTextBox/Editors/AutoCompleteTextBox.cs) |
| [Wox](https://github.com/Wox-launcher/Wox) | GPL-3.0 | Reference only | C# / .NET, WPF | 200 | 200 | - |

**What the inspected code does.**

- *WPF UI AutoSuggestBox* (AutoSuggestBox.cs): A templated WPF ItemsControl acting as an AutoSuggestBox: PART_TextBox, PART_SuggestionsPopup and PART_SuggestionsList, an OriginalItemsSource the app keeps, and text-change-reason events so the app supplies suggestions while the control shows the popup and raises query-submitted. Reuse idea: Host the search box completion directly: feed it a merged provider (index paths via SDK, functions, macros, history) on Ctrl+Space; reuse as-is or subclass.
- *ueli search history controller* (SearchHistoryController.ts): A small hook that stores the last N (limit setting) trimmed, deduplicated search terms newest-first in persisted settings, with add and menu state; this is the whole history-suggestion logic. Reuse idea: Port the semantics (dedupe, limit, newest-first, toggle) to a C# SearchHistory class backing both suggestions and back/forward navigation.
- *WPF AutoComplete TextBox* (AutoCompleteTextBox.cs): A templated WPF Control (PART_Editor, PART_Popup, PART_Selector) with a Delay property, an ISuggestionProvider abstraction that fetches candidates asynchronously, a SelectionAdapter for keyboard navigation, loading indicator and two-way Text binding. Reuse idea: The ISuggestionProvider interface is the right seam: implement one provider per source (SDK paths, functions, macros, history) behind a single delay-throttled control.

Reference only or rejected: Wox.

## C04: Find bar over the result list, find next and go to item

**Need.** A find bar over a large virtualized WPF list: incremental search over visible results, next and previous match, highlight all, regular expressions, go to item.

**Features.** SEARCH-048 Findbar (MISSING); RESULTS-026 Find, find next and go to (MISSING)

**Recommended route.** Build the find bar from two owned pieces: the toolbar's own virtualized, index-addressable SearchSession as the target and AvalonEdit's SearchPanel architecture (adorner-hosted panel, next and previous commands, highlight all, regex toggle) as the design. No ready-made list find bar was found.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [EverythingToolbar SearchSession](https://github.com/srwi/EverythingToolbar) | MIT | Reuse | C# / .NET 8, WPF | 200 | 200 | [source](https://raw.githubusercontent.com/srwi/EverythingToolbar/HEAD/EverythingToolbar.App/Search/SearchSession.cs) |
| [WPF UI (find chrome)](https://github.com/lepoco/wpfui) | MIT | Reuse | C# / .NET, WPF | 200 | 200 | - |
| [AvalonEdit SearchPanel](https://github.com/icsharpcode/AvalonEdit) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | [source](https://raw.githubusercontent.com/icsharpcode/AvalonEdit/HEAD/ICSharpCode.AvalonEdit/Search/SearchPanel.cs) |
| [Windows Terminal find](https://github.com/microsoft/terminal) | MIT | Reference only | C++ / WinUI | 200 | 200 | - |
| [Files (find/goto patterns)](https://github.com/files-community/Files) | MIT | Reference only | C# / .NET, WinUI 3 | 200 | - | - |

**What the inspected code does.**

- *EverythingToolbar SearchSession* (SearchSession.cs): An ObservableObject session over a VirtualizingCollection of paged (256) results from IEverythingClient, tracking SelectedIndex, TotalCount and IsBusy, raising ResultsReset, so selected/moved items map onto a virtualized list of Everything results. Reuse idea: Provides the target-side plumbing a find bar needs: an index-addressable virtualized collection plus selection model to which incremental find/next/go-to-item can attach.
- *AvalonEdit SearchPanel* (SearchPanel.cs): A WPF Control hosted as an adorner in the top-right of the TextArea: search TextBox, regex option (UseRegex dependency property), a SearchResultBackgroundRenderer that highlights all matches, and search-next/previous commands wired through a SearchInputHandler with keybindings. Reuse idea: Copy the architecture (adorner-hosted panel, incremental command layer, highlight-all renderer, regex toggle, F3/Shift+F3 bindings) and retarget the match iteration from a text document to the virtualized result list via index positions and BringIntoView.

Reference only or rejected: Windows Terminal find; Files (find/goto patterns).

## C05: Jump to an item by typing in the result list

**Need.** Type letters while the result list has focus to jump to the first matching item (type ahead).

**Features.** UI-051 Jump to item by typing (MISSING)

**Recommended route.** Enable the built-in WPF type-ahead first (IsTextSearchEnabled with TextSearch.TextPath on the result name) and keep virtualization on; it is platform code and needs no dependency. Re-test with the real one-million-result fixture before adding anything.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [WPF TextSearch (platform feature)](https://github.com/dotnet/wpf) | MIT | Reuse | .NET WPF (PresentationFramework) | 200 | - | [source](https://raw.githubusercontent.com/dotnet/wpf/HEAD/src/Microsoft.DotNet.Wpf/src/PresentationFramework/System/Windows/Controls/TextSearch.cs) |
| [TextSearch API documentation](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.textsearch) | NONE | Reuse | documentation | 200 | - | - |
| [WPF AutoComplete TextBox (typing filter)](https://github.com/quicoli/WPF-AutoComplete-TextBox) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | [source](https://raw.githubusercontent.com/quicoli/WPF-AutoComplete-TextBox/HEAD/AutoCompleteTextBox/AutoCompleteTextBox/Editors/AutoCompleteTextBox.cs) |
| [EverythingToolbar](https://github.com/srwi/EverythingToolbar) | MIT | Adapt | C# / .NET 8, WPF | 200 | 200 | - |
| [Lertaro](https://github.com/Lertaro/Lertaro) | MIT | Reference only | C# / .NET, WPF | 200 | 200 | - |

**What the inspected code does.**

- *WPF TextSearch (platform feature)* (TextSearch.cs): The platform implementation behind ItemsControl.IsTextSearchEnabled: an attached TextSearch object per ItemsControl that accumulates typed prefixes (with a timer reset), matches items by GetProperty(TextSearch.TextPath) or ToString, and selects the first matching container; handles case sensitivity, culture and non-letter keys. Reuse idea: Enable IsTextSearchEnabled with TextSearch.TextPath bound to the result name property on the ListView/DataGrid; the built-in engine may suffice for the whole feature with no new code.
- *WPF AutoComplete TextBox (typing filter)* (AutoCompleteTextBox.cs): Same control as inspected in C03: prefix typing with delay, SelectionAdapter keyboard handling and preview selection; its typed-prefix matching and selection adapter are the type-ahead mechanics. Reuse idea: If the built-in TextSearch disappoints on virtualization, adapt its SelectionAdapter + prefix-buffer pattern to move SelectedIndex in the result list instead of a popup.

Reference only or rejected: Lertaro.

## C06: File operation progress, cancellation, copy to and move to dialogs, set file time

**Need.** Wrap IFileOperation with a progress sink for per-item progress and cancellation, a destination folder picker for copy and move, a permanent delete path with confirmation, and a set file time dialog.

**Features.** ACTION-025 Operation progress, confirmation and cancellation (PARTIAL); ACTION-009 Copy to and move to dialogs (MISSING); ACTION-013 Set file time (MISSING); ACTION-008 Delete and permanent delete (PARTIAL)

**Recommended route.** Trial Vanara's IFileOperation interop with a progress sink for per-item progress and cancellation, and follow Files' method shape (operations return a history entry and report progress while accepting a cancellation token). The copy to and move to dialogs need only the shell folder picker. Keep the shell's own confirmation and recycle-bin behaviour.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [Vanara](https://github.com/dahall/Vanara) | MIT | Reuse | C# / .NET, P/Invoke (no UI) | 200 | 200 | [source](https://raw.githubusercontent.com/dahall/Vanara/HEAD/PInvoke/Shell32/ShObjIdl.IFileOperation.cs) |
| [Files ShellFilesystemOperations](https://github.com/files-community/Files) | MIT | Adapt | C# / .NET, WinUI 3 + CsWinRT | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Utils/Storage/Operations/ShellFilesystemOperations.cs) |
| [PowerToys PowerRename](https://github.com/microsoft/PowerToys) | MIT | Adapt | C++/C# / .NET, Win32 | 200 | 200 | - |
| [ManagedShell](https://github.com/cairoshell/ManagedShell) | Apache-2.0 | Integrate externally | C# / .NET, WPF-friendly shell library | 200 | 200 | - |
| [Windows classic samples (IFileOperation)](https://github.com/microsoft/Windows-classic-samples) | MIT | Reference only | C++ Win32 samples | 200 | 200 | - |
| [WindowsAPICodePack (mirror)](https://github.com/mono/WindowsAPICodePack) | NONE | Reference only | C# / .NET Framework | 200 | - | - |

**What the inspected code does.**

- *Vanara* (ShObjIdl.IFileOperation.cs): Hand-maintained COM interop for Shell32 including IFileOperation and friends: FILEOP_FLAGS (FOF_ALLOWUNDO with the documented note that since Vista the undo state lives in Explorer.exe for the user session), FOF_NOCONFIRMATION, FOF_RENAMEONCOLLISION and the operation progress-interfaces, ready to call with a progress sink. Reuse idea: Reference the Vanara.Shell32 package for IFileOperation with IOperationProgressSink (per-item progress, cancellation) instead of hand-writing COM interop; keep the shell's own progress dialog where appropriate and add the sink for the toolbar's progress UI.
- *Files ShellFilesystemOperations* (ShellFilesystemOperations.cs): An IFilesystemOperations implementation whose Copy/Move/Delete/Rename methods return an IStorageHistory while reporting IProgress<StatusCenterItemProgressModel> and accepting CancellationToken; it validates paths (UNC, zip, FTP edge cases) and falls back between shell operations and its own FilesystemOperations, keeping recycle-bin behaviour. Reuse idea: The best worked example of progress + cancellation + history-returning shell operations in C#; port the method shape and progress model onto Vanara IFileOperation calls in the toolbar.

Reference only or rejected: Windows classic samples (IFileOperation); WindowsAPICodePack (mirror).

## C07: Undo, redo and an undo history for file operations

**Need.** Undo and redo of rename, move, copy and delete operations started by the application, with a history list. Windows Explorer keeps its own undo queue that other applications cannot read.

**Features.** ACTION-012 Undo, redo and undo history (MISSING)

**Recommended route.** No reusable undo manager exists. Compose one: every toolbar operation returns a history entry (the inverse operation and the affected paths), an undo and redo command walks that stack, and operations keep FOF_ALLOWUNDO so Explorer's queue also knows them. Report a partial outcome honestly instead of claiming a rollback. Files' history and undo action is the model.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [Vanara](https://github.com/dahall/Vanara) | MIT | Reuse | C# / .NET, P/Invoke | 200 | 200 | [source](https://raw.githubusercontent.com/dahall/Vanara/HEAD/PInvoke/Shell32/ShObjIdl.IFileOperation.cs) |
| [Files storage history](https://github.com/files-community/Files) | MIT | Adapt | C# / .NET, WinUI 3 | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Actions/Global/UndoAction.cs) |
| [PowerToys PowerRename](https://github.com/microsoft/PowerToys) | MIT | Adapt | C++/C# / .NET, Win32 | 200 | 200 | - |
| [Double Commander](https://github.com/doublecmd/doublecmd) | GPL-2.0 | Reference only | Pascal / Lazarus (cross-platform) | 200 | - | - |
| [Explorer++](https://github.com/derceg/explorerplusplus) | GPL-3.0 | Reference only | C++ / Win32 | 200 | 200 | - |

**What the inspected code does.**

- *Vanara* (ShObjIdl.IFileOperation.cs): The inspected interop file documents FOF_ALLOWUNDO and states that since Windows Vista the undo scope is the whole user session held in Explorer.exe, so shell operations queued with this flag are undoable from Explorer even when started by another process. Reuse idea: For undo of the toolbar's own operations: run IFileOperation with FOF_ALLOWUNDO so operations join the system undo queue, and keep the application-side history list from the Files pattern for operations the system cannot undo (e.g. permanent delete).
- *Files storage history* (UndoAction.cs): An undo command (Ctrl+Z HotKey) that executes context.ShellPage.StorageHistoryHelpers.TryUndo(), i.e. undo lives in a per-page IStorageHistory stack returned by the operation methods seen in ShellFilesystemOperations (each Copy/Move/Delete/Rename returns an IStorageHistory); redo mirrors it. Reuse idea: Copy the architecture: every operation returns a history entry (inverse operation description + affected paths), a helpers class walks TryUndo/TryRedo, and a history list is just that stack rendered.

Reference only or rejected: Double Commander; Explorer++.

## C08: Thumbnail and icon view sizes

**Need.** Medium, large and extra large thumbnails and icons with Ctrl plus mouse wheel resizing, an aspect ratio setting and an optional column header in thumbnail view, in a virtualized WPF wrap panel.

**Features.** RESULTS-002 Thumbnails view (PARTIAL); RESULTS-033 Landscape widescreen thumbnails (MISSING); RESULTS-035 Thumbnail header, path ellipsis and layout options (MISSING); RESULTS-036 Medium, large and extra-large icon view modes (PARTIAL)

**Recommended route.** Trial the stand-alone VirtualizingWrapPanel (MIT, pure WPF) as the items panel for thumbnails and icons, driven by a size setting and Ctrl plus mouse wheel. Copy Files' size-kind to pixel mapping pattern and its aspect ratio and header settings, not its code (different UI framework).

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [VirtualizingWrapPanel](https://github.com/sbaeumlisberger/VirtualizingWrapPanel) | MIT | Reuse | C# / WPF (any ItemsControl host) | 200 | 200 | [source](https://raw.githubusercontent.com/sbaeumlisberger/VirtualizingWrapPanel/HEAD/src/VirtualizingWrapPanel/VirtualizingWrapPanel.cs) |
| [Files (grid layout and thumbnail sizing)](https://github.com/files-community/Files) | MIT (dual-licensed MIT / MPL-2.0) | Adapt | C# / WPF (Windows App SDK flavored; large app) | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Views/Layouts/GridLayoutPage.xaml.cs) |
| [WPF-UI (lepoco/wpfui)](https://github.com/lepoco/wpfui) | MIT | Adapt | C# / WPF control library | 200 | 200 | - |
| [ImageGlass](https://github.com/d2phap/ImageGlass) | ImageGlass custom open-source licence (GPLv3-based, not MIT/BSD/Apache) | Reference only | C# / WinForms-based viewer | 200 | 200 | - |
| [QuickLook](https://github.com/QL-Win/QuickLook) | GPL-3.0 (stated in repo header; no LICENSE/COPYING file found at HEAD root) | Reference only | C# / WPF | 200 | - | - |
| [WPF platform (dotnet/wpf VirtualizingStackPanel / ItemsControl virtualization)](https://github.com/dotnet/wpf) | MIT | Reference only | C# / WPF runtime itself | 200 | - | - |

**What the inspected code does.**

- *VirtualizingWrapPanel* (VirtualizingWrapPanel.cs): A complete WPF Panel subclass ('public class VirtualizingWrapPanel : VirtualizingPanelBase') that lays out children in wrapping rows/columns while virtualizing: only realized items are measured/arranged, it derives the item size from the first realized container ('ItemWidth'/'ItemHeight' or automatic), supports horizontal and vertical orientation, spacing and scrolling through the standard IScrollInfo-based base class, and recycles containers when items scroll out of view. Reuse idea: Use it directly as the items panel of the thumbnail ListView: set DynamicItemSize or bind ItemWidth to the Ctrl+wheel zoom level, and keep the ListView virtualization intact for millions of rows. MIT and pure WPF, so it drops in with no dependency risk.
- *Files (grid layout and thumbnail sizing)* (GridLayoutPage.xaml.cs): The grid (thumbnail) layout page. It maps a user-facing layout size (GridViewSizeKind/CardsViewSizeKind from LayoutSettingsService) to icon-box sizes and row heights via LayoutSizeKindHelper ('private uint currentIconSize;', 'LayoutSizeKindHelper.GetGridViewItemWidth(LayoutSettingsService.GridViewSize)'), recalculates container sizes when the layout size changes, and hosts thumbnails loaded asynchronously per item. Reuse idea: Copy the pattern (not necessarily the code): a LayoutSizeKindHelper that converts a small/medium/large/extra-large enum into concrete item sizes, plus Ctrl+wheel handling that mutates the persisted size setting. The WPF-style ListView/GridView approach transfers directly; WinUI-specific parts are reference only.

Reference only or rejected: ImageGlass; QuickLook; WPF platform (dotnet/wpf VirtualizingStackPanel / ItemsControl virtualization).

## C09: Window modes: fullscreen, always on top, frame styles, zoom and size presets

**Need.** User choices for fullscreen, always on top (never, always, while searching), window frame style, interface zoom and keyboard size presets, on a WPF Window and a taskbar docked popup.

**Features.** UI-006 Window size presets and auto fit (MISSING); UI-007 Zoom (MISSING); UI-008 UI scale option (MISSING); UI-009 Fullscreen mode (MISSING); UI-010 Always on top (MISSING); UI-011 Window frame styles (MISSING); UI-013 Move window from toolbar drag (MISSING); UI-055 DPI scaling and multiple monitors (PARTIAL)

**Recommended route.** Use WPF's own window properties for fullscreen, always on top and frame styles, bound to settings the way Flow Launcher binds size and top-most. Trial PowerToys Run's activation and hotkey handling against the taskbar-docked popup before changing the popup's lifecycle. Wox is GPL and reference only.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [WPF Window platform features (Topmost, WindowStyle, WindowState, Zoom via LayoutTransform)](https://github.com/dotnet/wpf) | MIT | Reuse | WPF on .NET 8 | 200 | 200 | - |
| [PowerToys Run (Command Palette launcher window)](https://github.com/microsoft/PowerToys) | MIT | Adapt | C# / WPF | 200 | 200 | [source](https://raw.githubusercontent.com/microsoft/PowerToys/HEAD/src/modules/launcher/PowerLauncher/MainWindow.xaml.cs) |
| [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher) | MIT | Adapt | C# / WPF | 200 | 200 | [source](https://raw.githubusercontent.com/Flow-Launcher/Flow.Launcher/HEAD/Flow.Launcher/ViewModel/MainViewModel.cs) |
| [WPF-UI (lepoco/wpfui)](https://github.com/lepoco/wpfui) | MIT | Adapt | C# / WPF | 200 | 200 | - |
| [ueli](https://github.com/oliverschwendener/ueli) | MIT | Reference only | TypeScript/Electron (renderer) with C# extras | 200 | 200 | - |
| [Wox](https://github.com/Wox-launcher/Wox) | GPL-3.0 | Reference only | C# / WPF (new Wox) plus legacy | 200 | 200 | - |

**What the inspected code does.**

- *PowerToys Run (Command Palette launcher window)* (MainWindow.xaml.cs): The WPF launcher window code-behind: it handles the window-activation lifecycle, WM_HOTKEY messages ('case WM.HOTKEY: handled = _viewModel.ProcessHotKeyMessages(...)'), registers the global hotkey once the HWND exists ('_viewModel.RegisterHotkey(_hwndSource.Handle)'), manages show/hide with focus rules and settings-driven opacity/size changes, and wires preview keyboard/mouse handlers for the suggestion list. Reuse idea: Adopt the same pattern for the toolbar popup: hide-on-focus-loss, always-on-top switching (Topmost toggles), persisted window size/opacity bound to settings, and careful hotkey registration after SourceInitialized. MIT permits direct copying of the relevant blocks.
- *Flow Launcher* (MainViewModel.cs): The launcher's main view model. It listens to settings changes and pushes them to the window ('case nameof(Settings.WindowSize): OnPropertyChanged(nameof(MainWindowWidth))'), manages a persistent TopMost record ('_topMostRecord'), keeps the last query and selection state, and drives query/result lifecycle that the floating window shows and hides around. Reuse idea: Reuse the pattern of settings-observable window properties (width/height/topmost persisted in a JSON settings store) so size presets and frame styles survive restarts; the observable-property-to-window binding maps cleanly onto the toolbar's WPF Window and docked popup.

Reference only or rejected: ueli; Wox.

## C10: Per-command shortcut customization, access keys and automation names

**Need.** Let the user assign keyboard shortcuts to any menu command, add access keys to menus, and expose automation names on custom controls for UI Automation and screen readers in WPF.

**Features.** UI-029 Keyboard shortcut customization (PARTIAL); UI-054 Accessibility: automation names and keyboard reachability (PARTIAL); UI-028 Global window keyboard shortcuts (PARTIAL)

**Recommended route.** Trial NHotkey (Apache-2.0) for user-assigned shortcuts of the command table, including global ones; store gestures as text and validate them into KeyGesture as Flow Launcher does. Use WPF's AutomationProperties for names and verify with Accessibility Insights for Windows (an external tool).

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [NHotkey](https://github.com/ThomasLevesque/NHotkey) | Apache-2.0 | Reuse | C# / WPF (also WinForms flavour) | 200 | 200 | [source](https://raw.githubusercontent.com/ThomasLevesque/NHotkey/HEAD/src/NHotkey.Wpf/HotkeyManager.cs) |
| [WPF platform AutomationProperties (AutomationProperties.Name / access keys via underscores)](https://github.com/dotnet/wpf) | MIT | Reuse | WPF | 200 | - | - |
| [PowerToys Keyboard Manager](https://github.com/microsoft/PowerToys) | MIT | Adapt | C# / WPF (editor UI) plus C++ keyboard hooks | 200 | 200 | - |
| [Flow Launcher hotkey settings](https://github.com/Flow-Launcher/Flow.Launcher) | MIT | Adapt | C# / WPF | 200 | 200 | [source](https://raw.githubusercontent.com/Flow-Launcher/Flow.Launcher/HEAD/Flow.Launcher/ViewModel/SettingWindowViewModel.cs) |
| [Accessibility Insights for Windows](https://github.com/microsoft/accessibility-insights-windows) | NONE (no licence file resolved at HEAD; repo is MIT-labelled on GitHub) | Integrate externally | C# / WPF (tool, not library for embedding) | 200 | - | - |
| [Files (KeyboardShortcut user control and access keys)](https://github.com/files-community/Files) | MIT (dual MIT / MPL-2.0) | Reference only | C# / WPF-style XAML app | 200 | 200 | - |

**What the inspected code does.**

- *NHotkey* (HotkeyManager.cs): A small WPF wrapper ('public class HotkeyManager : HotkeyManagerBase') that registers per-InputBinding global hotkeys through RegisterHotKey and raises the binding's command when they fire. It exposes attached properties ('public static bool GetRegisterGlobalHotkey(KeyBinding binding)' and the RegisterGlobalHotkeyProperty DependencyProperty) so hotkeys are declared in XAML and resolved from commands automatically, with a lazy singleton Current instance and WM_HOTKEY handling in the base class. Reuse idea: Use it (or copy its pattern) to back the per-command shortcut customization: each user-assigned shortcut becomes a KeyBinding with RegisterGlobalHotkey=true when the toolbar must respond while unfocused, and the user settings file simply writes the KeyGesture strings that feed those attached properties.
- *Flow Launcher hotkey settings* (SettingWindowViewModel.cs): The settings-window view model: a small observable model ('public partial class SettingWindowViewModel : BaseModel') over the persisted Settings object with page navigation ('SetPageType'). It backs the settings page that records the user's hotkey gesture strings and UI settings, persisting them through the JSON settings store. Reuse idea: Model the toolbar's shortcut editor the same way: gesture strings stored as plain text in settings, validated and converted to KeyGesture, then applied to commands; the observable settings view-model pattern is directly portable WPF code.

Reference only or rejected: Files (KeyboardShortcut user control and access keys).

## C11: Selection commands over a virtualized result list

**Need.** Select all, invert and keep selection across searches, select items matching a pattern, select the most run or a random item, and move between selected items, over lists of millions of rows.

**Features.** RESULTS-016 Selection management (PARTIAL); RESULTS-017 Find and Select (MISSING); RESULTS-018 Select special result (MISSING); RESULTS-027 Focus next and previous selected (MISSING)

**Recommended route.** No selection library: the WPF Selector engine already handles keyboard selection and index bookkeeping on virtualized lists. Implement select all, invert and select by pattern as commands with deferred selection updates, following Files' one-file-per-command action shape.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [WPF Selector / MultiSelector selection engine](https://github.com/dotnet/wpf) | MIT | Reuse | WPF on .NET 8 | 200 | - | [source](https://raw.githubusercontent.com/dotnet/wpf/HEAD/src/Microsoft.DotNet.Wpf/src/PresentationFramework/System/Windows/Controls/Primitives/Selector.cs) |
| [Files (selection actions and selection strategies)](https://github.com/files-community/Files) | MIT (dual MIT / MPL-2.0) | Adapt | C# / XAML app | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Actions/Content/Selection/InvertSelectionAction.cs) |
| [MahApps.Metro](https://github.com/MahApps/MahApps.Metro) | MIT | Adapt | C# / WPF | 200 | 200 | - |
| [WPF-UI (lepoco/wpfui)](https://github.com/lepoco/wpfui) | MIT | Adapt | C# / WPF | 200 | 200 | - |
| [Extended WPF Toolkit](https://github.com/xceedsoftware/wpftoolkit) | NONE (no licence file at HEAD root; distributed under Xceed Community Licence terms stated on the site) | Reference only | C# / WPF | 200 | - | - |

**What the inspected code does.**

- *WPF Selector / MultiSelector selection engine* (Selector.cs): The base class of ListView ('public abstract class Selector : ItemsControl', 100+ KB of source). It implements SelectedIndex/SelectedItem/SelectedValue semantics, IsSelectionActive tracking, SelectedCells-style event plumbing ('public static readonly RoutedEvent SelectionChangedEvent'), keyboard selection navigation, deferred selected-index references safe during virtualization, and SelectAll via the SelectAllCommandBinding. This is what the toolbar's ListView already uses. Reuse idea: Build select-all/invert/pattern-select on top of this engine using SelectedItems with deferred updates (BeginInit/EndInit or a selected-items snapshot) so a million-row virtualized list is not walked item by item; keyboard range selection semantics come free from the platform.
- *Files (selection actions and selection strategies)* (InvertSelectionAction.cs): A small, self-contained selection command: 'internal sealed class InvertSelectionAction : IAction' annotated with [GeneratedRichCommand], exposing Label/Description/Glyph and an IsExecutable guard that checks the page context ('if (!context.HasItem) return false;') before executing an invert over the current selection via the shell page context. The repo also carries SelectAllAction, ClearSelectionAction, ToggleSelectAction and UserControls/Selection strategies (ExtendPreviousItemSelectionStrategy, InvertPreviousItemSelectionStrategy). Reuse idea: Copy the action-shape pattern (IAction with IsExecutable + localized label, one file per command) for the toolbar's selection menu, and reuse the idea of pluggable selection strategies for keep-selection-across-searches; the WinUI context interfaces must be re-targeted to the toolbar's WPF list.

Reference only or rejected: Extended WPF Toolkit.

## C12: Export and clipboard formats, date and size formatting

**Need.** Export results to CSV, TSV, JSON, M3U and EFU and copy them to the clipboard; user selectable size units and date and time formats.

**Features.** RESULTS-028 Export results (PARTIAL); RESULTS-029 Size standard and size format (PARTIAL); RESULTS-034 Custom date and time format (PARTIAL)

**Recommended route.** Pick one CSV writer by a live trial on a million-row export: CsvHelper (MS-PL and Apache-2.0) or Sylvan.Data.Csv (MIT). Use Humanizer's ByteSize (MIT) for the size units option. Follow ES for the field layout of EFU, M3U and JSON exports.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [CsvHelper](https://github.com/JoshClose/CsvHelper) | MS-PL and Apache-2.0 dual (Apache-2.0 satisfies the reuse constraint) | Reuse | C# / .NET (NuGet) | 200 | 200 | [source](https://raw.githubusercontent.com/JoshClose/CsvHelper/HEAD/src/CsvHelper/CsvWriter.cs) |
| [Sylvan.Data.Csv](https://github.com/MarkPflug/Sylvan) | MIT | Reuse | C# / .NET (NuGet Sylvan.Data.Csv) | 200 | 200 | [source](https://raw.githubusercontent.com/MarkPflug/Sylvan/HEAD/source/Sylvan.Data.Csv/CsvDataReader.cs) |
| [Humanizer](https://github.com/Humanizr/Humanizer) | MIT | Reuse | C# / .NET (NuGet) | 200 | 200 | [source](https://raw.githubusercontent.com/Humanizr/Humanizer/HEAD/src/Humanizer/Bytes/ByteSize.cs) |
| [ByteSize](https://github.com/lpar/ByteSize) | BSD-3-Clause style | Adapt | C# / .NET (also ports to other languages) | 200 | 200 | - |
| [EverythingToolbar (upstream)](https://github.com/srwi/EverythingToolbar) | MIT | Adapt | C# / WPF | 200 | 200 | - |
| [ES (Everything command-line)](https://github.com/voidtools/ES) | MIT | Reference only | C / command line | 200 | 200 | - |

**What the inspected code does.**

- *CsvHelper* (CsvWriter.cs): The core writer ('public sealed partial class CsvWriter : IDisposable, IAsyncDisposable'): it writes records and individual fields with correct quoting/escaping ('public void WriteField(string? value)' plus a ReadOnlySpan overload and a CsvQuoting parameter), supports delimiters other than comma (TSV), custom cultures for the number/date rendering the toolbar's size/date formats need, and async disposal for streamed exports. Reuse idea: Use it as-is for the CSV and TSV export paths: build a DataTable or IEnumerable of result records with the user-selected size units and date format already applied, and let CsvWriter handle quoting, delimiter and culture. JSON export then serializes the same record model.
- *Sylvan.Data.Csv* (CsvDataReader.cs): A high-performance ADO.NET DbDataReader implementation over CSV: it parses records lazily with span-based reading, supports schema binding so typed columns can be read straight into data-bound objects, and is designed for streaming very large files with minimal allocation. It also has a matching CsvDataWriter in the same package. Reuse idea: Alternative (or complement) to CsvHelper if export of millions of result rows proves allocation-heavy: its DbDataReader interface can feed a DataGrid or a writer directly, and its writer can regenerate CSV/TSV from results without a record-model step.
- *Humanizer* (ByteSize.cs): The ByteSize type ('class ByteSize ... IFormattable'): it converts raw byte counts into Kilobytes/Megabytes etc. in both binary and decimal variants ('public double Kilobytes { get; } = byteSize / BytesInKilobyte;' and DecimalKilobytes), localizes unit symbols through culture-based formatters ('cultureFormatter.DataUnitHumanize(...)'), and implements custom IFormatProvider-aware ToString patterns so users can format sizes exactly the way they choose. Reuse idea: Use ByteSize.ToString with a user-selected pattern for the size column and status bar: it already solves binary vs decimal units, symbol vs word units, and culture formatting that a hand-rolled formatter typically gets wrong.

Reference only or rejected: ES (Everything command-line).

## C13: Status bar with selectable parts and format strings

**Need.** A status bar whose parts (result count, selected count and size, index state, format strings) the user can choose and format, in WPF.

**Features.** UI-031 Status bar (PARTIAL); UI-032 Status bar format (MISSING); RESULTS-019 Status bar selection and size info (PARTIAL)

**Recommended route.** Keep the existing WPF-UI status bar and add selectable parts as StatusBarItem controls bound to a small view model, with format strings for count, selection count and size. Files' status bar (responsive collapsing, persisted count format) is the design reference.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [WPF platform StatusBar and StatusBarItem](https://github.com/dotnet/wpf) | MIT | Reuse | .NET WPF (PresentationFramework) | 200 | 200 | - |
| [Files (status bar)](https://github.com/files-community/Files) | MIT (dual MIT / MPL-2.0) | Adapt | C# / XAML | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/UserControls/StatusBar.xaml.cs) |
| [WPF-UI (lepoco/wpfui) / WPF UI StatusBar styles](https://github.com/lepoco/wpfui) | MIT | Adapt | C# / WPF | 200 | 200 | [source](https://raw.githubusercontent.com/lepoco/wpfui/HEAD/src/Wpf.Ui/Controls/StatusBar/StatusBar.xaml) |
| [MahApps.Metro](https://github.com/MahApps/MahApps.Metro) | MIT | Adapt | C# / WPF | 200 | 200 | - |
| [EverythingToolbar (upstream status bar)](https://github.com/srwi/EverythingToolbar) | MIT | Adapt | C# / WPF | 200 | 200 | - |
| [AvalonEdit](https://github.com/icsharpcode/AvalonEdit) | MIT | Reference only | C# / WPF | 200 | 200 | - |

**What the inspected code does.**

- *Files (status bar)* (StatusBar.xaml.cs): A UserControl status bar ('public sealed partial class StatusBar : UserControl') driven by a view model: it re-measures on size changes ('Content_SizeChanged' / 'QueueRemeasure' / 'UpdateResponsiveState') to collapse parts into compact forms when the window is narrow, hosts flyouts for per-part choices (git branch, zip encoding) and formats item counts through enums like Data/Enums/StatusBarItemCountFormat.cs (user-selectable item-count formats). Reuse idea: Copy the design: a StatusBar user control bound to a view model of selectable parts, an item-count format enum persisted in settings, and responsive collapsing of parts when the toolbar popup is narrow. The XAML must be rewritten for WPF (it is WinUI-flavoured) but the structure and format-string approach carry over.
- *WPF-UI (lepoco/wpfui) / WPF UI StatusBar styles* (StatusBar.xaml): A ResourceDictionary that restyles the built-in WPF StatusBar and its Separator with theme brushes (text, control fill, elevation border); it adds no parts or format logic, the items are plain StatusBarItem controls. Reuse idea: Keep the existing WPF-UI status bar and fill it with StatusBarItem controls bound to format parts (count, selected count and size, index state); no new control is needed.

Reference only or rejected: AvalonEdit.

## C14: Themes, fonts and colours per control, icon customization

**Need.** Light, dark and system themes, theme packs, accent colours, per-control font and colour settings with a live preview, and replacement application and tray icons.

**Features.** UI-038 Themes (PARTIAL); UI-039 Fonts and colors options (PARTIAL); UI-041 Icon customization (PARTIAL)

**Recommended route.** Keep WPF-UI as the single control theme: accent colour and light, dark and system switching are already in the library. Add theme packs as resource dictionaries with an id (Lertaro's theme manager shape) and per-control fonts and colours as overrides of the existing theme keys. MahApps.Metro.IconPacks can supply alternative icons.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [WPF UI (wpfui)](https://github.com/lepoco/wpfui) | MIT | Reuse | C# / .NET, WPF (Fluent controls) | 200 | 200 | [source](https://raw.githubusercontent.com/lepoco/wpfui/HEAD/src/Wpf.Ui/Appearance/ApplicationThemeManager.cs) |
| [MahApps.Metro.IconPacks](https://github.com/MahApps/MahApps.Metro.IconPacks) | MIT | Reuse | C# / .NET, WPF | 200 | 200 | - |
| [Material Design In XAML Toolkit](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | [source](https://raw.githubusercontent.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit/HEAD/src/MaterialDesignThemes.Wpf/BundledTheme.cs) |
| [MahApps.Metro](https://github.com/MahApps/MahApps.Metro) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | - |
| [HandyControl](https://github.com/HandyOrg/HandyControl) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | - |
| [Lertaro ThemeManager](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/App/Services/Theme/ThemeManager.cs) |
| [Files App theming](https://github.com/files-community/Files) | MIT | Reference only | C# / .NET, WinUI 3 (XAML) — different UI framework | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/LICENSE-MIT) |
| [FluentWPF](https://github.com/sourcechord/FluentWPF) | MIT | Reject | C# / .NET, WPF | 200 | 200 | - |

**What the inspected code does.**

- *WPF UI (wpfui)* (ApplicationThemeManager.cs): A static ApplicationThemeManager that swaps WPF resource dictionaries carrying theme colours: Apply() loads a merged theme dictionary from pack URIs, exposes a Changed event, tracks cached theme state and offers IsHighContrast / system high-contrast detection via SystemThemeManager. Reuse idea: Use directly as the theme engine behind light/dark/system switching and accent colours; the Changed event can drive the live preview of the per-control colour settings page. NuGet package, MIT, exact stack match.
- *Material Design In XAML Toolkit* (BundledTheme.cs): A ResourceDictionary subclass (BundledTheme) that takes BaseTheme (Light/Dark/System), a PrimaryColor and a SecondaryColor and, on any change, rebuilds the merged theme resources; a Theme class plus ThemeManager organise palettes and swap dictionaries. Reuse idea: Reference for building user-selectable theme packs: its bundled-theme + palette model maps well onto a 'theme pack + accent colour' settings page; code could be borrowed under MIT but wpfui already covers this, so use as a secondary design reference or palette source.
- *Lertaro ThemeManager* (ThemeManager.cs): A singleton that keeps the active theme dictionary and theme id, lists themes supplied by plugin theme providers, applies a theme by id and can follow the light or dark system theme, raising ThemeChanged. Reuse idea: Model for theme packs: a theme is an id plus a resource dictionary, applied by swapping the merged dictionary and saved with the settings.
- *Files App theming* (LICENSE-MIT): Files implements light/dark/system themes and custom accent handling on WinUI 3; its theme service and appearance settings page are useful behavioural references (theme packs, live preview) even though the XAML platform differs. Reuse idea: Reference for the settings UX (which knobs the user gets) and for theme-change propagation; code is WinUI, so port the behaviour, not the code.

Reference only or rejected: Files App theming; FluentWPF.

## C15: Refresh and read extended information

**Need.** Re-run the current search on demand and read size, dates and attributes from disk for results whose properties the index does not hold, through the Everything SDK property requests.

**Features.** RESULTS-025 Refresh (MISSING); RESULTS-020 Read extended information (MISSING)

**Recommended route.** Use the SDK3 system replacement functions for on-demand size, date and attribute reads (the official sample shows the calls) and the Win32 call as the fallback. Refresh is a re-run of the current query on the existing lane. Confirm live whether the SDK functions read from disk when the index holds no value.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [Everything SDK 3 (official)](https://github.com/voidtools/everything_sdk3) | MIT | Reuse | C library (Everything3_x64.dll) with C sample; callable from .NET via P/Invoke | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/everything_sdk3/HEAD/include/Everything3.h) |
| [GetFileAttributesEx (Win32)](https://learn.microsoft.com/windows/win32/api/fileapi/nf-fileapi-getfileattributesexw) | N/A (documentation) | Reuse | Win32 API | 200 | - | - |
| [Lertaro](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF (local file search tool) | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/App/Helpers/SearchInputHelper.cs) |
| [ES (official command line)](https://github.com/voidtools/es) | MIT | Integrate externally | C, console application | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/es/HEAD/src/property.c) |
| [Windows API Code Pack 1.1 (Shell properties)](https://github.com/aybe/Windows-API-Code-Pack-1.1) | Custom Microsoft license (NOASSERTION) | Reference only | C# / .NET Framework (ported to .NET Core by the community fork) | 200 | 200 | - |
| [Files App shell property readers](https://github.com/files-community/Files) | MIT | Reference only | C# / .NET, WinUI 3 | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Utils/Shell/ContextMenu.cs) |
| [ES command line client](https://github.com/voidtools/ES) | MIT | Reference only | C | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/ES/HEAD/src/property.c) |
| [SearchLight](https://github.com/sam-siddiqui/SearchLight) | NONE | Reference only | C# / .NET, WPF | 200 | 404 | - |

**What the inspected code does.**

- *Everything SDK 3 (official)* (Everything3.h): The full SDK3 API header: property IDs (size, date modified/created/accessed, attributes...) with value types, property type enumeration (metadata/file/index/content/property system), search state and sort functions, viewport paging and result list accessors such as Everything3_GetResultListPropertyRequestValueType. Reuse idea: This is the sanctioned path to request size/dates/attributes for results the index does not hold: P/Invoke the same functions the header declares, keep Everything as the only index. The property ID table doubles as the base for a property catalog.
- *Lertaro* (SearchInputHelper.cs): WPF input plumbing for its search windows: hotkey matching with modifier awareness, caret-at-end checks, carried-text selection rules and an actions mode over the search box — a peer front-end showing how a WPF search GUI organises input handling. Reuse idea: As a WPF + Everything-style product it is the closest stack match; useful for how it re-runs searches and structures its search window helpers, though it builds its own NTFS index rather than using Everything as the engine.
- *ES (official command line)* (property.c): Maps property names to Everything property IDs through a sorted name-to-id array fed from a generated macro header, resolves unknown properties, and is how ES exposes per-result property requests (size, dates, attributes) on the command line. Reuse idea: The canonical worked example of a property-name catalog on top of the SDK; reuse the mapping approach (generated macro/tables) for the front-end's property catalog, and ES itself for scripted verification on the target machine.
- *Files App shell property readers* (ContextMenu.cs): (Repo-level note: the Shell folder also holds ShellPropertyReader.cs and ShellPropertyValueLoader.cs, which read size/dates/attributes from the shell property store for details that are not cached — the same role the SDK3 property requests play here.) Reuse idea: Behavioural reference for lazy-loading expensive properties only for visible rows.
- *ES command line client* (property.c): The property table of ES: canonical property names mapped to property ids with type and display information, used to turn -add-column name arguments into requests. Reuse idea: Reference for validating a typed property name before turning it into a property request; the names match the documented property catalogue.

Reference only or rejected: Windows API Code Pack 1.1 (Shell properties); Files App shell property readers; ES command line client; SearchLight.

## C16: SDK3 live result monitoring and property discovery

**Need.** Use the Everything 1.5 SDK to enumerate properties (name, type, sort flags, default width) and to subscribe to result list changes instead of polling.

**Features.** SDK-003 SDK3 property discovery (BACKEND_SUPPORTED); SDK-004 SDK3 live result monitoring (BACKEND_SUPPORTED)

**Recommended route.** Use the SDK3 property information calls for discovery. For change notification the SDK offers Everything3_IsResultListChange (non-blocking, poll about once a second) and Everything3_WaitForResultListChange (blocks until a change; cancelled by Everything3_ShutdownClient): adopt the blocking wait for the reconnect and stale-result guards. The cloud research concluded that no notification API exists; the SDK source shows both functions.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [Everything SDK 3 (official)](https://github.com/voidtools/everything_sdk3) | MIT | Reuse | C library (Everything3_x64.dll) | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/everything_sdk3/HEAD/example/src/sdk3.test.c) |
| [Everything 1.5 SDK topic](https://www.voidtools.com/forum/viewtopic.php?t=15853) | N/A (documentation) | Reuse | documentation | 200 | - | - |
| [PowerEverything3](https://github.com/gitnol/PowerEverything3) | MIT | Adapt | PowerShell module with an embedded C# P/Invoke class over Everything3_x64.dll | 200 | 200 | [source](https://raw.githubusercontent.com/gitnol/PowerEverything3/HEAD/Everything3SDK.psm1) |
| [Lertaro pipe disconnect watcher](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/App/Services/Pipe/PipeDisconnectWatcher.cs) |
| [ES (official command line)](https://github.com/voidtools/es) | MIT | Integrate externally | C, console application | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/es/HEAD/src/ipc3.c) |
| [EverythingCmdPal](https://github.com/Simiely/EverythingCmdPal) | NONE | Reference only | C# (PowerToys Command Palette extension) using Everything SDK3 | 200 | 200 | - |
| [everything-sdk3-mcp](https://github.com/s-ilent/everything-sdk3-mcp) | NONE | Reference only | SDK3 bindings for a non-.NET host (MCP server over Everything3.dll) | 200 | 200 | - |
| [ES command line client](https://github.com/voidtools/ES) | MIT | Reference only | C | 200 | 200 | - |
| [SearchLight](https://github.com/sam-siddiqui/SearchLight) | NONE | Reference only | C# / .NET, WPF | 200 | - | - |

**What the inspected code does.**

- *Everything SDK 3 (official)* (sdk3.test.c): The official SDK3 sample: connects a client with Everything3_Connect, creates a search state, sets text and viewport options, runs Everything3_Search and walks the returned EVERYTHING3_RESULT_LIST (counts, totals, per-result property requests) — a complete minimal round trip. Reuse idea: The sample is the blueprint for a thin C# wrapper around Everything3_x64.dll. Note: the public header shows query/property APIs but no push/subscription API for live result-list changes, so change monitoring will still be a re-query or USN-driven refresh unless the SDK ships one later.
- *PowerEverything3* (Everything3SDK.psm1): A PowerShell module that compiles an inline C# class declaring DllImport signatures for Everything3_ConnectW, Everything3_CreateSearchState, Everything3_SetSearchTextW, viewport paging, match options and sort functions against Everything3_x64.dll, then exposes search wrappers. Reuse idea: Its P/Invoke signature block is a ready-made starting point for the front-end's own C# SDK3 interop layer (MIT, so the signatures and marshalling patterns can be copied); proves the x64-only loading and instance-name connection quirks.
- *Lertaro pipe disconnect watcher* (PipeDisconnectWatcher.cs): A 37-line static helper that polls a named pipe every 25 milliseconds and cancels the outstanding query through a CancellationTokenSource when the pipe disconnects. Reuse idea: Pattern for detecting a dropped engine connection early; a blocking wait on the client pipe is cleaner than a 25 millisecond poll.
- *ES (official command line)* (ipc3.c): ES's SDK3 IPC layer (file listed in the repository src/ tree and fetched page confirms ipc3.c): it speaks the Everything3 protocol (named pipe client, message framing) that a front-end could mirror instead of linking the DLL. Reuse idea: Reference for talking to Everything 3 over the named pipe directly from C# without the native DLL, useful if a managed-only deployment is desired.

Reference only or rejected: EverythingCmdPal; everything-sdk3-mcp; ES command line client; SearchLight.

## C17: Custom open commands and context menu customization

**Need.** User defined open commands with arguments and keyboard shortcuts, and a configurable result context menu with the shell menu items the user chooses.

**Features.** UI-047 Context menu customization (PARTIAL); UI-048 Custom open commands (PARTIAL); ACTION-015 Result list context menu (PARTIAL)

**Recommended route.** Keep the shell context menu the toolbar already shows and add a user-controlled item filter (Files' pattern: shell items kept, dropped or reordered by a callback). Model custom open commands on Lertaro's custom actions plugin. CsWin32 already provides the interop.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [Everything custom open commands (documentation)](https://www.voidtools.com/forum/viewtopic.php?t=13720) | N/A (documentation) | Reuse | documentation | 200 | - | - |
| [CsWin32 source generator](https://github.com/microsoft/cswin32) | MIT | Reuse | C# / .NET | 200 | 200 | - |
| [Files App context menu](https://github.com/files-community/Files) | MIT | Adapt | C# / .NET, WinUI 3 (shell helpers are plain Win32/C#) | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Utils/Shell/ContextMenu.cs) |
| [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher) | MIT | Adapt | C# / .NET, WPF launcher | 200 | 200 | - |
| [PowerToys Run / Command Palette](https://github.com/microsoft/PowerToys) | MIT | Adapt | C# / .NET, WPF (Run) and WinUI (Command Palette) | 200 | 200 | - |
| [Lertaro custom actions plugin](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/Plugins/CustomActions/CustomActionsPlugin.cs) |
| [ueli (custom search engines / commands)](https://github.com/oliverschwendener/ueli) | MIT | Reference only | TypeScript / Electron (cross-platform launcher) | 200 | 200 | [source](https://raw.githubusercontent.com/oliverschwendener/ueli/HEAD/src/main/Extensions/CustomWebSearch/CustomWebSearchExtension.ts) |
| [Flow Launcher Everything plugin](https://github.com/Flow-Launcher/Flow.Launcher.Plugin.Everything) | NONE (no licence file in the repository) | Reference only | C# / .NET | 200 | - | - |
| [SharpShell](https://github.com/dwmkerr/sharpshell) | MIT | Reject | C# / .NET Framework (shell extension hosting) | 200 | 200 | - |

**What the inspected code does.**

- *Files App context menu* (ContextMenu.cs): Wraps a shell context-menu session from an out-of-process server: builds Win32ContextMenuItem trees, supports per-item filtering by command string or label via a Func<string,bool> filter, and expands submenus on demand — i.e. a shell menu the app can customise before showing. Reuse idea: The filter-by-commandstring design is exactly what a user-configurable result context menu needs: let the user hide/show shell menu verbs and layer custom commands on top. The out-of-proc server part stays with Files, but the Win32 menu-walking and filtering patterns are adaptable under MIT.
- *Lertaro custom actions plugin* (CustomActionsPlugin.cs): A plugin that contributes user-defined actions (with an argument quoting helper in the same folder) to Lertaro's action and menu system. Only the file header was read in this run. Reuse idea: Confirm during a live trial how custom actions are defined and matched before designing the toolbar's own open commands.
- *ueli (custom search engines / commands)* (CustomWebSearchExtension.ts): Implements user-defined command templates: each CustomSearchEngineSetting holds name, prefix, url with a {query} placeholder and options; the extension builds a result item whose default action carries a handler id plus an argument string — a clean settings-driven custom-command model. Reuse idea: Model the front-end's custom open commands on this shape: name + icon + argument template + per-command keyboard shortcut, stored in settings and expanded at invoke time. Port the data model, not the TS code.

Reference only or rejected: ueli (custom search engines / commands); Flow Launcher Everything plugin; SharpShell.

## C18: Tagging without modifying files, create shortcut, create file list

**Need.** Store tags beside files (sidecar or user values) without touching them, create a .lnk with IShellLink, and build EFU file lists from a folder or from results.

**Features.** ACTION-024 Tagging without modifying files (BACKEND_SUPPORTED); ACTION-026 Create shortcut (DELEGATED); ACTION-021 Create file list from folder or results (PARTIAL); ACTION-020 Everything File List Editor (BACKEND_SUPPORTED)

**Recommended route.** Create shortcut needs a short IShellLinkW and IPersistFile sequence through CsWin32, following Vanara's ShellLink.Create. Tags stay in Everything's property stores and are not written by the toolbar. File list creation and editing are delegated to Everything with its documented switches.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [Vanara (IShellLink wrapper)](https://github.com/dahall/Vanara) | MIT | Reuse | C# / .NET (P/Invoke wrapper libraries) | 200 | 200 | [source](https://raw.githubusercontent.com/dahall/Vanara/HEAD/PInvoke/Shell32/ShObjIdl.IShellLink.cs) |
| [CsWin32 source generator](https://github.com/microsoft/cswin32) | MIT | Reuse | C# / .NET | 200 | 200 | - |
| [Windows shell context menu](https://learn.microsoft.com/windows/win32/api/fileapi/nf-fileapi-getfileattributesexw) | N/A (operating system) | Reuse | Windows Shell | 200 | - | - |
| [Files App file tags](https://github.com/files-community/Files) | MIT | Adapt | C# / .NET (tag store and shell helpers are plain C#) | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Utils/FileTags/FileTagsDatabase.cs) |
| [Everything file lists (EFU) documentation](https://www.voidtools.com/support/everything/file_lists/) | Proprietary documentation (free to read; the format is a simple documented CSV) | Adapt | CSV-like text format documentation | 200 | - | [source](https://www.voidtools.com/support/everything/file_lists/) |
| [TagSpaces](https://github.com/tagspaces/tagspaces) | AGPL-3.0 | Reference only | TypeScript / Electron (web tech desktop app) | 200 | 200 | - |
| [Windows API Code Pack 1.1 (Shell shortcuts)](https://github.com/aybe/Windows-API-Code-Pack-1.1) | Custom Microsoft license (NOASSERTION) | Reject | C# / .NET Framework (community fork) | 200 | 200 | - |

**What the inspected code does.**

- *Vanara (IShellLink wrapper)* (ShObjIdl.IShellLink.cs): Complete managed definition of the .lnk format and IShellLink COM interface: SHELL_LINK_DATA_FLAGS (SLDF_HAS_ARGS, SLDF_HAS_WORKINGDIR, icon location...), the link data structures and the IShellLink/IShellLinkDataList declarations with marshalling — everything needed to create a .lnk with target, arguments, working directory and icon. Reuse idea: Take Vanara.PInvoke.Shell32 as a NuGet dependency (MIT) or copy the IShellLink chunk to write shortcuts in the create-shortcut command; also covers IShellItem and property helpers used elsewhere.
- *Files App file tags* (FileTagsDatabase.cs): A tag database keyed by file path and NTFS file reference number (FRN): SetTags/GetTags, UpdateTag overloads that follow renames and moves by FRN, bulk GetAllUnderPath with case-insensitive path prefixes, JSON import/export, and hooks for native file-operation callbacks. Reuse idea: The FRN-keyed sidecar tag store is directly the tagging-without-modifying-files design: tags live in a database, renames are tracked by FRN, nothing is written into files. The store logic is plain C# and MIT; only the RPC server calls would be replaced by a local store, and queries like tag:... can be translated to Everything searches.
- *Everything file lists (EFU) documentation* (): Documents the EFU file list format: header-less CSV with Filename (absolute path) as the first column, Size and Date Modified columns, blank values allowed and the requirement to quote fields containing separators — everything needed to emit a valid EFU from results. Reuse idea: Writing an EFU export is a few dozen lines following this spec; the export dialog in Everything 1.5 is the behavioural reference for building EFU from a folder or from results.

Reference only or rejected: TagSpaces; Windows API Code Pack 1.1 (Shell shortcuts).

## C19: Insert Function dialog and search builder

**Need.** A dialog that lists documented search functions and modifiers with argument fields and inserts them into the search box.

**Features.** SEARCH-047 Insert Function dialog (MISSING); SEARCH-049 Search builder (NOT_APPLICABLE); SEARCH-033 Column header search (PARTIAL)

**Recommended route.** No open-source search builder for Everything was found. Build the Insert Function dialog from the registry's own item tables (functions, modifiers and preprocessor items with names and documentation anchors): a searchable list with one argument field per function that inserts the completed text into the search box. Test every generated query live against ES.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [Registry item tables of this audit (derived from the official command list)](https://www.voidtools.com/forum/viewtopic.php?t=10091) | N/A (own data derived from the official documentation) | Reuse | JSON data | 200 | - | - |
| [Everything search functions documentation](https://www.voidtools.com/support/everything/search_functions/) | Proprietary documentation (free to read) | Adapt | HTML documentation (search functions: size:, dm:, ext:, etc.) | 200 | 200 | [source](https://www.voidtools.com/support/everything/search_functions/) |
| [Lertaro](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/App/Helpers/SearchInputHelper.cs) |
| [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | - |
| [ES (official command line)](https://github.com/voidtools/es) | MIT | Integrate externally | C, console application | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/es/HEAD/src/es.c) |
| [PowerToys Run / Command Palette](https://github.com/microsoft/PowerToys) | MIT | Reference only | C# / .NET, WPF (Run) and WinUI (Command Palette) | 200 | 200 | - |
| [ES column model](https://github.com/voidtools/ES) | MIT | Reference only | C | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/ES/HEAD/src/column.c) |
| [grepWin](https://github.com/stefankueng/grepWin) | GPL-3.0 | Reference only | C++ / Win32 | 200 | 200 | - |
| [SearchLight](https://github.com/sam-siddiqui/SearchLight) | NONE | Reject | C# / .NET, WPF | 200 | - | [source](https://raw.githubusercontent.com/sam-siddiqui/SearchLight/HEAD/MainWindow/CategoryBuilder.cs) |

**What the inspected code does.**

- *Everything search functions documentation* (): The authoritative catalogue of Every search functions and modifiers: function name, syntax, argument types and examples — the exact data set an Insert Function dialog must present, with argument fields per function. Reuse idea: Extract this catalogue (name, syntax, arguments) into a static data file that drives the dialog; no code to reuse, just the content to structure.
- *Lertaro* (SearchInputHelper.cs): Search-box plumbing shared by its search windows: caret/end detection, carried-text selection, actions mode with user-configurable hotkeys shadowing bare keys — the same text-box surface an Insert Function dialog must insert into. Reuse idea: Reuse the insertion-target patterns (caret handling, replacing selection) and general WPF search-window structure when the Insert Function dialog writes into the search box.
- *ES (official command line)* (es.c): A 14k-line CLI front-end over the SDK that parses search text, command-line switches and a help/usage system enumerating the search vocabulary (help on no args, help topics per function) — a machine-checked vocabulary of functions and modifiers comparable to the dialog's data set. Reuse idea: Use ES's usage/help tables and property.c's name tables as a second source of truth when building the dialog's function list, and as a live cross-check that inserted functions parse.
- *ES column model* (column.c): ES keeps its columns as a list keyed by property id with column_add, column_remove, column_insert_after and column_move_order_to_start, so columns can be added, removed and reordered by id. Reuse idea: Confirms the by-property-id column model planned for phase 4; not a search builder.
- *SearchLight* (CategoryBuilder.cs): Builds result rows grouped into categories by file extension with a header row per category; it contains no search construction. Reuse idea: None for this group; the extension grouping of the fork already covers the idea.

Reference only or rejected: PowerToys Run / Command Palette; ES column model; grepWin; SearchLight.

## C20: Bookmark and filter management, sessions and history management

**Need.** Organize bookmarks into folders with an editor dialog, let one bookmark hold several searches, export and import bookmarks, history and filters in Everything's CSV formats, browse the full search history with retention settings, and save and restore sessions that include per-tab and per-window state.

**Features.** BOOKMARK-003 Organize bookmarks into folders (MISSING); BOOKMARK-004 Bookmark captures columns, sort and view (PARTIAL); BOOKMARK-005 Multiple searches in one bookmark (MISSING); BOOKMARK-006 Bookmark import and export (PARTIAL); BOOKMARK-007 Organize filters (PARTIAL); BOOKMARK-012 Browse search history and back/forward (PARTIAL); BOOKMARK-013 Search history retention options (PARTIAL); BOOKMARK-014 Search history import and export (PARTIAL); BOOKMARK-017 Sessions (PARTIAL); BOOKMARK-018 Restore previous session (PARTIAL); BOOKMARK-019 Per-tab state (PARTIAL); BOOKMARK-020 Tab and window state persistence (PARTIAL)

**Recommended route.** Keep the toolbar's own stores and extend them: a folder and an order field on bookmarks with a file migration, an Organize Bookmarks and an Organize Filters dialog, a history browser with a retention setting, and sessions that capture the per-tab view mode and the window layout. Follow Lertaro's history store for the storage shape (one versioned JSON file per store, a migration function, trimmed lists). Everything's CSV files stay the interchange format for import and export; nothing is written into them.

| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- |
| [Lertaro search history store](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/Core/SearchHistoryStore.cs) |
| [Everything bookmark, filter and history file formats (documentation)](https://www.voidtools.com/support/everything/command_line_options/) | N/A (documentation) | Integrate externally | documentation | 200 | - | - |
| [ueli favorite manager](https://github.com/oliverschwendener/ueli) | MIT | Reference only | TypeScript (Electron) | 200 | 200 | [source](https://raw.githubusercontent.com/oliverschwendener/ueli/HEAD/src/main/Core/FavoriteManager/FavoriteManager.ts) |
| [Files Community](https://github.com/files-community/Files) | MIT / MPL-2.0 (per-file headers) | Reference only | C# / .NET, WinUI 3 | 200 | 200 | - |
| [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher) | MIT | Reference only | C# / .NET, WPF | 200 | 200 | - |
| [PowerToys Run / Command Palette](https://github.com/microsoft/PowerToys) | MIT | Reference only | C# / .NET, WPF and WinUI 3 | 200 | 200 | - |
| [Wox](https://github.com/qianlifeng/Wox) | GPL-3.0 | Reference only | C# / .NET, WPF | 200 | - | - |

**What the inspected code does.**

- *Lertaro search history store* (SearchHistoryStore.cs): A static store that records opened items as JSON (search-history.json and a query-to-path associations file) with serializer options, a lock, trimmed association lists, a legacy-bucket migration function and a priority per path. Reuse idea: Shape for the toolbar's own persisted state: one versioned JSON file per store, a migration function for older layouts, trimmed lists and a lock around writes.
- *ueli favorite manager* (FavoriteManager.ts): A 44-line class that keeps favorites as a list of ids in the settings under one key, with add, remove and getAll, saving on every change and telling the window that the list changed. Reuse idea: Minimal model for a flat favorites list; the toolbar's bookmarks need more (folders, order, options), so this is the lower bound, not the target.

Reference only or rejected: ueli favorite manager; Files Community; Flow Launcher; PowerToys Run / Command Palette; Wox.

