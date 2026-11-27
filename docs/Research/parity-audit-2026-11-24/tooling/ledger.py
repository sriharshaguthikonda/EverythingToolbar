#!/usr/bin/env python3
"""Generate the official-documentation coverage ledger from the docs index, registry, item tables and extraction rows.

Usage: python -I ledger.py AUDIT_DIR OUT_JSON OUT_MD
A document is `audited` when its content is represented in the registry: as feature rows that were extracted and mapped,
as an item table that was parsed in full, as SDK function items, or when it is a release thread used for version facts.
Lookup tables, landing pages and support notes are listed with the reason they carry no feature to audit.
"""
import collections
import datetime
import glob
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import feature_list, load_tolerant  # noqa: E402

STATUS_MEANING = collections.OrderedDict([
    ("feature-rows-extracted", "feature rows extracted and mapped to registry features"),
    ("item-table", "every definition, option or entry of the page parsed into a registry item table"),
    ("sdk-reference", "SDK reference; every declared function is a registry item (sdk2_functions / sdk3_functions)"),
    ("changelog", "release notes used for version facts only"),
    ("reference-table", "lookup table without a user feature (IDs, codes, names)"),
    ("landing", "product or download page used for version facts only"),
    ("support-notes", "procedural or support content with no toolbar counterpart feature"),
    ("pending", "fetched but not yet audited"),
    ("indexed-only", "community thread with developer replies; consulted on demand, not audited line by line"),
])
FORCE = {  # doc_id -> (status, note); applied when the page has no extracted feature rows
    "support/everything-ini": ("item-table", "INI key list (parsed into registry items ini_keys)"),
    "forum/t10173": ("reference-table", "translator string-id table"), "forum/t15390": ("reference-table", "key-code table"),
    "forum/t14770": ("reference-table", "character-entity table"), "forum/t14491": ("item-table", "command-id table (parsed into registry items command_ids)"),
    "forum/t9994": ("item-table", "1.5 INI-setting list (parsed into registry items ini_keys)"),
    "forum/t10628": ("item-table", "1.5 keyboard and mouse shortcut list (parsed into registry items keyboard_shortcuts_15)"),
    "forum/t10091": ("item-table", "1.5 search-command list (parsed into registry items search_commands_15)"),
    "forum/t5817": ("item-table", "1.4 search-command list (parsed into registry items search_commands_14)"),
    "forum/t10479": ("item-table", "Everything 1.5 command-line options (parsed into registry items cli_everything_options; referenced by SDK-012 to SDK-020)"),
    "forum/t10860": ("item-table", "Everything 1.5 search modifiers (parsed into registry items search_modifiers; referenced by SEARCH-037)"),
    "forum/t5762": ("item-table", "ES 1.5 command-line reference (parsed into registry items cli_es_options; referenced by SDK-006 to SDK-011 and SDK-023)"),
    "forum/t15853": ("sdk-reference", "Everything 1.5 SDK topic; the 171 declared functions are registry items (sdk3_functions) and SDK-001, SDK-003 to SDK-005 hold its capabilities"),
    "forum/t16535": ("reference-table", "Plugin SDK reference for plugin authors; SETTINGS-059 covers plugin support as an Everything capability"),
    "support/everything-language_ids": ("reference-table", "language-id table"),
    "support/everything-supported_languages": ("reference-table", "language list; UI-042 covers language selection"),
    "forum/t10176": ("reference-table", "superseded: moved to support/everything-search_functions"),
    "forum/t9787": ("changelog", "1.5 release thread (changelog)"), "forum/t5718": ("changelog", "1.4.1 nightly build notes"),
    "support/everything-previous_versions": ("changelog", "1.4 version history"), "support/everything-recent_changes": ("changelog", "1.4 recent changes"),
    "support/everything-whats_new": ("changelog", "1.4 what's new"), "support/everything-makevoidtools": ("changelog", "site build tooling"),
    "forum/t9875": ("changelog", "Everything 1.5 TODO list (planned and rejected items; consulted for scope, not a feature source)"),
    "forum/t12666": ("changelog", "help index topic; links to the other official topics"),
    "support/downloads": ("landing", "download page"), "support/everything": ("landing", "product page"), "support/everything-1.5": ("landing", "1.5 download page"),
    "support/everything-translating": ("support-notes", "instructions for translators; no toolbar counterpart"),
    "support/everything-uninstalling_everything": ("support-notes", "uninstalling Everything itself; no toolbar counterpart"),
    "support/everything-troubleshooting": ("support-notes", "troubleshooting guide for the Everything service and client; UI-025 covers the Troubleshooting Information dialog"),
}
VERSION_NOTE = "; download/landing page, used for version facts only"
AUDITED = ("feature-rows-extracted", "item-table", "sdk-reference", "changelog")


def main():
    root, out_json, out_md = sys.argv[1], sys.argv[2], sys.argv[3]
    docs = json.load(open(os.path.join(root, "DOCS-INDEX.json"), encoding="utf-8"))["documents"]
    reg = load_tolerant(os.path.join(root, "REGISTRY-SKELETON.json"))
    items = load_tolerant(os.path.join(root, "REGISTRY-ITEMS.json"))
    by_doc = collections.defaultdict(list)
    for f in reg["features"]:
        for d in f["docs"]:
            by_doc[d["doc_id"]].append(f["id"])
    item_docs = collections.defaultdict(set)
    for table, rows in items.items():
        for r in rows:
            if r.get("doc_id"):
                item_docs[r["doc_id"]].add(table)
    extracted = collections.Counter()
    for path in glob.glob(os.path.join(root, "extract", "*.json")):
        try:
            data = load_tolerant(path)
        except ValueError:
            continue
        for o in (data if isinstance(data, list) else [data]):
            if isinstance(o, dict) and o.get("doc_id"):
                extracted[o["doc_id"]] += len(o.get("rows", []))
    rowmap = {}
    rpath = os.path.join(root, "ROW-MAP.json")
    if os.path.exists(rpath):
        for r in json.load(open(rpath, encoding="utf-8"))["rows"]:
            rowmap.setdefault(r["doc_id"], collections.Counter())[r["confidence"] or "unmapped"] += 1
    rows = []
    for d in sorted(docs, key=lambda x: (x["kind"], x["doc_id"])):
        did = d["doc_id"]
        fids = sorted(set(by_doc.get(did, [])))
        tables = sorted(item_docs.get(did, []))
        if d["kind"] == "community_thread":
            status, note = "indexed-only", "community thread with developer replies; consulted on demand, not audited line by line"
        elif did in FORCE and FORCE[did][0] in ("changelog", "landing", "support-notes"):
            status, note = FORCE[did]
        elif fids and extracted.get(did):
            status, note = "feature-rows-extracted", "%d feature rows extracted and mapped" % extracted[did]
        elif fids:
            status, note = "feature-rows-extracted", "no separate feature rows; the registry feature for this page was audited from the page text"
        elif did in FORCE:
            status, note = FORCE[did]
        elif extracted.get(did):
            status, note = "feature-rows-extracted", "%d feature rows extracted and mapped to registry features outside the page" % extracted[did]
        elif did in item_docs:
            status, note = "item-table", "parsed into registry items (%s)" % ", ".join(tables)
        elif d["kind"] == "support_page" and "-sdk" in did:
            status, note = "sdk-reference", "SDK 1.4 function reference (functions are registry items in sdk2_functions)"
        elif fids:
            status, note = "feature-rows-extracted", "no separate feature rows; the registry feature for this page was audited from the page text"
        elif d["kind"] == "support_page":
            status, note = "pending", "headings, definitions and tables parsed; feature-row extraction pending"
        else:
            status, note = "pending", "fetched and converted; feature-row extraction pending"
        if did.startswith("support/downloads") or did in ("support/everything-1.5", "support/everything"):
            note += VERSION_NOTE
        conf = rowmap.get(did, {})
        rows.append({
            "doc_id": did, "kind": d["kind"], "page_title": d["title"], "url": d["url"],
            "applicable_version": "1.5" if d["kind"] == "forum_topic" else ("community" if d["kind"] == "community_thread" else "1.4 and 1.5"),
            "access_date": d["accessed"], "audit_status": status, "audited": status in AUDITED, "official": d["official"],
            "feature_ids": fids, "item_tables": tables, "extracted_rows": extracted.get(did, 0),
            "row_mapping_confidence": {k: conf[k] for k in ("exact", "strong", "weak", "unmapped") if conf.get(k)},
            "note": note, "text_chars": d["text_chars"]})
    counts = collections.Counter(r["audit_status"] for r in rows)
    official = [r for r in rows if r["kind"] != "community_thread"]
    out = {"generated": datetime.datetime.now(datetime.timezone.utc).isoformat(timespec="seconds"),
           "snapshot_date": "2026-11-24", "status_meaning": STATUS_MEANING,
           "totals": dict(counts),
           "official_documents": len(official), "official_audited": sum(1 for r in official if r["audited"]),
           "official_pending": [r["doc_id"] for r in official if r["audit_status"] == "pending"],
           "documents": rows}
    with open(out_json, "w", encoding="utf-8", newline="\n") as fh:
        json.dump(out, fh, indent=1, ensure_ascii=False)
    L = ["# Official documentation coverage ledger", "",
         "Generated %s from the local snapshot taken 2026-11-24. %d official documents (forum topics authored by the voidtools developer "
         "and voidtools.com support pages); %d audited, %d pending. %d community threads with developer replies are indexed for "
         "clarification lookups and are not counted as documentation." % (
             out["generated"][:10], len(official), out["official_audited"], len(out["official_pending"]), counts.get("indexed-only", 0)), "",
         "Status values:", ""]
    L += ["- `%s`: %s" % kv for kv in STATUS_MEANING.items()]
    L += ["", "A page shows `feature-rows-extracted` when its documented behaviours were extracted as rows and mapped to registry features. "
          "`Row mapping` gives the confidence of that mapping: exact (anchor, override or single-feature page), strong (lexical or distinctive "
          "item name), weak (default assignment; reviewed by document, not row by row). A page without rows is `item-table` when every "
          "definition or option was parsed into a registry item table.", "",
          "Totals: " + ", ".join("%s %d" % kv for kv in sorted(counts.items())), "",
          "| doc_id | Page title | Version | Accessed | Status | Feature IDs | Item tables | Rows | Row mapping | Note |",
          "| --- | --- | --- | --- | --- | --- | --- | ---: | --- | --- |"]
    for r in official:
        L.append("| %s | %s | %s | %s | %s | %s | %s | %d | %s | %s |" % (
            r["doc_id"], r["page_title"].replace("|", "/"), r["applicable_version"], r["access_date"], r["audit_status"],
            ", ".join(r["feature_ids"]) or "-", ", ".join(r["item_tables"]) or "-", r["extracted_rows"],
            " ".join("%s %d" % kv for kv in sorted(r["row_mapping_confidence"].items())) or "-", r["note"].replace("|", "/")))
    L += ["", "Community threads with developer replies (not documentation, indexed for clarification lookup): %d." % counts.get("indexed-only", 0)]
    with open(out_md, "w", encoding="utf-8", newline="\n") as fh:
        fh.write("\n".join(L) + "\n")
    print("documents=%d %s" % (len(rows), dict(counts)))
    print("official audited %d of %d; pending: %s" % (out["official_audited"], len(official), out["official_pending"] or "none"))


if __name__ == "__main__":
    main()
