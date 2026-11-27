#!/usr/bin/env python3
"""List rows of documents that have registry features but were mapped to a feature of another document.

Usage: python -I cross_rows.py AUDIT_DIR [DOC_PREFIX ...]
"""
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402


def main():
    root = sys.argv[1]
    prefixes = sys.argv[2:]
    reg = load_tolerant(os.path.join(root, "REGISTRY-SKELETON.json"))
    by_name = {f["id"]: f for f in reg["features"]}
    feats_of_doc = {}
    for f in reg["features"]:
        for d in f["docs"]:
            feats_of_doc.setdefault(d["doc_id"], set()).add(f["id"])
    rows = json.load(open(os.path.join(root, "ROW-MAP.json"), encoding="utf-8"))["rows"]
    cur = None
    for r in rows:
        did = r["doc_id"]
        if r.get("same_doc") is not False or not feats_of_doc.get(did) or str(r["mapped_to"]).startswith("EXCLUDED"):
            continue
        if prefixes and not any(did.startswith(p) for p in prefixes):
            continue
        if did != cur:
            cur = did
            print("\n## %s | own features: %s" % (did, ", ".join(sorted(feats_of_doc[did]))))
        print("  %-18s -> %-13s %-26s | %s" % (r["row"].split("#")[1], r["mapped_to"], by_name.get(r["mapped_to"], {}).get("name", "?")[:26], (r["feature"] or "")[:80]))


if __name__ == "__main__":
    main()
