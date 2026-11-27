#!/usr/bin/env python3
"""Mechanically verify citations inside worker findings against the source map and the repository.

Usage: python -I verify_findings.py AUDIT_DIR [--area SEARCH]
Writes AUDIT_dir/FINDINGS-VERIFY.json and prints features whose citations could not be confirmed.
Citation forms understood: Type.Member@line[-line], member@line, File.cs@line[-line], path/File.cs:line[-line],
"TestsFile TestName@line" inside test_evidence.
"""
import collections
import glob
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant, normalise_evidence, normalise_path, feature_list, tracked_files, file_length  # noqa: E402

RE_TYPED = re.compile(r"\b([A-Z][A-Za-z0-9_]*(?:\.[A-Za-z_][A-Za-z0-9_]*)+)@(\d+)(?:-(\d+))?")
RE_FILEAT = re.compile(r"\b([A-Za-z0-9_/\\.-]+\.(?:cs|xaml))[:@](\d+)(?:-(\d+))?")
RE_BARE = re.compile(r"(?<![A-Za-z0-9_.])([a-z_][A-Za-z0-9_]{3,})@(\d+)(?:-(\d+))?")
RE_TEST = re.compile(r"([A-Za-z0-9_]*Tests)\s+([A-Za-z0-9_]+)@(\d+)")
TOL = 3


def main():
    root = sys.argv[1]
    DIR = os.environ.get("FINDINGS_DIR", "findings")
    area = sys.argv[3] if len(sys.argv) > 3 and sys.argv[2] == "--area" else None
    repo = "C:/Tools/Search_everything_Levenshtein/EverythingToolbar"
    smap = load_tolerant(os.path.join(root, "SOURCE-MAP.json"))
    tracked = tracked_files(repo)
    by_suffix = collections.defaultdict(list)
    for f in tracked:
        by_suffix[f.split("/")[-1]].append(f)
    members = collections.defaultdict(list)   # member name -> [(file, line, owner)]
    types = collections.defaultdict(list)     # type name -> [(file, line)]
    tests = collections.defaultdict(dict)     # test file stem -> {name: line}
    for f, p in smap["cs"].items():
        if ".Tests/" in f:
            for t in p["tests"]:
                tests[f.split("/")[-1][:-3]][t["name"]] = t["line"]
            continue
        for m in p["members"]:
            members[m["name"]].append((f, m["line"], m.get("type_owner") or m.get("type") or ""))
        for t in p["types"]:
            types[t["name"]].append((f, t["line"]))
    lengths = {}

    def length(f):
        if f not in lengths:
            lengths[f] = file_length(repo, f) or 0
        return lengths[f]

    def resolve_file(name):
        name = normalise_path(name)
        if name in tracked:
            return name
        c = by_suffix.get(name.split("/")[-1], [])
        return c[0] if len(c) == 1 else None

    def check(sym, lo, hi, where):
        """Return (verdict, resolved 'file:lines')."""
        hi = hi or lo
        f = resolve_file(sym) if re.search(r"\.(cs|xaml)$", sym) else None
        if f:
            return ("verified-file", "%s:%d" % (f, lo)) if lo <= hi <= length(f) else ("out-of-range", "%s:%d" % (f, lo))
        owner = None
        name = sym
        if "." in sym and not re.search(r"\.(cs|xaml)$", sym):
            owner, name = sym.rsplit(".", 1)
            if name.endswith(")") :
                name = name[:-1]
        cands = [(f, ln) for f, ln, ow in members.get(name, []) if not owner or ow == owner or f.endswith("/" + owner + ".cs")]
        if not cands:
            cands = [(f, ln) for f, ln, ow in members.get(name, [])]
        if not cands and owner:
            tc = types.get(owner, [])
            if tc:
                return ("type-only", "%s:%d" % tc[0])
        if not cands:
            return ("unverified", None)
        near = [(f, ln) for f, ln in cands if abs(ln - lo) <= TOL]
        if near:
            return ("verified", "%s:%d" % (near[0]))
        owner_files = {f for f, _ in cands if owner and f.endswith("/" + owner + ".cs")}
        pick = sorted(owner_files or {f for f, _ in cands})
        first_line = next((ln for f, ln in cands if f == pick[0]), cands[0][1])
        return ("name-only", "%s:%d" % (pick[0], first_line))

    report = {}
    for path in sorted(glob.glob(os.path.join(root, DIR, "*.json"))):
        name = os.path.basename(path)
        if name.startswith("sdk-groups"):
            continue
        try:
            data = load_tolerant(path)
        except ValueError:
            continue
        for fid, fields in feature_list(data):
            if area and not str(fid).startswith(area + "-"):
                continue
            ev_items = normalise_evidence(fields.get("implementation_evidence"))
            te_raw = fields.get("test_evidence")
            te_text = " ".join(te_raw) if isinstance(te_raw, list) else str(te_raw or "")
            items = []
            seen_spans = set()
            for ev in ev_items:
                if ev.get("file"):
                    f = resolve_file(ev["file"])
                    m = re.match(r"\s*(\d+)", ev.get("lines") or "")
                    ok = bool(f) and (not m or int(m.group(1)) <= length(f))
                    items.append({"form": "object", "verdict": "verified" if ok else "unverified", "resolved": (f or ev["file"]) + ":" + (ev.get("lines") or "?")})
                    continue
                text = ev.get("note") or ""
                for rx in (RE_FILEAT, RE_TYPED, RE_BARE):
                    for m in rx.finditer(text):
                        if any(a <= m.start() <= b for a, b in seen_spans):
                            continue
                        seen_spans.add((m.start(), m.end()))
                        sym = m.group(1)
                        if sym.lower() in ("e.g", "i.e", "ctrl", "alt", "shift") or rx is RE_BARE and re.search(r"\.(cs|xaml)$", text[max(0, m.start() - 12):m.start()]):
                            continue
                        verdict, resolved = check(sym, int(m.group(2)), int(m.group(3) or 0), fid)
                        items.append({"form": sym + "@" + m.group(2), "verdict": verdict, "resolved": resolved})
            tests_out = []
            for m in RE_TEST.finditer(te_text):
                tf, tn, tl = m.group(1), m.group(2), int(m.group(3))
                idx = tests.get(tf)
                if not idx:
                    anywhere = [k for k, v in tests.items() if tn in v]
                    tests_out.append({"form": "%s %s@%d" % (tf, tn, tl), "verdict": "unverified" if not anywhere else "name-only",
                                      "resolved": ("%s:%d" % (anywhere[0], tests[anywhere[0]][tn])) if anywhere else None})
                elif tn in idx and abs(idx[tn] - tl) <= TOL:
                    tests_out.append({"form": "%s %s@%d" % (tf, tn, tl), "verdict": "verified", "resolved": "%s.cs:%d" % (tf, idx[tn])})
                elif tn in idx:
                    tests_out.append({"form": "%s %s@%d" % (tf, tn, tl), "verdict": "name-only", "resolved": "%s.cs:%d" % (tf, idx[tn])})
                else:
                    anywhere = [k for k, v in tests.items() if tn in v]
                    tests_out.append({"form": "%s %s@%d" % (tf, tn, tl), "verdict": "unverified" if not anywhere else "name-only",
                                      "resolved": ("%s:%d" % (anywhere[0], tests[anywhere[0]][tn])) if anywhere else None})
            c = collections.Counter(i["verdict"] for i in items)
            tc = collections.Counter(t["verdict"] for t in tests_out)
            report[fid] = {"status": fields.get("implementation_status"), "citations": items, "tests": tests_out,
                           "verified": c["verified"] + c["verified-file"], "name_only": c["name-only"], "type_only": c["type-only"],
                           "unverified": c["unverified"] + c["out-of-range"], "test_verified": tc["verified"],
                           "test_name_only": tc["name-only"], "test_unverified": tc["unverified"]}
    json.dump(report, open(os.path.join(root, "FINDINGS-VERIFY-" + DIR + ("-" + area if area else "") + ".json"), "w", encoding="utf-8", newline="\n"),
              indent=1, ensure_ascii=False)
    tot = collections.Counter()
    for fid, r in sorted(report.items()):
        tot.update({k: r[k] for k in ("verified", "name_only", "type_only", "unverified", "test_verified", "test_name_only", "test_unverified")})
        if r["unverified"] or r["test_unverified"]:
            bad = [i["form"] for i in r["citations"] if i["verdict"] in ("unverified", "out-of-range")] + \
                  ["TEST " + t["form"] for t in r["tests"] if t["verdict"] == "unverified"]
            print("%-12s %-18s citations v=%d n=%d t=%d U=%d | tests v=%d n=%d U=%d | %s" % (
                fid, r["status"], r["verified"], r["name_only"], r["type_only"], r["unverified"], r["test_verified"], r["test_name_only"],
                r["test_unverified"], "; ".join(bad)[:230]))
    print("TOTAL", dict(tot), "features", len(report))


if __name__ == "__main__":
    main()
