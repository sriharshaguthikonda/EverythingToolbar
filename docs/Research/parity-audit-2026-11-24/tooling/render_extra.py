#!/usr/bin/env python3
"""Render the companion audit documents from the merged registry and the deterministic inventories.

Usage: python -I render_extra.py AUDIT_DIR --out-dir REPO_DOCS_DIR --repo REPO
Writes into the audit folder of the repository docs:
  sdk-capability-matrix.md, test-inventory.md, test-inventory.json, ui-command-reconciliation.md/.json,
  findings-<family>.md for every registry family.
"""
import collections
import json
import os
import re
import shutil
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import feature_list, load_tolerant  # noqa: E402
from render_docs import AUDIT, CATEGORY_TITLE, FAMILY_ORDER, VER_ABBR, cell, evidence_cell, export_feature, verification_cell  # noqa: E402

WORKSTREAM = {"SEARCH": (2, "Search functionality"), "UI": (3, "User interface, navigation and accessibility"),
              "RESULTS": (4, "Results, properties and sorting"), "PROPERTY": (4, "Results, properties and sorting"),
              "ACTION": (5, "File operations and productivity tools"), "SETTINGS": (6, "Settings, indexing and backend"),
              "BOOKMARK": (7, "Bookmarks, sessions and persistent state"), "SDK": (8, "SDK, IPC and capability mapping"),
              "STABILITY": (10, "Stability and performance (fork)"), "EXTRA": (10, "Fork enhancements")}

# SDK3 functions the toolbar does not call and the parity features that would use them (supervisor, 2026-11-26)
SDK_RECOMMENDATIONS = [
    ("Everything3_SetSearchSortMix, Everything3_SetSearchFoldersFirst", "Set Search Functions",
     "Per-query mix of files and folders and folders-first ordering", "RESULTS-008",
     "Call both from the pipe client when the user picks the matching Sort By entry; the SDK2 path has no equivalent, so hide the entries there."),
    ("Everything3_AddSearchPropertyRequestFormatted, GetResultPropertyTextFormattedW", "Set Search / Result Functions",
     "Property values already formatted for display by Everything", "PROPERTY-021, PROPERTY-012, RESULTS-029, RESULTS-034",
     "Use for any new property column so dates, sizes and types render as in Everything instead of adding a formatter per property in the toolbar."),
    ("Everything3_GetResultPropertyTextW, GetResultPropertyBYTE .. GetResultPropertyPropVariant", "Result Functions",
     "Typed readers for every property value type", "PROPERTY-012, PROPERTY-026, PROPERTY-027",
     "Required for dynamic columns: read each requested property with the reader that matches its value type."),
    ("Everything3_FindPropertyW, GetPropertyNameW, GetPropertyType, IsPropertyIndexed, IsPropertyRightAligned, IsPropertySortDescending, GetPropertyDefaultWidth",
     "Property Information Functions",
     "Property discovery: name, type, index state, alignment, default sort direction and width", "SDK-003, PROPERTY-012, RESULTS-030",
     "Build the property picker from these calls instead of a hard-coded list; use the default width and alignment for new columns."),
    ("Everything3_SetSearchRequestTotalSize, GetResultListTotalSize", "Set Search / Result Functions",
     "Total size of the whole result set", "RESULTS-019",
     "Request the total size and show it in the status bar; it replaces summing pages in the toolbar."),
    ("Everything3_GetResultListFolderCount, GetResultListFileCount", "Result Functions",
     "Folder and file counts of the result set", "RESULTS-019, UI-032",
     "Feed the status bar format parts (files and folders) without a second query."),
    ("Everything3_IsResultListChange, WaitForResultListChange, Everything3_Sort", "Search Functions",
     "Wait for the result list to change instead of polling", "SDK-004, STABILITY-001, STABILITY-006",
     "Use in the reconnect and stale-result guards: block on WaitForResultListChange instead of timed retries; keep the existing cancellation tokens."),
    ("Everything3_GetRunCountFromFilenameW, Everything3_SetRunCountFromFilenameW", "Run History Functions",
     "Read and set the run count of an item", "ACTION-018, ACTION-028, RESULTS-018",
     "Set Run Count dialog and open most-run: sort by Run Count descending and open the first result."),
    ("Everything3_GetFolderSizeFromFilenameW", "Folder Size Functions",
     "Folder size for one path", "PROPERTY-005",
     "Show the size of a folder that is not in the current result page (for example in the status bar or the preview pane)."),
    ("Everything3_GetFileAttributesExW, FindFirstFileW, FindNextFileW, FindClose", "System Replacement Functions",
     "GetFileAttributesEx, FindFirstFile, FindNextFile and FindClose with the Win32 signatures, answered by Everything", "RESULTS-020, STABILITY-002",
     "Evaluate as the SDK route for reading size, dates and attributes of a selected item on demand; confirm in a live run whether they read from disk when the index holds no value before relying on them."),
    ("Everything3_GetJournalInfo, Everything3_ReadJournalW", "Journal Functions",
     "Recent file system changes recorded by Everything", "SETTINGS-044, BOOKMARK-012",
     "Not needed for parity now; a later recent-changes view can read the journal instead of rescanning."),
    ("Everything3_IsDBLoaded, Everything3_GetIPCPipeVersion, Everything3_GetBuildNumber", "General Functions",
     "Backend state and version facts", "STABILITY-006, STABILITY-008",
     "Report these in the troubleshooting information dialog so a user can see why no results arrive."),
    ("Everything3_ShutdownClient", "General Functions",
     "Cancel all pending requests at once", "STABILITY-013",
     "Call on shutdown so pending searches do not outlive the process; confirm against the existing shutdown ordering first."),
]
SDK2_RECOMMENDATIONS = [
    ("Everything_GetResultDateCreated, GetResultDateAccessed, GetResultAttributes, GetResultExtensionW, GetResultHighlightedPathW",
     "Result functions",
     "Properties the SDK2 client does not read", "PROPERTY-003, PROPERTY-004, PROPERTY-007, PROPERTY-008, PROPERTY-009",
     "The Everything 1.4 fallback shows size and date modified only. Reading these five calls gives the 1.4 path the same columns as the 1.5 path."),
    ("Everything_GetResultRunCount, GetResultDateRun, GetResultDateRecentlyChanged", "Result functions",
     "Run history columns on the 1.4 path", "PROPERTY-010",
     "Same columns as SDK3; cheap to add for users who force the legacy SDK."),
    ("Everything_SetRunCountFromFileNameW, Everything_GetRunCountFromFileNameW, Everything_IncRunCountFromFileNameW", "Run history functions",
     "Run count maintenance on the 1.4 path", "ACTION-018",
     "The IPC client already increments run counts through its own declaration Everything_IncRunCountFromFileName (EverythingToolbar.Platform/Search/EverythingIpcClient.cs:456-459), which the vendored header does not declare (it declares only the W and A variants). Add get and set for the Set Run Count dialog."),
    ("Everything_IsDBLoaded, Everything_GetTargetMachine, Everything_IsAdmin", "General functions",
     "Backend state", "STABILITY-006",
     "Use for the backend-state line in troubleshooting information on the legacy path."),
    ("Everything_RebuildDB, UpdateAllFolderIndexes, SaveDB, Exit", "Database and control functions",
     "Control of the Everything database from a client", "SDK-016, UI-020",
     "Deliberately unused: index maintenance stays in Everything's own window and service (see NOT_APPLICABLE SDK-016)."),
]


def md_table(header, rows):
    out = ["| " + " | ".join(header) + " |", "|" + " --- |" * len(header)]
    out += ["| " + " | ".join(str(c) for c in r) + " |" for r in rows]
    return out


def render_sdk_matrix(root, features, repo, out_dir):
    src = load_tolerant(os.path.join(root, "SDK-CAPABILITY-MATRIX.json"))
    fidx = {f["id"]: f for f in features}
    header_lines = {}
    for sdk, rel in (("SDK3", "EverythingSDK3/include/Everything3.h"), ("SDK2", "EverythingSDK/include/Everything.h")):
        text = open(os.path.join(repo, rel), encoding="utf-8", errors="replace").read().split("\n")
        for n, line in enumerate(text, 1):
            m = re.search(r"EVERYTHING3_API\s+(Everything3?_[A-Za-z0-9]+)\(", line)
            if m:
                header_lines.setdefault(m.group(1), n)
    L = ["# SDK capability matrix", "",
         "Generated from the vendored headers (`EverythingSDK3/include/Everything3.h` for Everything 1.5 and `EverythingSDK/include/Everything.h` for Everything 1.4) and a scan of tracked C# at commit `%s`. A function is **used** when its identifier appears in non-test code of the toolbar. `Header line` points at the declaration in the vendored header." % AUDIT["repository_commit"][:12],
         "",
         "The router prefers the SDK3 named-pipe client and falls back to the SDK2 window-message client when the pipe client cannot connect or when the legacy SDK is forced (`EverythingToolbar.Platform/Search/EverythingClientRouter.cs:49-70`, setting `IsForceLegacySdk`). Nothing in this table was invented: only functions declared in the two headers are listed.", ""]
    for sdk, label in (("SDK3", "Everything 1.5 SDK (named pipe)"), ("SDK2", "Everything 1.4 SDK (window messages)")):
        fns = [x for x in src["functions"] if x["sdk"] == sdk]
        used = [x for x in fns if x["toolbar_use"] == "used"]
        L += ["## %s: %d functions declared, %d used, %d unused" % (label, len(fns), len(used), len(fns) - len(used)), ""]
        groups = collections.OrderedDict()
        for x in fns:
            groups.setdefault(x["group"], [0, 0])
            groups[x["group"]][0] += 1
            groups[x["group"]][1] += x["toolbar_use"] == "used"
        L += md_table(["Group", "Declared", "Used"], [[g, v[0], v[1]] for g, v in groups.items()]) + [""]
    L += ["## Capabilities the SDK offers and the toolbar does not use yet", "",
          "Each row names the registry features that would use the calls and the recommended change. Rows marked as deliberately unused are backend-owned maintenance that stays in Everything.", ""]
    rows = []
    for sdk, recs in (("SDK3", SDK_RECOMMENDATIONS), ("SDK2", SDK2_RECOMMENDATIONS)):
        for fns, group, offers, fids, rec in recs:
            statuses = ", ".join("%s %s" % (i, fidx.get(i, {}).get("implementation_status") or "-") for i in [x.strip() for x in fids.split(",")])
            rows.append([sdk, "`%s`" % fns, group, offers, statuses, rec])
    L += md_table(["SDK", "Functions", "Group", "What it offers", "Registry features (status)", "Recommendation"], rows)
    L += ["", "Note on match options: the search box menu offers Match Diacritics, Match Prefix, Match Suffix, Ignore Punctuation and Ignore Whitespace. The toolbar applies them by wrapping the search text with the matching modifiers (`EverythingToolbar.App/Search/SearchState.cs:350-445`) and does not call the SDK3 setters `SetSearchMatchDiacritics`, `SetSearchMatchPrefix`, `SetSearchMatchSuffix`, `SetSearchIgnorePunctuation` or `SetSearchWhitespace`; those five setters therefore show as unused.", ""]
    for sdk, label in (("SDK3", "Everything 1.5 SDK"), ("SDK2", "Everything 1.4 SDK")):
        fns = [x for x in src["functions"] if x["sdk"] == sdk]
        L += ["## Function detail: %s" % label, ""]
        rows = []
        for x in sorted(fns, key=lambda y: (y["group"], y["function"])):
            rows.append(["`%s`" % x["function"], x["group"], "used" if x["toolbar_use"] == "used" else "-",
                         ", ".join(sorted({os.path.basename(p) for p in x.get("files") or []})) or "-",
                         header_lines.get(x["function"], x.get("header_line")), cell(x.get("description"), 110)])
        L += md_table(["Function", "Group", "Used", "Files", "Header line", "Description from the header"], rows) + [""]
    open(os.path.join(out_dir, "sdk-capability-matrix.md"), "w", encoding="utf-8", newline="\n").write("\n".join(L) + "\n")


def render_findings(root, features, out_dir):
    notes = collections.defaultdict(list)
    reg = load_tolerant(os.path.join(root, "REGISTRY-MERGED.json"))
    for n in reg.get("worker_notes", []):
        fams = set()
        path = os.path.join(root, n["pass"] if n["pass"] != "first" else "findings", n["file"])
        if n["pass"] == "first":
            path = os.path.join(root, "findings", n["file"])
        elif os.path.exists(os.path.join(root, "verify", n["file"])):
            path = os.path.join(root, "verify", n["file"])
        else:
            path = os.path.join(root, "override", n["file"])
        try:
            for fid, _ in feature_list(load_tolerant(path)):
                fams.add(fid.split("-")[0])
        except Exception:
            continue
        for fam in fams:
            notes[fam].append((n["pass"], n["worker"], n["file"], n["notes"]))
    for fam in FAMILY_ORDER:
        fs = [f for f in features if f["family"] == fam]
        if not fs:
            continue
        num, title = WORKSTREAM[fam]
        cnt = collections.Counter(f["implementation_status"] or "NOT AUDITED" for f in fs)
        L = ["# Workstream %d findings: %s" % (num, title), "",
             "Family `%s`: %d features. Statuses: %s. Generated from the feature registry; every line below is backed by the registry entry with the same ID." % (
                 fam, len(fs), ", ".join("%s %d" % kv for kv in cnt.most_common())), ""]
        rows = []
        for f in fs:
            gap = f["missing_functionality"] or f["known_limitations"] or "-"
            surf = "%s -> %s" % (",".join(f["surfaces"]["expected"]) or "-", ",".join(f["surfaces"]["implemented"]) or "-")
            rows.append([f["id"], cell(f["name"], 60), f["applicable_everything_version"] or "-", f["implementation_status"] or "NOT AUDITED",
                         f["backend_support"] or "-", f["frontend_exposure"] or "-", cell(f.get("ownership"), 16), surf,
                         verification_cell(f), evidence_cell(f, 90), cell(gap, 230), f["roadmap_phase"] if f["roadmap_phase"] else "-"])
        L += md_table(["ID", "Feature", "Ver", "Status", "Backend", "Frontend", "Owner", "Surfaces expected -> implemented", "Checks",
                       "Source evidence", "Missing or limited", "Phase"], rows)
        L += ["", "Checks: `src` source read, `unit` a named unit test exists, `int` integration test, `live` live Windows run, `regr` regression test. Source evidence gives file and lines in commit `%s`." % AUDIT["repository_commit"][:12], ""]
        for role, label in (("first", "First pass (ornith worker) notes"), ("second", "Second pass (flash worker) notes"), ("supervisor", "Supervisor notes")):
            items = [(w, fn, ns) for (p, w, fn, ns) in notes[fam] if p == role]
            if items:
                L += ["## %s" % label, ""]
                for w, fn, ns in items:
                    L.append("- **%s** (`%s`):" % (w, fn))
                    L += ["  - " + cell(x, 420) for x in ns]
                L.append("")
        corr = [f for f in fs if any(p.get("status_changed") for p in f["audit"]["passes"][1:])]
        if corr:
            L += ["## Features where the passes disagreed", "",
                  "The passes assigned different statuses; the final status is the supervisor's decision after reading the source.", ""]
            L += md_table(["ID", "Feature", "Passes", "Final"], [
                [f["id"], cell(f["name"], 50), " -> ".join("%s: %s" % (p["pass"], p.get("status")) for p in f["audit"]["passes"]), f["implementation_status"]] for f in corr]) + [""]
        open(os.path.join(out_dir, "findings-%s.md" % fam.lower()), "w", encoding="utf-8", newline="\n").write("\n".join(L) + "\n")


def main():
    root = sys.argv[1]
    out_dir = sys.argv[sys.argv.index("--out-dir") + 1]
    repo = sys.argv[sys.argv.index("--repo") + 1]
    os.makedirs(out_dir, exist_ok=True)
    reg = load_tolerant(os.path.join(root, "REGISTRY-MERGED.json"))
    items = load_tolerant(os.path.join(root, "REGISTRY-ITEMS.json"))
    features = [export_feature(f, items) for f in reg["features"]]
    render_sdk_matrix(root, features, repo, out_dir)
    render_findings(root, features, out_dir)
    for name in ("TEST-INVENTORY.md", "TEST-INVENTORY.json"):
        src = os.path.join(root, name)
        dst = os.path.join(out_dir, name.lower())
        if os.path.exists(src):
            text = open(src, encoding="utf-8").read()
            if name.endswith(".md"):
                text = "# Test inventory (deterministic)" + text[len("# Test inventory (deterministic)"):] if text.startswith("# Test inventory") else text
            open(dst, "w", encoding="utf-8", newline="\n").write(text)
    for src, dst in (("COMMAND-RECON.md", "ui-command-reconciliation.md"), ("COMMAND-RECON.json", "ui-command-reconciliation.json")):
        s = os.path.join(root, src)
        if os.path.exists(s):
            text = open(s, encoding="utf-8").read()
            text = text.replace("`tooling/command_rules.py`", "[tooling/command_rules.py](tooling/command_rules.py)")
            open(os.path.join(out_dir, dst), "w", encoding="utf-8", newline="\n").write(text)
    print("wrote companion documents to", out_dir)


if __name__ == "__main__":
    main()
