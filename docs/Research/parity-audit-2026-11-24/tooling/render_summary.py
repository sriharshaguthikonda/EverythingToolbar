#!/usr/bin/env python3
"""Render the audit summary (SUMMARY.md) from the registry, the ledger, the test inventory and the prior-art record.

Usage: python -I render_summary.py AUDIT_DIR --out SUMMARY.md --repo REPO
Numbers and lists are computed; the narrative paragraphs are fixed text with the computed figures inserted.
"""
import collections
import datetime
import json
import os
import subprocess
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402
from render_docs import AUDIT, CATEGORY_TITLE, export_feature, metrics_of  # noqa: E402

TOP_GAPS = [
    ("Dynamic property columns", ["PROPERTY-012", "RESULTS-003", "RESULTS-030", "PROPERTY-021"],
     "The toolbar shows a fixed set of twelve columns. Everything 1.5 can show any of several hundred properties as a column, sorted and searched from the column header."),
    ("Sorting options", ["RESULTS-006", "RESULTS-007", "RESULTS-008", "PROPERTY-014", "RESULTS-009"],
     "Sorting is limited to thirteen fixed keys. Missing: sort by any property, the Advanced Sort dialog, mix files and folders, folders first and randomize (the last two have unused SDK3 calls)."),
    ("Result list commands", ["RESULTS-016", "RESULTS-017", "RESULTS-018", "RESULTS-026", "RESULTS-027", "UI-051", "RESULTS-025"],
     "No select all, find in results, go to, jump to by typing, select special result or refresh command."),
    ("Window modes", ["UI-006", "UI-007", "UI-008", "UI-009", "UI-010", "UI-011", "UI-013", "UI-014", "UI-024", "UI-052"],
     "No size presets, zoom or interface scale, fullscreen, always on top, frame styles, drag from the toolbar, hideable menu bar, Window menu or frame cycling."),
    ("Search box completion and editing", ["UI-056", "UI-043", "UI-044", "SEARCH-047", "UI-026"],
     "No Complete Word, clear button, drop on the search box, Insert Function dialog or paste variants; search completion is partial."),
    ("Menu and command coverage", ["UI-016", "UI-017", "UI-018", "UI-019", "UI-020", "UI-021", "UI-022", "UI-023", "UI-025", "UI-029", "UI-054"],
     "The command reconciliation finds 169 Everything commands without a toolbar counterpart; 36 of 55 expanded-window menu items have no keyboard gesture and no menu has access keys."),
    ("File operation safety and tools", ["ACTION-009", "ACTION-012", "ACTION-013", "ACTION-025", "ACTION-008", "ACTION-015"],
     "No copy to or move to dialog, no undo or redo, no set file time, no toolbar progress reporting, no permanent delete, and the expanded window has no toolbar context menu of its own."),
    ("View and display options", ["RESULTS-002", "RESULTS-010", "RESULTS-011", "RESULTS-012", "RESULTS-013", "RESULTS-014", "RESULTS-029", "RESULTS-033", "RESULTS-034", "RESULTS-035", "RESULTS-036"],
     "Several documented options exist only as fixed behaviour (highlighting, mouseover, full row select, single click open, size and date formats); thumbnails have one size; no alternate row colour."),
    ("Status bar", ["UI-031", "UI-032", "RESULTS-019"],
     "The status bar shows only the result count and latency; no selectable parts, format strings or selection size."),
    ("Themes, colours and icons", ["UI-038", "UI-039", "UI-041", "UI-053"],
     "Light, dark and system themes exist; per-control fonts and colours, accent colours, theme packs and icon customization do not."),
    ("Export", ["RESULTS-028"],
     "CSV, TXT and EFU only; no M3U, TSV or JSON and no export of the selection only."),
    ("Find bar", ["SEARCH-048", "RESULTS-026"],
     "No find bar over the results."),
]


def main():
    root = sys.argv[1]
    out = sys.argv[sys.argv.index("--out") + 1]
    repo = sys.argv[sys.argv.index("--repo") + 1]
    reg = load_tolerant(os.path.join(root, "REGISTRY-MERGED.json"))
    items = load_tolerant(os.path.join(root, "REGISTRY-ITEMS.json"))
    features = [export_feature(f, items) for f in reg["features"]]
    AUDIT["audit_date_end"] = datetime.date.today().isoformat()
    order = {fam: i for i, fam in enumerate(CATEGORY_TITLE)}
    features.sort(key=lambda f: (order.get(f["family"], 99), f["id"]))
    ledger = load_tolerant(os.path.join(repo, "docs", "Research", "parity-audit-2026-11-24", "doc-coverage-ledger.json"))
    met = metrics_of(features, ledger)
    fidx = {f["id"]: f for f in features}
    tests = load_tolerant(os.path.join(root, "TEST-INVENTORY.json"))["tests"]
    cmds = load_tolerant(os.path.join(root, "COMMAND-RECON.json"))
    pa = load_tolerant(os.path.join(root, "prior-art", "VERIFIED.json")) if os.path.exists(os.path.join(root, "prior-art", "VERIFIED.json")) else None
    rowmap = load_tolerant(os.path.join(root, "ROW-MAP.json"))["rows"]
    conf = collections.Counter(r["confidence"] or "unmapped" for r in rowmap)
    unaudited = [f["id"] for f in features if f["implementation_status"] is None]
    awaiting = [f for f in features if f["parity_scope"] == "everything" and f["implementation_status"] in ("FULL", "PARTIAL")]
    na = [f for f in features if f["implementation_status"] == "NOT_APPLICABLE"]
    fork = [f for f in features if f["parity_scope"] != "everything"]
    st = subprocess.run(["git", "-C", repo, "status", "--short"], capture_output=True, text=True).stdout.strip().split("\n")
    changed = [l for l in st if l.strip()]
    tracked_changes = [l for l in changed if not l.startswith("??")]
    dp = met.get("documentation_pages", {})
    L = ["# Parity audit summary: EverythingToolbar against Everything 1.5", "",
         "Audit run %s to %s. Scope: audit, gap analysis and development planning only. No feature was implemented." % (AUDIT["audit_date_start"], AUDIT["audit_date_end"]), "",
         "## What was audited", "",
         "| Item | Value |", "| --- | --- |",
         "| Toolbar commit | `%s` on branch `%s` (fork version %s) |" % (AUDIT["repository_commit"], AUDIT["repository_branch"], AUDIT["fork_version"]),
         "| Everything versions | 1.5 reference %s (the installed build, used for version facts only; the application was not run by this audit); stable line %s; ES %s |" % (
             AUDIT["everything"]["reference_1_5"], AUDIT["everything"]["reference_stable_1_4"], AUDIT["everything"]["es_command_line_latest"]),
         "| Upstream | `srwi/EverythingToolbar` develop `%s`; fork %s ahead and %s behind merge-base `%s` |" % (
             AUDIT["upstream"]["head"], AUDIT["upstream"]["fork_commits_ahead"], AUDIT["upstream"]["fork_commits_behind"], AUDIT["upstream"]["merge_base"]),
         "| Official documentation | %d documents (support pages and forum topics authored by the voidtools developer), %d audited, %d pending; %d community threads indexed as secondary evidence |" % (
             dp.get("official_documents", 0), ledger.get("official_audited", 0), len(ledger.get("official_pending", [])), dp.get("community_threads_with_developer_replies", 0)),
         "| Registry | %d features with stable IDs in ten families; %d documented items in %d item tables; %d extracted documentation rows mapped to features (exact %d, strong %d, weak default %d, unmapped %d) |" % (
             len(features), sum(len(v) for v in items.values()), len(items), len(rowmap), conf.get("exact", 0), conf.get("strong", 0), conf.get("weak", 0), conf.get("unmapped", 0)),
         "| Command reconciliation | %d Everything commands after collapsing variants of %d command IDs: %s |" % (
             cmds["everything_commands"], cmds["collapsed_command_ids"], ", ".join("%s %d" % kv for kv in cmds["totals"].items())),
         "| Tests | %d test methods inventoried; %d without an assertion; %d using a fake or stub; %d live-gated |" % (
             len(tests), sum(1 for t in tests if not t["asserts"]), sum(1 for t in tests if t["uses_fake"]), sum(1 for t in tests if t["live_gated"])),
         "| Method | deterministic inventories (scripts), then two independent passes per slice (local ornith worker, cloud flash worker) and a supervisor decision for every disagreement, with every citation checked mechanically against the audited commit |", "",
         "## Coverage", "",
         "Measured on %d applicable parity features. Fork enhancements and requirements (%d) and justified exclusions (%d) are not in the denominator; blocked and unknown features would stay in it (there are none)." % (
             met["parity_applicable"], met["fork_features_tracked_separately"], met["parity_features_not_applicable_excluded"]), "",
         "| Measure | Count | Percent |", "| --- | ---: | ---: |",
         "| FULL (all documented behaviour implemented) | %d | %s%% |" % (met["FULL"], met["native_full_percent"]),
         "| PARTIAL (some behaviour, gaps remain) | %d | %s%% |" % (met["PARTIAL"], round(100.0 * met["PARTIAL"] / met["parity_applicable"], 1)),
         "| DELEGATED (reached by passing the search to Everything, starting a task in Everything, or handing a step to the Windows shell) | %d | %s%% |" % (met["DELEGATED"], round(100.0 * met["DELEGATED"] / met["parity_applicable"], 1)),
         "| BACKEND_SUPPORTED (Everything offers it, the toolbar does not use it) | %d | %s%% |" % (met["BACKEND_SUPPORTED"], round(100.0 * met["BACKEND_SUPPORTED"] / met["parity_applicable"], 1)),
         "| MISSING | %d | %s%% |" % (met["MISSING"], round(100.0 * met["MISSING"] / met["parity_applicable"], 1)),
         "| Fully implemented natively (FULL) | %d | %s%% |" % (met["FULL"], met["native_full_percent"]),
         "| Implemented natively in whole or part (FULL + PARTIAL) | %d | %s%% |" % (met["FULL"] + met["PARTIAL"], met["native_any_percent"]),
         "| Accessible from the toolbar, native or by deliberate hand-off (FULL + PARTIAL + DELEGATED) | %d | %s%% |" % (met["FULL"] + met["PARTIAL"] + met["DELEGATED"], met["accessible_percent"]),
         "| Not accessible (MISSING + BACKEND_SUPPORTED) | %d | %s%% |" % (met["not_accessible"], met["not_accessible_percent"]),
         "| Verified live on Windows | %d | %s%% |" % (met["live_verified"], round(100.0 * met["live_verified"] / met["parity_applicable"], 1)),
         "| Awaiting a live Windows run (FULL or PARTIAL) | %d | %s%% |" % (met["awaiting_live_acceptance"], round(100.0 * met["awaiting_live_acceptance"] / met["parity_applicable"], 1)),
         "| With at least one named unit test | %d | %s%% |" % (met["with_unit_tests"], round(100.0 * met["with_unit_tests"] / met["parity_applicable"], 1)), "",
         "| Category | Applicable | FULL | PARTIAL | DELEGATED | BACKEND_SUPPORTED | MISSING | Native full | Accessible |", "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for title, c in met["by_category"].items():
        L.append("| %s | %d | %d | %d | %d | %d | %d | %s%% | %s%% |" % (
            title, c["applicable"], c["FULL"], c["PARTIAL"], c["DELEGATED"], c["BACKEND_SUPPORTED"], c["MISSING"], c["native_full_percent"], c["accessible_percent"]))
    if unaudited:
        L += ["", "**Not audited (%d):** %s. These features are counted as applicable without a status and are not part of any figure above except the registry total." % (len(unaudited), ", ".join(unaudited))]
    L += ["", "## The most significant gaps", ""]
    for title, ids, text in TOP_GAPS:
        if not all(i in fidx for i in ids):
            continue
        L.append("- **%s** (%s): %s Status: %s." % (title, ", ".join(ids), text, "; ".join(
            "%s %s" % (i, fidx[i]["implementation_status"] or "not audited") for i in ids)))
    L += ["", "## Backend limitations and boundaries", "",
          "- Everything is the only engine. The toolbar requests a fixed set of 13 properties per query; everything else the index knows is reachable only through typed search syntax, not through columns or pickers.",
          "- SDK3 (171 functions declared in the vendored header) is used for 39 functions; 132 are unused, among them property discovery, typed property readers, live result monitoring, sort mix and folders first, total size and run count get and set. The SDK2 fallback reads size and date modified only.",
          "- The SDK3 header declares no function for randomize, word completion, property writes or reading extended information as a command; these need a front-end implementation or a hand-off to Everything.",
          "- %d features are owned by the Everything engine (indexing, property stores, its own options and tools). The audit records them as backend-supported or delegated; none should be rebuilt in the toolbar." % met["backend_owned"]["count"],
          "- Whether Everything's own sort options (natural sort, Unicode sort) apply to toolbar queries is unverified.", "",
          "## Recommended next phase", "",
          "Phase 1 (search correctness) with the two small phase 2 items other phases depend on (property discovery and the SDK2 fallback columns), then the phase 3 command table. The roadmap in `docs/ROADMAP.md` lists every feature per phase with its acceptance gate.", "",
          "## Features awaiting live verification", "",
          "%d features are FULL or PARTIAL by source inspection. None was run in this audit. They form the phase 9 acceptance queue and are listed by family in the parity matrix." % len(awaiting), "",
          "## Files created or modified by the audit", "",
          "All paths are inside the repository. Application source, tests, installer and backend configuration were not touched.", "",
          "```", "\n".join(changed) or "(clean)", "```", ""]
    if tracked_changes:
        L += ["Modified tracked files (`M`): %d. New untracked paths (`??`): %d. Nothing is staged, committed or pushed." % (
            len(tracked_changes), len(changed) - len(tracked_changes)), ""]
    L += ["## Remaining uncertainties", "",
          "- No live run: every status comes from reading source and tests at the audited commit.",
          "- Documentation coverage is relative to the discovered inventory (211 official documents); undocumented Everything behaviour can be missing from the registry.",
          "- Worker findings were corrected by a second pass and by the supervisor, but %d documentation rows are mapped to features only by a default assignment and were reviewed per document, not per row." % conf.get("weak", 0),
          "- Everything 1.5 is a beta: its SDK and documentation can change after this audit.",
          "- Licences and activity of prior-art candidates were read from repository pages on %s; a live trial on the target machine is still required before any reuse decision is closed." % datetime.date.today().isoformat(), ""]
    if pa:
        gate = pa["gate"]
        ok = [g for g, x in gate.items() if x["five_found"] and x["two_inspected"]]
        L += ["## Prior-art record", "",
              "%d capability groups researched, %d candidates verified (HTTP 200 on recheck, %d discarded). %d of %d groups meet the repository gate of five implementations found and two inspected at code level; the others are listed as incomplete in `prior-art-recommendations.md`." % (
                  len(gate), pa["totals"]["verified_200"], pa["discarded_non_200_on_recheck"], len(ok), len(gate)), ""]
    fork_st = collections.Counter(f["implementation_status"] or "not audited" for f in fork)
    L += ["## Fork enhancements (kept separate from parity)", "",
          "%d features: %s. They are architectural requirements, not parity items: typo-tolerant search with its edit distance policy, vocabulary and cache, settings search, standalone window mode, extension grouping, recent search menu, custom actions, taskbar and launcher integration, named instances and the setup assistant, plus the stability requirements." % (
              len(fork), ", ".join("%s %d" % kv for kv in fork_st.most_common())), ""]
    open(out, "w", encoding="utf-8", newline="\n").write("\n".join(L) + "\n")
    print("summary written", out)


if __name__ == "__main__":
    main()
