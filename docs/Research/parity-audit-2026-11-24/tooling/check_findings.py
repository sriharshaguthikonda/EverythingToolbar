#!/usr/bin/env python3
"""Validate worker findings files against the registry: ids, enums, evidence paths and lines.

Usage: python -I check_findings.py AUDIT_DIR [--show ID,ID|*] [--area FAMILY]
"""
import collections
import glob
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant, normalise_evidence, normalise_path, feature_list, tracked_files, file_length  # noqa: E402

STATUSES = {"FULL", "PARTIAL", "MISSING", "BACKEND_SUPPORTED", "DELEGATED", "BLOCKED", "NOT_APPLICABLE", "UNKNOWN"}
ENUMS = {"backend_support": {"NATIVE", "PARTIAL", "NONE", "N/A", "UNKNOWN"},
         "frontend_exposure": {"FULL", "PARTIAL", "NONE", "DELEGATED", "N/A"},
         "ownership": {"Frontend", "Everything backend", "Windows Shell", "External integration", "Shared"},
         "priority": {"P0", "P1", "P2", "P3"}, "complexity": {"S", "M", "L", "XL"}, "confidence": {"high", "medium", "low"}}
VERIFY = {"Documentation only", "Source verified", "Unit tested", "Integration tested", "Live Windows verified", "Regression tested"}
ALLOWED = set(ENUMS) | {"implementation_status", "implementation_evidence", "test_evidence", "verification_level", "surfaces_implemented",
                        "known_limitations", "missing_functionality", "recommended_approach", "dependencies", "acceptance_criteria",
                        "roadmap_phase", "runtime_observation", "audit_note", "items_status", "item_status_summary", "item_findings",
                        "id", "name", "everything_version", "parity_scope", "expected_behavior", "docs", "surfaces_expected", "description",
                        "category", "family", "items", "notes"}
LINE_RX = re.compile(r"\s*(\d+)\s*(?:[-–]\s*(\d+))?")


def main():
    root = sys.argv[1]
    DIR = os.environ.get("FINDINGS_DIR", "findings")
    show = sys.argv[3] if len(sys.argv) > 3 and sys.argv[2] == "--show" else None
    area = sys.argv[3] if len(sys.argv) > 3 and sys.argv[2] == "--area" else None
    reg = load_tolerant(os.path.join(root, "REGISTRY-SKELETON.json"))
    repo = "C:/Tools/Search_everything_Levenshtein/EverythingToolbar"
    files = tracked_files(repo)
    by_suffix = collections.defaultdict(list)
    for f in files:
        by_suffix[f.split("/")[-1]].append(f)
    lengths = {}
    ids = {f["id"]: f for f in reg["features"]}
    total = collections.Counter()
    for path in sorted(glob.glob(os.path.join(root, DIR, "*.json"))):
        name = os.path.basename(path)
        if name.startswith("sdk-groups"):
            continue
        try:
            data = load_tolerant(path)
        except ValueError as e:
            print("FAIL", name, str(e)[:120])
            continue
        feats = feature_list(data)
        if area and not any(str(fid).startswith(area + "-") for fid, _ in feats):
            continue
        problems, st = [], collections.Counter()
        for fid, fields in feats:
            if fid not in ids:
                problems.append("unknown id %r" % fid)
                continue
            st[fields.get("implementation_status")] += 1
            for k in fields:
                if k not in ALLOWED:
                    problems.append("%s unknown field %s" % (fid, k))
            for k, allowed in ENUMS.items():
                if k in fields and fields[k] is not None and fields[k] not in allowed:
                    problems.append("%s %s=%r" % (fid, k, fields[k]))
            if fields.get("implementation_status") not in STATUSES:
                problems.append("%s bad status %r" % (fid, fields.get("implementation_status")))
            for v in fields.get("verification_level") or []:
                if v not in VERIFY:
                    problems.append("%s bad verification %r" % (fid, v))
            for ev in normalise_evidence(fields.get("implementation_evidence")) + normalise_evidence(fields.get("test_evidence")):
                if not ev["file"]:
                    problems.append("%s evidence not parseable: %r" % (fid, (ev.get("note") or "")[:70]))
                    continue
                f = normalise_path(ev["file"])
                if f not in files:
                    cands = by_suffix.get(f.split("/")[-1], [])
                    if len(cands) == 1:
                        f = cands[0]
                    else:
                        problems.append("%s evidence file not tracked: %s" % (fid, f))
                        continue
                m = LINE_RX.match(ev.get("lines") or "")
                if m:
                    lo = int(m.group(1))
                    hi = int(m.group(2) or lo)
                    if f not in lengths:
                        lengths[f] = file_length(repo, f)
                    if not 1 <= lo <= hi <= (lengths[f] or 0):
                        problems.append("%s evidence lines out of range: %s:%s (file has %s)" % (fid, f, ev.get("lines"), lengths[f]))
            for d in fields.get("dependencies") or []:
                if d not in ids:
                    problems.append("%s unknown dependency %s" % (fid, d))
            if fields.get("implementation_status") in ("FULL", "PARTIAL") and not fields.get("implementation_evidence"):
                problems.append("%s status %s without evidence" % (fid, fields.get("implementation_status")))
            if show and (show == "*" or fid in show.split(",")):
                ev = "; ".join("%s:%s %s" % ((e.get("file") or "?").split("/")[-1], e.get("lines") or "", (e.get("symbol") or "")[:70])
                               for e in normalise_evidence(fields.get("implementation_evidence"))[:4])
                te = "; ".join("%s::%s" % ((t.get("file") or "?").split("/")[-1], t.get("test") or (t.get("symbol") or "")[:50])
                               for t in normalise_evidence(fields.get("test_evidence"))[:3])
                print("-- %s %s [%s] be=%s fe=%s own=%s ver=%s prio=%s cx=%s ph=%s" % (
                    fid, fields.get("name"), fields.get("implementation_status"), fields.get("backend_support"),
                    fields.get("frontend_exposure"), fields.get("ownership"), ",".join(fields.get("verification_level") or []),
                    fields.get("priority"), fields.get("complexity"), fields.get("roadmap_phase")))
                print("     evidence: %s" % ev[:380])
                print("     tests: %s" % te[:260])
                for k in ("known_limitations", "missing_functionality", "recommended_approach", "audit_note"):
                    if fields.get(k):
                        print("     %s: %s" % (k, str(fields.get(k))[:340]))
        fam = sorted({str(fid).rsplit("-", 1)[0] for fid, _ in feats if fid})
        have = {fid for fid, _ in feats}
        missing = [f["id"] for f in reg["features"] if f["family"] in fam and f["id"] not in have]
        print("%-20s features=%-3d notes=%-2d %s" % (name, len(feats), len(data.get("notes", [])), dict(st)))
        print("   missing ids: %d %s" % (len(missing), missing[:12]))
        print("   problems: %d %s" % (len(problems), problems[:10]))
        total.update(st)
    print("TOTAL", dict(total))


if __name__ == "__main__":
    main()
