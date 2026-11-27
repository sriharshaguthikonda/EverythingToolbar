#!/usr/bin/env python3
"""Sample the row map by mapping method so mapping quality can be judged by eye.

Usage: python -I sample_rowmap.py AUDIT_DIR METHOD [N] [--seed S]
"""
import collections
import json
import os
import random
import sys


def main():
    root, method = sys.argv[1], sys.argv[2]
    n = int(sys.argv[3]) if len(sys.argv) > 3 and not sys.argv[3].startswith("--") else 20
    seed = int(sys.argv[sys.argv.index("--seed") + 1]) if "--seed" in sys.argv else 1
    data = json.load(open(os.path.join(root, "ROW-MAP.json"), encoding="utf-8"))
    rows = data["rows"] if isinstance(data, dict) else data
    if isinstance(rows, dict):
        rows = [dict(r, key=k) for k, r in rows.items()]
    sample = [r for r in rows if r.get("how") == method]
    random.seed(seed)
    for r in random.sample(sample, min(n, len(sample))):
        feat = r.get("mapped_to")
        rowtext = (r.get("feature") or "")[:90]
        print("%-22s -> %-14s | %s" % (r.get("row"), feat, rowtext))
    print("total for method:", len(sample), "| keys:", sorted(rows[0].keys()))


if __name__ == "__main__":
    main()
