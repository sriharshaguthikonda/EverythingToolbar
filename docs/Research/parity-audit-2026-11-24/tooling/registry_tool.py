#!/usr/bin/env python3
"""Validate a feature registry, merge worker findings into it, and compute coverage metrics (stdlib only).

Usage:
  python -I registry_tool.py validate REGISTRY_JSON [ITEMS_JSON]
  python -I registry_tool.py merge SKELETON_JSON FINDINGS_DIR OUT_JSON      (findings/*.json applied in name order)
  python -I registry_tool.py report REGISTRY_JSON LEDGER_JSON OUT_METRICS_JSON

Status model (brief section 5). Counts are always computed from the registry, never typed by hand.
"""
import collections
import glob
import json
import os
import re
import sys

STATUSES = ["FULL", "PARTIAL", "MISSING", "BACKEND_SUPPORTED", "DELEGATED", "BLOCKED", "NOT_APPLICABLE", "UNKNOWN"]
OWNERS = ["Frontend", "Everything backend", "Windows Shell", "External integration", "Shared"]
VERIFY = ["Documentation only", "Source verified", "Unit tested", "Integration tested", "Live Windows verified", "Regression tested"]
BACKEND = ["NATIVE", "PARTIAL", "NONE", "N/A", "UNKNOWN"]
FRONTEND = ["FULL", "PARTIAL", "NONE", "DELEGATED", "N/A"]
PRIORITIES = ["P0", "P1", "P2", "P3"]
COMPLEXITY = ["S", "M", "L", "XL"]
TEXT_FIELDS = ["description", "known_limitations", "missing_functionality", "recommended_approach"]
LIST_FIELDS = ["implementation_evidence", "test_evidence", "acceptance_criteria", "verification_level", "dependencies",
               "surfaces_implemented"]
MERGEABLE = TEXT_FIELDS + LIST_FIELDS + ["implementation_status", "backend_support", "frontend_exposure", "ownership",
                                         "priority", "complexity", "roadmap_phase", "runtime_observation", "audit_note", "confidence"]


def load_tolerant(path):
    text = open(path, encoding="utf-8-sig").read()
    try:
        return json.loads(text)
    except ValueError:
        return json.loads(re.sub(r'\\(?!["\\/bfnrt]|u[0-9a-fA-F]{4})', r"\\\\", text))  # repair bare backslashes inside strings


def validate(reg, items=None):
    errors, warnings = [], []
    ids = collections.Counter(f.get("id") for f in reg["features"])
    for i, n in ids.items():
        if n > 1:
            errors.append("duplicate feature id %s (%d times)" % (i, n))
        if not i or not re.match(r"^[A-Z]+-\d{3}$", i or ""):
            errors.append("malformed feature id %r" % i)
    tables = items or {}
    for f in reg["features"]:
        fid = f.get("id")
        fam = (fid or "").split("-")[0]
        if fam != f.get("family"):
            errors.append("%s family field %r does not match id" % (fid, f.get("family")))
        for field in ["name", "category", "everything_version", "docs", "surfaces_expected", "parity_scope"]:
            if f.get(field) in (None, "", []):
                errors.append("%s missing mandatory field %s" % (fid, field))
        if not any(d.get("url") for d in f.get("docs", [])) and f.get("parity_scope") == "everything":
            errors.append("%s has no official documentation URL" % fid)
        st = f.get("implementation_status")
        if st not in STATUSES:
            errors.append("%s invalid implementation_status %r" % (fid, st))
        for field, allowed in (("backend_support", BACKEND), ("frontend_exposure", FRONTEND), ("ownership", OWNERS),
                               ("priority", PRIORITIES), ("complexity", COMPLEXITY)):
            if f.get(field) not in allowed:
                errors.append("%s invalid %s %r" % (fid, field, f.get(field)))
        for v in f.get("verification_level") or []:
            if v not in VERIFY:
                errors.append("%s invalid verification_level %r" % (fid, v))
        if st == "UNKNOWN" and not (f.get("audit_note") or "").strip():
            warnings.append("%s is UNKNOWN without audit_note" % fid)
        if st == "NOT_APPLICABLE" and not (f.get("audit_note") or f.get("missing_functionality") or "").strip():
            errors.append("%s NOT_APPLICABLE without justification" % fid)
        if st in ("FULL", "PARTIAL") and not f.get("implementation_evidence"):
            errors.append("%s status %s without implementation evidence" % (fid, st))
        for ev in (f.get("implementation_evidence") or []) + (f.get("test_evidence") or []):
            if not (isinstance(ev, dict) and ev.get("file")):
                errors.append("%s evidence entry without file: %r" % (fid, ev))
        for d in f.get("dependencies") or []:
            if d not in ids:
                errors.append("%s dependency references unknown id %s" % (fid, d))
        for s in f.get("surfaces_implemented") or []:
            if s not in ("compact", "expanded"):
                errors.append("%s invalid surface %r" % (fid, s))
        if f.get("items"):
            t = f["items"].get("table")
            if t not in tables:
                errors.append("%s items table %r missing" % (fid, t))
            else:
                keys = {x["key"] for x in tables[t]}
                for k in f["items"].get("keys", []):
                    if k not in keys:
                        errors.append("%s item key %r not in table %s" % (fid, k, t))
                if f["items"].get("count") != len(f["items"].get("keys", [])):
                    errors.append("%s items count does not match keys" % fid)
    return errors, warnings


def merge(skeleton, findings_dir):
    reg = json.loads(json.dumps(skeleton))
    index = {f["id"]: f for f in reg["features"]}
    applied, rejected = [], []
    for path in sorted(glob.glob(os.path.join(findings_dir, "*.json"))):
        try:
            data = load_tolerant(path)
        except Exception as e:
            rejected.append("%s: unreadable (%s)" % (os.path.basename(path), e))
            continue
        feats = data.get("features") or {}
        n = 0
        for fid, fields in feats.items():
            f = index.get(fid)
            if not f:
                rejected.append("%s: unknown id %s" % (os.path.basename(path), fid))
                continue
            for k, v in fields.items():
                if k in MERGEABLE and v is not None:
                    f[k] = v
                elif k in ("items_status", "item_findings", "item_status_summary"):
                    f.setdefault(k, {})[os.path.basename(path).split(".")[0]] = v
            n += 1
        applied.append("%s: %d features" % (os.path.basename(path), n))
        if data.get("notes"):
            reg.setdefault("worker_notes", []).append({"area": data.get("area") or os.path.basename(path).split(".")[0],
                                                        "file": os.path.basename(path), "worker": data.get("worker"),
                                                        "notes": data["notes"]})
    return reg, applied, rejected


def report(reg, ledger):
    feats = reg["features"]
    parity = [f for f in feats if f["parity_scope"] == "everything"]
    fork = [f for f in feats if f["parity_scope"] != "everything"]
    na = [f for f in parity if f["implementation_status"] == "NOT_APPLICABLE"]
    applicable = [f for f in parity if f["implementation_status"] != "NOT_APPLICABLE"]
    c = collections.Counter(f["implementation_status"] for f in applicable)
    n = len(applicable)

    def live(fs):
        return sum(1 for f in fs if "Live Windows verified" in (f.get("verification_level") or []))

    def pct(k):
        return round(100.0 * k / n, 1) if n else 0.0

    by_cat = {}
    for f in applicable:
        by_cat.setdefault(f["category"], []).append(f)
    categories = {}
    for cat, fs in sorted(by_cat.items()):
        cc = collections.Counter(x["implementation_status"] for x in fs)
        m = len(fs)
        categories[cat] = {
            "applicable": m, "FULL": cc["FULL"], "PARTIAL": cc["PARTIAL"], "MISSING": cc["MISSING"],
            "BACKEND_SUPPORTED": cc["BACKEND_SUPPORTED"], "DELEGATED": cc["DELEGATED"], "BLOCKED": cc["BLOCKED"],
            "UNKNOWN": cc["UNKNOWN"], "live_verified": live(fs), "native_full_percent": round(100.0 * cc["FULL"] / m, 1),
            "native_any_percent": round(100.0 * (cc["FULL"] + cc["PARTIAL"]) / m, 1),
            "accessible_percent": round(100.0 * (cc["FULL"] + cc["PARTIAL"] + cc["DELEGATED"]) / m, 1)}
    status_counts = collections.Counter(f["implementation_status"] for f in parity)
    not_accessible = c["MISSING"] + c["BACKEND_SUPPORTED"] + c["BLOCKED"] + c["UNKNOWN"]
    metrics = {
        "features_total": len(feats), "parity_features": len(parity), "fork_features_excluded_from_parity": len(fork),
        "not_applicable_excluded": len(na), "applicable": n,
        "FULL": c["FULL"], "PARTIAL": c["PARTIAL"], "MISSING": c["MISSING"], "BACKEND_SUPPORTED": c["BACKEND_SUPPORTED"],
        "DELEGATED": c["DELEGATED"], "BLOCKED": c["BLOCKED"], "UNKNOWN": c["UNKNOWN"],
        "NOT_APPLICABLE": status_counts["NOT_APPLICABLE"],
        "live_verified": live(applicable),
        "native_full_percent": pct(c["FULL"]),
        "native_any_percent": pct(c["FULL"] + c["PARTIAL"]),
        "accessible_percent": pct(c["FULL"] + c["PARTIAL"] + c["DELEGATED"]),
        "not_accessible": not_accessible, "not_accessible_percent": pct(not_accessible),
        "pending_live_acceptance": sum(1 for f in applicable if f["implementation_status"] in ("FULL", "PARTIAL")
                                       and "Live Windows verified" not in (f.get("verification_level") or [])),
        "verification_levels": dict(collections.Counter(v for f in applicable for v in (f.get("verification_level") or []))),
        "nested_items": sum(f["items"]["count"] for f in feats if f.get("items")),
        "by_category": categories}
    if ledger:
        tot = collections.Counter(d["audit_status"] for d in ledger["documents"] if d.get("kind") != "community_thread")
        metrics["documentation_pages"] = {
            "official_documents": sum(tot.values()), "audited": tot["extracted"] + tot["reference-table"],
            "pending": tot["pending"] + tot["structural-only"] + tot["sdk-reference"],
            "changelog": tot["changelog"], "community_threads_indexed": sum(
                1 for d in ledger["documents"] if d.get("kind") == "community_thread"),
            "by_status": dict(tot)}
    return metrics


def main():
    cmd = sys.argv[1]
    if cmd == "validate":
        reg = load_tolerant(sys.argv[2])
        items = load_tolerant(sys.argv[3]) if len(sys.argv) > 3 else None
        errors, warnings = validate(reg, items)
        for e in errors:
            print("ERROR", e)
        for w in warnings[:200]:
            print("WARN", w)
        print("features=%d errors=%d warnings=%d" % (len(reg["features"]), len(errors), len(warnings)))
        sys.exit(1 if errors else 0)
    if cmd == "merge":
        reg, applied, rejected = merge(load_tolerant(sys.argv[2]), sys.argv[3])
        with open(sys.argv[4], "w", encoding="utf-8", newline="\n") as fh:
            json.dump(reg, fh, indent=1, ensure_ascii=False)
        for a in applied:
            print("applied", a)
        for r in rejected:
            print("REJECTED", r)
    if cmd == "report":
        reg = load_tolerant(sys.argv[2])
        ledger = load_tolerant(sys.argv[3]) if len(sys.argv) > 3 and os.path.exists(sys.argv[3]) else None
        metrics = report(reg, ledger)
        with open(sys.argv[4] if len(sys.argv) > 4 else os.path.join(os.path.dirname(sys.argv[2]), "metrics.json"), "w",
                  encoding="utf-8", newline="\n") as fh:
            json.dump(metrics, fh, indent=1, ensure_ascii=False)
        print(json.dumps({k: v for k, v in metrics.items() if k not in ("by_category", "verification_levels", "documentation_pages")},
                         indent=1))


if __name__ == "__main__":
    main()
