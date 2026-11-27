#!/usr/bin/env python3
"""Validate the three search findings slices: JSON loads, field values sane."""
import collections
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402

REQUIRED = {
    "id", "name", "everything_version", "parity_scope", "expected_behavior",
    "implementation_status", "backend_support", "frontend_exposure", "ownership",
    "implementation_evidence", "test_evidence", "roadmap_phase", "priority",
    "complexity", "confidence", "audit_note",
}
STATUSES = {"DELEGATED", "NATIVE", "PARTIAL", "FULL", "MISSING", "NOT_APPLICABLE"}
WORKERS = set()


def main():
    root = sys.argv[1]
    files = [
        os.path.join(root, "findings", "search-a.json"),
        os.path.join(root, "findings", "search-b.json"),
        os.path.join(root, "findings", "search-c.json"),
    ]
    status_counts = collections.Counter()
    total = 0
    for p in files:
        try:
            data = load_tolerant(p)
        except ValueError as e:
            print("FAIL %s %s" % (os.path.basename(p), str(e)[:120]))
            continue
        worker = data.get("worker")
        WORKERS.add(worker)
        feats = data.get("features", [])
        names = []
        for f in feats:
            total += 1
            missing = REQUIRED - set(f.keys())
            bad_status = f.get("implementation_status") not in STATUSES
            status_counts[f.get("implementation_status")] += 1
            problems = []
            if missing:
                problems.append("missing=%s" % sorted(missing)[:4])
            if bad_status:
                problems.append("bad_status=%s" % f.get("implementation_status"))
            tag = "ok  " if not problems else "BAD "
            names.append("%s %-12s %s" % (tag, f.get("id"), "|".join(problems)))
        print("== %s worker=%s features=%d" % (os.path.basename(p), worker, len(feats)))
        for n in names:
            print("   " + n)
    print("---")
    print("workers=%s" % sorted(WORKERS))
    print("status_counts=%s" % dict(status_counts))
    print("total_features=%d" % total)


if __name__ == "__main__":
    main()
