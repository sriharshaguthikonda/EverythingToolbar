#!/usr/bin/env python3
"""Per-document coverage: extracted rows versus registry features and the ledger status.

Usage: python -I doc_coverage.py AUDIT_DIR [--weak]
Prints every document that has extracted rows: rows, registry features, rows mapped to a feature of the same document,
rows mapped elsewhere, unmapped. With --weak lists only documents that have rows not covered by their own features.
"""
import collections
import glob
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402


def main():
    root = sys.argv[1]
    reg = load_tolerant(os.path.join(root, "REGISTRY-SKELETON.json"))
    rm = json.load(open(os.path.join(root, "ROW-MAP.json"), encoding="utf-8"))["rows"]
    ledger = {}
    lpath = os.path.join(root, "doc-coverage-ledger.json")
    if os.path.exists(lpath):
        ledger = {d["doc_id"]: d for d in json.load(open(lpath, encoding="utf-8"))["documents"]}
    by_name = {f["id"]: f for f in reg["features"]}
    feats_of_doc = collections.defaultdict(set)
    for f in reg["features"]:
        for d in f["docs"]:
            feats_of_doc[d["doc_id"]].add(f["id"])
    docs_of_feat = collections.defaultdict(set)
    for f in reg["features"]:
        docs_of_feat[f["id"]] = {d["doc_id"] for d in f["docs"]}
    stat = collections.defaultdict(collections.Counter)
    for r in rm:
        s = stat[r["doc_id"]]
        s["rows"] += 1
        if not r["mapped_to"]:
            s["unmapped"] += 1
        elif str(r["mapped_to"]).startswith("EXCLUDED"):
            s["excluded"] += 1
        elif r["mapped_to"] in feats_of_doc[r["doc_id"]]:
            s["same"] += 1
        else:
            s["cross"] += 1
            s["cross:" + r["mapped_to"]] += 1
    weak_only = "--weak" in sys.argv
    tot = collections.Counter()
    for did in sorted(stat, key=lambda d: -stat[d]["rows"]):
        s = stat[did]
        for k in ("rows", "same", "cross", "excluded", "unmapped"):
            tot[k] += s[k]
        feats = feats_of_doc.get(did, set())
        ld = ledger.get(did, {}).get("audit_status", "?")
        if weak_only and (s["cross"] + s["unmapped"]) == 0:
            continue
        print("%-44s rows %4d same %4d cross %4d excl %3d unmapped %2d | feats %2d | %s" % (
            did, s["rows"], s["same"], s["cross"], s["excluded"], s["unmapped"], len(feats), ld))
        if "--features" in sys.argv:
            print("      features:", ", ".join(sorted(feats)) or "-")
        if "--targets" in sys.argv:
            tg = [(n, k[6:]) for k, n in s.items() if k.startswith("cross:")]
            print("      cross targets:", ", ".join("%s(%d) %s" % (t, n, by_name.get(t, {}).get("name", "?")[:28]) for n, t in sorted(tg, reverse=True)[:14]))
    print("TOTAL", dict(tot))


if __name__ == "__main__":
    main()
