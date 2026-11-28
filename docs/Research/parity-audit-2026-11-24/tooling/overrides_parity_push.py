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
AREAS = {"results": ("zz-parity-push-results.json", "results", RESULTS), "sdk": ("zz-parity-push-sdk.json", "sdk", SDK), "property": ("zz-parity-push-property.json", "property", PROPERTY)}

if __name__ == "__main__":
    root = sys.argv[1]
    for area in sys.argv[2:] or list(AREAS):
        name, key, features = AREAS[area]
        print(area, update(root, name, key, features), "features")
