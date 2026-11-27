#!/usr/bin/env python3
"""Consolidate worker findings into the registry with mechanical verification (stdlib only).

Usage:
  python -I finalize.py check AUDIT_DIR [--dir findings|verify] [--area FAMILY]
  python -I finalize.py merge AUDIT_DIR OUT_JSON        first pass = findings/*.json, second pass = verify/*.json (second wins)
  python -I finalize.py report AUDIT_DIR REGISTRY_JSON OUT_METRICS_JSON

Every citation is checked against the source map: symbol names and line numbers must exist in the tracked source,
test names must exist in the test project. Claims that fail the check are kept as text but marked unverified.
"""
import collections
import glob
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant, normalise_evidence, normalise_path, feature_list, tracked_files, file_length  # noqa: E402

STATUSES = ["FULL", "PARTIAL", "MISSING", "BACKEND_SUPPORTED", "DELEGATED", "BLOCKED", "NOT_APPLICABLE", "UNKNOWN"]
ENUMS = {"backend_support": {"NATIVE", "PARTIAL", "NONE", "N/A", "UNKNOWN"},
         "frontend_exposure": {"FULL", "PARTIAL", "NONE", "DELEGATED", "N/A"},
         "ownership": {"Frontend", "Everything backend", "Windows Shell", "External integration", "Shared"},
         "priority": {"P0", "P1", "P2", "P3"}, "complexity": {"S", "M", "L", "XL"}, "confidence": {"high", "medium", "low"}}
VERIFY = ["Documentation only", "Source verified", "Unit tested", "Integration tested", "Live Windows verified", "Regression tested"]
MERGEABLE = ["implementation_status", "implementation_evidence", "test_evidence", "backend_support", "frontend_exposure", "ownership",
             "verification_level", "known_limitations", "missing_functionality", "recommended_approach", "dependencies",
             "priority", "complexity", "acceptance_criteria", "roadmap_phase", "surfaces_implemented", "runtime_observation",
             "audit_note", "confidence", "items_status", "item_status_summary", "item_findings", "agrees_with_first_pass", "correction_note"]
RE_TYPED = re.compile(r"\b([A-Z][A-Za-z0-9_]*(?:\.[A-Za-z_][A-Za-z0-9_]*)+)@(\d+)(?:-(\d+))?")
RE_FILEAT = re.compile(r"\b([A-Za-z0-9_/\\.-]+\.(?:cs|xaml))[:@](\d+)(?:-(\d+))?")
RE_BARE = re.compile(r"(?<![A-Za-z0-9_.])([a-z_][A-Za-z0-9_]{3,})@(\d+)(?:-(\d+))?")
RE_TEST = re.compile(r"([A-Za-z0-9_]*Tests)\.?([A-Za-z0-9_]+)@(\d+)")
TOL = 3


class Index:
    def __init__(self, root):
        reg = load_tolerant(os.path.join(root, "REGISTRY-SKELETON.json"))
        self.repo = "C:/Tools/Search_everything_Levenshtein/EverythingToolbar"
        smap = load_tolerant(os.path.join(root, "SOURCE-MAP.json"))
        self.tracked = tracked_files(self.repo)
        self.by_suffix = collections.defaultdict(list)
        for f in self.tracked:
            self.by_suffix[f.split("/")[-1]].append(f)
        self.members = collections.defaultdict(list)
        self.types = collections.defaultdict(list)
        self.tests = collections.defaultdict(dict)
        for f, p in smap["cs"].items():
            if ".Tests/" in f:
                for t in p["tests"]:
                    self.tests[f.split("/")[-1][:-3]][t["name"]] = t["line"]
                continue
            for m in p["members"]:
                self.members[m["name"]].append((f, m["line"], m.get("type_owner") or m.get("type") or ""))
            for t in p["types"]:
                self.types[t["name"]].append((f, t["line"]))
        self.lengths = {}
        self.lines_cache = {}
        self.ids = {f["id"] for f in reg["features"]}

    def length(self, f):
        if f not in self.lengths:
            self.lengths[f] = file_length(self.repo, f) or 0
        return self.lengths[f]

    def resolve_file(self, name):
        name = normalise_path(name or "")
        if name in self.tracked:
            return name
        c = self.by_suffix.get(name.split("/")[-1], [])
        return c[0] if len(c) == 1 else None

    def check_symbol(self, sym, lo):
        f = self.resolve_file(sym) if re.search(r"\.(cs|xaml)$", sym) else None
        if f:
            return ("verified-file", "%s:%d" % (f, lo)) if 1 <= lo <= self.length(f) else ("unverified", None)
        owner, name = (sym.rsplit(".", 1) + [None])[:2] if "." in sym else (None, sym)
        cands = list(self.members.get(name, []))
        if owner:
            owned = [c for c in cands if c[2] == owner or c[0].endswith("/" + owner + ".cs")]
            cands = owned or cands
        if not cands:
            if owner and self.types.get(owner):
                return ("type-only", "%s:%d" % self.types[owner][0])
            return ("unverified", None)
        near = [(f, ln) for f, ln, _ in cands if abs(ln - lo) <= TOL]
        if near:
            return ("verified", "%s:%d" % near[0])
        return ("name-only", "%s:%d" % (cands[0][0], cands[0][1]))

    def check_tokens(self, f, lines, symbol):
        """True when an identifier of the cited symbol text occurs in the cited line range (widened by two lines)."""
        if not f or not symbol:
            return False
        spans = [(int(a), int(b or a)) for a, b in re.findall(r"(\d+)(?:-(\d+))?", str(lines or ""))]
        if not spans:
            return False
        if f not in self.lines_cache:
            try:
                self.lines_cache[f] = open(os.path.join(self.repo, f), encoding="utf-8-sig", errors="replace").read().split("\n")
            except OSError:
                self.lines_cache[f] = []
        src = self.lines_cache[f]
        toks = [t for t in re.findall(r"[A-Za-z_][A-Za-z0-9_]{3,}", str(symbol)) if t.lower() not in ("self", "null", "true", "false", "with", "that", "when", "which")]
        window = []
        for lo, hi in spans:
            window += src[max(0, lo - 3):min(len(src), hi + 2)]
        text = "\n".join(window)
        return any(t in text for t in toks[:6])

    def check_test(self, tfile, tname):
        tfile = (tfile or "").split("/")[-1][:-3]
        m = re.match(r"\s*([A-Za-z0-9_]+)\s*(?:@\s*(\d+))?", str(tname or ""))
        if not m:
            return ("unverified", None)
        tname, tline = m.group(1), m.group(2)
        if tfile in self.tests and tname in self.tests[tfile]:
            line = self.tests[tfile][tname]
            if tline and abs(int(tline) - line) > TOL:
                return ("name-only", "%s.cs:%d" % (tfile, line))
            return ("verified", "%s.cs:%d" % (tfile, line))
        anywhere = [k for k, v in self.tests.items() if tname in v]
        if anywhere:
            return ("name-only", "%s.cs:%d" % (anywhere[0], self.tests[anywhere[0]][tname]))
        return ("unverified", None)


def verify_fields(index, fields):
    """Return (evidence_objects, test_objects, citation_report, problems)."""
    problems, cites = [], []
    evidence = []
    for ev in normalise_evidence(fields.get("implementation_evidence")):
        if ev.get("file"):
            f = index.resolve_file(ev["file"])
            m = re.match(r"\s*(\d+)", ev.get("lines") or "")
            if not f:
                problems.append("evidence file not tracked: %s" % ev["file"])
                cites.append({"form": ev["file"], "verdict": "unverified"})
            elif m and not 1 <= int(m.group(1)) <= index.length(f):
                problems.append("evidence line out of range: %s:%s" % (f, ev.get("lines")))
                cites.append({"form": "%s:%s" % (f, ev.get("lines")), "verdict": "unverified"})
            else:
                found = index.check_tokens(f, ev.get("lines"), ev.get("symbol"))
                cites.append({"form": "%s:%s" % (f, ev.get("lines") or "?"), "verdict": "verified" if found else "verified-file", "resolved": f,
                              "symbol_found": found})
            ev["file"] = f or ev["file"]
            evidence.append(ev)
            continue
        text = ev.get("note") or ""
        spans = []
        before = len(evidence)
        for rx in (RE_FILEAT, RE_TYPED, RE_BARE):
            for m in rx.finditer(text):
                if any(a <= m.start() <= b for a, b in spans):
                    continue
                spans.append((m.start(), m.end()))
                sym = m.group(1)
                if sym.lower() in ("e.g", "i.e", "ctrl", "alt", "shift", "etc"):
                    continue
                verdict, resolved = index.check_symbol(sym, int(m.group(2)))
                cites.append({"form": "%s@%s" % (sym, m.group(2)), "verdict": verdict, "resolved": resolved})
                if verdict.startswith("verified") and resolved:
                    fl, ln = resolved.rsplit(":", 1)
                    evidence.append({"file": fl, "lines": m.group(2) + (("-" + m.group(3)) if m.group(3) else ""),
                                     "symbol": sym, "note": text[:240], "resolved_by": "index"})
        if len(evidence) == before and text.strip():
            evidence.append({"file": None, "lines": None, "symbol": None, "note": text[:400], "resolved_by": "text-only"})
    tests = []
    te_items = fields.get("test_evidence")
    candidates = []  # (test file hint, test name)
    for t in (te_items if isinstance(te_items, list) else ([te_items] if te_items else [])):
        if isinstance(t, dict):
            tf, tn = str(t.get("file") or ""), str(t.get("test") or "")
            if not tn:
                tn = str(t.get("symbol") or "")
            else:
                m = re.match(r"\s*`?([A-Za-z0-9_./\\-]+\.cs)`?\s*:\s*(.+)", tn)
                if m:
                    tf, tn = m.group(1), m.group(2)
            if tn:
                candidates.append((tf, tn))
            for extra in re.findall(r"([A-Za-z][A-Za-z0-9_]{5,})@(\d+)", str(t.get("note") or "")):
                candidates.append(("", extra[0]))
        elif isinstance(t, str):
            for m in re.finditer(r"([A-Za-z0-9_]*Tests)(?:\.cs)?[\s.]+([A-Za-z0-9_]+)@(\d+)", t):
                candidates.append((m.group(1), m.group(2)))
            if "@" not in t:
                nm = re.search(r"([A-Za-z][A-Za-z0-9_]{5,})\s*$", t.strip())
                if nm:
                    candidates.append(("", nm.group(1)))
    seen = set()
    for tf, tn in candidates:
        tn = re.sub(r"\s*@\s*\d+(?:-\d+)?\s*$", "", tn.strip()).strip("`. ")
        if not tn or (tf, tn) in seen:
            continue
        seen.add((tf, tn))
        verdict, resolved = index.check_test(tf, tn)
        cites.append({"form": "test %s %s" % (tf.split("/")[-1] or "?", tn), "verdict": verdict, "resolved": resolved})
        if verdict == "unverified":
            problems.append("test not found: %s %s" % (tf, tn))
        else:
            tests.append({"file": resolved.rsplit(":", 1)[0], "test": tn, "kind": "unit"})
    return evidence, tests, cites, problems


CLEARABLE = {"known_limitations", "missing_functionality", "recommended_approach", "dependencies", "audit_note", "runtime_observation", "surfaces_implemented"}


def clean_fields(index, fields, allow_clear=False):
    """Normalise one worker's fields; returns (clean, problems). With allow_clear (supervisor pass) an explicit null
    empties the descriptive fields, so a correction can withdraw an earlier worker's limitation text."""
    problems = []
    clean = {}
    for k, v in fields.items():
        if k in MERGEABLE and v is not None and v != "" and v != []:
            clean[k] = v
        elif k in MERGEABLE and allow_clear and v is None and k in CLEARABLE:
            clean[k] = None
    st = clean.get("implementation_status")
    if "implementation_status" in clean and st not in STATUSES:
        problems.append("bad status %r" % st)
        clean["implementation_status"] = "UNKNOWN"
    alias = {"backend_support": {"EXTERNAL_CLI": "NATIVE", "EXTERNAL": "NATIVE", "BACKEND": "NATIVE", "YES": "NATIVE", "NO": "NONE"},
             "priority": {"P4": "P3", "CRITICAL": "P0", "HIGH": "P1", "MEDIUM": "P2", "LOW": "P3"},
             "ownership": {"BACKEND": "Everything backend", "FRONTEND": "Frontend", "SHELL": "Windows Shell", "UI": "Frontend"},
             "complexity": {"XS": "S", "XLARGE": "XL", "HUGE": "XL"}, "confidence": {"VERY HIGH": "high", "CERTAIN": "high"},
             "frontend_exposure": {"NOT EXPOSED": "NONE", "NONE ": "NONE"}}
    for k, allowed in ENUMS.items():
        if k in clean and clean[k] not in allowed:
            raw = str(clean[k])
            problems.append("%s=%r" % (k, raw))
            if raw.strip().upper() in alias.get(k, {}):
                clean[k] = alias[k][raw.strip().upper()]
            elif k == "ownership":
                low = raw.lower()
                clean[k] = next((o for o in allowed if o.lower() in low or low in o.lower()), "Shared" if "shared" in low else "Frontend")
            else:
                del clean[k]
    if "verification_level" in clean:
        clean["verification_level"] = [v for v in clean["verification_level"] if v in VERIFY]
    if clean.get("surfaces_implemented"):
        clean["surfaces_implemented"] = [s for s in clean["surfaces_implemented"] if s in ("compact", "expanded")]
    deps, notes = [], []
    for d in clean.get("dependencies") or []:
        (deps if d in index.ids else notes).append(d)
    if notes:
        clean["dependencies"] = deps
        clean["audit_note"] = ((clean.get("audit_note") or "") + " Depends on: " + "; ".join(map(str, notes))).strip()
    if "roadmap_phase" in clean and not isinstance(clean["roadmap_phase"], int):
        m = re.search(r"\d+", str(clean["roadmap_phase"]))
        clean["roadmap_phase"] = int(m.group()) if m else None
    for k in ("known_limitations", "missing_functionality", "recommended_approach", "audit_note", "correction_note"):
        if k in clean and clean[k] is not None and not isinstance(clean[k], str):
            clean[k] = "; ".join(map(str, clean[k])) if isinstance(clean[k], list) else str(clean[k])
    for k in ("acceptance_criteria",):
        if k in clean and isinstance(clean[k], str):
            clean[k] = [clean[k]]
    if "agrees_with_first_pass" in clean:
        clean["agrees_with_first_pass"] = bool(clean["agrees_with_first_pass"]) and str(clean.get("correction_note") or "").strip().lower() not in ("", "no first pass")
    return clean, problems


def load_dir(root, sub, family=None):
    out = []
    for path in sorted(glob.glob(os.path.join(root, sub, "*.json"))):
        name = os.path.basename(path)
        if name.startswith(("sdk-groups", "_")):
            continue
        try:
            data = load_tolerant(path)
        except ValueError as e:
            print("UNREADABLE", sub + "/" + name, str(e)[:100])
            continue
        pairs = [(fid, f) for fid, f in feature_list(data) if fid and (not family or str(fid).startswith(family + "-"))]
        if pairs or family is None:
            out.append((sub + "/" + name, data, pairs))
    return out


def cmd_check(root, sub, family):
    index = Index(root)
    total = collections.Counter()
    for name, data, pairs in load_dir(root, sub, family):
        st, problems, cit = collections.Counter(), [], collections.Counter()
        for fid, fields in pairs:
            if fid not in index.ids:
                problems.append("unknown id %r" % fid)
                continue
            st[fields.get("implementation_status")] += 1
            clean, pr = clean_fields(index, fields)
            problems += ["%s %s" % (fid, p) for p in pr]
            _, _, cites, cpr = verify_fields(index, clean)
            problems += ["%s %s" % (fid, p) for p in cpr]
            cit.update(c["verdict"] for c in cites)
        print("%-22s features=%-3d %s" % (name, len(pairs), dict(st)))
        print("   citations %s" % dict(cit))
        print("   problems %d: %s" % (len(problems), problems[:6]))
        total.update(cit)
    print("TOTAL citations", dict(total))


def cmd_merge(root, out_json):
    index = Index(root)
    reg = load_tolerant(os.path.join(root, "REGISTRY-SKELETON.json"))
    index_map = {f["id"]: f for f in reg["features"]}
    notes = []
    applied = collections.Counter()
    phases = (("findings", "first"), ("verify", "second"), ("override", "supervisor"))
    for sub, role in phases:
        for name, data, pairs in load_dir(root, sub):
            if data.get("notes"):
                notes.append({"pass": role, "file": name, "worker": data.get("worker"), "notes": data["notes"]})
            for fid, fields in pairs:
                f = index_map.get(fid)
                if not f:
                    continue
                clean, problems = clean_fields(index, fields, allow_clear=(role == "supervisor"))
                evidence, tests, cites, cpr = verify_fields(index, clean)
                problems += cpr
                clean["implementation_evidence"] = evidence
                clean["test_evidence"] = tests
                counts = collections.Counter(c["verdict"] for c in cites)
                worker = str(data.get("worker") or ("ornith " + role if role == "first" else role))
                passes = f.setdefault("passes", [])
                if role == "first" or not passes:
                    f["first_pass"] = {"worker": worker, "status": clean.get("implementation_status"),
                                       "evidence_text": " | ".join(str(e.get("note") or e.get("symbol") or "") for e in normalise_evidence(fields.get("implementation_evidence")))[:1500],
                                       "audit_note": fields.get("audit_note"), "known_limitations": fields.get("known_limitations"),
                                       "missing_functionality": fields.get("missing_functionality"),
                                       "citations": {k: counts[k] for k in ("verified", "verified-file", "name-only", "unverified")}}
                    passes.append({"pass": "first", "worker": worker, "status": clean.get("implementation_status")})
                else:
                    fp = f.setdefault("first_pass", {"worker": None, "status": None, "evidence_text": "", "audit_note": None,
                                                     "known_limitations": None, "missing_functionality": None, "citations": {}})
                    fp[role + "_correction_note"] = clean.get("correction_note")
                    prev = passes[-1]["status"] if passes else None
                    passes.append({"pass": role, "worker": worker, "status": clean.get("implementation_status"),
                                   "status_changed": "implementation_status" in clean and bool(prev) and prev != clean.get("implementation_status"),
                                   "note": clean.get("correction_note") or clean.get("audit_note")})
                for k in ("implementation_evidence", "test_evidence", "verification_level", "surfaces_implemented"):
                    if clean.get(k):
                        f[k] = clean[k]
                if "surfaces_implemented" in clean and clean["surfaces_implemented"] is None:
                    f["surfaces_implemented"] = []
                if fields.get("extra_evidence"):
                    extra, _, xcites, xpr = verify_fields(index, {"implementation_evidence": fields["extra_evidence"]})
                    f["implementation_evidence"] = (f.get("implementation_evidence") or []) + extra
                    problems += xpr
                for k in ("implementation_status", "backend_support", "frontend_exposure", "ownership", "known_limitations",
                          "missing_functionality", "recommended_approach", "dependencies", "priority", "complexity",
                          "acceptance_criteria", "roadmap_phase", "runtime_observation", "confidence", "items_status",
                          "item_status_summary", "item_findings", "duplicate_of", "backend_detail"):
                    if k in clean:
                        f[k] = clean[k]
                if clean.get("audit_note"):
                    f["audit_note"] = clean["audit_note"] if role == "first" else (str(f.get("audit_note") or "") + " | " + clean["audit_note"]).strip(" |")
                acc = f.setdefault("_citation_sum", collections.Counter())
                acc.update(counts)
                f["citation_check"] = {k: acc[k] for k in ("verified", "verified-file", "name-only", "unverified")}
                f["citation_problems"] = sorted(set(problems))[:12]
                f["last_pass"] = role
                applied[sub] += 1
    for f in reg["features"]:
        f.pop("_citation_sum", None)
    reg["worker_notes"] = notes
    with open(out_json, "w", encoding="utf-8", newline="\n") as fh:
        json.dump(reg, fh, indent=1, ensure_ascii=False)
    print("merged features: %s; notes entries: %d" % (dict(applied), len(notes)))
    fam = collections.defaultdict(lambda: [0, 0, 0, 0])
    for f in reg["features"]:
        if f.get("implementation_status") is None:
            continue
        famp = f["family"]
        fam[famp][0] += 1
        if any(p.get("status_changed") for p in f.get("passes", [])):
            fam[famp][1] += 1
        if any(p.get("note") and not p.get("status_changed") for p in f.get("passes", [])[1:]):
            fam[famp][3] += 1
        if f.get("citation_check", {}).get("unverified"):
            fam[famp][2] += 1
    for k, (n, dis, unv, cit) in sorted(fam.items()):
        print("  %-9s audited=%-3d status changed by second pass=%-3d citation-only corrections=%-3d unverified citations=%d" % (k, n, dis, cit, unv))


def cmd_report(root, reg_json, out_json):
    reg = load_tolerant(reg_json)
    feats = reg["features"]
    parity = [f for f in feats if f["parity_scope"] == "everything"]
    fork = [f for f in feats if f["parity_scope"] != "everything"]
    applicable = [f for f in parity if f["implementation_status"] != "NOT_APPLICABLE"]
    na = [f for f in parity if f["implementation_status"] == "NOT_APPLICABLE"]
    c = collections.Counter(f["implementation_status"] for f in applicable)
    n = len(applicable)

    def live(fs):
        return sum(1 for f in fs if "Live Windows verified" in (f.get("verification_level") or []))

    def pct(k):
        return round(100.0 * k / n, 1) if n else 0.0

    by_cat = collections.defaultdict(list)
    for f in applicable:
        by_cat[f["category"]].append(f)
    categories = {}
    for cat, fs in sorted(by_cat.items()):
        cc = collections.Counter(x["implementation_status"] for x in fs)
        m = len(fs)
        categories[cat] = dict({"applicable": m, "FULL": cc["FULL"], "PARTIAL": cc["PARTIAL"], "MISSING": cc["MISSING"],
                                "BACKEND_SUPPORTED": cc["BACKEND_SUPPORTED"], "DELEGATED": cc["DELEGATED"], "BLOCKED": cc["BLOCKED"],
                                "UNKNOWN": cc["UNKNOWN"], "live_verified": live(fs)}, **{
            "native_full_percent": round(100.0 * cc["FULL"] / m, 1),
            "native_any_percent": round(100.0 * (cc["FULL"] + cc["PARTIAL"]) / m, 1),
            "accessible_percent": round(100.0 * (cc["FULL"] + cc["PARTIAL"] + cc["DELEGATED"]) / m, 1)})
    not_accessible = c["MISSING"] + c["BACKEND_SUPPORTED"] + c["BLOCKED"] + c["UNKNOWN"]
    metrics = {
        "features_total": len(feats), "parity_features": len(parity), "fork_features_excluded_from_parity": len(fork),
        "not_audited_yet": sum(1 for f in feats if f["implementation_status"] is None),
        "not_applicable_excluded": len(na), "applicable": n,
        "FULL": c["FULL"], "PARTIAL": c["PARTIAL"], "MISSING": c["MISSING"], "BACKEND_SUPPORTED": c["BACKEND_SUPPORTED"],
        "DELEGATED": c["DELEGATED"], "BLOCKED": c["BLOCKED"], "UNKNOWN": c["UNKNOWN"], "NOT_APPLICABLE": len(na),
        "live_verified": live(applicable),
        "native_full_percent": pct(c["FULL"]), "native_any_percent": pct(c["FULL"] + c["PARTIAL"]),
        "accessible_percent": pct(c["FULL"] + c["PARTIAL"] + c["DELEGATED"]),
        "not_accessible": not_accessible, "not_accessible_percent": pct(not_accessible),
        "pending_live_acceptance": sum(1 for f in applicable if f["implementation_status"] in ("FULL", "PARTIAL")
                                       and "Live Windows verified" not in (f.get("verification_level") or [])),
        "unit_tested": sum(1 for f in applicable if "Unit tested" in (f.get("verification_level") or [])),
        "verification_levels": dict(collections.Counter(v for f in applicable for v in (f.get("verification_level") or []))),
        "nested_items": sum(f["items"]["count"] for f in feats if f.get("items")),
        "by_category": categories}
    ledger_path = os.path.join("C:/Tools/Search_everything_Levenshtein/EverythingToolbar/docs/Research/parity-audit-2026-11-24", "doc-coverage-ledger.json")
    if os.path.exists(ledger_path):
        led = load_tolerant(ledger_path)
        tot = collections.Counter(d["audit_status"] for d in led["documents"] if d.get("kind") != "community_thread")
        metrics["documentation_pages"] = {"official_documents": sum(tot.values()), "by_status": dict(tot),
                                          "community_threads_indexed": sum(1 for d in led["documents"] if d.get("kind") == "community_thread")}
    with open(out_json, "w", encoding="utf-8", newline="\n") as fh:
        json.dump(metrics, fh, indent=1, ensure_ascii=False)
    print(json.dumps({k: v for k, v in metrics.items() if k not in ("by_category", "verification_levels", "documentation_pages")}, indent=1))


if __name__ == "__main__":
    cmd = sys.argv[1]
    opts = dict(zip(sys.argv[3::2], sys.argv[4::2]))
    if cmd == "check":
        cmd_check(sys.argv[2], opts.get("--dir", "findings"), opts.get("--area"))
    elif cmd == "merge":
        cmd_merge(sys.argv[2], opts.get("--out", os.path.join(sys.argv[2], "REGISTRY-MERGED.json")))
    elif cmd == "report":
        cmd_report(sys.argv[2], opts.get("--registry", os.path.join(sys.argv[2], "REGISTRY-MERGED.json")),
                   opts.get("--out", os.path.join(sys.argv[2], "METRICS.json")))
