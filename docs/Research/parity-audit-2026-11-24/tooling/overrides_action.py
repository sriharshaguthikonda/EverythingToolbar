#!/usr/bin/env python3
"""Supervisor decisions for the file-operations slice after both passes (2026-11-26).
Usage: python -I overrides_action.py AUDIT_DIR   (updates override/action.json in place)"""
import json
import os
import sys

root = sys.argv[1]
path = os.path.join(root, "override", "action.json")
data = json.load(open(path, encoding="utf-8")) if os.path.exists(path) else {"area": "action", "worker": "supervisor", "features": {}}
data["features"].update({
    "ACTION-003": {"ownership": "Windows Shell",
                   "audit_note": "Supervisor decision 2026-11-26: the Open With dialog and the native verbs belong to the Windows shell, which is also how Everything 1.5 opens them. The toolbar reaches them from its own menu on both surfaces (compact: Open with... > Choose app; expanded: Windows shell context menu), so the feature is complete and shell-owned."},
    "ACTION-010": {"missing_functionality": None,
                   "known_limitations": "F2 renames one item at a time; a multi-selection is ignored. The rename box selects the whole name including the extension (see ACTION-017). Undo is available only through Explorer."},
    "ACTION-012": {"implementation_status": "MISSING", "backend_support": "N/A", "frontend_exposure": "NONE", "ownership": "Frontend",
                   "audit_note": "Supervisor decision 2026-11-26: both passes found no undo or redo command, no Ctrl+Z handler and no undo history in the toolbar. Undo through Explorer's own Edit menu is a side effect of FOF_ALLOWUNDO, not the documented feature, so the status is MISSING.",
                   "extra_evidence": ["EverythingToolbar.Platform/Shell/FileOperationsService.cs:234-236 FOF_DEFAULT_FOR_MOVE: operations are undoable only through Explorer because FOF_ALLOWUNDO is set"],
                   "recommended_approach": "Keep an operation journal in the toolbar (paths, operation kind, outcome) and offer Edit > Undo and Redo by reversing with IFileOperation, plus an undo history list. Do not rely on Explorer's undo queue.",
                   "priority": "P3", "complexity": "L", "roadmap_phase": 6,
                   "acceptance_criteria": ["After a move, copy, rename or delete from the toolbar, Edit > Undo restores the previous state", "Redo reapplies an undone operation", "The undo history lists the last operations with their outcome"]},
    "ACTION-015": {"missing_functionality": "Toolbar commands on the expanded window's result context menu (Show in Everything, Copy Name, Copy Path, Open Path); Everything's parent-folder submenu for acting on the containing folder",
                   "known_limitations": "The compact popup has a toolbar context menu (Open, Open Path, Run as admin, Open with, Show in Everything, copy name and path, Copy, Properties) plus the Windows shell menu behind Show more options. The expanded window shows only the Windows shell context menu; its toolbar commands are on the menu bar and keyboard only.",
                   "ownership": "Shared",
                   "audit_note": "Supervisor check 2026-11-26: SearchResultsDataView (expanded results) defines no context menu of its own; right-click calls ShowShellContextMenu (EverythingToolbar/Controls/SearchResultsDataView.xaml.cs:829). The compact menu is EverythingToolbar/Controls/SearchResultsView.xaml."},
    "ACTION-018": {"implementation_status": "PARTIAL", "backend_support": "NATIVE", "frontend_exposure": "PARTIAL", "ownership": "Shared",
                   "audit_note": "Supervisor correction 2026-11-26: the second pass stated that nothing increments a run count. Opening a result, running it as administrator and opening its path all call everything.IncrementRunCount (EverythingToolbar.App/Search/SearchResultActions.cs:28,42,60; SDK3 Everything3_IncRunCountFromFilenameW at EverythingToolbar.Platform/Search/EverythingPipeClient.cs:528). The Set Run Count dialog of the documented section is not reachable from the toolbar.",
                   "extra_evidence": ["EverythingToolbar.App/Search/SearchResultActions.cs:23-29 Open: launches the file and increments its run count in Everything", "EverythingToolbar.Platform/Search/EverythingPipeClient.cs:528-533 IncrementRunCount: forwards to Everything3_IncRunCountFromFilenameW on the SDK3 path"],
                   "known_limitations": "Set Run Count... exists only in Everything. Opening an item's path also increments the item's own run count, which Everything does not do.",
                   "missing_functionality": "Set Run Count dialog", "priority": "P3", "complexity": "S", "roadmap_phase": 6,
                   "acceptance_criteria": ["A result opened from the toolbar shows a run count one higher in the Run Count column", "A context command sets the run count of a selected item"]},
    "ACTION-023": {"implementation_status": "NOT_APPLICABLE", "backend_support": "N/A", "frontend_exposure": "N/A", "ownership": "Frontend",
                   "duplicate_of": "ACTION-002",
                   "audit_note": "Supervisor decision 2026-11-26: duplicate. The documented item is the Everything command-line switch -explore / -explore-path, which is held as a registry item under SDK-012; the user-facing behaviour (open the containing folder) is counted once under ACTION-002."},
    "ACTION-025": {"missing_functionality": "Toolbar-owned progress reporting with per-item completion (IFileOperation.Advise is declared at EverythingToolbar.Platform/Shell/FileOperationsService.cs:844 and never called). Undo and redo are counted under ACTION-012.",
                   "audit_note": "Supervisor correction 2026-11-26: the earlier missing text repeated ACTION-012. What exists: the shell progress dialog stays visible, aborts are read through GetAnyOperationsAborted and reported, conflicts raise the shell's own confirmation, and failures reach the user through the notifier."},
    "ACTION-026": {"implementation_status": "DELEGATED", "backend_support": "N/A", "frontend_exposure": "DELEGATED", "ownership": "Windows Shell",
                   "audit_note": "Supervisor decision 2026-11-26: the toolbar has no Create shortcut command, but both surfaces open the Windows shell context menu for the selection (compact: Show more options; expanded: right-click), which contains the shell's Create shortcut command. That is a hand-off to the Windows shell, so the status is DELEGATED with medium confidence until a live run confirms the verb is present.",
                   "known_limitations": "No toolbar command or key gesture; the user must open the Windows shell menu. Not confirmed in a live run.",
                   "confidence": "medium"},
})
open(path, "w", encoding="utf-8", newline="\n").write(json.dumps(data, indent=1, ensure_ascii=False) + "\n")
print("action.json", len(data["features"]), "features")
