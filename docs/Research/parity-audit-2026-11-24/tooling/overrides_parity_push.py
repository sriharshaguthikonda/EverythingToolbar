#!/usr/bin/env python3
"""Supervisor decisions 2026-11-29 for features landed after the audit baseline 86efd1c
(feature push on feat/standalone-window).

Rule: FULL only when the landed commits implement every point of the entry's acceptance
criteria and missing functionality; otherwise PARTIAL with the remainder named. Nothing
here is live-verified. Later areas are appended by the workers that decided them.
Usage: python -I overrides_parity_push.py AUDIT_DIR [area ...]"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ovr import update  # noqa: E402

LIMIT = "No live run yet (roadmap phase 9). "
DECIDED = "Supervisor decision 2026-11-29: landed in "


def E(file, lines, symbol, note):
    return {"file": file, "lines": str(lines), "symbol": symbol, "note": note}


RESULTS = {
    "RESULTS-025": {"implementation_status": "FULL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/SearchSession.cs", 65, "SearchSession.Refresh", "Re-issues the current search and drops every cached result page (1f8c854)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 561, "OnPreviewKeyDown (F5)", "F5 triggers the refresh window-wide; the search text is untouched (1f8c854).")],
        "known_limitations": LIMIT + "Expanded window only.",
        "missing_functionality": None,
        "audit_note": DECIDED + "1f8c854 - F5 and a View menu command re-run the current query and refresh the status bar without changing the search text."},
    "RESULTS-016": {"implementation_status": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar/Controls/SearchResultsDataView.xaml.cs", 1137, "SelectAllResults", "Ctrl+A and Edit > Select All select every loaded result (db95998)."),
            E("EverythingToolbar.Platform/Shell/EditOperationPlanner.cs", 11, "EditOperationPlanner (SelectAll)", "Ctrl+A maps to SelectAll except while a text box has focus (db95998).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/EditOperationPlannerTests.cs", 11, "EditOperationPlannerTests", "SelectAll gesture planning (db95998).")],
        "known_limitations": LIMIT + "The selection is still cleared when the search changes; expanded window only.",
        "missing_functionality": "Keep the selection across search changes (Everything's 'Clear selection on search = off').",
        "audit_note": DECIDED + "db95998 - Select All (Ctrl+A, Edit menu) added. The keep-selection option is still missing."},
    "RESULTS-017": {"implementation_status": "PARTIAL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/FindAndSelectResolver.cs", 16, "FindAndSelectResolver.FindIndex", "Case-insensitive substring match on file names (fd74239)."),
            E("EverythingToolbar/App/FindDialog.xaml", 2, "FindDialog", "Find and Select dialog (fd74239)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 887, "ApplyFindAndSelect", "Selects the first matching result and scrolls it into view (fd74239).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/FindAndSelectResolverTests.cs", 12, "FindAndSelectResolverTests", "Match resolver tests (fd74239).")],
        "known_limitations": LIMIT + "The dialog selects one match at a time, not every match.",
        "missing_functionality": "Select all matching results at once instead of the first match.",
        "audit_note": DECIDED + "fd74239 - Find and Select dialog (Ctrl+Shift+F) selects the first match; selecting all matches is still missing."},
    "RESULTS-023": {"implementation_status": "FULL", "frontend_exposure": "FULL",
        "implementation_evidence": [E("EverythingToolbar/Controls/SearchResultsDataView.xaml.cs", 987, "Path cell double-click", "Double-clicking the path cell opens the containing folder; other cells still open the file (2522c61).")],
        "known_limitations": LIMIT + "Expanded details view only.",
        "missing_functionality": None,
        "audit_note": DECIDED + "2522c61 - double-click on the path column opens the folder."},
    "RESULTS-028": {"implementation_status": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/ResultsExportService.cs", 18, "ResultsExportService", "Runs the export for the chosen format (e45afeb)."),
            E("EverythingToolbar.Core/Search/ResultExporter.cs", 162, "ResultExporter", "TSV, M3U (one absolute path per line) and streamed JSON writers (e45afeb)."),
            E("EverythingToolbar/App/ExportDialog.xaml", 65, "ExportDialog", "Format list offers the new formats (e45afeb).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/ResultsExportTests.cs", 18, "ResultsExportTests", "TSV, M3U and JSON output tests (e45afeb).")],
        "known_limitations": LIMIT + "Export always covers the whole result set.",
        "missing_functionality": "Export of the selection only.",
        "audit_note": DECIDED + "e45afeb - TSV, M3U and JSON export added next to CSV, TXT and EFU. Selection-only export is still missing."},
    "RESULTS-026": {"implementation_status": "PARTIAL", "frontend_exposure": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 804, "FindNextResult", "F3 repeats the last find from just past the selection (bf558a0)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 845, "OnFindBarKeyDown", "Find bar: Enter next match, Shift+Enter previous, Escape closes (59d51ce, 54d7e4d)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml", 653, "FindBarBox", "Find bar text box in the status row (54d7e4d).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/FindAndSelectResolverTests.cs", 12, "FindAndSelectResolverTests", "Forward and backward match stepping (59d51ce).")],
        "known_limitations": LIMIT + "The find bar opens with Ctrl+Alt+F (Ctrl+F still focuses the search box); typing selects the first match instead of highlighting all matches.",
        "missing_functionality": "Find bar on Ctrl+F; match highlighting; Shift+F3 for the previous match; go-to-item.",
        "audit_note": DECIDED + "bf558a0, 59d51ce, 54d7e4d - F3 find next and an in-window find bar. Ctrl+F, highlighting, Shift+F3 and go-to-item are still missing."},
    "RESULTS-027": {"implementation_status": "FULL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/SelectedFocusHop.cs", 17, "SelectedFocusHop.FindIndex", "Next/previous selected index with wrap-around (450f69e)."),
            E("EverythingToolbar/Controls/SearchResultsDataView.xaml.cs", 277, "FocusAdjacentSelected", "F4 / Shift+F4 move the keyboard focus between selected rows without changing the selection (450f69e).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/SelectedFocusHopTests.cs", 11, "SelectedFocusHopTests", "Hop resolver tests (450f69e).")],
        "known_limitations": LIMIT + "Expanded details view only.",
        "missing_functionality": None,
        "audit_note": DECIDED + "a8213b1, 450f69e - F4 and Shift+F4 (and Tab / Shift+Tab with several rows selected) move the focus between the selected rows."},
    "RESULTS-019": {"implementation_status": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/SelectionStatusText.cs", 12, "SelectionStatusText.Build", "'N items selected' plus the total size when known (de006cb)."),
            E("EverythingToolbar.App/Search/StatusBarFormat.cs", 57, "StatusBarFormat.RenderForSelection", "Configurable status bar formats for nothing / one / several selected items (d4cabef)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 113, "UpdateSelectionStatusText", "Status bar selection text (d4cabef).")],
        "test_evidence": [
            E("EverythingToolbar.FuzzySearch.Tests/SelectionStatusTextTests.cs", 11, "SelectionStatusTextTests", "Selection summary text tests (de006cb)."),
            E("EverythingToolbar.FuzzySearch.Tests/StatusBarFormatTests.cs", 13, "StatusBarFormatTests", "Status bar format tests (8a4d61d).")],
        "known_limitations": LIMIT + "The total result size is not shown when nothing is selected; expanded window only.",
        "missing_functionality": "Total result size in the status bar with no selection; the compact popup surface.",
        "audit_note": DECIDED + "de006cb, d4cabef - selection count and size, and configurable status bar formats. Total size and the compact popup are still missing."},
    "RESULTS-008": {"implementation_status": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.App/ToolbarSettings.cs", 265, "IsSortMixFilesAndFolders / SortFoldersFirst", "Persisted sort order options (3e2850d)."),
            E("EverythingToolbar.App/Search/SearchState.cs", 529, "SearchState sort options", "Applied to the query (3e2850d)."),
            E("EverythingToolbar.Core/Search/IEverythingClient.cs", 21, "SetSearchSortMix", "SDK3 calls used for the options (3e2850d).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/SortOrderOptionsSettingsPersistenceTests.cs", 14, "SortOrderOptionsSettingsPersistenceTests", "Ini persistence of both options (3e2850d).")],
        "known_limitations": LIMIT + "SDK3 pipe only; the entries are hidden on the SDK2 client.",
        "missing_functionality": "Randomize sort; natural sort and improved Unicode sort settings.",
        "audit_note": DECIDED + "3e2850d - View > Sort By gains Mix Files and Folders and Folders First. Randomize and the natural/Unicode sort settings are still missing."},
    "RESULTS-006": {"implementation_status": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar/App/PropertyPickerDialog.xaml.cs", 17, "PropertyPickerDialog (single-select)", "Sort By > Other... picks any catalogue property (a3720a7).")],
        "test_evidence": [ {"file": "SortMenuItemsTests.cs", "test": "ItemsCoverWholeEnum", "kind": "unit"}, {"file": "SortMenuItemsTests.cs", "test": "GetDisplayNameReturnsNameForEveryEnumValue", "kind": "unit"} ],
        "known_limitations": LIMIT + "Other... requires the SDK3 pipe; the SDK2 client keeps the fixed sort list.",
        "missing_functionality": None,
        "audit_note": DECIDED + "a3720a7 - View > Sort By > Other... sorts by any property from the catalogue."},
    "RESULTS-007": {"implementation_status": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.Core/Data/SecondarySortShiftResolver.cs", 14, "SecondarySortShiftResolver", "Shift-click on a header cycles the secondary sort (f972772).")],
        "test_evidence": [ {"file": "MultiSortTests.cs", "test": "BuildSearchQueryIncludesSecondarySortsInSlotOrder", "kind": "unit"}, {"file": "MultiSortTests.cs", "test": "ClientReceivesSecondarySortsInOrderAfterPrimary", "kind": "unit"}, E("EverythingToolbar.FuzzySearch.Tests/SecondarySortShiftResolverTests.cs", 13, "SecondarySortShiftResolverTests", "Secondary sort cycle tests (f972772).") ],
        "known_limitations": LIMIT + "Built-in column headers only.",
        "missing_functionality": "Advanced Sort dialog for secondary and tertiary order.",
        "audit_note": DECIDED + "f972772 - Shift-click on a column header sets the secondary sort. The Advanced Sort dialog is still missing."},
}

SDK = {
    "SDK-003": {"implementation_status": "FULL", "frontend_exposure": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.Core/Search/IEverythingClient.cs", 30, "TryFindProperty / TryGetPropertyInfo", "Property discovery on the client interface (b1aaa4c)."),
            E("EverythingToolbar.Platform/Search/EverythingPipeClient.cs", 619, "Everything3_FindPropertyW", "SDK3 property calls imported and used (b1aaa4c)."),
            E("EverythingToolbar.Core/Search/EverythingPropertyInfo.cs", 7, "EverythingPropertyInfo", "Property name, type and width record (b1aaa4c).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/PropertyDiscoveryTests.cs", 13, "PropertyDiscoveryTests", "Discovery contract against the fake client (b1aaa4c).")],
        "known_limitations": LIMIT + "Exercised only through the property picker and the dynamic columns.",
        "missing_functionality": None,
        "audit_note": DECIDED + "b1aaa4c - the SDK3 property discovery calls resolve names to ids at runtime."},
}

PROPERTY = {
    "PROPERTY-028": {"implementation_status": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.Core/Data/EverythingBuiltInProperties.cs", 21, "EverythingBuiltInProperties", "Generated catalogue of the 417 built-in property ids (15d700a)."),
            E("EverythingToolbar.Core/Search/SearchQuery.cs", 25, "SearchQuery.ExtraPropertyIds", "Extra property ids requested with the search (fcb3e4b)."),
            E("EverythingToolbar.Core/Data/SearchResult.cs", 28, "SearchResult.DynamicProperties", "Formatted text of the requested properties (fcb3e4b).")],
        "test_evidence": [ {"file": "ColumnLayoutPersistenceTests.cs", "test": "RestoreOrder_UsesKnownSavedKeysAndAppendsNewColumns", "kind": "unit"}, {"file": "ColumnVisibilityStateTests.cs", "test": "ToggleCyclesHideThenRestore", "kind": "unit"}, E("EverythingToolbar.FuzzySearch.Tests/EverythingBuiltInPropertiesTests.cs", 12, "EverythingBuiltInPropertiesTests", "Catalogue tests (15d700a)."), E("EverythingToolbar.FuzzySearch.Tests/DynamicPropertyQueryTests.cs", 16, "DynamicPropertyQueryTests", "Request and read-back tests (fcb3e4b).") ],
        "known_limitations": LIMIT + "Built-in catalogue only.",
        "missing_functionality": "prop: search-function support; per-property gathering settings.",
        "audit_note": DECIDED + "15d700a, fcb3e4b, 6d29f67 - property catalogue, dynamic property request and the picker. prop: and gathering settings are still missing."},
    "PROPERTY-012": {"implementation_status": "PARTIAL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar/App/PropertyPickerDialog.xaml.cs", 17, "PropertyPickerDialog", "Searchable property picker (6d29f67)."),
            E("EverythingToolbar/Controls/SearchResultsDataView.xaml.cs", 471, "Add Property Column command", "Column header menu entry that opens the picker (6d29f67)."),
            E("EverythingToolbar.Core/Data/DynamicPropertyColumnState.cs", 12, "DynamicPropertyColumnState", "Enabled dynamic columns persisted as ids (6d29f67)."),
            E("EverythingToolbar/Markup/DynamicPropertyTextConverter.cs", 14, "DynamicPropertyTextConverter", "Cell text for dynamic columns (6d29f67).")],
        "test_evidence": [ {"file": "ColumnLayoutPersistenceTests.cs", "test": "RestoreOrder_UsesKnownSavedKeysAndAppendsNewColumns", "kind": "unit"}, {"file": "ColumnVisibilityStateTests.cs", "test": "RoundTripThroughHideAndRestorePreservesDefaults", "kind": "unit"}, E("EverythingToolbar.FuzzySearch.Tests/DynamicPropertyColumnStateTests.cs", 18, "DynamicPropertyColumnStateTests", "State and persistence tests (6d29f67).") ],
        "known_limitations": LIMIT + "Properties come from the generated built-in catalogue; at most 32 dynamic columns; SDK3 pipe only.",
        "missing_functionality": "Properties outside the built-in catalogue; an explicit per-property show/hide toggle.",
        "audit_note": DECIDED + "6d29f67 - any catalogue property can be added as a column with order and width persisted. Properties beyond the catalogue and the show/hide toggle are still missing."},
    "PROPERTY-014": {"implementation_status": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.Core/Search/SearchQuery.cs", 29, "SearchQuery.SortPropertyIdOverride", "Sort by a raw property id (a029d9a)."),
            E("EverythingToolbar.Core/Data/SortCycle.cs", 7, "SortCycle", "Sort cycle for property sorts (a029d9a)."),
            E("EverythingToolbar.App/Search/SearchState.cs", 528, "SearchState.SetPropertySort", "Tracks the sorted property id (a029d9a)."),
            E("EverythingToolbar/Controls/SearchResultsDataView.xaml.cs", 373, "Dynamic header click sort", "Clicking a dynamic column header sorts by that property (a029d9a).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/SortCyclePropertyTests.cs", 11, "SortCyclePropertyTests", "Property sort cycle tests (a029d9a).")],
        "known_limitations": LIMIT + "Dynamic-property sort requires the SDK3 pipe; the SDK2 client falls back to a name sort.",
        "missing_functionality": None,
        "audit_note": DECIDED + "a029d9a - sorting by any property from a dynamic column header and from Sort By > Other...."},
}

# finalize.py merge applies override/*.json in filename order and the last file wins, so these
# names sort after the audit's own per-area files (results.json, sdk.json, property.json, ...).

UI = {
    "UI-010": {"implementation_status": "FULL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 1366, "SetAlwaysOnTop", "View menu checkbox and Ctrl+Alt+T keep the window on top (291d099)."),
            E("EverythingToolbar.App/ToolbarSettings.cs", 94, "IsAlwaysOnTopEnabled", "Persisted setting, applied on window load (291d099).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/AlwaysOnTopSettingsPersistenceTests.cs", 13, "AlwaysOnTopSettingsPersistenceTests", "Ini persistence of the option (291d099).")],
        "known_limitations": LIMIT + "Expanded window only.",
        "missing_functionality": None,
        "audit_note": DECIDED + "291d099 - checkable Always on Top (View menu, Ctrl+Alt+T), persisted across restarts."},
    "UI-009": {"implementation_status": "FULL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/WindowFullscreenState.cs", 12, "WindowFullscreenState", "Pure fullscreen state logic (291d099)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 545, "OnPreviewKeyDown (F11)", "F11 toggles fullscreen; the View menu item reflects it (291d099).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/WindowFullscreenLogicTests.cs", 11, "WindowFullscreenLogicTests", "Fullscreen state tests (291d099).")],
        "known_limitations": LIMIT + "Expanded window only.",
        "missing_functionality": None,
        "audit_note": DECIDED + "291d099 - F11 and View > Fullscreen toggle the expanded window."},
    "UI-043": {"implementation_status": "FULL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar/Controls/SearchBox.xaml", 11, "SearchBoxClearButton", "Clear button style in the shared search box (91eb04e)."),
            E("EverythingToolbar/Controls/SearchBox.xaml.cs", 367, "OnClearClicked", "Empties the query and refocuses the box (91eb04e)."),
            E("EverythingToolbar/Converters/TextNotEmptyToVisibilityConverter.cs", 10, "TextNotEmptyToVisibilityConverter", "The button shows only while the box has text (91eb04e).")],
        "known_limitations": LIMIT + "The SearchBox control is shared by the compact popup and the expanded window; neither surface was run live.",
        "missing_functionality": None,
        "audit_note": DECIDED + "91eb04e - a clear button at the right of the shared search box."},
    "RESULTS-011": {"implementation_status": "FULL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/ToolbarSettings.cs", 91, "IsAlternateRowColorEnabled", "Alternate row color setting (86efd1c)."),
            E("EverythingToolbar/Controls/SearchResultsDataView.xaml", 63, "AlternationIndex row background", "Odd and even rows use different backgrounds (86efd1c).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/AlternateRowColorSettingsPersistenceTests.cs", 13, "AlternateRowColorSettingsPersistenceTests", "Ini persistence of the option (86efd1c).")],
        "known_limitations": LIMIT + "Expanded details view only.",
        "missing_functionality": None,
        "audit_note": DECIDED + "86efd1c - alternate row colors option (landed together with the audit baseline commit)."},
    "UI-051": {"implementation_status": "PARTIAL", "frontend_exposure": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/TypeAheadResolver.cs", 11, "TypeAheadResolver", "Prefix match on names, forward from the selection with wrap-around (4a5d85a)."),
            E("EverythingToolbar/Controls/SearchResultsDataView.xaml.cs", 1192, "Type-ahead key handling", "Typed characters accumulate for one second and jump to the first match (4a5d85a).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/TypeAheadResolverTests.cs", 12, "TypeAheadResolverTests", "Type-ahead resolver tests (4a5d85a).")],
        "known_limitations": LIMIT + "No jump-to indicator in the status bar; expanded window only.",
        "missing_functionality": "Jump-to indicator in the status bar; the compact popup surface.",
        "audit_note": DECIDED + "4a5d85a - typing in the results list jumps to the first matching name. The status bar indicator and the compact popup are still missing."},
    "UI-052": {"implementation_status": "PARTIAL", "frontend_exposure": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/FrameFocusCycleResolver.cs", 15, "FrameFocusCycleResolver", "Cycle order search box, sidebar, results (f0a5dc9)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 380, "CycleFrameFocus", "Ctrl+Tab walks the frames (f0a5dc9).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/FrameFocusCycleResolverTests.cs", 10, "FrameFocusCycleResolverTests", "Cycle resolver tests (f0a5dc9).")],
        "known_limitations": LIMIT + "Cycling is bound to Ctrl+Tab and Ctrl+Shift+Tab, not to F6.",
        "missing_functionality": "F6 / Shift+F6 as the cycling keys.",
        "audit_note": DECIDED + "f0a5dc9 - frame focus cycling with Ctrl+Tab. F6 / Shift+F6 are not bound."},
    "UI-044": {"implementation_status": "PARTIAL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar/Controls/SearchBox.xaml.cs", 382, "Drop handler", "A dropped file searches for its name; dropped text searches for the text (418bd05)."),
            E("EverythingToolbar/Controls/SearchBox.xaml", 54, "AllowDrop", "The search box accepts drops (418bd05).")],
        "known_limitations": LIMIT + "A dropped file is searched by its file name, matching Everything's default; the full-path format is not offered.",
        "missing_functionality": "Configurable drop format (full path instead of the file name).",
        "audit_note": DECIDED + "418bd05 - files and text can be dropped on the search box. The drop format option is still missing."},
    "UI-014": {"implementation_status": "PARTIAL", "frontend_exposure": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar/ExpandedSearchWindow.xaml", 169, "MenuBarMenuItem", "View > Menu Bar toggles the menu row (8c824fe)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 607, "OnPreviewKeyDown (Ctrl+M)", "Ctrl+M toggles the menu row; Alt shows it again (8c824fe).")],
        "known_limitations": LIMIT + "The hidden state is not persisted; every new window starts with the bar visible.",
        "missing_functionality": "Persist the hidden state; right-click on the caption to reach the menu commands.",
        "audit_note": DECIDED + "8c824fe - hideable menu bar (Ctrl+M, View menu, Alt restores). Persistence and the caption fallback are still missing."},
    "UI-006": {"implementation_status": "PARTIAL", "frontend_exposure": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/WindowSizePreset.cs", 6, "WindowSizePreset", "Named size presets (068ed8a)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml", 191, "WindowSizeMenu", "View > Window Size with Small, Default and Large (068ed8a).")],
        "test_evidence": [ {"file": "WindowPlacementStoreTests.cs", "test": "Clamp_OnMonitorGone_ShiftsBackOnScreen", "kind": "unit"}, {"file": "SettingsPersistenceTests.cs", "test": "ExpandedWindowPlacement_PersistsRoundTrip", "kind": "unit"}, E("EverythingToolbar.FuzzySearch.Tests/WindowSizePresetTests.cs", 7, "WindowSizePresetTests", "Preset parsing tests (068ed8a).") ],
        "known_limitations": LIMIT + "Three fixed presets in the View menu.",
        "missing_functionality": "Alt+1..Alt+4 shortcuts; an auto-fit-to-content preset.",
        "audit_note": DECIDED + "068ed8a - View > Window Size presets. The Alt+1..4 shortcuts and auto-fit are still missing."},
    "UI-026": {"implementation_status": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar/Controls/SearchBox.xaml.cs", 459, "OnPasteAndSearchClicked", "Context-menu Paste and Search replaces the term with the clipboard text (27bcf9f).")],
        "known_limitations": LIMIT + "Paste and Search and Ctrl+Space completion exist; the remaining edit commands do not.",
        "missing_functionality": "Alt+D / Ctrl+E / Ctrl+L focus shortcuts; Ctrl+Backspace deletes the previous word; Ctrl+Shift+V history; paste without punctuation; paste a literal space.",
        "audit_note": DECIDED + "27bcf9f (Paste and Search) and 0ab4b2c (Ctrl+Space completion). The other search edit commands are still missing."},
    "UI-024": {"implementation_status": "PARTIAL", "frontend_exposure": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/FrameFocusCycleResolver.cs", 15, "FrameFocusCycleResolver", "Next/previous frame order (f0a5dc9)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 380, "CycleFrameFocus", "Ctrl+Tab next frame, Ctrl+Shift+Tab previous frame (f0a5dc9).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/FrameFocusCycleResolverTests.cs", 10, "FrameFocusCycleResolverTests", "Cycle resolver tests (f0a5dc9).")],
        "known_limitations": LIMIT + "Next/previous frame exist as keyboard shortcuts only.",
        "missing_functionality": "A Window menu with Next Frame / Previous Frame items.",
        "audit_note": DECIDED + "f0a5dc9 - the next/previous frame shortcuts exist. Window menu items are still missing. Commit 5562453 was tagged UI-024 but implements the Index menu (UI-020)."},
    "UI-020": {"implementation_status": "PARTIAL", "frontend_exposure": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar/ExpandedSearchWindow.xaml", 313, "Index menu", "Force Rescan and Rebuild Index entries (5562453)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 1339, "Index commands", "Delegates to Everything.exe with -rescan / -reindex (5562453).")],
        "known_limitations": LIMIT + "Force Rescan and Rebuild Index only, delegated to Everything's own process.",
        "missing_functionality": "Index Journal; pause and resume index updates; omit results.",
        "audit_note": DECIDED + "5562453 - an Index menu delegates rescan and rebuild to Everything (the commit is tagged UI-024). The rest of the Index menu is still missing."},
    "UI-005": {"implementation_status": "PARTIAL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/WindowTitleFormat.cs", 38, "WindowTitleFormat.Render", "$variable title syntax with conditionals (7b177c1)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 207, "UpdateWindowTitle", "Title re-rendered on load, activation and search state change (d77d994)."),
            E("EverythingToolbar/Settings/UserInterface.xaml", 144, "Window title format setting", "Format text box on the settings page (d77d994).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/WindowTitleFormatTests.cs", 11, "WindowTitleFormatTests", "Title syntax tests (7b177c1)."), E("EverythingToolbar.FuzzySearch.Tests/WindowTitleFormatSettingsPersistenceTests.cs", 14, "WindowTitleFormatSettingsPersistenceTests", "Setting persistence tests (7b177c1).")],
        "known_limitations": LIMIT + "The compact popup caption is not formatted; documented variables outside the fork's list render empty.",
        "missing_functionality": "Compact popup surface; the remaining documented variables ($filelist-filename:, $l:, $is-* flags).",
        "audit_note": DECIDED + "7b177c1, d77d994 - configurable window title for the standalone window. The compact popup and the remaining variables are still missing."},
    "UI-032": {"implementation_status": "PARTIAL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/StatusBarFormat.cs", 43, "StatusBarFormat.Render", "Status bar variables for nothing / one / several selected (8a4d61d)."),
            E("EverythingToolbar.App/Search/SearchSession.cs", 58, "StatusCountFormatter", "Injectable status count formatter (d4cabef)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 113, "UpdateSelectionStatusText", "Selection part of the status bar (d4cabef)."),
            E("EverythingToolbar/Settings/UserInterface.xaml", 159, "Status bar format settings", "Three format text boxes on the settings page (d4cabef).")],
        "test_evidence": [ {"file": "StatusBarTextTests.cs", "test": "CountAndLatency_FormatsLikeEverything", "kind": "unit"}, E("EverythingToolbar.FuzzySearch.Tests/StatusBarFormatTests.cs", 13, "StatusBarFormatTests", "Status bar format tests (8a4d61d)."), E("EverythingToolbar.FuzzySearch.Tests/StatusBarFormatSettingsPersistenceTests.cs", 15, "StatusBarFormatSettingsPersistenceTests", "Setting persistence tests (8a4d61d).") ],
        "known_limitations": LIMIT + "The compact popup status text is not formatted; Everything preprocessor functions inside formats are not supported.",
        "missing_functionality": "Preprocessor functions inside formats (e.g. #TEXT:); the compact popup surface.",
        "audit_note": DECIDED + "8a4d61d, d4cabef - three configurable status bar formats. Preprocessor functions and the compact popup are still missing."},
    "UI-007": {"implementation_status": "PARTIAL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/ZoomLevel.cs", 11, "ZoomLevel", "Zoom steps, clamp and scale factor (4a7eb8e)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 415, "ApplyZoom", "Scales the window content and resizes with it (f9f4ad3)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml", 207, "View > Zoom menu", "Zoom In, Zoom Out, Reset (f9f4ad3).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/ZoomLevelTests.cs", 11, "ZoomLevelTests", "Zoom step tests (4a7eb8e)."), E("EverythingToolbar.FuzzySearch.Tests/ZoomSettingsPersistenceTests.cs", 13, "ZoomSettingsPersistenceTests", "Zoom setting persistence tests (4a7eb8e).")],
        "known_limitations": LIMIT + "Expanded window only.",
        "missing_functionality": "Compact popup surface.",
        "audit_note": DECIDED + "4a7eb8e, f9f4ad3 - Ctrl+= / Ctrl+- / Ctrl+0 and View > Zoom, persisted. The compact popup is still missing."},
    "UI-008": {"implementation_status": "PARTIAL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/ToolbarSettings.cs", 294, "UiScalePercent", "Scale setting 50 to 500 (b4359e3)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 421, "ApplyZoom (UI scale)", "Scale factor is the zoom times the UI scale (b4359e3)."),
            E("EverythingToolbar/Settings/UserInterface.xaml", 393, "Scale setting", "Number box on the settings page (b4359e3).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/UiScaleSettingsPersistenceTests.cs", 13, "UiScaleSettingsPersistenceTests", "Scale setting persistence tests (b4359e3).")],
        "known_limitations": LIMIT + "Applied to the expanded window only, re-applied when the window is activated.",
        "missing_functionality": "Compact popup surface.",
        "audit_note": DECIDED + "b4359e3 - UI scale option multiplying the zoom. The compact popup is still missing."},
    "UI-056": {"implementation_status": "PARTIAL", "frontend_exposure": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/SearchCompletion.cs", 12, "SearchCompletion", "Word at the caret and its candidates (d794ebe)."),
            E("EverythingToolbar/Controls/SearchBox.xaml.cs", 245, "ShowCompletions", "Ctrl+Space list with Up/Down, Enter, Tab and Escape (0ab4b2c).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/SearchCompletionTests.cs", 15, "SearchCompletionTests", "Completion resolver tests (d794ebe).")],
        "known_limitations": LIMIT + "Functions, modifiers and the children of the typed folder only; folder children come from the file system, not the index.",
        "missing_functionality": "Commands, settings and the user's filter and bookmark macros; Right arrow / backslash acceptance; completion of indexed paths; the compact popup surface.",
        "audit_note": DECIDED + "d794ebe, 0ab4b2c - Ctrl+Space completes functions, modifiers and folder names. Commands, settings, macros and the rest are still missing."},
    "UI-013": {"implementation_status": "FULL", "frontend_exposure": "FULL",
        "implementation_evidence": [E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 446, "OnToolbarPreviewMouseLeftButtonDown", "A press on the blank part of the search box drags the window (d2db511).")],
        "known_limitations": LIMIT + "Only the blank part of the search box moves the window.",
        "missing_functionality": None,
        "audit_note": DECIDED + "d2db511 - dragging the blank search box area moves the window."},
    "ACTION-017": {"implementation_status": "FULL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/RenameSelectionPlanner.cs", 7, "RenameSelectionPlanner", "Stem-only selection rule (2a76f08)."),
            E("EverythingToolbar/App/RenameDialog.xaml.cs", 24, "RenameDialog (RenameSelectionPlanner)", "The rename box applies it (2a76f08).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/RenameSelectionPlannerTests.cs", 11, "RenameSelectionPlannerTests", "Selection planner tests (2a76f08)."), E("EverythingToolbar.FuzzySearch.Tests/RenameSelectionSettingsPersistenceTests.cs", 13, "RenameSelectionSettingsPersistenceTests", "Option persistence tests (2a76f08).")],
        "known_limitations": LIMIT + "On by default; switchable in the settings.",
        "missing_functionality": None,
        "audit_note": DECIDED + "2a76f08 - the rename box preselects the file name only, leaving the extension unselected."},
}

SEARCH = {
    "SEARCH-052": {"implementation_status": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/ColumnPropertySearchResolver.cs", 53, "ColumnPropertySearchResolver (dupe: term)", "dupe:<property> term for the chosen column (53e6c97)."),
            E("EverythingToolbar/Controls/SearchResultsDataView.xaml.cs", 441, "Find Duplicates submenu", "Column header context menu with one entry per current column (53e6c97).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/ColumnPropertySearchResolverTests.cs", 12, "ColumnPropertySearchResolverTests", "Column property and dupe term tests (53e6c97, 59cdb06).")],
        "known_limitations": LIMIT + "No way back to the previous results from the status bar; the duplicate search runs in Everything.",
        "missing_functionality": "Status-bar affordance to restore the results after a duplicate search.",
        "audit_note": DECIDED + "53e6c97 - Find Duplicates on the column header (the resolver later merged into ColumnPropertySearchResolver, 59cdb06). The restore affordance is still missing."},
    "SEARCH-063": {"implementation_status": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/ColumnPropertySearchResolver.cs", 14, "ColumnPropertySearchResolver", "Canonical property name of a column (59cdb06)."),
            E("EverythingToolbar/Controls/SearchResultsDataView.xaml.cs", 639, "Search For submenu", "Starts a search restricted to the column's property (59cdb06).")],
        "test_evidence": [ {"file": "AdvancedSearchQueryTests.cs", "test": "Filename_WithSpace_IsQuoted", "kind": "unit"}, {"file": "AdvancedSearchQueryTests.cs", "test": "DateModifiedBoth_BecomesRange", "kind": "unit"}, E("EverythingToolbar.FuzzySearch.Tests/ColumnPropertySearchResolverTests.cs", 12, "ColumnPropertySearchResolverTests", "Column property term tests (59cdb06).") ],
        "known_limitations": LIMIT + "Inserts the property prefix into the search box instead of opening a pre-filled Advanced Search dialog.",
        "missing_functionality": "Pre-filling the Advanced Search dialog with the property constraint.",
        "audit_note": DECIDED + "59cdb06 - Search For on the column header inserts the property prefix. A pre-filled Advanced Search dialog is still missing."},
    "SEARCH-047": {"implementation_status": "FULL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/SearchFunctionCatalog.cs", 37, "SearchFunctionCatalog", "Generated catalogue of the 204 documented functions (e6cb134)."),
            E("EverythingToolbar/App/SearchFunctionDialog.xaml.cs", 15, "SearchFunctionDialog", "Filterable catalogue dialog (e6cb134)."),
            E("EverythingToolbar/Controls/SearchBox.xaml.cs", 474, "OnInsertFunctionClicked", "Insert Function... inserts the choice at the caret (e6cb134).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/SearchTextInsertionTests.cs", 14, "SearchTextInsertionTests", "Catalogue and caret insertion tests (e6cb134).")],
        "known_limitations": LIMIT + "The catalogue is generated from the Everything 1.5 documentation snapshot.",
        "missing_functionality": None,
        "audit_note": DECIDED + "e6cb134 - searchable Insert Function dialog over the documented function catalogue."},
    "SEARCH-037": {"implementation_status": "PARTIAL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/SearchModifierCatalog.cs", 20, "SearchModifierCatalog", "Generated catalogue of the 49 documented modifiers (f6ccc63)."),
            E("EverythingToolbar/App/SearchModifierDialog.xaml.cs", 15, "SearchModifierDialog", "Searchable modifier reference dialog (540c760)."),
            E("EverythingToolbar/Controls/SearchBox.xaml.cs", 499, "OnInsertModifierClicked", "Insert Modifier... inserts the choice at the caret (540c760).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/SearchModifierCatalogTests.cs", 12, "SearchModifierCatalogTests", "Catalogue tests (f6ccc63).")],
        "known_limitations": LIMIT + "Using a 1.5-only modifier with Everything 1.4 gives no warning.",
        "missing_functionality": "A warning when a 1.5-only modifier is used with Everything 1.4.",
        "audit_note": DECIDED + "f6ccc63, 540c760 - Insert Modifier reference dialog over the documented modifiers. The 1.4 warning is still missing."},
    "SEARCH-048": {"implementation_status": "PARTIAL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 845, "OnFindBarKeyDown", "Enter next match, Shift+Enter previous, Escape closes (54d7e4d)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml", 653, "FindBarBox", "Find bar text box in the status row (54d7e4d).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/FindAndSelectResolverTests.cs", 12, "FindAndSelectResolverTests", "Forward and backward match stepping (59d51ce).")],
        "known_limitations": LIMIT + "Opens with Ctrl+Alt+F (Ctrl+F still focuses the search box); the previous match is Shift+Enter, not Shift+F3; matches are not highlighted.",
        "missing_functionality": "Ctrl+F as the opening key; Shift+F3 for the previous match; highlight-all.",
        "audit_note": DECIDED + "59d51ce, 54d7e4d - find bar with next/previous match navigation. Ctrl+F, Shift+F3 and highlighting are still missing."},
}

SETTINGS = {
    "SETTINGS-029": {"implementation_status": "FULL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/SettingsResetService.cs", 12, "SettingsResetService", "Writes every setting back to its declared default (ba80a40)."),
            E("EverythingToolbar/Settings/SettingsWindow.xaml.cs", 316, "Restore default settings command", "Settings-window footer item with confirmation (ba80a40).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/SettingsResetServiceTests.cs", 14, "SettingsResetServiceTests", "Reset tests (ba80a40).")],
        "known_limitations": LIMIT + "A restart after the reset was not run live.",
        "missing_functionality": None,
        "audit_note": DECIDED + "ba80a40 - Restore default settings resets every option to its default."},
    "SETTINGS-027": {"implementation_status": "PARTIAL", "frontend_exposure": "PARTIAL",
        "implementation_evidence": [E("EverythingToolbar/Settings/SettingsWindow.xaml.cs", 210, "Open settings file command", "Launches Notepad on settings.ini (b512ea0).")],
        "known_limitations": LIMIT + "Values are read back on reload or restart; nothing reloads the running application when the file is saved.",
        "missing_functionality": "Reload the running application when the settings file is saved.",
        "audit_note": DECIDED + "b512ea0 - the raw settings file can be opened in Notepad. The reload on save is still missing."},
    "SETTINGS-023": {"implementation_status": "PARTIAL", "frontend_exposure": "PARTIAL",
        "implementation_evidence": [
            E("EverythingToolbar.Core/Data/SettingsIniValidator.cs", 11, "SettingsIniValidator", "Validates an imported settings file (2ad755f)."),
            E("EverythingToolbar/Settings/SettingsWindow.xaml.cs", 269, "Export / Import settings commands", "Settings-window footer items (2ad755f).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/SettingsIniValidatorTests.cs", 11, "SettingsIniValidatorTests", "Validator tests (2ad755f).")],
        "known_limitations": LIMIT + "Covers the settings file only; bookmarks and sessions are not included.",
        "missing_functionality": "Include the bookmark and session stores in the export; a wizard flow.",
        "audit_note": DECIDED + "2ad755f - export and import of the settings file with validation. Stores and a wizard are still missing."},
}

ACTION = {
    "ACTION-013": {"implementation_status": "FULL", "frontend_exposure": "FULL",
        "implementation_evidence": [
            E("EverythingToolbar.App/Search/FileTimeResolver.cs", 11, "FileTimeResolver", "Resolves and writes the chosen created, modified and accessed timestamps (3f91a0a)."),
            E("EverythingToolbar/App/SetFileTimeDialog.xaml.cs", 12, "SetFileTimeDialog", "Per-timestamp choice: No change, another timestamp, Now or Custom (abaa349)."),
            E("EverythingToolbar/ExpandedSearchWindow.xaml.cs", 1189, "OnSetFileTimeClick", "Edit > Set File Time applies the plan to every selected item (abaa349).")],
        "test_evidence": [E("EverythingToolbar.FuzzySearch.Tests/FileTimeResolverTests.cs", 15, "FileTimeResolverTests", "Resolver and file-writing tests on a temp file (3f91a0a).")],
        "known_limitations": LIMIT + "The dialog itself has no automated test.",
        "missing_functionality": None,
        "audit_note": DECIDED + "3f91a0a, abaa349 - Set File Time dialog under Edit with the five documented choices per timestamp."},
}

AREAS = {"results": ("zz-parity-push-results.json", "results", RESULTS), "sdk": ("zz-parity-push-sdk.json", "sdk", SDK), "property": ("zz-parity-push-property.json", "property", PROPERTY), "ui": ("zz-parity-push-ui.json", "ui", UI), "search": ("zz-parity-push-search.json", "search", SEARCH), "settings": ("zz-parity-push-settings.json", "settings", SETTINGS), "action": ("zz-parity-push-action.json", "action", ACTION)}

if __name__ == "__main__":
    root = sys.argv[1]
    for area in sys.argv[2:] or list(AREAS):
        name, key, features = AREAS[area]
        print(area, update(root, name, key, features), "features")
