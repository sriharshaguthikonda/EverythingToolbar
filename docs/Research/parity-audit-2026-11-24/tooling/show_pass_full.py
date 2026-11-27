#!/usr/bin/env python3
"""Print the first pass (from the findings folder) and the final merged fields of the named features.

Usage: python -I show_pass_full.py AUDIT_DIR "ID,ID,..." [--width 600] [--raw]
"""
import glob
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import feature_list, load_tolerant  # noqa: E402

KEYS = ["implementation_status", "backend_support", "frontend_exposure", "ownership", "surfaces_implemented", "verification_level",
        "implementation_evidence", "test_evidence", "known_limitations", "missing_functionality", "recommended_approach", "audit_note"]


def show(v, width):
    if isinstance(v, list):
        for x in v:
            show(x, width)
    elif v:
        print("      " + str(v)[:width])


def emit(src, width, keys):
    for k in keys:
        if k in src and src[k]:
            print("      %s:" % k)
            show(src[k], width)


def main():
    root, ids = sys.argv[1], sys.argv[2].split(",")
    width = int(sys.argv[sys.argv.index("--width") + 1]) if "--width" in sys.argv else 600
    raw = "--raw" in sys.argv
    reg = load_tolerant(os.path.join(root, "REGISTRY-MERGED.json"))
    first = {}
    for path in sorted(glob.glob(os.path.join(root, "findings", "*.json"))):
        try:
            data = load_tolerant(path)
        except ValueError:
            continue
        for fid, fields in feature_list(data):
            first[fid] = fields
    for fid in ids:
        f = next(x for x in reg["features"] if x["id"] == fid)
        print("\n==", fid, "|", f["name"], "|", f["description"][:220])
        print("   expected surfaces:", f.get("surfaces_expected"), "| FIRST:", (f.get("first_pass") or {}).get("status"), "| FINAL:",
              f.get("implementation_status"), "| backend", f.get("backend_support"), "| exposure", f.get("frontend_exposure"))
        print("   -- FIRST PASS (ornith)")
        emit(first.get(fid) or {}, width, KEYS if raw else ["implementation_status", "implementation_evidence", "known_limitations", "missing_functionality"])
        print("   -- FINAL (second pass or supervisor override)")
        emit(f, width, KEYS if raw else ["implementation_status", "backend_support", "frontend_exposure", "implementation_evidence", "known_limitations", "missing_functionality"])
        if f.get("citation_problems"):
            print("   citation problems:", f["citation_problems"])


if __name__ == "__main__":
    main()
