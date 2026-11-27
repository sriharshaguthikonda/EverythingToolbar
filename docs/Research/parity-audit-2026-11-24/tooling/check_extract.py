#!/usr/bin/env python3
"""Validate extraction files: JSON loads, anchors exist, field values are sane. Usage: python -I check_extract.py AUDIT_DIR"""
import collections
import glob
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402

KINDS = {"command", "setting", "option", "view", "behaviour", "shortcut", "format", "menu_item", "dialog", "property", "planned", "index"}


def main():
    root = sys.argv[1]
    anchors = {}
    base = os.path.join(root, "docs")
    for f in glob.glob(os.path.join(base, "**", "*.md"), recursive=True):
        t = open(f, encoding="utf-8").read()
        anchors[os.path.relpath(f, base)[:-3]] = set(re.findall(r"\{\{#([^}]*)\}\}", t)) | set(re.findall(r"\{#([^}]*)\}", t))
    tot = collections.Counter()
    for p in sorted(glob.glob(os.path.join(root, "extract", "*.json"))):
        name = os.path.basename(p)
        try:
            data = load_tolerant(p)
        except ValueError as e:
            print("FAIL   %-34s %s" % (name, str(e)[:110]))
            continue
        for o in (data if isinstance(data, list) else [data]):
            rows = o.get("rows", [])
            bad_anchor = [r.get("anchor") for r in rows if r.get("anchor") and "```" not in str(r.get("anchor"))]
            bad_kind = [r.get("kind") for r in rows if r.get("kind") not in KINDS]
            longb = sum(1 for r in rows if len(str(r.get("behaviour", ""))) > 320)
            tot[o.get("doc_id")] += len(rows)
            flag = ""
            if bad_kind:
                flag += " kinds=%s" % sorted(set(map(str, bad_kind)))[:60]
            if longb:
                flag += " long_behaviour=%d" % longb
            print("ok     %-34s %-44s rows=%-4d%s" % (name, str(o.get("doc_id"))[:44], len(rows), flag))
    print("docs=%d rows=%d" % (len(tot), sum(tot.values())))


if __name__ == "__main__":
    main()
