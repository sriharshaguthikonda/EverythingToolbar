#!/usr/bin/env python3
"""Supervisor decisions for the bookmarks, sessions and history slice (single ornith pass, 2026-11-27).
Usage: python -I overrides_bookmark.py AUDIT_DIR"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ovr import update  # noqa: E402

update(sys.argv[1], "bookmark.json", "bookmark", {
    "BOOKMARK-003": {"implementation_status": "MISSING", "backend_support": "N/A", "frontend_exposure": "NONE", "ownership": "Frontend",
                     "surfaces_implemented": None,
                     "audit_note": "Supervisor decision 2026-11-27: the worker marked this BACKEND_SUPPORTED with Everything as owner. Organising the toolbar's own bookmarks into folders is front-end behaviour: the bookmark record has no folder field and the store keeps a flat, alphabetically sorted list (EverythingToolbar.App/Search/SearchBookmark.cs:16-25, SearchBookmarkStore.cs:343-354).",
                     "known_limitations": "Bookmarks are a flat list sorted by name; there is no Organize Bookmarks dialog, no folders and no manual ordering.",
                     "missing_functionality": "Bookmark folders and an Organize Bookmarks dialog (create, rename, move, delete, reorder)",
                     "recommended_approach": "Add a parent-folder field to the bookmark record with a file-version migration, an order field, and an Organize Bookmarks dialog with a tree on the left and a list on the right; keep the import from Everything's Bookmarks.csv mapping its folder column.",
                     "priority": "P2", "complexity": "M", "roadmap_phase": 5,
                     "acceptance_criteria": ["A bookmark can be moved into a folder and the order of bookmarks is kept after a restart", "Everything's Bookmarks.csv with nested folders imports with the same structure", "The Bookmarks menu and sidebar show the folder structure"]},
    "BOOKMARK-004": {"implementation_status": "PARTIAL", "backend_support": "N/A", "frontend_exposure": "PARTIAL", "ownership": "Frontend",
                     "audit_note": "Supervisor decision 2026-11-27: SearchBookmarkOptions captures the match flags, secondary sorts and grouping (EverythingToolbar.App/Search/SearchBookmark.cs:41-62). The documented behaviour also includes restoring columns and the view; neither the column layout nor the result view mode is captured, so the feature is PARTIAL.",
                     "known_limitations": "A bookmark restores the search text, filter, sort, secondary sorts, grouping and match options. Column visibility, column order and widths and the result view mode are not captured.",
                     "missing_functionality": "Capture and restore the column layout and the result view mode",
                     "priority": "P3", "complexity": "S", "roadmap_phase": 5,
                     "acceptance_criteria": ["A bookmark saved in Thumbnails view with three columns hidden reopens in Thumbnails view with the same columns"]},
    "BOOKMARK-005": {"implementation_status": "MISSING", "backend_support": "N/A", "frontend_exposure": "NONE", "ownership": "Frontend",
                      "surfaces_implemented": None,
                      "audit_note": "Supervisor decision 2026-11-27: front-end behaviour marked BACKEND_SUPPORTED by the worker. A toolbar bookmark holds one search term (EverythingToolbar.App/Search/SearchBookmark.cs:16-25).",
                      "known_limitations": "A bookmark runs exactly one search.",
                      "missing_functionality": "Several searches in one bookmark, run in order or shown as combined results",
                      "priority": "P3", "complexity": "M", "roadmap_phase": 5,
                      "acceptance_criteria": ["A bookmark with three searches opens them as three tabs in the saved order"]},
    "BOOKMARK-006": {"audit_note": "Supervisor check 2026-11-27: import from Everything's Bookmarks.csv exists (EverythingToolbar.App/Search/SearchBookmarkStore.cs:117-193); a search for bookmark export code found none, so the status stays PARTIAL."},
    "BOOKMARK-011": {"implementation_status": "NOT_APPLICABLE", "backend_support": "N/A", "frontend_exposure": "N/A", "ownership": "Frontend",
                     "duplicate_of": "SEARCH-045", "surfaces_implemented": None,
                     "audit_note": "Supervisor decision 2026-11-27: duplicate. Search history suggestions and search completion are one documented feature (the search suggestions section of the Search History page) and are counted once under SEARCH-045."},
    "BOOKMARK-013": {"implementation_status": "PARTIAL", "backend_support": "N/A", "frontend_exposure": "PARTIAL", "ownership": "Frontend",
                      "surfaces_implemented": ["compact", "expanded"],
                      "audit_note": "Supervisor decision 2026-11-27: recording search history can be switched off (IsEnableHistory, EverythingToolbar.App/Search/SearchHistory.cs:54-72) and the list is capped at 50 entries (MaxHistorySize, line 26). The worker marked the feature BACKEND_SUPPORTED; the retention options are toolbar settings, so the feature is PARTIAL.",
                      "known_limitations": "History can be enabled or disabled; the retention limit is fixed at 50 entries and there are no options for suggestions or sort order.",
                      "missing_functionality": "Configurable history size; option to always show suggestions; sort order of the history list",
                      "priority": "P3", "complexity": "S", "roadmap_phase": 5,
                      "acceptance_criteria": ["Setting the history size to 500 keeps the last 500 distinct searches across restarts"]},
    "BOOKMARK-015": {"implementation_status": "PARTIAL", "backend_support": "NATIVE", "frontend_exposure": "PARTIAL", "ownership": "Shared",
                      "audit_note": "Supervisor decision 2026-11-27: run counts are incremented by Everything when an item is opened from the toolbar (EverythingToolbar.App/Search/SearchResultActions.cs:28-60). The second documented behaviour, Enter opening the result with the highest run count, does not exist in the toolbar, so the feature is PARTIAL rather than DELEGATED.",
                      "known_limitations": "Run counts are kept by Everything and shown in the Run Count and Date Run columns. Enter opens the selected first result; it does not choose the most-run result.",
                      "missing_functionality": "Open the most-run result from the search box (or an option for it)",
                      "priority": "P3", "complexity": "S", "roadmap_phase": 5,
                      "acceptance_criteria": ["With run history present, the documented command opens the result with the highest run count for the typed search"]},
    "BOOKMARK-016": {"implementation_status": "BACKEND_SUPPORTED", "backend_support": "NATIVE", "frontend_exposure": "NONE", "ownership": "Everything backend",
                      "surfaces_implemented": None,
                      "audit_note": "Supervisor decision 2026-11-27: the Run History window with its import and export is an Everything tool. The toolbar has no route to it, which is BACKEND_SUPPORTED by the registry definition, the same as the File List Editor (ACTION-020)."},
    "BOOKMARK-019": {"implementation_status": "PARTIAL", "backend_support": "N/A", "frontend_exposure": "PARTIAL", "ownership": "Frontend",
                      "audit_note": "Supervisor decision 2026-11-27: a tab stores the search text, filter, sort, secondary sorts, grouping and match options (EverythingToolbar.App/Search/SearchTab.cs:14-59). The result view mode is not part of the tab, so the documented per-tab view is missing and the feature is PARTIAL.",
                      "known_limitations": "Search, match options, filter, sort and grouping are kept per tab; the result view mode is one setting shared by all tabs and windows.",
                      "missing_functionality": "Result view mode per tab",
                      "priority": "P3", "complexity": "S", "roadmap_phase": 5,
                      "acceptance_criteria": ["Two tabs saved in Details and Thumbnails view reopen in their own views"]},
    "BOOKMARK-020": {"known_limitations": "Tabs, the active tab and the window placement survive a restart. Sidebar, bookmark bar, preview, status bar, column order and widths and the view mode persist as global settings shared by all windows, not per window. Extra windows are not restored.",
                     "missing_functionality": "Per-window layout state and restoring additional windows",
                     "audit_note": "Supervisor correction 2026-11-27: the worker reported that column widths are not persisted. They are, as global settings (ResultColumnOrder and ResultColumnWidths, EverythingToolbar/Controls/SearchResultsDataView.xaml.cs:515-565); what is missing is per-window scoping."},
    "BOOKMARK-021": {"implementation_status": "BACKEND_SUPPORTED", "backend_support": "NATIVE", "frontend_exposure": "NONE", "ownership": "Everything backend",
                      "surfaces_implemented": None,
                      "audit_note": "Supervisor decision 2026-11-27: Macros.csv belongs to Everything and the toolbar neither reads nor writes it; macro expansion for the toolbar's own and imported filters is counted under SEARCH-009. The toolbar does not hand anything to Everything for this file, so BACKEND_SUPPORTED fits better than DELEGATED."},
})
update(sys.argv[1], "ui.json", "ui", {
    "UI-049": {"implementation_status": "BACKEND_SUPPORTED", "backend_support": "NATIVE", "frontend_exposure": "NONE", "ownership": "Everything backend",
               "surfaces_implemented": None,
               "audit_note": "Supervisor decision 2026-11-27: the documented feature is Everything's Tools > Debug submenu. The toolbar has its own internal logging but no route to Everything's debug tools, which is BACKEND_SUPPORTED by the registry definition (consistent with ACTION-020 and BOOKMARK-016)."},
})
