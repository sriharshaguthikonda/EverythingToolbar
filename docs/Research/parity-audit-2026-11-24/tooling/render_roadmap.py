#!/usr/bin/env python3
"""Render docs/ROADMAP.md from the feature registry plus the hand-written phase narratives below.

Usage: python -I render_roadmap.py AUDIT_DIR --out ROADMAP.md
Feature lists, counts and gap texts are computed from the registry; the phase narratives are fixed text.
A feature is assigned to a phase when its status needs work (not FULL, DELEGATED or NOT_APPLICABLE).
"""
import collections
import datetime
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402
from render_docs import AUDIT, PHASE_NAMES, cell, export_feature  # noqa: E402

DEFAULT = {"SEARCH": 1, "UI": 3, "RESULTS": 4, "PROPERTY": 4, "ACTION": 6, "SETTINGS": 7, "BOOKMARK": 5, "SDK": 2, "STABILITY": 8, "EXTRA": 8}
EXPLICIT = {"SEARCH-033": 4, "SEARCH-052": 4, "SEARCH-063": 4, "SEARCH-035": 8, "SEARCH-043": 7, "SEARCH-045": 3, "SEARCH-048": 4,
            "SEARCH-056": 5, "SEARCH-057": 7, "UI-027": 4, "UI-051": 4, "UI-020": 7, "UI-049": 7, "RESULTS-009": 2,
            "ACTION-014": 3, "ACTION-015": 3, "ACTION-017": 3, "ACTION-027": 3, "ACTION-028": 3}
NO_WORK = ("FULL", "DELEGATED", "NOT_APPLICABLE")
PHASE_FAMILIES = {1: ["SEARCH"], 2: ["SDK"], 3: ["UI"], 4: ["RESULTS", "PROPERTY"], 5: ["BOOKMARK"], 6: ["ACTION"], 7: ["SETTINGS"],
                 8: ["STABILITY", "EXTRA"], 9: ["SEARCH", "RESULTS", "PROPERTY", "ACTION", "UI", "SETTINGS", "BOOKMARK", "SDK"]}
ORD = {"P0": 0, "P1": 1, "P2": 2, "P3": 3}


def phase_of(f):
    st = f["implementation_status"]
    if st in NO_WORK:
        return None
    return EXPLICIT.get(f["id"], DEFAULT.get(f["family"]))


def fmt(f):
    return "%s %s" % (f["id"], f["name"])


P = {
    0: {
        "status": "DONE (2026-11-27)",
        "objective": "One registry with stable IDs for every documented Everything 1.5 feature, a snapshot of the official documentation with a coverage ledger, deterministic inventories of source, SDK, commands and tests, two independent audit passes and a supervisor decision for every disagreement.",
        "existing": "Registry with 349 features and 6,027 documented items; 211 official documents captured and audited (202 carry features or item tables, 12 are lookup tables, landing pages or support notes); 4,320 extracted documentation rows mapped; 604 Everything commands reconciled with the toolbar's commands; 534 tests inventoried; SDK3 (171 functions, 39 used) and SDK2 (87 functions, 24 used) mapped.",
        "remaining": "No implementation work. Maintenance: re-run the tooling under `Research/parity-audit-2026-11-24/tooling/` when the fork or the Everything documentation changes, and re-verify the live-acceptance queue in phase 9.",
        "dependencies": "None.",
        "architecture": "`docs/everything-1.5-feature-registry.json` is the canonical record; the parity matrix, the phase lists in this roadmap and the coverage figures are rendered from it. Worker findings are kept as research documents, never edited by hand into the registry.",
        "prior_art": "Not applicable (documentation work).",
        "risks": "Coverage is relative to the discovered documentation: undocumented Everything behaviour can be missing. Everything 1.5 is a beta and its documentation changes; forum topics can move. Worker findings were corrected by a second pass and by reading the source, but a live run (phase 9) is the only proof of behaviour.",
        "tests": "Registry validation: unique IDs, valid statuses and enums, evidence for FULL and PARTIAL, justification for NOT_APPLICABLE and UNKNOWN, resolvable dependencies and duplicates, no FULL or DELEGATED feature listing missing functionality, acceptance criteria for every feature that needs work.",
        "gate": "Zero validation errors; registry counts equal the counts in the parity matrix and in this roadmap; every documentation page audited or listed with a reason; no application source, test or backend configuration changed by the audit.",
    },
    1: {
        "status": "NOT STARTED",
        "objective": "Every documented search behaviour returns what Everything 1.5 returns for the same text, on both surfaces, and the typo-tolerant layer never changes the results of an exact match.",
        "dependencies": "Phase 2 for SDK calls; phase 4 for the commands that start from a column header; phase 3 for completion and the Insert Function dialog.",
        "architecture": "Keep one pipeline: search box text, macro and global-modifier rewriting in SearchState (EverythingToolbar.App/Search/SearchState.cs), then IEverythingClient with the TypoFallbackClient decorator. Every new search feature is a text transformation or a dialog that produces text; nothing may open a second query path. The typo fallback stays restricted to a zero-result raw query with regex off.",
        "prior_art": "Lertaro (MIT, WPF) for its query building and sort handling; Flow Launcher Everything plugin (MIT) for the SDK sort map; voidtools/es (MIT) as the reference for command-line semantics.",
        "risks": "Text rewriting can change meaning inside quoted strings, after regex:, or in a modifier followed by an angle group. Completion queries add load while typing. Filters and macros imported from Everything depend on file formats owned by Everything.",
        "tests": "Unit tests for every transformation (quotes, regex, groups, modifiers with angle groups); tests that the fallback never fires on a non-empty raw result; live tests that compare result counts with ES for a fixture corpus.",
        "gate": "Every SEARCH feature is FULL, DELEGATED or an accepted exclusion; the typo-fallback regression suite passes; a live comparison shows identical result counts for exact searches before and after the phase.",
    },
    2: {
        "status": "NOT STARTED",
        "objective": "Use the SDK3 surface the toolbar already ships for capabilities it lacks or does only on the 1.4 path, and keep the SDK2 fallback useful.",
        "dependencies": "None. Phases 1, 3 and 4 consume the capability flags this phase adds.",
        "architecture": "All SDK calls stay behind IEverythingClient with the pipe client first and the window-message client as fallback (EverythingToolbar.Platform/Search/EverythingClientRouter.cs). New capabilities are announced with Supports flags so the interface layer can hide them on the 1.4 path. No P/Invoke outside the Platform project.",
        "prior_art": "voidtools/everything_sdk3 samples (MIT), Lertaro (MIT) and voidtools/es (MIT) for SDK3 usage patterns.",
        "risks": "SDK3 is shipped with a beta and its ABI can change. The from-disk reads of the system replacement functions are not documented in detail and must be verified live before use.",
        "tests": "One contract test suite over IEverythingClient run against both clients with the live-gated fixtures; unit tests with the fake transport for every new call.",
        "gate": "Both clients pass the same contract tests for the shared columns; capability flags are confirmed live on Everything 1.5.0.1424b and 1.4.1.1032.",
    },
    3: {
        "status": "NOT STARTED (expanded window exists; see the feature list for the gaps)",
        "objective": "The expanded window and the compact popup expose the documented commands, windows, sidebars, menus and shortcuts. Compact and expanded are compared separately: a feature may be complete on one and absent on the other.",
        "dependencies": "Phase 2 for anything that needs a new SDK call; phase 4 for result-list commands.",
        "architecture": "One command table (identifier, label, gesture, handler, surfaces) drives the menu bar, the context menus, shortcut customisation, access keys and the command reconciliation, and maps each entry to its Everything command ID. Custom controls set automation names. Window modes are settings applied by the window classes of both surfaces.",
        "prior_art": "WPF-UI (MIT, already a dependency) for controls and theming; Lertaro (MIT, WPF) for menus and columns; Flow Launcher (MIT) for launcher window modes; NHotkey (MIT) for shortcut registration. Wox is GPL-3.0 and reference only.",
        "risks": "The compact popup must stay lightweight. Several toolbar gestures differ from the Everything defaults (Ctrl+B, Ctrl+F, Ctrl+Shift+E, Ctrl+P), so an Everything-defaults shortcut pack is needed before customisation makes sense. Interface scale on the taskbar-docked window interacts with the DPI placement code.",
        "tests": "A UI-automation test per menu command on each surface; a test that detects gesture conflicts; a live pass with Accessibility Insights; DPI checks at 100, 150 and 200 percent.",
        "gate": "Every command of the menus in scope is reachable from the keyboard; the command reconciliation lists no absent command for those menus without an accepted exclusion; accessibility and DPI checks pass live on the elevated launcher.",
    },
    4: {
        "status": "NOT STARTED (fixed twelve-column details view exists; see the feature list)",
        "objective": "The result list matches Everything 1.5: any property as a column, the documented sort options, selection and find commands, export formats and thumbnail sizes.",
        "dependencies": "Phase 2 (property discovery, typed property readers, total size); phase 3 for the find bar and jump-to.",
        "architecture": "Replace the fixed column enum with a column model of property IDs stored by canonical property name, with versioned layout persistence by property name. Read values through the typed SDK readers or the formatted-text calls so dates, sizes and types render as in Everything. Keep virtualization and paging.",
        "prior_art": "Lertaro ResultsControlColumns (MIT, WPF GridView dynamic columns); Files column definitions and property system (MIT, WinUI 3, reference); PropertyTools (MIT); AvalonEdit SearchPanel (MIT) for the find bar; WPF TextSearch (built in) for jump-to; CsvHelper or Sylvan.Data.Csv (MIT) for export; Humanizer and ByteSize (MIT) for formats.",
        "risks": "Many columns raise the query cost on large result sets. Properties that are not indexed come back empty and need a visible hint. The exact semantics of formatted property text must be confirmed live.",
        "tests": "Layout persistence round-trips per property; reader mapping tests per value type; golden-file tests for each export format; selection and find tests over a fixture of one million results.",
        "gate": "Any documented property can be added as a column and used as a sort key on SDK3; export in CSV, TXT, EFU, M3U, TSV and JSON matches the ES output for a fixture; scrolling one million results stays within the latency budget set in phase 8.",
    },
    5: {
        "status": "NOT STARTED (bookmarks, a bookmark bar, filters, search history and sessions exist; see the feature list)",
        "objective": "Bookmarks, filters, search and run history and sessions behave as documented and stay compatible with Everything's own files.",
        "dependencies": "Phase 1 for filter and macro handling; phase 3 for the sidebar and menu commands.",
        "architecture": "Keep the toolbar's own stores as the source of truth for toolbar state and treat Everything's files as import and export formats owned by Everything. Persist per tab and per window with versioned files and a disk guard.",
        "prior_art": "Lertaro search history store (MIT, C#): one versioned JSON file per store with a migration function. ueli favorite manager (MIT, TypeScript) is the minimal flat-list model. Files Community multitasking sessions (MIT, per-file headers) are the behaviour reference for per-tab and per-window state. Everything's Bookmarks.csv, Filters.csv and Search History.csv stay the interchange format.",
        "risks": "Two sources of truth (toolbar and Everything) for bookmarks and filters; format drift when Everything changes its CSV files.",
        "tests": "Store round-trip and migration tests for every persisted file; import tests against Everything's CSV fixtures; live export and re-import.",
        "gate": "Every BOOKMARK feature is FULL, DELEGATED or an accepted exclusion; a bookmark created in the toolbar opens in Everything after export and the reverse import works.",
    },
    6: {
        "status": "NOT STARTED (open, path, properties, clipboard, cut, copy, paste, delete, rename and batch rename exist; see the feature list)",
        "objective": "File operations that are at least as safe as Explorer's: visible progress, cancellation, confirmation where it matters and undo, plus the documented tools.",
        "dependencies": "Phase 3 for menu and context-menu entries.",
        "architecture": "All operations go through FileOperationsService over IFileOperation. Add a progress sink (IFileOperation.Advise) that feeds a toolbar progress window, an operation journal that backs undo and redo, a destination folder picker for copy to and move to, and a permanent-delete path that always confirms.",
        "prior_art": "dahall/Vanara (MIT) for IFileOperation wrappers; Files ShellFilesystemOperations (MIT, WinUI 3, adapt); PowerRename in PowerToys (MIT); ManagedShell (Apache-2.0). Double Commander and Explorer++ are GPL and reference only.",
        "risks": "Permanent deletion is irreversible. Undo of a partially completed operation cannot be exact; the outcome must be reported honestly. Elevation differences between the toolbar and Explorer change what the shell allows.",
        "tests": "Planner tests for every gesture; a fake IFileOperation for progress, cancel and failure paths; live tests on a disposable folder for delete, rename, copy, move, undo and redo.",
        "gate": "No operation bypasses the recycle bin without a confirmation; undo and redo are verified live; cancelling mid-operation reports the partial outcome without claiming a rollback.",
    },
    7: {
        "status": "TO BE CONFIRMED by the settings slice",
        "objective": "The settings window exposes the toolbar settings that correspond to Everything's options, and backend-owned options are reached deliberately: either opened in Everything with a documented route or listed as not applicable.",
        "dependencies": "Phases 3 and 4 for the settings they introduce.",
        "architecture": "Settings stay in the Config.Net settings file with defaults for missing keys so older configuration files keep working. Everything's own options are never written directly: no database, registry or INI edits without a documented and safe method.",
        "prior_art": "To be completed from the prior-art record after the slice is audited.",
        "risks": "Undocumented manipulation of Everything's configuration can corrupt its settings; settings added by new features must not break older files.",
        "tests": "Persistence tests for every setting, including defaults for a file that lacks the key; a settings-search test for every new page.",
        "gate": "Every SETTINGS feature is FULL, DELEGATED, BACKEND_SUPPORTED with a documented reason or an accepted exclusion; an old configuration file loads without data loss.",
    },
    8: {
        "status": "IN PROGRESS (fork requirement, tracked separately from parity): 14 of 15 stability requirements and all 14 enhancements are FULL by source inspection and wait for live acceptance; one requirement (STABILITY-001) is PARTIAL",
        "objective": "The fork-specific stability and performance requirements hold after the parity phases: cancellation, typing latency, large result sets, memory of the spelling index, reconnect and restart recovery.",
        "dependencies": "Follows phases 1 to 7; re-measured after each of them.",
        "architecture": "Keep the search lane shared by both surfaces, the cancellation tokens and the TypoFallbackClient decorator. Measure before changing anything.",
        "prior_art": "Everything SDK3 client source (MIT): Everything3_WaitForResultListChange blocks until the result list changes and is cancelled by Everything3_ShutdownClient. Lertaro pipe disconnect watcher (MIT, C#) is the pattern for early disconnect detection. PowerEverything3 (MIT, PowerShell) shows the C# DllImport signatures for the SDK.",
        "risks": "New features (completion queries, many columns, live monitoring) add load on the same lane. Several requirements have no test at all (resume recovery, reconnect, deskband hosting, setup assistant).",
        "tests": "The existing stability suite plus latency and memory budgets measured on the production index.",
        "gate": "Budgets met on the production machine; sleep, hibernation and backend-restart recovery verified live.",
    },
    9: {
        "status": "NOT STARTED",
        "objective": "Live acceptance of every FULL and PARTIAL feature on an elevated launcher, then release: version bump, installer and CI.",
        "dependencies": "The feature phases that produce the FULL and PARTIAL features.",
        "architecture": "Acceptance runs per feature ID and records the observation in the registry (`runtime_observation`); only then is the verification level raised to live. Fork enhancements are checked in the same run so parity work has not regressed them.",
        "prior_art": "Not applicable.",
        "risks": "UIPI blocks synthetic input and UI Automation against the elevated process, so some checks need the owner at the keyboard.",
        "tests": "The full unit suite, the live-gated integration tests and the manual acceptance checklist.",
        "gate": "Every feature in the live-acceptance queue has a recorded observation; zero validation errors; the owner's privacy review of the diff before any push.",
    },
}


def main():
    root = sys.argv[1]
    out = sys.argv[sys.argv.index("--out") + 1]
    reg = load_tolerant(os.path.join(root, "REGISTRY-MERGED.json"))
    items = load_tolerant(os.path.join(root, "REGISTRY-ITEMS.json"))
    features = [export_feature(f, items) for f in reg["features"]]
    today = datetime.date.today().isoformat()
    parity = [f for f in features if f["parity_scope"] == "everything"]
    cnt = collections.Counter(f["implementation_status"] for f in parity if f["implementation_status"] != "NOT_APPLICABLE")
    awaiting = [f for f in parity if f["implementation_status"] in ("FULL", "PARTIAL")]
    by_phase = collections.defaultdict(list)
    for f in features:
        p = phase_of(f)
        if p:
            by_phase[p].append(f)
    work = sum(len(v) for k, v in by_phase.items() if k != 9)
    L = ["# ROADMAP: Everything 1.5 parity inside EverythingToolbar", "",
         "Mission: a near-complete, modern front-end for Everything 1.5 inside the fork, keeping the compact taskbar toolbar, the expanded search window and the typo-tolerant search.", "",
         "This roadmap is derived from the feature registry (`docs/everything-1.5-feature-registry.json`) and was rendered on %s for commit `%s` by `Research/parity-audit-2026-11-24/tooling/render_roadmap.py`. Feature lists and counts are computed; the phase narratives are fixed text. Status detail per feature: `docs/everything-1.5-parity-matrix.md`." % (
             today, AUDIT["repository_commit"][:12]), "",
         "## Where the fork stands", "",
         "Parity with Everything %s, measured on %d applicable features (fork enhancements and justified exclusions are not counted): FULL %d, PARTIAL %d, MISSING %d, BACKEND_SUPPORTED %d, DELEGATED %d, BLOCKED %d, UNKNOWN %d. %d features are FULL or PARTIAL by source inspection and wait for a live run (phase 9). %d features need implementation work and are assigned to phases 1 to 8 below." % (
             AUDIT["everything"]["reference_1_5"], cnt["FULL"] + cnt["PARTIAL"] + cnt["MISSING"] + cnt["BACKEND_SUPPORTED"] + cnt["DELEGATED"] + cnt["BLOCKED"] + cnt["UNKNOWN"],
             cnt["FULL"], cnt["PARTIAL"], cnt["MISSING"], cnt["BACKEND_SUPPORTED"], cnt["DELEGATED"], cnt["BLOCKED"], cnt["UNKNOWN"], len(awaiting), work), "",
         "What exists today: search pass-through for every documented operator, function and modifier (the typed text goes to Everything), match option toggles, the advanced search dialog, filters, the compact popup and the expanded window with tabs, folder, filter and bookmark navigation, a bookmark bar, history and session menus, a twelve-column details view with List, icon and thumbnails modes, column hide/show and reorder with saved layout, export to CSV, TXT and EFU, batch rename, the shell context menu, cut, copy, paste, delete, rename, drag out, the preview pane, themes and a settings window.", "",
         "## Rules that do not change", "",
         "- Everything is the only search and index engine. No second index, no copy of its index format, no query path beside `SearchState` and `IEverythingClient`.",
         "- SDK3 (named pipe) is preferred; the SDK2 window-message client stays as the fallback and must not lose the common columns.",
         "- Backend-owned behaviour (indexing, property stores, Everything's options and tools) is delegated with documented limits or left in Everything. Nothing is rebuilt for visual parity.",
         "- File operations stay with the Windows shell (`IFileOperation`): its confirmation, progress and recycle-bin behaviour are kept.",
         "- The compact toolbar, the expanded window and the typo-tolerant search are kept; configuration stays backwards compatible.",
         "- The fork enhancements (STABILITY and EXTRA families) are tracked separately from parity and are re-checked in phase 9.", "",
         "## Phases", "",
         "A feature appears in a phase when its status needs work. **MISSING** = not implemented; **PARTIAL** = some behaviour exists; **BACKEND_SUPPORTED** = Everything offers it and the toolbar does not use it yet. Each phase ends with its own acceptance gate; a phase is done only when its gate is met and recorded here.", ""]
    for p in range(0, 10):
        n = P[p]
        fs = sorted(by_phase.get(p, []), key=lambda f: (ORD.get(f["priority"], 4), f["id"]))
        c = collections.Counter(f["implementation_status"] for f in fs)
        L += ["### Phase %d: %s" % (p, PHASE_NAMES[p]), "", "**Completion status:** %s" % n["status"], "",
              "**Objective.** %s" % n["objective"], ""]
        if p == 0:
            L += ["**Existing implementation.** %s" % n["existing"], ""]
        if fs:
            L += ["**Feature IDs (%d):** %s" % (len(fs), ", ".join(f["id"] for f in fs)), ""]
        if p == 9:
            L += ["**Feature IDs (%d awaiting a live run):** %s" % (len(awaiting), ", ".join(f["id"] for f in awaiting)), ""]
        fams = PHASE_FAMILIES.get(p, [])
        done = [f for f in features if f["family"] in fams and f["implementation_status"] in ("FULL", "DELEGATED")]
        if done:
            L += ["**Existing implementation** (%d features of the same families are FULL or DELEGATED): %s" % (
                len(done), "; ".join(f["id"] for f in done)), ""]
        if p == 8:
            debt = [f for f in features if f["family"] in ("STABILITY", "EXTRA") and f["implementation_status"] == "FULL" and not f["test_evidence"]]
            if debt:
                L += ["**Test debt** (%d FULL fork features without a named test, to be covered in this phase): %s" % (len(debt), "; ".join(fmt(f) for f in debt)), ""]
        if fs:
            L.append("**Remaining work.**")
            L.append("")
            for st in ("MISSING", "PARTIAL", "BACKEND_SUPPORTED", "BLOCKED", "UNKNOWN"):
                g = [f for f in fs if f["implementation_status"] == st]
                if not g:
                    continue
                L.append("- *%s (%d)*" % (st.capitalize() if st != "BACKEND_SUPPORTED" else "Backend-supported, not used by the toolbar", len(g)))
                for f in g:
                    gap = f["missing_functionality"] or f["known_limitations"] or "-"
                    L.append("  - %s (%s, %s): %s" % (fmt(f), f["priority"], f["complexity"], cell(gap, 210)))
            L.append("")
        L += ["**Dependencies.** %s" % n["dependencies"], "",
              "**Recommended architecture.** %s" % n["architecture"], "",
              "**Prior-art reuse.** %s" % n["prior_art"], "",
              "**Risks.** %s" % n["risks"], "",
              "**Required tests.** %s" % n["tests"], "",
              "**Acceptance gate.** %s" % n["gate"], ""]
    L += ["## Recommended next phase", "",
          "Start with phase 1 (search correctness) together with the two phase 2 items that other phases depend on (property discovery and the SDK2 fallback columns). They are small, they are covered by unit tests, and they remove the search-side gaps that every later phase builds on. Phase 3's command table is the next structural step because it unlocks menu, shortcut and accessibility parity in one design.", "",
          "## History: phases A to H (2026-10-25 to 2026-11-12)", "",
          "The first roadmap used lettered phases. They are kept as history; the table below is the text of 2026-11-12.", "",
          "| Phase | Scope | Status (as recorded) |", "|---|---|---|",
          "| A Preflight | repo audit, skills (T-REX + REA), baseline build/tests | DONE: REA MCP live after restart; T-REX invoked (trace in `.investigations/toolbar-search-pipeline/`) |",
          "| B Inventory | Everything feature inventory + parity matrix | DONE and maintained per commit; superseded by the feature registry of 2026-11-27 |",
          "| C Prior-art | inspect Lertaro, SearchLight, Flow.Launcher, Files, QuickLook, PowerToys | DONE: `docs/Research/prior-art-expanded-ui.md` (licence conflicts flagged: QuickLook GPL, Files MIT/MPL split, SearchLight no LICENSE) |",
          "| D Expanded UI | menu bar, virtualized result table, property columns, tabs, sidebars, preview, keyboard, context menu | 5 features landed in session 2 (255/255 tests): native shell context menu (a818812), tabs (f37149b), folder sidebar (f186153), details table and expanded window (e9938d6, 1b40717). Live elevated acceptance was still pending |",
          "| E Advanced features | bookmarks, sessions, export, batch rename, file ops, advanced search UI | bookmarks (f88866b), export (d5879e7), sessions (bfa5ae5), Edit-menu file ops (c578ef8), advanced search dialog (e180861) with drafts (cededd3), bookmark import (1372f84), history menu (7fa109a), extension grouping (9d4e1a8), Tools file-list entry (3d2ca3d). Remaining then: group-by beyond extension, bookmark export, index-journal launch item |",
          "| F Stability | IPC recovery, sleep/hibernation (issue #4), DPI, perf budgets | shutdown-race hardening (4a27fae), detach crash fix (6053b8b), thumbnail extraction bound (bcca150), shell-op reporting (af22a84); sleep/wake and Explorer-restart live proof still open |",
          "| G Settings and defaults (owner 2026-11-12) | expose unexposed feature settings; `DefaultToWindowMode` | CORE DONE: d60f8e2 (visible columns), e3a58f0 (search window layout), e0dda2f (`DefaultToWindowMode`, 699/699). Remaining: default-sort exposure, taskbar-window options |",
          "| H Acceptance and release | elevated reinstall, computer-use GUI acceptance, privacy-safe push decision | 3.5.1.0 and 3.5.2.0 INSTALLED; `DefaultToWindowMode=true` set as the owner's end state; shortcut opens the expanded window, live-verified. UIPI blocked synthesized input and UI Automation against the elevated process |",
          "",
          "## Updates", "",
          "- 2026-11-04: Milestone 1 standalone window landed (615a94b, local-only): `--window` launch with single-instance forwarding, placement persistence, GridSplitters, tray Open Search Window; 527/527 tests; live-verified.",
          "- 2026-11-05: theme gate closed (5d77532): black-on-black fixed in the expanded window; dark and light live-verified on a 9.1M-object index. 532/532 tests.",
          "- 2026-11-06: five virtualized result modes, folders, filters and bookmarks navigation, per-window scopes, validated column layout persistence, saved-session disk guard; IFileOperation vtable mismatch repaired after a real fixture crashed.",
          "- 2026-11-12: settings exposure (d60f8e2, e3a58f0) and `DefaultToWindowMode` (e0dda2f) landed; 699/699 tests; 3.5.2.0 built (54895cd) and installed; elevated launcher relaunched; shortcut opens the expanded window end-to-end.",
          "- 2026-11-27: exhaustive parity audit against the official Everything 1.5 documentation. Feature registry with 349 stable IDs, documentation coverage ledger, command reconciliation, SDK capability matrix, test inventory and prior-art record added under `docs/` and `docs/Research/parity-audit-2026-11-24/`. No application code, test or backend configuration changed. PR #2 is merged into `main` (the earlier note that it was unmerged is superseded).",
          "- 2026-11-27 (feature push): 18 parity features landed commit-by-commit on feat/standalone-window (86efd1c..de006cb), all pushed. Covers prior-art groups C04 (find bar: find and select, find next), C05 (jump to item by typing), C09 (window modes: always on top, fullscreen, size presets, hideable menu bar), C11 (selection commands: select all, invert, focus next/previous selected), C12 (export: TSV, M3U and JSON), C13 (status bar selection summary) plus alternate row colors, the search box clear button, refresh (F5), path-column double-click open, rename name-only selection and search by dropping files or text on the search box. Suite grew from 699 to 756 tests, all green; CSharpier and XamlStyler gates green after a one-commit formatting repair (b50403e + a9edc68). The results list now shades alternate rows, and the rename box preselects the file name only (Everything parity).",
          "- 2026-11-29 (feature push): nine more parity features commit-by-commit on feat/standalone-window (f6ccc63..54d7e4d), all pushed and CI-green: Insert Modifier reference (SEARCH-037), window title format (UI-005), status bar format (UI-032), zoom (UI-007), UI scale (UI-008), Complete Word (UI-056), window drag from the search box (UI-013), focus next/previous selected (RESULTS-027) and the find bar (SEARCH-048). Suite grew from 833 to 941 tests; the thumbnail burst test's start wait was raised to 30 s after a CI timing flake (0049e05). Registry statuses of the landed features were re-rendered through the audit override scripts in the same pass; nothing is live-verified yet.",
          ""]
    open(out, "w", encoding="utf-8", newline="\n").write("\n".join(L) + "\n")
    print("roadmap written; features needing work:", work, {p: len(v) for p, v in sorted(by_phase.items())})


if __name__ == "__main__":
    main()
