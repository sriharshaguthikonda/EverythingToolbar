#!/usr/bin/env python3
"""Re-check negative claims: for every audited feature that is not FULL, count where the nouns of its
'missing_functionality' / 'known_limitations' text occur in production source. A hit does not disprove the
claim, but a claim of absence for a term that appears in many places must be read by the supervisor.

Usage: python -I negcheck.py AUDIT_DIR REGISTRY_JSON [FAMILY]
"""
import collections
import json
import os
import re
import subprocess
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402

STOP = set("""a an the and or not no none only with without from into for to of in on by is are be been was were this that these those it its
as at than then there here which who whom whose what when where why how all any some most other another such very more less least
also just both each few many much nor too can could may might must shall should will would has have had do does did
toolbar everything frontend backend app application user users search searched searching feature features implemented implement
implementation support supported exists exist available via per tab window settings setting ui documented documentation
everything's search's does doesn't don't""".split())


def terms(text):
    out = []
    for t in re.findall(r"[A-Za-z][A-Za-z0-9_-]{4,}", text or ""):
        tl = t.lower().strip("_-")
        if tl not in STOP and tl not in out:
            out.append(tl)
    return out[:14]


def main():
    root, reg_json = sys.argv[1], sys.argv[2]
    family = sys.argv[3] if len(sys.argv) > 3 else None
    reg = load_tolerant(reg_json)
    repo = "C:/Tools/Search_everything_Levenshtein/EverythingToolbar"
    files = [f for f in subprocess.run(["git", "-C", repo, "ls-files"], capture_output=True, text=True).stdout.splitlines()
             if f.endswith((".cs", ".xaml", ".resx")) and ".Tests/" not in f and "/obj/" not in f and "/bin/" not in f]
    blob = {}
    for f in files:
        try:
            blob[f] = open(os.path.join(repo, f), encoding="utf-8-sig", errors="replace").read().lower()
        except OSError:
            pass
    for f in reg["features"]:
        if family and f["family"] != family:
            continue
        st = f.get("implementation_status")
        if st not in ("MISSING", "PARTIAL", "BACKEND_SUPPORTED", "BLOCKED", "UNKNOWN"):
            continue
        text = "%s %s %s %s" % (f["name"], f.get("missing_functionality") or "", f.get("known_limitations") or "", f.get("audit_note") or "")
        ts = terms(text)
        hits = []
        for t in ts:
            n_files = sum(1 for c in blob.values() if t in c)
            total = sum(c.count(t) for c in blob.values())
            if total:
                top = sorted(blob.items(), key=lambda kv: -kv[1].count(t))[:2]
                hits.append("%s=%d(%s)" % (t, total, ",".join(os.path.basename(k) for k, _ in top)[:70]))
        print("%-12s %-18s %s" % (f["id"], st, f["name"]))
        print("     missing: %s" % ((f.get("missing_functionality") or "-")[:230]))
        print("     term hits in production source: %s" % ("; ".join(hits)[:600] or "none"))
        neg = [e for e in (f.get("implementation_evidence") or []) if not e.get("file")]
        if neg:
            print("     auditor's negative-search note: %s" % " | ".join((e.get("note") or "")[:200] for e in neg[:2]))


if __name__ == "__main__":
    main()
