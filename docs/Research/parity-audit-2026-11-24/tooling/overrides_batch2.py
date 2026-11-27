#!/usr/bin/env python3
"""Supervisor consistency corrections found by the FULL-with-gaps and command-reconciliation checks (2026-11-26).
Usage: python -I overrides_batch2.py AUDIT_DIR   (updates override/*.json in place)"""
import json
import os
import sys

root = sys.argv[1]


def update(name, area, features):
    path = os.path.join(root, "override", name)
    data = json.load(open(path, encoding="utf-8")) if os.path.exists(path) else {"area": area, "worker": "supervisor", "features": {}}
    data["features"].update(features)
    open(path, "w", encoding="utf-8", newline="\n").write(json.dumps(data, indent=1, ensure_ascii=False) + "\n")
    print(name, len(data["features"]), "features")


update("ui.json", "ui", {
    "UI-003": {"implementation_status": "PARTIAL", "backend_support": "N/A", "frontend_exposure": "PARTIAL", "ownership": "Frontend",
               "audit_note": "Supervisor decision 2026-11-26: both passes marked this FULL while listing documented behaviour that is absent, and the command reconciliation (tabcontrol menu) shows ten Everything tab commands without a counterpart. A feature with missing documented behaviour is PARTIAL.",
               "known_limitations": "Tabs have a header with a close button, Ctrl+T, Ctrl+W, Ctrl+Tab and Ctrl+Shift+Tab. No tab context menu (duplicate tab, close other tabs, close tabs to the left or right), no dragging a tab into a new window, no reopening a closed tab, and bookmarks open in the current tab.",
               "missing_functionality": "Tab context menu commands; drag a tab into a new window; open a bookmark in a new tab",
               "priority": "P2", "complexity": "M", "roadmap_phase": 3,
               "acceptance_criteria": ["Right-clicking a tab offers Duplicate, Close, Close other tabs, Close tabs to the left and Close tabs to the right", "Dragging a tab out of the window opens it in a new window", "Shift-clicking a bookmark opens it in a new tab"]},
    "UI-033": {"known_limitations": "Filters are shown as tabs in a selector next to the search box with a combo box for overflow; Tab and Shift+Tab cycle them and Ctrl+0 to Ctrl+9 select by index. There are no separate next and previous buttons.",
               "missing_functionality": None,
               "audit_note": "Supervisor note 2026-11-26: the filter bar exists on both surfaces (EverythingToolbar/Controls/FilterSelector.xaml, SearchWindow.xaml:50, ExpandedSearchWindow.xaml:413-418); the earlier limitation text described a different control than the one implemented and was corrected."},
    "UI-035": {"missing_functionality": None,
               "known_limitations": "Filters are a tab of the navigation sidebar (ExpandedSearchWindow.xaml:429-482), shown in the same pane as Folders and Bookmarks, not a separate always-visible pane.",
               "audit_note": "Supervisor decision 2026-11-26: the navigation sidebar has a Filters tab (EverythingToolbar/ExpandedSearchWindow.xaml:429-482). The first pass reported no filter sidebar pane; it exists."},
    "UI-036": {"implementation_status": "PARTIAL", "ownership": "Frontend"},
})
update("property.json", "property", {
    "PROPERTY-002": {"missing_functionality": None}, "PROPERTY-003": {"missing_functionality": None},
    "PROPERTY-004": {"missing_functionality": None}, "PROPERTY-010": {"missing_functionality": None},
    "PROPERTY-013": {"missing_functionality": None},
    "PROPERTY-019": {"missing_functionality": None, "known_limitations": "Values are edited in the Windows Properties dialog (Details tab), which is the method the Everything documentation describes for Windows Property System properties. Everything's other value stores (user values, .metadata.efu, alternate data streams, Desktop.ini, Summary Information) have no toolbar entry point.",
                     "ownership": "Windows Shell"},
})
update("results.json", "results", {
    "RESULTS-031": {"missing_functionality": None, "known_limitations": "Thumbnails for real files come from the Windows shell and are shown in the expanded window only. File list (EFU) results are never rendered by the toolbar: opening a file list hands it to Everything, where the filelist_thumbnails and filelist_icons options apply."},
})
update("search.json", "search", {
    "SEARCH-014": {"missing_functionality": None, "known_limitations": "Typed pass-through. The caret anchor settings of Everything itself (for example match_start_of_filename_with_caret) are configured in Everything's own options; the toolbar has no setting for them."},
    "SEARCH-038": {"missing_functionality": None, "known_limitations": "Typed pass-through. There is no toolbar control for the :: global modifier syntax; the toolbar's own match toggles are applied through GetGlobalModifierPrefix (EverythingToolbar.App/Search/SearchState.cs:399-425), which is a different mechanism."},
})
update("action.json", "action", {
    "ACTION-016": {"implementation_status": "MISSING", "backend_support": "N/A", "frontend_exposure": "NONE", "ownership": "Frontend",
                   "audit_note": "Supervisor decision 2026-11-26: the documented feature is a configurable file manager. Open Path always goes through the Windows shell (EverythingToolbar.App/Search/SearchResultActions.cs:55-65, IShellDialogs.OpenParentFolderAndSelect) and no setting chooses another file manager, so the feature is MISSING rather than delegated. Everything's own external file manager setting does not affect the toolbar.",
                   "known_limitations": "Paths open in Explorer or whatever the system default is; no file manager can be configured.",
                   "missing_functionality": "Setting for an external file manager used by Open Path",
                   "priority": "P3", "complexity": "S", "roadmap_phase": 6,
                   "acceptance_criteria": ["With a file manager configured, Open Path opens the folder in that file manager with the item selected"]},
})
update("sdk.json", "sdk", {
    "SDK-017": {"implementation_status": "PARTIAL", "backend_support": "NATIVE", "frontend_exposure": "PARTIAL", "ownership": "Shared",
                "audit_note": "Supervisor decision 2026-11-26: the toolbar uses one of the documented file-list items (it passes an .efu path to Everything to open it) and none of the editor or creation switches, which is PARTIAL by the same rule as SDK-012 to SDK-015.",
                "missing_functionality": "File List Editor (-edit, -filelist-editor) and file list creation switches (-create-file-list and its filters)"},
})
