#!/usr/bin/env python3
"""List the weak-tier rows per document next to that document's registry features, for supervisor review.

Usage: python -I weak_rows.py AUDIT_DIR [--strong-cross]
"""
import collections
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402


def main():
    root = sys.argv[1]
    cross_only = "--strong-cross" in sys.argv
    reg = load_tolerant(os.path.join(root, "REGISTRY-SKELETON.json"))
    rm = json.load(open(os.path.join(root, "ROW-MAP.json"), encoding="utf-8"))["rows"]
    by_id = {f["id"]: f for f in reg["features"]}
    feats_of_doc = collections.defaultdict(list)
    for f in reg["features"]:
        for d in f["docs"]:
            feats_of_doc[d["doc_id"]].append(f["id"])
    docs = collections.defaultdict(list)
    for r in rm:
        if r["confidence"] == "weak" or (cross_only and r["confidence"] == "strong" and r["how"] == "item-text"
                                         and r["doc_id"] not in [d["doc_id"] for d in by_id[r["mapped_to"]]["docs"]]):
            docs[r["doc_id"]].append(r)
    for did in sorted(docs, key=lambda d: -len(docs[d])):
        print("\n## %s — %d rows" % (did, len(docs[did])))
        print("registry features:", "; ".join("%s %s" % (i, by_id[i]["name"]) for i in sorted(feats_of_doc[did])) or "-")
        for r in docs[did]:
            same = "same" if r["mapped_to"] in feats_of_doc[did] else "CROSS"
            print("  %-28s -> %-13s %s | %s" % (r["row"], r["mapped_to"], same, (r["feature"] or "")[:95]))


if __name__ == "__main__":
    main()
