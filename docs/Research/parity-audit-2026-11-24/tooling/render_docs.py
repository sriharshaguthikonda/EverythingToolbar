#!/usr/bin/env python3
"""Export the merged registry and render the parity matrix from it.

Usage: python -I render_docs.py AUDIT_DIR --out-dir DIR [--draft]
Writes: feature-registry.json, feature-items.json, coverage-metrics.json, parity-matrix.md, roadmap-phase-lists.md
Every number in the rendered documents is computed here from the registry; nothing is typed by hand.
"""
import collections
import datetime
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402

STATUSES = ["FULL", "PARTIAL", "MISSING", "BACKEND_SUPPORTED", "DELEGATED", "BLOCKED", "NOT_APPLICABLE", "UNKNOWN"]
FAMILY_ORDER = ["SEARCH", "RESULTS", "PROPERTY", "ACTION", "UI", "SETTINGS", "BOOKMARK", "SDK", "STABILITY", "EXTRA"]
CATEGORY_TITLE = {"SEARCH": "Search", "RESULTS": "Results and sorting", "PROPERTY": "Properties", "ACTION": "File operations",
                 "UI": "User interface", "SETTINGS": "Settings, indexing and backend",
                 "BOOKMARK": "Bookmarks, filters, sessions and history", "SDK": "SDK, IPC and command line",
                 "STABILITY": "Stability (fork requirement)", "EXTRA": "Fork enhancements"}
VER_ABBR = {"Source verified": "src", "Unit tested": "unit", "Integration tested": "int", "Live Windows verified": "live",
            "Regression tested": "regr", "Documentation only": "doc"}
PHASE_NAMES = {0: "Baseline and documentation reconciliation", 1: "Search correctness", 2: "Core SDK capabilities",
               3: "Full application UI", 4: "Results and properties", 5: "Bookmarks, sessions and history",
               6: "File operations and tools", 7: "Settings and backend integration", 8: "Stability and performance",
               9: "Acceptance and release readiness"}
AUDIT = {
    "audit_date_start": "2026-11-24", "audit_date_end": "2026-11-26",
    "repository_commit": "403d6c92bd4f9148f6964469586630ab3c0069e5", "repository_branch": "feat/standalone-window",
    "fork_version": "3.5.2.0",
    "everything": {"installed": "1.5.0.1424b", "reference_1_5": "1.5.0.1424b Beta", "reference_stable_1_4": "1.4.1.1032",
                   "es_command_line_latest": "1.1.1.40"},
    "upstream": {"repository": "srwi/EverythingToolbar", "branch": "develop", "head": "1260a08 (2026-11-01)",
                 "merge_base": "4752441", "fork_commits_ahead": 133, "fork_commits_behind": 7}}


def cell(text, limit):
    text = " ".join(str(text or "").split())
    text = text.replace("|", "/")
    return (text[:limit] + "…") if len(text) > limit else text


def evidence_cell(f, limit=70):
    parts = []
    for e in f.get("implementation_evidence") or []:
        if not e.get("file"):
            continue
        base = e["file"].split("/")[-1]
        parts.append("`%s%s`" % (base, ":" + str(e["lines"]) if e.get("lines") else ""))
        if len(parts) == 2:
            break
    return " ".join(parts) or "-"


def verification_cell(f):
    abbr = [VER_ABBR[v] for v in f.get("verification_level") or [] if v in VER_ABBR]
    n = len(f.get("test_evidence") or [])
    if n and "unit" not in abbr:
        abbr.append("unit")
    return ", ".join(abbr) or "doc"


def needs_work(f):
    return f.get("implementation_status") not in ("FULL", "DELEGATED", "NOT_APPLICABLE")


def phase_of(f):
    if not needs_work(f):
        return None
    p = f.get("roadmap_phase")
    return p if isinstance(p, int) and 1 <= p <= 9 else 8


def export_feature(f, items):
    docs = []
    for d in f.get("docs") or []:
        docs.append({"url": d.get("url"), "section": d.get("section"), "anchor": d.get("anchor"), "kind": d.get("kind"),
                     "accessed": d.get("accessed")})
    ev = [{"file": e.get("file"), "lines": e.get("lines"), "symbol": e.get("symbol"), "note": e.get("note")}
          for e in f.get("implementation_evidence") or [] if e.get("file")]
    text_notes = [e.get("note") for e in f.get("implementation_evidence") or [] if not e.get("file") and e.get("note")]
    te = [{"file": t.get("file"), "test": t.get("test"), "kind": t.get("kind") or "unit"} for t in f.get("test_evidence") or []]
    passes = [{"pass": p.get("pass"), "worker": p.get("worker"), "status": p.get("status")} for p in f.get("passes") or []]
    note = f.get("audit_note")
    if not note and f.get("implementation_status") in ("NOT_APPLICABLE", "UNKNOWN"):
        note = next((e.get("note") for e in (f.get("implementation_evidence") or []) if e.get("note")), None)
    it = f.get("items") or {}
    return {
        "id": f["id"], "name": f["name"], "family": f["family"], "category": CATEGORY_TITLE.get(f["family"], f["family"]),
        "description": f.get("description"),
        "expected_original_behaviour": f.get("description"),
        "applicable_everything_version": f.get("everything_version"),
        "docs": docs,
        "runtime_observation": f.get("runtime_observation"),
        "implementation_status": f.get("implementation_status"),
        "implementation_evidence": ev,
        "evidence_notes": text_notes,
        "source_file_and_symbol": sorted({(e["file"] + (":" + str(e["lines"])) if e.get("lines") else e["file"]) +
                                          (" " + e["symbol"] if e.get("symbol") else "") for e in ev}),
        "test_evidence": te,
        "backend_support": f.get("backend_support"),
        "frontend_exposure": f.get("frontend_exposure"),
        "ownership": f.get("ownership"),
        "verification_level": f.get("verification_level") or [],
        "known_limitations": f.get("known_limitations"),
        "missing_functionality": f.get("missing_functionality"),
        "recommended_approach": f.get("recommended_approach"),
        "dependencies": f.get("dependencies") or [],
        "priority": f.get("priority"),
        "complexity": f.get("complexity"),
        "acceptance_criteria": f.get("acceptance_criteria") or [],
        "surfaces": {"expected": f.get("surfaces_expected") or [], "implemented": f.get("surfaces_implemented") or []},
        "items": ({"table": it["table"], "count": it["count"]} if it else None),
        "roadmap_phase": phase_of(f),
        "parity_scope": f.get("parity_scope"),
        "duplicate_of": f.get("duplicate_of"),
        "backend_detail": f.get("backend_detail"),
        "audit": {"passes": passes, "citation_check": f.get("citation_check"),
                  "first_pass_worker": (f.get("first_pass") or {}).get("worker"),
                  "first_pass_status": (f.get("first_pass") or {}).get("status"),
                  "second_pass_correction": (f.get("first_pass") or {}).get("second_correction_note"),
                  "supervisor_correction": (f.get("first_pass") or {}).get("supervisor_correction_note"),
                  "confidence": f.get("confidence"), "note": note,
                  "unverified_citations": [p for p in f.get("citation_problems") or []]}}


def validate(features):
    errors = []
    ids = collections.Counter(f["id"] for f in features)
    errors += ["duplicate id " + i for i, n in ids.items() if n > 1]
    index = {f["id"]: f for f in features}
    for f in features:
        fid = f["id"]
        if f.get("implementation_status") is None:
            errors.append("%s has no implementation status" % fid)
            continue
        if f["implementation_status"] not in STATUSES:
            errors.append("%s invalid status" % fid)
        if f["implementation_status"] in ("FULL", "PARTIAL") and not f["implementation_evidence"]:
            errors.append("%s %s without source evidence" % (fid, f["implementation_status"]))
        if f["implementation_status"] == "NOT_APPLICABLE" and not (f["known_limitations"] or f["missing_functionality"] or f["audit"]["note"]):
            errors.append("%s NOT_APPLICABLE without justification" % fid)
        if f["implementation_status"] == "UNKNOWN" and not f["audit"]["note"]:
            errors.append("%s UNKNOWN without note" % fid)
        if not f["docs"] and f["parity_scope"] == "everything":
            errors.append("%s without documentation reference" % fid)
        for d in f["dependencies"]:
            if d not in index:
                errors.append("%s dependency %s does not resolve" % (fid, d))
        if f["parity_scope"] == "everything" and not f["applicable_everything_version"]:
            errors.append("%s without version" % fid)
        if "Live Windows verified" in f["verification_level"] and not f.get("runtime_observation"):
            errors.append("%s live verified without runtime observation" % fid)
        if f["implementation_status"] in ("FULL", "DELEGATED") and f["missing_functionality"]:
            errors.append("%s %s but lists missing functionality" % (fid, f["implementation_status"]))
        if f["implementation_status"] in ("FULL", "PARTIAL") and not f["missing_functionality"] and not f["known_limitations"]                 and f["implementation_status"] == "PARTIAL":
            errors.append("%s PARTIAL without a stated gap" % fid)
        if f.get("duplicate_of") and f["duplicate_of"] not in index:
            errors.append("%s duplicate_of %s does not resolve" % (fid, f["duplicate_of"]))
        if f.get("duplicate_of") and f["implementation_status"] != "NOT_APPLICABLE":
            errors.append("%s is a duplicate but not NOT_APPLICABLE" % fid)
        if f["implementation_status"] in ("MISSING", "PARTIAL", "BACKEND_SUPPORTED", "BLOCKED") and not f["acceptance_criteria"]:
            errors.append("%s needs work but has no acceptance criteria" % fid)
        if f["implementation_status"] in ("FULL", "PARTIAL", "MISSING", "BACKEND_SUPPORTED", "DELEGATED", "BLOCKED", "UNKNOWN"):
            for k in ("backend_support", "frontend_exposure", "ownership"):
                if not f.get(k):
                    errors.append("%s %s is empty" % (fid, k))
            if f["priority"] not in ("P0", "P1", "P2", "P3"):
                errors.append("%s priority %r invalid" % (fid, f["priority"]))
            if f["complexity"] not in ("S", "M", "L", "XL"):
                errors.append("%s complexity %r invalid" % (fid, f["complexity"]))
    return errors


def metrics_of(features, ledger, documented_items_total=None):
    parity = [f for f in features if f["parity_scope"] == "everything"]
    applicable = [f for f in parity if f["implementation_status"] != "NOT_APPLICABLE"]
    n = len(applicable)
    c = collections.Counter(f["implementation_status"] for f in applicable)
    pct = lambda k: round(100.0 * k / n, 1) if n else 0.0
    by_cat = collections.defaultdict(list)
    for f in applicable:
        by_cat[f["category"]].append(f)
    cats = {}
    for order in FAMILY_ORDER:
        title = CATEGORY_TITLE[order]
        fs = by_cat.get(title, [])
        if not fs:
            continue
        cc = collections.Counter(x["implementation_status"] for x in fs)
        m = len(fs)
        cats[title] = {"applicable": m, **{s: cc[s] for s in STATUSES}, "live_verified": sum(1 for x in fs if "Live Windows verified" in x["verification_level"]),
                       "unit_tested": sum(1 for x in fs if x["test_evidence"]),
                       "native_full_percent": round(100.0 * cc["FULL"] / m, 1),
                       "native_any_percent": round(100.0 * (cc["FULL"] + cc["PARTIAL"]) / m, 1),
                       "accessible_percent": round(100.0 * (cc["FULL"] + cc["PARTIAL"] + cc["DELEGATED"]) / m, 1)}
    fork = [f for f in features if f["parity_scope"] != "everything"]
    fc = collections.Counter(f["implementation_status"] for f in fork)
    by_surface = {}
    for surface in ("compact", "expanded"):
        fs = [f for f in applicable if surface in f["surfaces"]["expected"]]
        sc = collections.Counter(f["implementation_status"] for f in fs)
        by_surface[surface] = {"expected": len(fs), **{st: sc[st] for st in STATUSES},
                               "implemented_on_surface": sum(1 for f in fs if surface in f["surfaces"]["implemented"]),
                               "full_percent": round(100.0 * sc["FULL"] / len(fs), 1) if fs else 0.0,
                               "any_percent": round(100.0 * (sc["FULL"] + sc["PARTIAL"]) / len(fs), 1) if fs else 0.0,
                               "accessible_percent": round(100.0 * (sc["FULL"] + sc["PARTIAL"] + sc["DELEGATED"]) / len(fs), 1) if fs else 0.0}
    backend_fs = [f for f in features if f.get("ownership") == "Everything backend" and f["implementation_status"] != "NOT_APPLICABLE"]
    not_accessible = c["MISSING"] + c["BACKEND_SUPPORTED"] + c["BLOCKED"] + c["UNKNOWN"]
    out = {
        "computed_from": "feature registry", "registry_features_total": len(features),
        "parity_features": len(parity), "parity_features_not_applicable_excluded": len(parity) - n, "parity_applicable": n,
        **{s: c[s] for s in STATUSES if s != "NOT_APPLICABLE"},
        "native_full_percent": pct(c["FULL"]), "native_any_percent": pct(c["FULL"] + c["PARTIAL"]),
        "accessible_percent": pct(c["FULL"] + c["PARTIAL"] + c["DELEGATED"]),
        "not_accessible": not_accessible, "not_accessible_percent": pct(not_accessible),
        "live_verified": sum(1 for f in applicable if "Live Windows verified" in f["verification_level"]),
        "awaiting_live_acceptance": sum(1 for f in applicable if f["implementation_status"] in ("FULL", "PARTIAL")
                                        and "Live Windows verified" not in f["verification_level"]),
        "with_unit_tests": sum(1 for f in applicable if f["test_evidence"]),
        "fork_features_tracked_separately": len(fork), "fork_status_counts": {s: fc[s] for s in STATUSES},
        "nested_documented_items": sum(f["items"]["count"] for f in features if f["items"]),
        "documented_items_total": documented_items_total,
        "by_category": cats, "by_surface": by_surface,
        "backend_owned": {"count": len(backend_fs), "ids": sorted(f["id"] for f in backend_fs),
                          "by_status": dict(collections.Counter(f["implementation_status"] for f in backend_fs))}}
    if ledger:
        tot = collections.Counter(d["audit_status"] for d in ledger["documents"] if d.get("kind") != "community_thread")
        out["documentation_pages"] = {"official_documents": sum(tot.values()), "by_status": dict(tot),
                                     "community_threads_with_developer_replies": sum(1 for d in ledger["documents"] if d.get("kind") == "community_thread"),
                                     "feature_rows_extracted": sum(d.get("extracted_rows", 0) for d in ledger["documents"])}
    return out


def render_matrix(features, items, met, ledger, old_map):
    L = ["# Everything 1.5 parity matrix", "",
         "Audited %s to %s against commit `%s` on branch `%s` (fork version %s). Reference Everything: **%s** (installed build is identical), stable line %s, ES %s. Upstream `srwi/EverythingToolbar` develop `%s`; the fork is %s commits ahead of merge-base `%s` and %s behind." % (
             AUDIT["audit_date_start"], AUDIT["audit_date_end"], AUDIT["repository_commit"][:12], AUDIT["repository_branch"], AUDIT["fork_version"],
             AUDIT["everything"]["reference_1_5"], AUDIT["everything"]["reference_stable_1_4"], AUDIT["everything"]["es_command_line_latest"],
             AUDIT["upstream"]["head"], AUDIT["upstream"]["fork_commits_ahead"], AUDIT["upstream"]["merge_base"], AUDIT["upstream"]["fork_commits_behind"]),
         "",
         "Canonical data: [feature registry](everything-1.5-feature-registry.json) (one entry per stable ID), [documented item tables](everything-1.5-feature-items.json), [documentation coverage ledger](Research/parity-audit-2026-11-24/doc-coverage-ledger.md). Every count and status below is generated from the registry by `Research/parity-audit-2026-11-24/tooling/render_docs.py`. Companion documents: [command reconciliation](Research/parity-audit-2026-11-24/ui-command-reconciliation.md), [SDK capability matrix](Research/parity-audit-2026-11-24/sdk-capability-matrix.md), [test inventory](Research/parity-audit-2026-11-24/test-inventory.md), [prior-art recommendations](Research/parity-audit-2026-11-24/prior-art-recommendations.md), [audit summary](Research/parity-audit-2026-11-24/SUMMARY.md).",
         "",
         "## How to read this matrix", "",
         "**Implementation status** (implementation and verification are separate dimensions):",
         "",
         "- **FULL**: all relevant behaviour is implemented.",
         "- **PARTIAL**: some behaviour is implemented, gaps remain.",
         "- **MISSING**: required behaviour is not implemented.",
         "- **BACKEND_SUPPORTED**: Everything or its SDK offers it, the toolbar does not use it.",
         "- **DELEGATED**: reachable through a deliberate hand-off: the raw query is passed to Everything unchanged, a task is started in Everything with documented switches, or the Windows shell owns the step.",
         "- **BLOCKED**: a verified interface or technical limitation prevents it.",
         "- **NOT_APPLICABLE**: justified exclusion (reason recorded in the registry; excluded from the parity denominator).",
         "- **UNKNOWN**: evidence is insufficient.",
         "",
         "**Verification** is listed per feature: `src` source read, `unit` a named unit test exists, `int` integration test, `live` live Windows run with recorded observation, `regr` regression test, `doc` documentation only. A feature can be FULL by source inspection and still await live acceptance. Nothing is marked live in this audit: no application was run.",
         "",
         "**Coverage is measured against the discovered documentation inventory (%d official documents, see the ledger), not proof that every undocumented Everything behaviour was found.**" % (met.get("documentation_pages", {}).get("official_documents", 0)),
         "",
         "## Coverage", "",
         "Parity counts exclude the fork's own requirements and enhancements (%d features tracked separately at the end) and justified NOT_APPLICABLE exclusions (%d). Blocked and unknown features stay in the denominator." % (
             met["fork_features_tracked_separately"], met["parity_features_not_applicable_excluded"]), "",
         "| Measure | Count | Percent of %d applicable features |" % met["parity_applicable"], "| --- | ---: | ---: |",
         "| Fully implemented natively (FULL) | %d | %s%% |" % (met["FULL"], met["native_full_percent"]),
         "| Implemented natively in whole or part (FULL + PARTIAL) | %d | %s%% |" % (met["FULL"] + met["PARTIAL"], met["native_any_percent"]),
         "| Accessible from the toolbar, native or by deliberate hand-off (FULL + PARTIAL + DELEGATED) | %d | %s%% |" % (met["FULL"] + met["PARTIAL"] + met["DELEGATED"], met["accessible_percent"]),
         "| Not accessible (MISSING + BACKEND_SUPPORTED + BLOCKED + UNKNOWN) | %d | %s%% |" % (met["not_accessible"], met["not_accessible_percent"]),
         "| Awaiting live Windows acceptance (FULL or PARTIAL without a live run) | %d | %s%% |" % (met["awaiting_live_acceptance"], round(100.0 * met["awaiting_live_acceptance"] / max(1, met["parity_applicable"]), 1)),
         "| With at least one named unit test | %d | %s%% |" % (met["with_unit_tests"], round(100.0 * met["with_unit_tests"] / max(1, met["parity_applicable"]), 1)),
         "", "Status counts: " + ", ".join("**%s** %d" % (s, met[s]) for s in ("FULL", "PARTIAL", "MISSING", "BACKEND_SUPPORTED", "DELEGATED", "BLOCKED", "UNKNOWN")) + ".", "",
         "### Coverage by category", "",
         "| Category | Applicable | FULL | PARTIAL | MISSING | BACKEND_SUPPORTED | DELEGATED | BLOCKED | UNKNOWN | Native full | Native any | Accessible |",
         "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for order in FAMILY_ORDER:
        title = CATEGORY_TITLE[order]
        if title not in met["by_category"]:
            continue
        c = met["by_category"][title]
        L.append("| %s | %d | %d | %d | %d | %d | %d | %d | %d | %s%% | %s%% | %s%% |" % (
            title, c["applicable"], c["FULL"], c["PARTIAL"], c["MISSING"], c["BACKEND_SUPPORTED"], c["DELEGATED"], c["BLOCKED"],
            c["UNKNOWN"], c["native_full_percent"], c["native_any_percent"], c["accessible_percent"]))
    L.append("| **Total** | **%d** | **%d** | **%d** | **%d** | **%d** | **%d** | **%d** | **%d** | **%s%%** | **%s%%** | **%s%%** |" % (
        met["parity_applicable"], met["FULL"], met["PARTIAL"], met["MISSING"], met["BACKEND_SUPPORTED"], met["DELEGATED"], met["BLOCKED"],
        met["UNKNOWN"], met["native_full_percent"], met["native_any_percent"], met["accessible_percent"]))
    if met.get("by_surface"):
        L += ["", "### Coverage by surface", "",
              "Compact is the toolbar popup; expanded is the standalone search window. Each feature is counted once per surface it is expected on. "
              "A feature can be complete on the expanded window and absent on the compact popup.", "",
              "| Surface | Expected | FULL | PARTIAL | MISSING | BACKEND_SUPPORTED | DELEGATED | BLOCKED | UNKNOWN | Native full | Native any | Accessible | Implemented on the surface |",
              "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"]
        for surface, c in met["by_surface"].items():
            L.append("| %s | %d | %d | %d | %d | %d | %d | %d | %d | %s%% | %s%% | %s%% | %d |" % (
                surface, c["expected"], c["FULL"], c["PARTIAL"], c["MISSING"], c["BACKEND_SUPPORTED"], c["DELEGATED"], c["BLOCKED"], c["UNKNOWN"],
                c["full_percent"], c["any_percent"], c["accessible_percent"], c["implemented_on_surface"]))
    unaudited = [f["id"] for f in features if f["implementation_status"] is None]
    if unaudited:
        L += ["", "**Not yet audited (%d):** %s" % (len(unaudited), ", ".join(unaudited))]
    L += ["", "### Documented item tables", "",
          "Features that stand for a family of documented items carry the item count; the items themselves are in the item tables.", "",
          "| Table | Documented items | Registry features |", "| --- | ---: | --- |"]
    owner = collections.defaultdict(list)
    for f in features:
        if f["items"]:
            owner[f["items"]["table"]].append(f["id"])
    for table, rows in items.items():
        L.append("| `%s` | %d | %s |" % (table, len(rows), ", ".join(owner.get(table, ["-"]))))
    dp = met.get("documentation_pages", {})
    if dp:
        L += ["", "### Documentation coverage", "",
              "%d official documents: %s. %d community threads with developer replies are indexed as secondary evidence only; %d feature rows were extracted from the official text." % (
                  dp["official_documents"], ", ".join("%s %d" % (k, v) for k, v in sorted(dp["by_status"].items())),
                  dp["community_threads_with_developer_replies"], dp["feature_rows_extracted"])]
    L += ["", "## Features by category", ""]
    for order in FAMILY_ORDER:
        title = CATEGORY_TITLE[order]
        fs = [f for f in features if f["category"] == title]
        if not fs:
            continue
        if order in ("STABILITY", "EXTRA"):
            continue
        L += ["### %s" % title, "",
              "| ID | Feature | Ver | Status | Backend | Frontend | Owner | Checks | Source evidence | Missing or limited | Phase |",
              "| --- | --- | --- | --- | --- | --- | --- | --- | --- | ---: |"]
        for f in fs:
            gap = f["missing_functionality"] or f["known_limitations"] or "-"
            L.append("| %s | %s | %s | %s | %s | %s | %s | %s | %s | %s | %s |" % (
                f["id"], cell(f["name"], 60), f["applicable_everything_version"] or "-", f["implementation_status"] or "NOT AUDITED",
                f["backend_support"] or "-", f["frontend_exposure"] or "-", cell(f.get("ownership"), 16), verification_cell(f), evidence_cell(f),
                cell(gap, 150),
                f["roadmap_phase"] if f["roadmap_phase"] else "-"))
        L.append("")
    L += ["## Awaiting live Windows acceptance", "",
          "These features are FULL or PARTIAL by source inspection. None was run in this audit; each needs a live check on an elevated launcher before release.", ""]
    pend = [f for f in features if f["parity_scope"] == "everything" and f["implementation_status"] in ("FULL", "PARTIAL")]
    for order in FAMILY_ORDER:
        fs = [f for f in pend if f["family"] == order]
        if fs:
            L.append("- **%s:** %s" % (CATEGORY_TITLE[order], ", ".join(f["id"] for f in fs)))
    bo = met.get("backend_owned", {})
    if bo.get("count"):
        own = collections.defaultdict(list)
        ids = set(bo["ids"])
        for f in features:
            if f["id"] in ids:
                own[f["implementation_status"]].append("%s %s" % (f["id"], f["name"]))
        L += ["", "## Backend-owned features", "",
              "%d features are owned by the Everything engine. %d of them are reached by passing the typed search to Everything (DELEGATED, counted in the search category). "
              "The rest are Everything's own options, property stores and tools: the toolbar never builds its own index and parity work must not try to reimplement them. "
              "They can be delegated with documented limits where Everything offers a command, or left in Everything's own window." % (
                  bo["count"], len(own.get("DELEGATED", []))), ""]
        for st in ("BACKEND_SUPPORTED", "PARTIAL", "MISSING"):
            if own.get(st):
                L.append("- **%s (%d):** %s" % (st, len(own[st]), "; ".join(own[st])))
        L.append("")
    blocked = [f for f in features if f["implementation_status"] == "BLOCKED"]
    L += ["", "## Blocked", "", ("None. No feature was found blocked by a verified technical limitation." if not blocked else
                                 "\n".join("- %s %s: %s" % (f["id"], f["name"], cell(f["missing_functionality"] or f["known_limitations"], 200)) for f in blocked))]
    unknown = [f for f in features if f["implementation_status"] == "UNKNOWN"]
    L += ["", "## Unknown", "", ("None." if not unknown else "\n".join("- %s %s: %s" % (f["id"], f["name"], cell(f["audit"]["note"], 200)) for f in unknown))]
    na = [f for f in features if f["implementation_status"] == "NOT_APPLICABLE"]
    L += ["", "## Justified exclusions (NOT_APPLICABLE, outside the parity denominator)", ""]
    for order in FAMILY_ORDER:
        fs = [f for f in na if f["family"] == order]
        for f in fs:
            L.append("- %s %s: %s" % (f["id"], f["name"], cell(f["audit"]["note"] or f["known_limitations"] or f["missing_functionality"], 220)))
    L += ["", "## Fork-specific requirements and enhancements", "",
          "These are not Everything parity and are excluded from the coverage figures. They are tracked so that parity work does not regress them.", "",
          "| ID | Feature | Status | Checks | Source evidence | Limitations |", "| --- | --- | --- | --- | --- | --- |"]
    for order in ("STABILITY", "EXTRA"):
        for f in features:
            if f["family"] == order:
                L.append("| %s | %s | %s | %s | %s | %s |" % (
                    f["id"], cell(f["name"], 70), f["implementation_status"] or "NOT AUDITED", verification_cell(f), evidence_cell(f),
                    cell(f["known_limitations"] or f["missing_functionality"] or "-", 170)))
    if old_map:
        L += ["", "## Reconciliation with the 2026-11-05 and 2026-11-12 matrix", "",
              "The previous matrix had 56 table rows and an 18-row addendum without stable IDs. Every row maps to the registry IDs below; the earlier evidence and history remain in this file's git history.", "",
              "| Section | Previous row | Registry IDs | Note |", "| --- | --- | --- | --- |"]
        for r in old_map["rows"]:
            L.append("| %s | %s | %s | %s |" % (r["section"], r["old"], ", ".join(r["new"]), cell(r.get("note", ""), 140) or "-"))
    return "\n".join(L) + "\n"


def render_phase_lists(features):
    L = ["# Roadmap phase lists (generated)", "", "Every ID is derived from the registry: a feature is listed in a phase when its status is not FULL, DELEGATED or NOT_APPLICABLE.", ""]
    by = collections.defaultdict(list)
    for f in features:
        if f["parity_scope"] == "everything" and f["roadmap_phase"]:
            by[f["roadmap_phase"]].append(f)
    for p in sorted(by):
        fs = sorted(by[p], key=lambda f: ({"P0": 0, "P1": 1, "P2": 2, "P3": 3}.get(f["priority"], 4), f["id"]))
        L += ["## Phase %d: %s (%d features)" % (p, PHASE_NAMES[p], len(fs)), "",
              "Statuses: " + ", ".join("%s %d" % (s, n) for s, n in collections.Counter(f["implementation_status"] for f in fs).most_common()) + ".", ""]
        for st in ("MISSING", "BACKEND_SUPPORTED", "PARTIAL", "BLOCKED", "UNKNOWN"):
            g = [f for f in fs if f["implementation_status"] == st]
            if g:
                L.append("- **%s (%d):** %s" % (st, len(g), "; ".join("%s %s" % (f["id"], f["name"]) for f in g)))
        L.append("")
    return "\n".join(L) + "\n"


def main():
    root = sys.argv[1]
    out_dir = sys.argv[sys.argv.index("--out-dir") + 1]
    os.makedirs(out_dir, exist_ok=True)
    reg = load_tolerant(os.path.join(root, "REGISTRY-MERGED.json"))
    AUDIT["audit_date_end"] = datetime.date.today().isoformat()
    items = load_tolerant(os.path.join(root, "REGISTRY-ITEMS.json"))
    old_map = load_tolerant(os.path.join(root, "old-matrix-map.json"))
    repo_docs = "C:/Tools/Search_everything_Levenshtein/EverythingToolbar/docs"
    ledger = load_tolerant(os.path.join(repo_docs, "Research/parity-audit-2026-11-24/doc-coverage-ledger.json")) if os.path.exists(
        os.path.join(repo_docs, "Research/parity-audit-2026-11-24/doc-coverage-ledger.json")) else None
    features = [export_feature(f, items) for f in reg["features"]]
    errors = validate(features)
    for e in errors:
        print("VALIDATION", e)
    order = {fam: i for i, fam in enumerate(FAMILY_ORDER)}
    features.sort(key=lambda f: (order.get(f["family"], 99), f["id"]))
    met = metrics_of(features, ledger, sum(len(v) for v in items.values()))
    registry = {"schema_version": "1.0", "audit": AUDIT, "status_definitions": {
        "FULL": "All relevant behaviour is implemented.", "PARTIAL": "Some behaviour is implemented, but gaps remain.",
        "MISSING": "Required behaviour is not implemented.", "BACKEND_SUPPORTED": "Everything or its SDK supports it, but the toolbar does not use it.",
        "DELEGATED": "Accessible through a deliberate hand-off: raw query passed unchanged, task started in Everything with documented switches, or the Windows shell owns the step.",
        "BLOCKED": "A verified interface or technical limitation prevents it.", "NOT_APPLICABLE": "Justified exclusion.", "UNKNOWN": "Evidence is insufficient."},
        "field_notes": {
            "roadmap_phase": "null when no work is left beyond live acceptance (phase 9)",
            "audit.passes": "first = ornith worker, second = flash worker, supervisor = decision after reading the source",
            "implementation_evidence": "file and lines exist in the audited commit; entries were checked mechanically",
            "evidence_notes": "auditor statements without a file citation, for example the searches that proved something absent"},
        "coverage": met, "feature_count": len(features), "validation_errors": errors, "features": features}
    dump = lambda obj, name: json.dump(obj, open(os.path.join(out_dir, name), "w", encoding="utf-8", newline="\n"), indent=1, ensure_ascii=False)
    dump(registry, "feature-registry.json")
    dump({"schema_version": "1.0", "note": "Documented items per family. Items are the individual functions, options, commands and keys that official pages list; the registry feature that owns a table cites it in `items`.",
          "tables": items}, "feature-items.json")
    dump({"generated_from": "feature-registry.json", "coverage": met}, "coverage-metrics.json")
    open(os.path.join(out_dir, "parity-matrix.md"), "w", encoding="utf-8", newline="\n").write(render_matrix(features, items, met, ledger, old_map))
    open(os.path.join(out_dir, "roadmap-phase-lists.md"), "w", encoding="utf-8", newline="\n").write(render_phase_lists(features))
    print("features=%d validation_errors=%d parity_applicable=%d FULL=%d PARTIAL=%d MISSING=%d BACKEND_SUPPORTED=%d DELEGATED=%d BLOCKED=%d UNKNOWN=%d NA=%d" % (
        len(features), len(errors), met["parity_applicable"], met["FULL"], met["PARTIAL"], met["MISSING"], met["BACKEND_SUPPORTED"],
        met["DELEGATED"], met["BLOCKED"], met["UNKNOWN"], met["parity_features_not_applicable_excluded"]))
    print("native full %s%% | native any %s%% | accessible %s%%" % (met["native_full_percent"], met["native_any_percent"], met["accessible_percent"]))


if __name__ == "__main__":
    main()
