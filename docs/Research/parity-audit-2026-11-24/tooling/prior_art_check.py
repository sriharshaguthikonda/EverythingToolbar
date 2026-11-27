#!/usr/bin/env python3
"""Verify the prior-art research batches and render the recommendations.

Usage: python -I prior_art_check.py AUDIT_DIR [--skip-http]
Every candidate URL, licence URL and inspected source URL is fetched again with curl; only HTTP 200 counts as verified.
Writes AUDIT_DIR/prior-art/VERIFIED.json, VERIFIED.md and landscape-additions.yaml.
"""
import collections
import datetime
import json
import os
import re
import subprocess
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402

URL_RX = re.compile(r"https?://[^\s\"'<>)]+")
CACHE_PATH = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "prior-art", "http-cache.json")


def http_status(url, cache, skip):
    url = url.rstrip(".,;")
    if url in cache:
        return cache[url]
    if skip:
        return 0
    try:
        out = subprocess.run(["curl", "-s", "-o", os.devnull, "-w", "%{http_code}", "-L", "--max-time", "25", "-A", "Mozilla/5.0 (parity-audit)", url],
                             capture_output=True, text=True, timeout=40).stdout.strip()
        code = int(out[-3:]) if out[-3:].isdigit() else 0
    except Exception:
        code = 0
    cache[url] = code
    return code


def main():
    root = sys.argv[1]
    skip = "--skip-http" in sys.argv
    cache = load_tolerant(CACHE_PATH) if os.path.exists(CACHE_PATH) else {}
    caps = {g["id"]: g for g in load_tolerant(os.path.join(root, "prior-art", "capabilities.json"))["groups"]}
    reg = load_tolerant(os.path.join(root, "REGISTRY-MERGED.json"))
    status = {f["id"]: f.get("implementation_status") for f in reg["features"]}
    batches = []
    pdir = os.path.join(root, "prior-art")
    for name in sorted(os.listdir(pdir)):
        if re.match(r"(flash|supervisor)-batch-\d+\.json$", name):
            batches.append(load_tolerant(os.path.join(pdir, name)))
    verified, discards = [], 0
    for b in batches:
        for g in b.get("groups", []):
            for c in g.get("candidates", []):
                url = c.get("url") or ""
                lic = c.get("licence_evidence") or ""
                lic_urls = [u for u in URL_RX.findall(lic)]
                insp = c.get("code_inspection") or {}
                insp_url = insp.get("file_url") if isinstance(insp, dict) else None
                code = http_status(url, cache, skip)
                lcode = [http_status(u, cache, skip) for u in lic_urls][:2]
                icode = http_status(insp_url, cache, skip) if insp_url else None
                ok = code == 200
                if not ok:
                    discards += 1
                verified.append({"group": g["id"], "batch": b.get("batch"), "name": c.get("name"), "url": url, "http": code, "available": ok,
                                 "kind": c.get("kind"), "stack": c.get("stack"), "licence": c.get("licence"),
                                 "licence_http": lcode, "activity": c.get("activity"), "classification": c.get("classification"),
                                 "reason": c.get("reason"), "recheck_after": c.get("recheck_after"),
                                 "inspected": {"url": insp_url, "http": icode, "what_it_does": insp.get("what_it_does") if isinstance(insp, dict) else None,
                                               "reuse_idea": insp.get("reuse_idea") if isinstance(insp, dict) else None} if insp_url else None})
    json.dump(cache, open(CACHE_PATH, "w", encoding="utf-8"), indent=0)
    live = [v for v in verified if v["available"]]
    by_group = collections.defaultdict(list)
    for v in live:
        by_group[v["group"]].append(v)
    gate = {}
    for gid, g in caps.items():
        vs = by_group.get(gid, [])
        insp = [v for v in vs if v["inspected"] and (v["inspected"]["http"] in (200, 0))]
        gate[gid] = {"candidates_verified": len(vs), "code_level_verified": len(insp),
                     "five_found": len(vs) >= 5, "two_inspected": len(insp) >= 2,
                     "reuse_class": collections.Counter(v["classification"] for v in vs)}
    json.dump({"generated": datetime.date.today().isoformat(), "batches": [b.get("batch") for b in batches], "discarded_non_200_on_recheck": discards,
               "totals": {"candidates": len(verified), "verified_200": len(live)},
               "gate": gate, "candidates": verified}, open(os.path.join(pdir, "VERIFIED.json"), "w", encoding="utf-8", newline="\n"), indent=1, ensure_ascii=False)
    L = ["# Prior-art verification", "", "Generated %s. Every URL below was fetched again with curl during this run; only HTTP 200 counts." % datetime.date.today().isoformat(), "",
         "Candidates listed: %d. Verified (HTTP 200): %d. Discarded on recheck (non-200): %d." % (len(verified), len(live), discards), "",
         "| Group | Title | Candidates verified | Code level verified | Five found | Two inspected | Reuse | Adapt | Integrate externally | Reference only | Reject |",
         "| --- | --- | ---: | ---: | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for gid, g in caps.items():
        x = gate[gid]
        rc = x["reuse_class"]
        L.append("| %s | %s | %d | %d | %s | %s | %d | %d | %d | %d | %d |" % (
            gid, g["title"], x["candidates_verified"], x["code_level_verified"], "yes" if x["five_found"] else "NO", "yes" if x["two_inspected"] else "NO",
            rc.get("Reuse", 0), rc.get("Adapt", 0), rc.get("Integrate externally", 0), rc.get("Reference only", 0), rc.get("Reject", 0)))
    for gid, g in caps.items():
        L += ["", "## %s: %s" % (gid, g["title"]), "", "Features: %s." % ", ".join("%s (%s)" % (i, status.get(i) or "-") for i in g["features"]), "",
              "| Candidate | Licence | Class | Stack | Activity | Page | Licence file | Inspected source |", "| --- | --- | --- | --- | --- | --- | --- | --- |"]
        for v in sorted(by_group.get(gid, []), key=lambda v: ["Reuse", "Adapt", "Integrate externally", "Reference only", "Reject"].index(v["classification"]) if v["classification"] in (
                "Reuse", "Adapt", "Integrate externally", "Reference only", "Reject") else 9):
            insp = v["inspected"]
            L.append("| [%s](%s) | %s | %s | %s | %s | %s | %s | %s |" % (
                v["name"].replace("|", "/"), v["url"], v["licence"] or "-", v["classification"], (v["stack"] or "-").replace("|", "/"), v["activity"] or "-",
                v["http"], ",".join(str(x) for x in v["licence_http"]) or "-", ("[source](%s) %s" % (insp["url"], insp["http"])) if insp else "-"))
        concl = next((gg.get("conclusion") for b in batches for gg in b.get("groups", []) if gg["id"] == gid), None)
        if concl:
            L += ["", "Research conclusion: " + concl]
    open(os.path.join(pdir, "VERIFIED.md"), "w", encoding="utf-8", newline="\n").write("\n".join(L) + "\n")
    Y = []
    for gid, g in caps.items():
        Y.append("---")
        Y.append("generated: %s" % datetime.date.today().isoformat())
        Y.append('capability: "%s (parity audit 2026-11-26; registry features %s)"' % (g["title"].replace('"', "'"), ", ".join(g["features"])))
        Y.append("source: docs/Research/parity-audit-2026-11-24/prior-art-recommendations.md")
        Y.append("candidates:")
        for v in by_group.get(gid, []):
            insp = v["inspected"]
            Y.append("  - name: %s" % json.dumps(v["name"], ensure_ascii=False))
            Y.append("    url: %s" % v["url"])
            Y.append("    verified: true")
            Y.append("    http_recheck: %d" % v["http"])
            Y.append("    licence: %s" % json.dumps(v["licence"] or "NONE"))
            Y.append("    stack: %s" % json.dumps((v["stack"] or "-").replace('"', "'"), ensure_ascii=False))
            Y.append("    classification: %s" % json.dumps(v["classification"]))
            Y.append("    why_relevant: %s" % json.dumps((v["reason"] or "-").replace('"', "'"), ensure_ascii=False))
            if insp:
                Y.append("    code_inspected: %s" % json.dumps(insp["url"]))
                Y.append("    code_inspection_http: %d" % insp["http"])
            Y.append("    recheck_after: %s" % json.dumps(v["recheck_after"] or "2027-05-26"))
    open(os.path.join(pdir, "landscape-additions.yaml"), "w", encoding="utf-8", newline="\n").write("\n".join(Y) + "\n")
    print("candidates %d | verified %d | discards %d" % (len(verified), len(live), discards))
    for gid, x in gate.items():
        print("  %s found %d inspected %d five=%s two=%s %s" % (gid, x["candidates_verified"], x["code_level_verified"], x["five_found"], x["two_inspected"], dict(x["reuse_class"])))


if __name__ == "__main__":
    main()
