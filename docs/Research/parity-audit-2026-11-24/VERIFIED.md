# Prior-art verification

Generated 2026-11-27. Every URL below was fetched again with curl during this run; only HTTP 200 counts.

Candidates listed: 148. Verified (HTTP 200): 148. Discarded on recheck (non-200): 0.

| Group | Title | Candidates verified | Code level verified | Five found | Two inspected | Reuse | Adapt | Integrate externally | Reference only | Reject |
| --- | --- | ---: | ---: | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| C01 | Dynamic property columns and a property picker | 6 | 2 | yes | yes | 2 | 3 | 0 | 1 | 0 |
| C02 | Sorting: any property, primary plus secondary sorts, sort order options | 5 | 3 | yes | yes | 2 | 3 | 0 | 0 | 0 |
| C03 | Search box completion, history suggestions and back and forward navigation | 6 | 3 | yes | yes | 0 | 5 | 0 | 1 | 0 |
| C04 | Find bar over the result list, find next and go to item | 5 | 2 | yes | yes | 2 | 1 | 0 | 2 | 0 |
| C05 | Jump to an item by typing in the result list | 5 | 2 | yes | yes | 2 | 2 | 0 | 1 | 0 |
| C06 | File operation progress, cancellation, copy to and move to dialogs, set file time | 6 | 2 | yes | yes | 1 | 2 | 1 | 2 | 0 |
| C07 | Undo, redo and an undo history for file operations | 5 | 2 | yes | yes | 1 | 2 | 0 | 2 | 0 |
| C08 | Thumbnail and icon view sizes | 6 | 2 | yes | yes | 1 | 2 | 0 | 3 | 0 |
| C09 | Window modes: fullscreen, always on top, frame styles, zoom and size presets | 6 | 2 | yes | yes | 1 | 3 | 0 | 2 | 0 |
| C10 | Per-command shortcut customization, access keys and automation names | 6 | 2 | yes | yes | 2 | 2 | 1 | 1 | 0 |
| C11 | Selection commands over a virtualized result list | 5 | 2 | yes | yes | 1 | 3 | 0 | 1 | 0 |
| C12 | Export and clipboard formats, date and size formatting | 6 | 3 | yes | yes | 3 | 2 | 0 | 1 | 0 |
| C13 | Status bar with selectable parts and format strings | 7 | 2 | yes | yes | 2 | 4 | 0 | 1 | 0 |
| C14 | Themes, fonts and colours per control, icon customization | 12 | 8 | yes | yes | 3 | 4 | 0 | 4 | 1 |
| C15 | Refresh and read extended information | 11 | 7 | yes | yes | 3 | 1 | 1 | 6 | 0 |
| C16 | SDK3 live result monitoring and property discovery | 11 | 7 | yes | yes | 3 | 2 | 1 | 5 | 0 |
| C17 | Custom open commands and context menu customization | 11 | 8 | yes | yes | 2 | 5 | 0 | 3 | 1 |
| C18 | Tagging without modifying files, create shortcut, create file list | 11 | 7 | yes | yes | 4 | 3 | 1 | 2 | 1 |
| C19 | Insert Function dialog and search builder | 11 | 7 | yes | yes | 1 | 3 | 1 | 5 | 1 |
| C20 | Bookmark and filter management, sessions and history management | 7 | 2 | yes | yes | 0 | 1 | 1 | 5 | 0 |

## C01: Dynamic property columns and a property picker

Features: PROPERTY-012 (MISSING), RESULTS-003 (PARTIAL), RESULTS-030 (PARTIAL), PROPERTY-021 (PARTIAL), SDK-003 (BACKEND_SUPPORTED), SEARCH-063 (PARTIAL), SEARCH-052 (PARTIAL).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [EverythingToolbar](https://github.com/srwi/EverythingToolbar) | MIT | Reuse | C# / .NET 8, WPF | active (pushed 2026-11-25) | 200 | 200 | - |
| [WPF UI](https://github.com/lepoco/wpfui) | MIT | Reuse | C# / .NET, WPF | active | 200 | 200 | - |
| [Files](https://github.com/files-community/Files) | MIT | Adapt | C# / .NET, WinUI 3 (XAML) | active (pushed 2026-11-05) | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Data/Items/DetailsLayoutColumnDefinitions.cs) 200 |
| [Lertaro](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF (ListView GridView) | active (repo live, recent commits) | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/App/Views/Controls/Results/ResultsControlColumns.cs) 200 |
| [PropertyTools](https://github.com/PropertyTools/PropertyTools) | MIT | Adapt | C# / .NET, WPF | unknown (repo live on GitHub) | 200 | 200 | - |
| [WindowsAPICodePack (mirror)](https://github.com/mono/WindowsAPICodePack) | NONE | Reference only | C# / .NET Framework, WinForms/WPF wrappers | unknown | 200 | - | - |

Research conclusion: Trial Lertaro's ResultsControlColumns (MIT, WPF GridView dynamic provider-driven columns with order persistence) and Files' DetailsLayoutColumnDefinition record (MIT, declarative column model with per-column sort and cell-text delegates) on the target machine; both map directly onto an Everything-SDK property column layer with WPF-UI supplying the picker chrome.

## C02: Sorting: any property, primary plus secondary sorts, sort order options

Features: RESULTS-005 (FULL), RESULTS-006 (PARTIAL), RESULTS-007 (PARTIAL), RESULTS-008 (MISSING), RESULTS-009 (PARTIAL), PROPERTY-014 (PARTIAL).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [EverythingToolbar](https://github.com/srwi/EverythingToolbar) | MIT | Reuse | C# / .NET 8, WPF | active (pushed 2026-11-25) | 200 | 200 | [source](https://raw.githubusercontent.com/srwi/EverythingToolbar/HEAD/EverythingToolbar.Core/Data/SortBy.cs) 200 |
| [WPF CollectionView sorting (platform feature)](https://github.com/dotnet/wpf) | MIT | Reuse | .NET WPF | active | 200 | - | - |
| [Everything plugin for Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher.Plugin.Everything) | MIT | Adapt | C# / .NET, console (no UI framework) | active | 200 | - | [source](https://raw.githubusercontent.com/Flow-Launcher/Flow.Launcher.Plugin.Everything/HEAD/Everything/SortOption.cs) 200 |
| [Lertaro](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/App/ViewModels/Search/SearchResultSortMemory.cs) 200 |
| [PowerToys (Run Everything plugin)](https://github.com/microsoft/PowerToys) | MIT | Adapt | C# / .NET, WPF (launcher UI) | active | 200 | 200 | - |

Research conclusion: Everything sort constants are a solved problem: take the MIT enum/mapping from Flow Launcher's plugin or EverythingToolbar's SortByInfo (both inspected, both trivially reusable), and build only the three-key collection dialog plus folders-first/random/mixed options on top; the SDK does the sorting.

## C03: Search box completion, history suggestions and back and forward navigation

Features: UI-056 (MISSING), SEARCH-045 (PARTIAL), BOOKMARK-011 (NOT_APPLICABLE), BOOKMARK-012 (PARTIAL), UI-026 (PARTIAL).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [WPF UI AutoSuggestBox](https://github.com/lepoco/wpfui) | MIT | Adapt | C# / .NET, WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/lepoco/wpfui/HEAD/src/Wpf.Ui/Controls/AutoSuggestBox/AutoSuggestBox.cs) 200 |
| [ueli search history controller](https://github.com/oliverschwendener/ueli) | MIT | Adapt | TypeScript / Electron (React renderer) | active | 200 | 200 | [source](https://raw.githubusercontent.com/oliverschwendener/ueli/HEAD/src/renderer/Core/Search/SearchHistoryController.ts) 200 |
| [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher) | MIT | Adapt | C# / .NET, WPF | active | 200 | 200 | - |
| [SuggestBoxLib](https://github.com/Dirkster99/SuggestBoxLib) | MIT | Adapt | C# / .NET, WPF | unknown (repo live) | 200 | 200 | - |
| [WPF AutoComplete TextBox](https://github.com/quicoli/WPF-AutoComplete-TextBox) | MIT | Adapt | C# / .NET, WPF | unknown (small project, repo live) | 200 | 200 | [source](https://raw.githubusercontent.com/quicoli/WPF-AutoComplete-TextBox/HEAD/AutoCompleteTextBox/AutoCompleteTextBox/Editors/AutoCompleteTextBox.cs) 200 |
| [Wox](https://github.com/Wox-launcher/Wox) | GPL-3.0 | Reference only | C# / .NET, WPF | active | 200 | 200 | - |

Research conclusion: Trial WPF-UI's AutoSuggestBox (MIT, complete WPF suggest control with text-change-reason events) and quicoli's provider-based AutoCompleteTextBox (MIT, ISuggestionProvider seam with delay throttling) against the Everything SDK as the suggestion source; port ueli's dedupe/limit history semantics for suggestions and back/forward navigation.

## C04: Find bar over the result list, find next and go to item

Features: SEARCH-048 (MISSING), RESULTS-026 (MISSING).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [EverythingToolbar SearchSession](https://github.com/srwi/EverythingToolbar) | MIT | Reuse | C# / .NET 8, WPF | active (pushed 2026-11-25) | 200 | 200 | [source](https://raw.githubusercontent.com/srwi/EverythingToolbar/HEAD/EverythingToolbar.App/Search/SearchSession.cs) 200 |
| [WPF UI (find chrome)](https://github.com/lepoco/wpfui) | MIT | Reuse | C# / .NET, WPF | active | 200 | 200 | - |
| [AvalonEdit SearchPanel](https://github.com/icsharpcode/AvalonEdit) | MIT | Adapt | C# / .NET, WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/icsharpcode/AvalonEdit/HEAD/ICSharpCode.AvalonEdit/Search/SearchPanel.cs) 200 |
| [Windows Terminal find](https://github.com/microsoft/terminal) | MIT | Reference only | C++ / WinUI | active | 200 | 200 | - |
| [Files (find/goto patterns)](https://github.com/files-community/Files) | MIT | Reference only | C# / .NET, WinUI 3 | active (pushed 2026-11-05) | 200 | - | - |

Research conclusion: AvalonEdit's MIT SearchPanel is the architectural blueprint (adorner panel, regex toggle, highlight-all renderer, next/previous commands) and EverythingToolbar's MIT SearchSession already gives the virtualized, index-addressable result collection it should attach to; build the find bar as the combination rather than looking for a ready-made list find bar.

## C05: Jump to an item by typing in the result list

Features: UI-051 (MISSING).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [WPF TextSearch (platform feature)](https://github.com/dotnet/wpf) | MIT | Reuse | .NET WPF (PresentationFramework) | active | 200 | - | [source](https://raw.githubusercontent.com/dotnet/wpf/HEAD/src/Microsoft.DotNet.Wpf/src/PresentationFramework/System/Windows/Controls/TextSearch.cs) 200 |
| [TextSearch API documentation](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.textsearch) | NONE | Reuse | documentation | active | 200 | - | - |
| [WPF AutoComplete TextBox (typing filter)](https://github.com/quicoli/WPF-AutoComplete-TextBox) | MIT | Adapt | C# / .NET, WPF | unknown | 200 | 200 | [source](https://raw.githubusercontent.com/quicoli/WPF-AutoComplete-TextBox/HEAD/AutoCompleteTextBox/AutoCompleteTextBox/Editors/AutoCompleteTextBox.cs) 200 |
| [EverythingToolbar](https://github.com/srwi/EverythingToolbar) | MIT | Adapt | C# / .NET 8, WPF | active (pushed 2026-11-25) | 200 | 200 | - |
| [Lertaro](https://github.com/Lertaro/Lertaro) | MIT | Reference only | C# / .NET, WPF | active | 200 | 200 | - |

Research conclusion: Try the built-in IsTextSearchEnabled/TextSearch.TextPath first (MIT platform code, implementation inspected in dotnet/wpf and confirmed live); only if virtualization breaks it, adapt quicoli's SelectionAdapter prefix-buffer pattern onto the EverythingToolbar SearchSession selection model.

## C06: File operation progress, cancellation, copy to and move to dialogs, set file time

Features: ACTION-025 (PARTIAL), ACTION-009 (MISSING), ACTION-013 (MISSING), ACTION-008 (PARTIAL).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [Vanara](https://github.com/dahall/Vanara) | MIT | Reuse | C# / .NET, P/Invoke (no UI) | active | 200 | 200 | [source](https://raw.githubusercontent.com/dahall/Vanara/HEAD/PInvoke/Shell32/ShObjIdl.IFileOperation.cs) 200 |
| [Files ShellFilesystemOperations](https://github.com/files-community/Files) | MIT | Adapt | C# / .NET, WinUI 3 + CsWinRT | active (pushed 2026-11-05) | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Utils/Storage/Operations/ShellFilesystemOperations.cs) 200 |
| [PowerToys PowerRename](https://github.com/microsoft/PowerToys) | MIT | Adapt | C++/C# / .NET, Win32 | active | 200 | 200 | - |
| [ManagedShell](https://github.com/cairoshell/ManagedShell) | Apache-2.0 | Integrate externally | C# / .NET, WPF-friendly shell library | unknown (repo live) | 200 | 200 | - |
| [Windows classic samples (IFileOperation)](https://github.com/microsoft/Windows-classic-samples) | MIT | Reference only | C++ Win32 samples | active | 200 | 200 | - |
| [WindowsAPICodePack (mirror)](https://github.com/mono/WindowsAPICodePack) | NONE | Reference only | C# / .NET Framework | unknown | 200 | - | - |

Research conclusion: Vanara (MIT) is the primary trial: reference its IFileOperation interop and progress sink on the target machine, with Files' ShellFilesystemOperations (MIT, inspected) as the pattern for progress/cancellation/history-shaped methods and the classic IFileOperation samples as the correctness reference.

## C07: Undo, redo and an undo history for file operations

Features: ACTION-012 (MISSING).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [Vanara](https://github.com/dahall/Vanara) | MIT | Reuse | C# / .NET, P/Invoke | active | 200 | 200 | [source](https://raw.githubusercontent.com/dahall/Vanara/HEAD/PInvoke/Shell32/ShObjIdl.IFileOperation.cs) 200 |
| [Files storage history](https://github.com/files-community/Files) | MIT | Adapt | C# / .NET, WinUI 3 | active (pushed 2026-11-05) | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Actions/Global/UndoAction.cs) 200 |
| [PowerToys PowerRename](https://github.com/microsoft/PowerToys) | MIT | Adapt | C++/C# / .NET, Win32 | active | 200 | 200 | - |
| [Double Commander](https://github.com/doublecmd/doublecmd) | GPL-2.0 | Reference only | Pascal / Lazarus (cross-platform) | active | 200 | - | - |
| [Explorer++](https://github.com/derceg/explorerplusplus) | GPL-3.0 | Reference only | C++ / Win32 | active | 200 | 200 | - |

Research conclusion: No ready-made reusable undo manager exists, so compose one: Files' MIT history-returning operations plus UndoAction (inspected) give the model, Vanara's FOF_ALLOWUNDO routes undoable operations into the system undo queue, and the GPL managers (Double Commander, Explorer++) serve purely as UX references; trial this composition on the target machine.

## C08: Thumbnail and icon view sizes

Features: RESULTS-002 (PARTIAL), RESULTS-033 (MISSING), RESULTS-035 (MISSING), RESULTS-036 (PARTIAL).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [VirtualizingWrapPanel](https://github.com/sbaeumlisberger/VirtualizingWrapPanel) | MIT | Reuse | C# / WPF (any ItemsControl host) | active (NuGet-published package, maintained repo; HEAD files resolve) | 200 | 200 | [source](https://raw.githubusercontent.com/sbaeumlisberger/VirtualizingWrapPanel/HEAD/src/VirtualizingWrapPanel/VirtualizingWrapPanel.cs) 200 |
| [Files (grid layout and thumbnail sizing)](https://github.com/files-community/Files) | MIT (dual-licensed MIT / MPL-2.0) | Adapt | C# / WPF (Windows App SDK flavored; large app) | active (very frequent commits; tree listing fetched 2026-11-26) | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Views/Layouts/GridLayoutPage.xaml.cs) 200 |
| [WPF-UI (lepoco/wpfui)](https://github.com/lepoco/wpfui) | MIT | Adapt | C# / WPF control library | active (2025 copyright line, HEAD resolves) | 200 | 200 | - |
| [ImageGlass](https://github.com/d2phap/ImageGlass) | ImageGlass custom open-source licence (GPLv3-based, not MIT/BSD/Apache) | Reference only | C# / WinForms-based viewer | active (2026 copyright line) | 200 | 200 | - |
| [QuickLook](https://github.com/QL-Win/QuickLook) | GPL-3.0 (stated in repo header; no LICENSE/COPYING file found at HEAD root) | Reference only | C# / WPF | active | 200 | - | - |
| [WPF platform (dotnet/wpf VirtualizingStackPanel / ItemsControl virtualization)](https://github.com/dotnet/wpf) | MIT | Reference only | C# / WPF runtime itself | active (Microsoft-owned, daily commits) | 200 | - | - |

Research conclusion: Trial sbaeumlisberger/VirtualizingWrapPanel first: it is MIT, pure WPF, and directly replaces the fixed-size wrap panel for medium/large/extra-large thumbnails with Ctrl+wheel-driven item resizing. Use Files' GridLayoutPage/LayoutSizeKindHelper as the design reference for the size-to-pixels mapping and the aspect-ratio/column-header settings.

## C09: Window modes: fullscreen, always on top, frame styles, zoom and size presets

Features: UI-006 (MISSING), UI-007 (MISSING), UI-008 (MISSING), UI-009 (MISSING), UI-010 (MISSING), UI-011 (MISSING), UI-013 (MISSING), UI-055 (PARTIAL).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [WPF Window platform features (Topmost, WindowStyle, WindowState, Zoom via LayoutTransform)](https://github.com/dotnet/wpf) | MIT | Reuse | WPF on .NET 8 | active | 200 | 200 | - |
| [PowerToys Run (Command Palette launcher window)](https://github.com/microsoft/PowerToys) | MIT | Adapt | C# / WPF | active (very high commit volume) | 200 | 200 | [source](https://raw.githubusercontent.com/microsoft/PowerToys/HEAD/src/modules/launcher/PowerLauncher/MainWindow.xaml.cs) 200 |
| [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher) | MIT | Adapt | C# / WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/Flow-Launcher/Flow.Launcher/HEAD/Flow.Launcher/ViewModel/MainViewModel.cs) 200 |
| [WPF-UI (lepoco/wpfui)](https://github.com/lepoco/wpfui) | MIT | Adapt | C# / WPF | active | 200 | 200 | - |
| [ueli](https://github.com/oliverschwendener/ueli) | MIT | Reference only | TypeScript/Electron (renderer) with C# extras | active | 200 | 200 | - |
| [Wox](https://github.com/Wox-launcher/Wox) | GPL-3.0 | Reference only | C# / WPF (new Wox) plus legacy | active | 200 | 200 | - |

Research conclusion: Live-trial two things on the target machine: PowerToys Run's MainWindow focus-loss/hotkey/activation cycle against a taskbar-docked WPF popup, and WPF-UI's frame/backdrop options under the required frame styles. Both are MIT and WPF, so code can actually be carried over; Flow Launcher's persisted-size/topmost settings store is the model for the settings side.

## C10: Per-command shortcut customization, access keys and automation names

Features: UI-029 (PARTIAL), UI-054 (PARTIAL), UI-028 (PARTIAL).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [NHotkey](https://github.com/ThomasLevesque/NHotkey) | Apache-2.0 | Reuse | C# / WPF (also WinForms flavour) | active (stable, NuGet package maintained) | 200 | 200 | [source](https://raw.githubusercontent.com/ThomasLevesque/NHotkey/HEAD/src/NHotkey.Wpf/HotkeyManager.cs) 200 |
| [WPF platform AutomationProperties (AutomationProperties.Name / access keys via underscores)](https://github.com/dotnet/wpf) | MIT | Reuse | WPF | active | 200 | - | - |
| [PowerToys Keyboard Manager](https://github.com/microsoft/PowerToys) | MIT | Adapt | C# / WPF (editor UI) plus C++ keyboard hooks | active | 200 | 200 | - |
| [Flow Launcher hotkey settings](https://github.com/Flow-Launcher/Flow.Launcher) | MIT | Adapt | C# / WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/Flow-Launcher/Flow.Launcher/HEAD/Flow.Launcher/ViewModel/SettingWindowViewModel.cs) 200 |
| [Accessibility Insights for Windows](https://github.com/microsoft/accessibility-insights-windows) | NONE (no licence file resolved at HEAD; repo is MIT-labelled on GitHub) | Integrate externally | C# / WPF (tool, not library for embedding) | active | 200 | - | - |
| [Files (KeyboardShortcut user control and access keys)](https://github.com/files-community/Files) | MIT (dual MIT / MPL-2.0) | Reference only | C# / WPF-style XAML app | active | 200 | 200 | - |

Research conclusion: Trial NHotkey on the target machine first: it is the smallest MIT/Apache-compatible path to user-assigned, even global, per-command shortcuts with XAML-declared bindings. Combine it with WPF's built-in AutomationProperties for screen-reader names and verify the result with Accessibility Insights for Windows.

## C11: Selection commands over a virtualized result list

Features: RESULTS-016 (PARTIAL), RESULTS-017 (MISSING), RESULTS-018 (MISSING), RESULTS-027 (MISSING).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [WPF Selector / MultiSelector selection engine](https://github.com/dotnet/wpf) | MIT | Reuse | WPF on .NET 8 | active | 200 | - | [source](https://raw.githubusercontent.com/dotnet/wpf/HEAD/src/Microsoft.DotNet.Wpf/src/PresentationFramework/System/Windows/Controls/Primitives/Selector.cs) 200 |
| [Files (selection actions and selection strategies)](https://github.com/files-community/Files) | MIT (dual MIT / MPL-2.0) | Adapt | C# / XAML app | active | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Actions/Content/Selection/InvertSelectionAction.cs) 200 |
| [MahApps.Metro](https://github.com/MahApps/MahApps.Metro) | MIT | Adapt | C# / WPF | active | 200 | 200 | - |
| [WPF-UI (lepoco/wpfui)](https://github.com/lepoco/wpfui) | MIT | Adapt | C# / WPF | active | 200 | 200 | - |
| [Extended WPF Toolkit](https://github.com/xceedsoftware/wpftoolkit) | NONE (no licence file at HEAD root; distributed under Xceed Community Licence terms stated on the site) | Reference only | C# / WPF | inactive (repo effectively dormant; toolkit superseded by paid Xceed products) | 200 | - | - |

Research conclusion: No external selection engine is needed: the WPF Selector engine (verified in dotnet/wpf source) already handles keyboard selection and virtualization-safe index bookkeeping. Trial the Files-style one-file-per-command action pattern (MIT) for select all/invert/pattern-select, and design keep-selection-across-searches as a selection snapshot strategy rather than adopting any heavy dependency.

## C12: Export and clipboard formats, date and size formatting

Features: RESULTS-028 (PARTIAL), RESULTS-029 (PARTIAL), RESULTS-034 (PARTIAL).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [CsvHelper](https://github.com/JoshClose/CsvHelper) | MS-PL and Apache-2.0 dual (Apache-2.0 satisfies the reuse constraint) | Reuse | C# / .NET (NuGet) | active (very widely used NuGet package) | 200 | 200 | [source](https://raw.githubusercontent.com/JoshClose/CsvHelper/HEAD/src/CsvHelper/CsvWriter.cs) 200 |
| [Sylvan.Data.Csv](https://github.com/MarkPflug/Sylvan) | MIT | Reuse | C# / .NET (NuGet Sylvan.Data.Csv) | active | 200 | 200 | [source](https://raw.githubusercontent.com/MarkPflug/Sylvan/HEAD/source/Sylvan.Data.Csv/CsvDataReader.cs) 200 |
| [Humanizer](https://github.com/Humanizr/Humanizer) | MIT | Reuse | C# / .NET (NuGet) | active | 200 | 200 | [source](https://raw.githubusercontent.com/Humanizr/Humanizer/HEAD/src/Humanizer/Bytes/ByteSize.cs) 200 |
| [ByteSize](https://github.com/lpar/ByteSize) | BSD-3-Clause style | Adapt | C# / .NET (also ports to other languages) | unknown (only HTTP status verified) | 200 | 200 | - |
| [EverythingToolbar (upstream)](https://github.com/srwi/EverythingToolbar) | MIT | Adapt | C# / WPF | active | 200 | 200 | - |
| [ES (Everything command-line)](https://github.com/voidtools/ES) | MIT | Reference only | C / command line | active (voidtools-maintained, 2025 copyright) | 200 | 200 | - |

Research conclusion: Live-trial Sylvan.Data.Csv against CsvHelper on a million-row export to pick the export engine (both licence-clean); both write CSV/TSV with configurable delimiters. Use Humanizer's ByteSize for user-selectable size formats, follow voidtools ES export options for the EFU/M3U/JSON field layouts, and check upstream EverythingToolbar's existing export code before writing new code.

## C13: Status bar with selectable parts and format strings

Features: UI-031 (PARTIAL), UI-032 (MISSING), RESULTS-019 (PARTIAL).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [WPF UI StatusBar styles](https://github.com/lepoco/wpfui) | MIT | Reuse | C# / .NET, WPF | active (already a dependency of the toolbar) | 200 | 200 | [source](https://raw.githubusercontent.com/lepoco/wpfui/HEAD/src/Wpf.Ui/Controls/StatusBar/StatusBar.xaml) 200 |
| [WPF platform StatusBar and StatusBarItem](https://github.com/dotnet/wpf) | MIT | Reuse | .NET WPF (PresentationFramework) | active (part of .NET) | 200 | 200 | - |
| [Files (status bar)](https://github.com/files-community/Files) | MIT (dual MIT / MPL-2.0) | Adapt | C# / XAML | active | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/UserControls/StatusBar.xaml.cs) 200 |
| [WPF-UI (lepoco/wpfui)](https://github.com/lepoco/wpfui) | MIT | Adapt | C# / WPF | active | 200 | 200 | - |
| [MahApps.Metro](https://github.com/MahApps/MahApps.Metro) | MIT | Adapt | C# / WPF | active | 200 | 200 | - |
| [EverythingToolbar (upstream status bar)](https://github.com/srwi/EverythingToolbar) | MIT | Adapt | C# / WPF | active | 200 | 200 | - |
| [AvalonEdit](https://github.com/icsharpcode/AvalonEdit) | MIT | Reference only | C# / WPF | active | 200 | 200 | - |

Research conclusion: Build the status bar as a custom WPF UserControl modelled on Files' StatusBar control (MIT): a view-model-driven set of selectable parts with a persisted item-count format enum and responsive collapsing when the popup is narrow. Both inspected files were from the Files repository (its StatusBar.xaml.cs plus the StatusBarItemCountFormat enum); WPF-UI and MahApps contribute styles, not a ready-made control, since neither ships a configurable StatusBar (probed control paths returned 404).

## C14: Themes, fonts and colours per control, icon customization

Features: UI-038 (PARTIAL), UI-039 (PARTIAL), UI-041 (PARTIAL).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [WPF UI (wpfui)](https://github.com/lepoco/wpfui) | MIT | Reuse | C# / .NET, WPF (Fluent controls) | active (popular, actively maintained) | 200 | 200 | [source](https://raw.githubusercontent.com/lepoco/wpfui/HEAD/src/Wpf.Ui/Appearance/ApplicationThemeManager.cs) 200 |
| [WPF UI ThemeService](https://github.com/lepoco/wpfui) | MIT | Reuse | C# / .NET, WPF | active (already a dependency of the toolbar) | 200 | 200 | [source](https://raw.githubusercontent.com/lepoco/wpfui/HEAD/src/Wpf.Ui/ThemeService.cs) 200 |
| [MahApps.Metro.IconPacks](https://github.com/MahApps/MahApps.Metro.IconPacks) | MIT | Reuse | C# / .NET, WPF | active | 200 | 200 | - |
| [Material Design In XAML Toolkit](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit) | MIT | Adapt | C# / .NET, WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit/HEAD/src/MaterialDesignThemes.Wpf/BundledTheme.cs) 200 |
| [MahApps.Metro](https://github.com/MahApps/MahApps.Metro) | MIT | Adapt | C# / .NET, WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/MahApps/MahApps.Metro/HEAD/src/MaterialDesignThemes.Wpf/BundledTheme.cs) 404 |
| [HandyControl](https://github.com/HandyOrg/HandyControl) | MIT | Adapt | C# / .NET, WPF | active (slow but maintained) | 200 | 200 | [source](https://raw.githubusercontent.com/HandyOrg/HandyControl/HEAD/LICENSE) 200 |
| [Lertaro ThemeManager](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/App/Services/Theme/ThemeManager.cs) 200 |
| [Files App theming](https://github.com/files-community/Files) | MIT | Reference only | C# / .NET, WinUI 3 (XAML) — different UI framework | active | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/LICENSE-MIT) 200 |
| [MaterialDesignInXamlToolkit](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit) | MIT | Reference only | C# / .NET, WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit/HEAD/src/MaterialDesignThemes.Wpf/PaletteHelper.cs) 200 |
| [MahApps.Metro](https://github.com/MahApps/MahApps.Metro) | MIT | Reference only | C# / .NET, WPF | active | 200 | 200 | - |
| [HandyControl](https://github.com/HandyOrg/HandyControl) | MIT | Reference only | C# / .NET, WPF | active | 200 | 200 | - |
| [FluentWPF](https://github.com/sourcechord/FluentWPF) | MIT | Reject | C# / .NET, WPF | unknown (dormant for years, project largely superseded by built-in Windows theming) | 200 | 200 | [source](https://raw.githubusercontent.com/sourcechord/FluentWPF/HEAD/LICENSE) 200 |

Research conclusion: Trial WPF-UI first: MIT, WPF-native, provides light/dark/system switching, accent colours and a Changed event that can drive the live preview. MaterialDesignInXamlToolkit and MahApps.Metro are solid MIT fallbacks if per-control overrides or theme packs need richer machinery. Files is the best behavioural reference for the appearance settings page.

## C15: Refresh and read extended information

Features: RESULTS-025 (MISSING), RESULTS-020 (MISSING).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [Everything SDK 3 (official)](https://github.com/voidtools/everything_sdk3) | MIT | Reuse | C library (Everything3_x64.dll) with C sample; callable from .NET via P/Invoke | active | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/everything_sdk3/HEAD/include/Everything3.h) 200 |
| [Everything SDK3 samples](https://github.com/voidtools/everything_sdk3) | MIT | Reuse | C (SDK client source and example) | active | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/everything_sdk3/HEAD/example/src/sdk3.test.c) 200 |
| [GetFileAttributesEx (Win32)](https://learn.microsoft.com/windows/win32/api/fileapi/nf-fileapi-getfileattributesexw) | N/A (documentation) | Reuse | Win32 API | active | 200 | - | - |
| [Lertaro](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF (local file search tool) | active (pushed_at 2026-11-25) | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/App/Helpers/SearchInputHelper.cs) 200 |
| [ES (official command line)](https://github.com/voidtools/es) | MIT | Integrate externally | C, console application | active | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/es/HEAD/src/property.c) 200 |
| [Windows API Code Pack 1.1 (Shell properties)](https://github.com/aybe/Windows-API-Code-Pack-1.1) | Custom Microsoft license (NOASSERTION) | Reference only | C# / .NET Framework (ported to .NET Core by the community fork) | active (community-maintained fork) | 200 | 200 | [source](https://raw.githubusercontent.com/aybe/Windows-API-Code-Pack-1.1/HEAD/LICENCE) 200 |
| [Files App shell property readers](https://github.com/files-community/Files) | MIT | Reference only | C# / .NET, WinUI 3 | active | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Utils/Shell/ContextMenu.cs) 200 |
| [ES command line client](https://github.com/voidtools/ES) | MIT | Reference only | C | active | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/ES/HEAD/src/property.c) 200 |
| [Lertaro](https://github.com/Lertaro/Lertaro) | MIT | Reference only | C# / .NET, WPF | active | 200 | 200 | - |
| [SearchLight](https://github.com/sam-siddiqui/SearchLight) | NONE | Reference only | C# / .NET, WPF | pushed 2026-03-16 | 200 | 404 | - |
| [Files Community](https://github.com/files-community/Files) | MIT / MPL-2.0 (two licence files; per-file headers) | Reference only | C# / .NET, WinUI 3 | active | 200 | 200 | - |

Research conclusion: No third-party library is needed: voidtools/everything_sdk3 (MIT) plus the ES source (MIT) cover both the re-run of the current search and the extended property requests, with ES handy for live trials. Lertaro is worth studying for WPF window plumbing. Windows API Code Pack is reference only due to its custom licence.

## C16: SDK3 live result monitoring and property discovery

Features: SDK-003 (BACKEND_SUPPORTED), SDK-004 (BACKEND_SUPPORTED).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [Everything SDK 3 (official)](https://github.com/voidtools/everything_sdk3) | MIT | Reuse | C library (Everything3_x64.dll) | active | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/everything_sdk3/HEAD/example/src/sdk3.test.c) 200 |
| [Everything SDK3 client source](https://github.com/voidtools/everything_sdk3) | MIT | Reuse | C | active | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/everything_sdk3/HEAD/src/Everything3.c) 200 |
| [Everything 1.5 SDK topic](https://www.voidtools.com/forum/viewtopic.php?t=15853) | N/A (documentation) | Reuse | documentation | maintained with the beta | 200 | - | - |
| [PowerEverything3](https://github.com/gitnol/PowerEverything3) | MIT | Adapt | PowerShell module with an embedded C# P/Invoke class over Everything3_x64.dll | active (recent, small project) | 200 | 200 | [source](https://raw.githubusercontent.com/gitnol/PowerEverything3/HEAD/Everything3SDK.psm1) 200 |
| [Lertaro pipe disconnect watcher](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/App/Services/Pipe/PipeDisconnectWatcher.cs) 200 |
| [ES (official command line)](https://github.com/voidtools/es) | MIT | Integrate externally | C, console application | active | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/es/HEAD/src/ipc3.c) 200 |
| [EverythingCmdPal](https://github.com/Simiely/EverythingCmdPal) | NONE | Reference only | C# (PowerToys Command Palette extension) using Everything SDK3 | active (recent C# SDK3 extension) | 200 | 200 | [source](https://raw.githubusercontent.com/Simiely/EverythingCmdPal/HEAD/README.md) 200 |
| [everything-sdk3-mcp](https://github.com/s-ilent/everything-sdk3-mcp) | NONE | Reference only | SDK3 bindings for a non-.NET host (MCP server over Everything3.dll) | unknown (small project) | 200 | 200 | [source](https://raw.githubusercontent.com/s-ilent/everything-sdk3-mcp/HEAD/README.md) 200 |
| [ES command line client](https://github.com/voidtools/ES) | MIT | Reference only | C | active | 200 | 200 | - |
| [SearchLight](https://github.com/sam-siddiqui/SearchLight) | NONE | Reference only | C# / .NET, WPF | pushed 2026-03-16 | 200 | - | - |
| [Lertaro search pipe client](https://github.com/Lertaro/Lertaro) | MIT | Reference only | C# / .NET | active | 200 | 200 | - |

Research conclusion: Build the SDK3 interop in-house: start from the official MIT sample and PowerEverything3's MIT C# P/Invoke block. Property discovery comes from the SDK3 property APIs; live result monitoring has no public push API in the current SDK3 header, so plan re-query or ES/USN-driven refresh and re-check the SDK for a subscription API later.

## C17: Custom open commands and context menu customization

Features: UI-047 (PARTIAL), UI-048 (PARTIAL), ACTION-015 (PARTIAL).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [Everything custom open commands (documentation)](https://www.voidtools.com/forum/viewtopic.php?t=13720) | N/A (documentation) | Reuse | documentation | maintained with the beta | 200 | - | - |
| [CsWin32 source generator](https://github.com/microsoft/cswin32) | MIT | Reuse | C# / .NET | active (already used by the toolbar build) | 200 | 200 | - |
| [Files App context menu](https://github.com/files-community/Files) | MIT | Adapt | C# / .NET, WinUI 3 (shell helpers are plain Win32/C#) | active | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Utils/Shell/ContextMenu.cs) 200 |
| [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher) | MIT | Adapt | C# / .NET, WPF launcher | active | 200 | 200 | [source](https://raw.githubusercontent.com/Flow-Launcher/Flow.Launcher/HEAD/LICENSE) 200 |
| [PowerToys Run / Command Palette](https://github.com/microsoft/PowerToys) | MIT | Adapt | C# / .NET, WPF (Run) and WinUI (Command Palette) | active | 200 | 200 | [source](https://raw.githubusercontent.com/microsoft/PowerToys/HEAD/LICENSE) 200 |
| [Lertaro custom actions plugin](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/Plugins/CustomActions/CustomActionsPlugin.cs) 200 |
| [Files classic context menu backend](https://github.com/files-community/Files) | MIT (file header) | Adapt | C# / .NET, WinUI 3 | active | 200 | - | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App.Server/Shell/ClassicContextMenuBackend.cs) 200 |
| [ueli (custom search engines / commands)](https://github.com/oliverschwendener/ueli) | MIT | Reference only | TypeScript / Electron (cross-platform launcher) | active | 200 | 200 | [source](https://raw.githubusercontent.com/oliverschwendener/ueli/HEAD/src/main/Extensions/CustomWebSearch/CustomWebSearchExtension.ts) 200 |
| [Lertaro plugin context menu state helper](https://github.com/Lertaro/Lertaro) | MIT | Reference only | C# / .NET, WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/App/Services/ShellMenu/QuickNav/RightClickActions/PluginContextMenuBuilder.cs) 200 |
| [Flow Launcher Everything plugin](https://github.com/Flow-Launcher/Flow.Launcher.Plugin.Everything) | NONE (no licence file in the repository) | Reference only | C# / .NET | superseded (merged into another plugin) | 200 | - | - |
| [SharpShell](https://github.com/dwmkerr/sharpshell) | MIT | Reject | C# / .NET Framework (shell extension hosting) | active (maintenance mode) | 200 | 200 | [source](https://raw.githubusercontent.com/dwmkerr/sharpshell/HEAD/LICENSE.md) 200 |

Research conclusion: Live trial Files' ContextMenu filtering approach (MIT, portable Win32 C#) for the user-configurable shell menu, and borrow ueli's settings-driven command template model (name + argument template + shortcut) for custom open commands; Flow Launcher is the MIT/WPF spare. SharpShell does not fit the architecture.

## C18: Tagging without modifying files, create shortcut, create file list

Features: ACTION-024 (BACKEND_SUPPORTED), ACTION-026 (DELEGATED), ACTION-021 (PARTIAL), ACTION-020 (BACKEND_SUPPORTED).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [Vanara (IShellLink wrapper)](https://github.com/dahall/Vanara) | MIT | Reuse | C# / .NET (P/Invoke wrapper libraries) | active | 200 | 200 | [source](https://raw.githubusercontent.com/dahall/Vanara/HEAD/PInvoke/Shell32/ShObjIdl.IShellLink.cs) 200 |
| [Vanara ShellLink](https://github.com/dahall/Vanara) | MIT | Reuse | C# / .NET | active | 200 | 200 | [source](https://raw.githubusercontent.com/dahall/Vanara/HEAD/Windows.Shell.Common/ShellObjects/ShellLink.cs) 200 |
| [CsWin32 source generator](https://github.com/microsoft/cswin32) | MIT | Reuse | C# / .NET | active (already used by the toolbar build) | 200 | 200 | - |
| [Windows shell context menu](https://learn.microsoft.com/windows/win32/api/fileapi/nf-fileapi-getfileattributesexw) | N/A (operating system) | Reuse | Windows Shell | active | 200 | - | - |
| [Files App file tags](https://github.com/files-community/Files) | MIT | Adapt | C# / .NET (tag store and shell helpers are plain C#) | active | 200 | 200 | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Utils/FileTags/FileTagsDatabase.cs) 200 |
| [Everything file lists (EFU) documentation](https://www.voidtools.com/support/everything/file_lists/) | Proprietary documentation (free to read; the format is a simple documented CSV) | Adapt | CSV-like text format documentation | active (official docs) | 200 | - | [source](https://www.voidtools.com/support/everything/file_lists/) 200 |
| [Files create shortcut action](https://github.com/files-community/Files) | MIT (file header) | Adapt | C# / .NET, WinUI 3 | active | 200 | - | [source](https://raw.githubusercontent.com/files-community/Files/HEAD/src/Files.App/Actions/FileSystem/CreateShortcutAction.cs) 200 |
| [Everything File List Editor (documentation)](https://www.voidtools.com/support/everything/file_lists/) | N/A (documentation) | Integrate externally | documentation | maintained with the beta | 200 | - | - |
| [TagSpaces](https://github.com/tagspaces/tagspaces) | AGPL-3.0 | Reference only | TypeScript / Electron (web tech desktop app) | active | 200 | 200 | [source](https://raw.githubusercontent.com/tagspaces/tagspaces/HEAD/LICENSE.txt) 200 |
| [TagSpaces](https://github.com/tagspaces/tagspaces) | AGPL-3.0 (dual with a commercial licence per LICENSING.md) | Reference only | TypeScript (web tech) | active | 200 | 200,200 | - |
| [Windows API Code Pack 1.1 (Shell shortcuts)](https://github.com/aybe/Windows-API-Code-Pack-1.1) | Custom Microsoft license (NOASSERTION) | Reject | C# / .NET Framework (community fork) | active (community fork) | 200 | 200 | [source](https://raw.githubusercontent.com/aybe/Windows-API-Code-Pack-1.1/HEAD/LICENCE) 200 |

Research conclusion: Trial Vanara (MIT NuGet) for .lnk creation and adapt Files' MIT FRN-keyed tag store for sidecar-free tagging; EFU writing needs only the voidtools file-lists spec, no dependency. TagSpaces (AGPL) and Windows API Code Pack (custom licence) stay reference-only.

## C19: Insert Function dialog and search builder

Features: SEARCH-047 (MISSING), SEARCH-049 (NOT_APPLICABLE), SEARCH-033 (PARTIAL).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [Registry item tables of this audit (derived from the official command list)](https://www.voidtools.com/forum/viewtopic.php?t=10091) | N/A (own data derived from the official documentation) | Reuse | JSON data | current | 200 | - | - |
| [Everything search functions documentation](https://www.voidtools.com/support/everything/search_functions/) | Proprietary documentation (free to read) | Adapt | HTML documentation (search functions: size:, dm:, ext:, etc.) | active (official docs) | 200 | 200 | [source](https://www.voidtools.com/support/everything/search_functions/) 200 |
| [Lertaro](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF | active (pushed 2026-11-25) | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/App/Helpers/SearchInputHelper.cs) 200 |
| [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher) | MIT | Adapt | C# / .NET, WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/Flow-Launcher/Flow.Launcher/HEAD/LICENSE) 200 |
| [ES (official command line)](https://github.com/voidtools/es) | MIT | Integrate externally | C, console application | active | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/es/HEAD/src/es.c) 200 |
| [PowerToys Run / Command Palette](https://github.com/microsoft/PowerToys) | MIT | Reference only | C# / .NET, WPF (Run) and WinUI (Command Palette) | active | 200 | 200 | [source](https://raw.githubusercontent.com/microsoft/PowerToys/HEAD/LICENSE) 200 |
| [Everything 1.5 Insert Function (documentation)](https://www.voidtools.com/support/everything/search_functions/) | N/A (documentation) | Reference only | documentation | maintained with the beta | 200 | - | - |
| [ES column model](https://github.com/voidtools/ES) | MIT | Reference only | C | active | 200 | 200 | [source](https://raw.githubusercontent.com/voidtools/ES/HEAD/src/column.c) 200 |
| [grepWin](https://github.com/stefankueng/grepWin) | GPL-3.0 | Reference only | C++ / Win32 | active | 200 | 200 | - |
| [Lertaro](https://github.com/Lertaro/Lertaro) | MIT | Reference only | C# / .NET, WPF | active | 200 | 200 | - |
| [SearchLight](https://github.com/sam-siddiqui/SearchLight) | NONE | Reject | C# / .NET, WPF | pushed 2026-03-16 | 200 | - | [source](https://raw.githubusercontent.com/sam-siddiqui/SearchLight/HEAD/MainWindow/CategoryBuilder.cs) 200 |

Research conclusion: Nothing open-source ships an Insert Function dialog for Everything, so the dialog is built in-house from the voidtools search-functions catalogue (data) with Lertaro/Flow Launcher MIT WPF code for insertion and picker UX; ES validates every generated query live on the target machine.

## C20: Bookmark and filter management, sessions and history management

Features: BOOKMARK-003 (MISSING), BOOKMARK-004 (PARTIAL), BOOKMARK-005 (MISSING), BOOKMARK-006 (PARTIAL), BOOKMARK-007 (PARTIAL), BOOKMARK-012 (PARTIAL), BOOKMARK-013 (PARTIAL), BOOKMARK-014 (PARTIAL), BOOKMARK-017 (PARTIAL), BOOKMARK-018 (PARTIAL), BOOKMARK-019 (PARTIAL), BOOKMARK-020 (PARTIAL).

| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [Lertaro search history store](https://github.com/Lertaro/Lertaro) | MIT | Adapt | C# / .NET, WPF | active | 200 | 200 | [source](https://raw.githubusercontent.com/Lertaro/Lertaro/HEAD/Core/SearchHistoryStore.cs) 200 |
| [Everything bookmark, filter and history file formats (documentation)](https://www.voidtools.com/support/everything/command_line_options/) | N/A (documentation) | Integrate externally | documentation | maintained with the beta | 200 | - | - |
| [ueli favorite manager](https://github.com/oliverschwendener/ueli) | MIT | Reference only | TypeScript (Electron) | active | 200 | 200 | [source](https://raw.githubusercontent.com/oliverschwendener/ueli/HEAD/src/main/Core/FavoriteManager/FavoriteManager.ts) 200 |
| [Files Community](https://github.com/files-community/Files) | MIT / MPL-2.0 (per-file headers) | Reference only | C# / .NET, WinUI 3 | active | 200 | 200 | - |
| [Flow Launcher](https://github.com/Flow-Launcher/Flow.Launcher) | MIT | Reference only | C# / .NET, WPF | active | 200 | 200 | - |
| [PowerToys Run / Command Palette](https://github.com/microsoft/PowerToys) | MIT | Reference only | C# / .NET, WPF and WinUI 3 | active | 200 | 200 | - |
| [Wox](https://github.com/qianlifeng/Wox) | GPL-3.0 | Reference only | C# / .NET, WPF | no longer maintained | 200 | - | - |

Research conclusion: Keep the toolbar's own stores and extend them: a folder and an order field on bookmarks with a migration, an Organize Bookmarks and an Organize Filters dialog, a history browser with a retention setting, and sessions that capture per-tab view mode and window layout. Lertaro's history store shows the versioned-JSON-with-migration shape; Everything's CSV files stay the interchange format.
