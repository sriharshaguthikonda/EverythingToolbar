#!/usr/bin/env python3
"""Render the prior-art recommendations document from the verified prior-art record.

Usage: python -I prior_art_render.py AUDIT_DIR --out OUT_MD
Input: prior-art/VERIFIED.json (written by prior_art_check.py). The per-group routes below are supervisor text;
every candidate line and every count comes from the verified record.
"""
import collections
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402

CLASS_ORDER = ["Reuse", "Adapt", "Integrate externally", "Reference only", "Reject"]

ROUTE = {
    "C01": "Build the property picker on the SDK3 property information calls and feed a column model keyed by property id. Follow Lertaro's dynamic GridView columns (attached column identity plus a persisted order list) for the WPF side; take Files' column-definition record shape as the declarative model. Trial Lertaro's column code live first.",
    "C02": "No new sorting engine: the engine sorts. Collect up to three keys in a small dialog, add Mix files and folders and Folders first as Sort By entries backed by the two unused SDK3 calls, and leave Randomize as a documented hand-off until an SDK route exists. The sort enum mapping of the Flow Launcher plugin is the reference for the constants.",
    "C03": "Trial WPF-UI's AutoSuggestBox (already a dependency) as the completion host, with one suggestion provider per source: index paths through prefix queries, functions, modifiers and commands from the registry item tables, the user's filter and bookmark macros, and history. Port ueli's history rules (deduplicated, newest first, limited) for suggestions.",
    "C04": "Build the find bar from two owned pieces: the toolbar's own virtualized, index-addressable SearchSession as the target and AvalonEdit's SearchPanel architecture (adorner-hosted panel, next and previous commands, highlight all, regex toggle) as the design. No ready-made list find bar was found.",
    "C05": "Enable the built-in WPF type-ahead first (IsTextSearchEnabled with TextSearch.TextPath on the result name) and keep virtualization on; it is platform code and needs no dependency. Re-test with the real one-million-result fixture before adding anything.",
    "C06": "Trial Vanara's IFileOperation interop with a progress sink for per-item progress and cancellation, and follow Files' method shape (operations return a history entry and report progress while accepting a cancellation token). The copy to and move to dialogs need only the shell folder picker. Keep the shell's own confirmation and recycle-bin behaviour.",
    "C07": "No reusable undo manager exists. Compose one: every toolbar operation returns a history entry (the inverse operation and the affected paths), an undo and redo command walks that stack, and operations keep FOF_ALLOWUNDO so Explorer's queue also knows them. Report a partial outcome honestly instead of claiming a rollback. Files' history and undo action is the model.",
    "C08": "Trial the stand-alone VirtualizingWrapPanel (MIT, pure WPF) as the items panel for thumbnails and icons, driven by a size setting and Ctrl plus mouse wheel. Copy Files' size-kind to pixel mapping pattern and its aspect ratio and header settings, not its code (different UI framework).",
    "C09": "Use WPF's own window properties for fullscreen, always on top and frame styles, bound to settings the way Flow Launcher binds size and top-most. Trial PowerToys Run's activation and hotkey handling against the taskbar-docked popup before changing the popup's lifecycle. Wox is GPL and reference only.",
    "C10": "Trial NHotkey (Apache-2.0) for user-assigned shortcuts of the command table, including global ones; store gestures as text and validate them into KeyGesture as Flow Launcher does. Use WPF's AutomationProperties for names and verify with Accessibility Insights for Windows (an external tool).",
    "C11": "No selection library: the WPF Selector engine already handles keyboard selection and index bookkeeping on virtualized lists. Implement select all, invert and select by pattern as commands with deferred selection updates, following Files' one-file-per-command action shape.",
    "C12": "Pick one CSV writer by a live trial on a million-row export: CsvHelper (MS-PL and Apache-2.0) or Sylvan.Data.Csv (MIT). Use Humanizer's ByteSize (MIT) for the size units option. Follow ES for the field layout of EFU, M3U and JSON exports.",
    "C13": "Keep the existing WPF-UI status bar and add selectable parts as StatusBarItem controls bound to a small view model, with format strings for count, selection count and size. Files' status bar (responsive collapsing, persisted count format) is the design reference.",
    "C14": "Keep WPF-UI as the single control theme: accent colour and light, dark and system switching are already in the library. Add theme packs as resource dictionaries with an id (Lertaro's theme manager shape) and per-control fonts and colours as overrides of the existing theme keys. MahApps.Metro.IconPacks can supply alternative icons.",
    "C15": "Use the SDK3 system replacement functions for on-demand size, date and attribute reads (the official sample shows the calls) and the Win32 call as the fallback. Refresh is a re-run of the current query on the existing lane. Confirm live whether the SDK functions read from disk when the index holds no value.",
    "C16": "Use the SDK3 property information calls for discovery. For change notification the SDK offers Everything3_IsResultListChange (non-blocking, poll about once a second) and Everything3_WaitForResultListChange (blocks until a change; cancelled by Everything3_ShutdownClient): adopt the blocking wait for the reconnect and stale-result guards. The cloud research concluded that no notification API exists; the SDK source shows both functions.",
    "C17": "Keep the shell context menu the toolbar already shows and add a user-controlled item filter (Files' pattern: shell items kept, dropped or reordered by a callback). Model custom open commands on Lertaro's custom actions plugin. CsWin32 already provides the interop.",
    "C18": "Create shortcut needs a short IShellLinkW and IPersistFile sequence through CsWin32, following Vanara's ShellLink.Create. Tags stay in Everything's property stores and are not written by the toolbar. File list creation and editing are delegated to Everything with its documented switches.",
    "C20": "Keep the toolbar's own stores and extend them: a folder and an order field on bookmarks with a file migration, an Organize Bookmarks and an Organize Filters dialog, a history browser with a retention setting, and sessions that capture the per-tab view mode and the window layout. Follow Lertaro's history store for the storage shape (one versioned JSON file per store, a migration function, trimmed lists). Everything's CSV files stay the interchange format for import and export; nothing is written into them.",
    "C19": "No open-source search builder for Everything was found. Build the Insert Function dialog from the registry's own item tables (functions, modifiers and preprocessor items with names and documentation anchors): a searchable list with one argument field per function that inserts the completed text into the search box. Test every generated query live against ES.",
}

DOC_CLASS = {"Reuse": "use as is (licence and stack fit)", "Adapt": "code or design to modify (licence and stack fit)",
             "Integrate externally": "run or talk to it as a separate tool", "Reference only": "learn from the behaviour or design; code is never copied",
             "Reject": "does not address the need, or unfit"}


import re  # noqa: E402


def code_file(url):
    if not url:
        return False
    return not re.search(r"(^|[/_-])(licen[cs]e(\.[a-z]+)?|copying(\.[a-z]+)?|readme(\.[a-z]+)?|notice(\.[a-z]+)?)$", url.rsplit("/", 1)[-1], re.I)


def main():
    root = sys.argv[1]
    out = sys.argv[sys.argv.index("--out") + 1]
    ver = load_tolerant(os.path.join(root, "prior-art", "VERIFIED.json"))
    caps = {g["id"]: g for g in load_tolerant(os.path.join(root, "prior-art", "capabilities.json"))["groups"]}
    reg = load_tolerant(os.path.join(root, "REGISTRY-MERGED.json"))
    status = {f["id"]: (f.get("implementation_status") or "not audited") for f in reg["features"]}
    by_group = collections.OrderedDict()
    for c in ver["candidates"]:
        if not c["available"]:
            continue
        lst = by_group.setdefault(c["group"], [])
        same = next((x for x in lst if x["url"] == c["url"]), None)
        if same is None:
            lst.append(c)
        elif not same.get("inspected") and c.get("inspected"):
            same["inspected"] = c["inspected"]  # same project found twice: keep the entry that carries a code inspection
            same["name"] = same["name"] + " / " + c["name"]
    gate = {}
    for gid in caps:
        vs = by_group.get(gid, [])
        ins = [v for v in vs if v["inspected"] and v["inspected"]["http"] == 200 and code_file(v["inspected"]["url"])]
        gate[gid] = {"n": len(vs), "inspected": len(ins), "classes": collections.Counter(v["classification"] for v in vs)}
    total = sum(g["n"] for g in gate.values())
    ok = [g for g, x in gate.items() if x["n"] >= 5 and x["inspected"] >= 2]
    L = ["# Prior-art recommendations for the parity gaps", "",
         "Generated %s from `prior-art/VERIFIED.json`. Method: for each capability group built from the registry features that are MISSING or PARTIAL, at least five existing implementations were sought, two were inspected at code level, and every candidate was classified as Reuse, Adapt, Integrate externally, Reference only or Reject. Every URL in this document was fetched again by the audit tooling and returned HTTP 200. Nothing was copied and nothing was cloned; only single source files were read." % ver["generated"], "",
         "Groups: %d. Verified candidates: %d. Groups that meet the gate (five found, two inspected at code level): %d of %d.%s" % (
             len(caps), total, len(ok), len(gate), "" if len(ok) == len(gate) else " Incomplete: " + ", ".join(g for g in gate if g not in ok) + "."), "",
         "This is a lead record, not a build decision. Per the repository rule only a live run on the target machine can close a reuse decision, and nothing here is permanently rejected: every candidate carries a recheck date in `docs/Research/landscape.yaml`.", "",
         "## Gate summary", "",
         "| Group | Capability | Features (status) | Candidates | Code level | Reuse | Adapt | Integrate externally | Reference only | Reject |",
         "| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for gid, g in caps.items():
        x = gate[gid]
        cl = x["classes"]
        L.append("| %s | %s | %s | %d | %d | %d | %d | %d | %d | %d |" % (
            gid, g["title"], ", ".join(i for i in g["features"]), x["n"], x["inspected"], cl.get("Reuse", 0), cl.get("Adapt", 0),
            cl.get("Integrate externally", 0), cl.get("Reference only", 0), cl.get("Reject", 0)))
    L += ["", "## Licence rules applied", "",
          "- Code may be reused only from MIT, BSD or Apache-2.0 sources. MS-PL is noted separately. GPL, LGPL and AGPL sources are reference only and their code is never copied.",
          "- A project without a licence file is treated as unlicensed: reference only (SearchLight, EverythingCmdPal, everything-sdk3-mcp).",
          "- Files Community carries two licence files (MIT and MPL-2.0); each file was judged by its own header.",
          "- Documentation of Everything is used to define behaviour, never as a source of code.", ""]
    for gid, g in caps.items():
        x = gate[gid]
        vs = sorted(by_group.get(gid, []), key=lambda v: CLASS_ORDER.index(v["classification"]) if v["classification"] in CLASS_ORDER else 9)
        L += ["## %s: %s" % (gid, g["title"]), "",
              "**Need.** " + g["need"], "",
              "**Features.** " + "; ".join("%s %s (%s)" % (i, next((f["name"] for f in reg["features"] if f["id"] == i), ""), status.get(i, "-")) for i in g["features"]), "",
              "**Recommended route.** " + ROUTE.get(gid, ""), "",
              "| Candidate | Licence | Class | Stack | Page | Licence file | Inspected source |", "| --- | --- | --- | --- | --- | --- | --- |"]
        for v in vs:
            ins = v["inspected"]
            L.append("| [%s](%s) | %s | %s | %s | %d | %s | %s |" % (
                v["name"].replace("|", "/").replace("[", "(").replace("]", ")"), v["url"], (v["licence"] or "NONE").replace("|", "/"),
                v["classification"], (v["stack"] or "-").replace("|", "/"), v["http"], ",".join(str(k) for k in v["licence_http"]) or "-",
                ("[source](%s)" % ins["url"]) if ins and ins["http"] == 200 and code_file(ins["url"]) else "-"))
        ins_list = [v for v in vs if v["inspected"] and v["inspected"]["http"] == 200 and code_file(v["inspected"]["url"])]
        if ins_list:
            L += ["", "**What the inspected code does.**", ""]
            for v in ins_list:
                L.append("- *%s* (%s): %s Reuse idea: %s" % (v["name"].replace("|", "/"), v["inspected"]["url"].rsplit("/", 1)[-1],
                                                             v["inspected"]["what_it_does"], v["inspected"]["reuse_idea"]))
        ref = [v["name"] for v in vs if v["classification"] in ("Reference only", "Reject")]
        if ref:
            L += ["", "Reference only or rejected: %s." % "; ".join(ref)]
        L.append("")
    open(out, "w", encoding="utf-8", newline="\n").write("\n".join(L) + "\n")
    print("recommendations written: %d groups, %d candidates, gate met for %d" % (len(caps), total, len(ok)), [g for g in gate if g not in ok])


if __name__ == "__main__":
    main()
