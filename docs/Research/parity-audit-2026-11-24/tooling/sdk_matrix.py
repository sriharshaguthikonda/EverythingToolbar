#!/usr/bin/env python3
"""Deterministic SDK capability matrix: every function declared in the vendored SDK headers versus toolbar usage.

Usage: python -I sdk_matrix.py AUDIT_DIR
Writes AUDIT_DIR/SDK-CAPABILITY-MATRIX.json and AUDIT_DIR/SDK-CAPABILITY-MATRIX.md (facts only; no recommendations).
"""
import collections
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402

DOC_GROUP_FILE = {"EverythingSDK3/include/Everything3.h": "forum-t15853-everything-1-5-sdk.md",
                  "EverythingSDK/include/Everything.h": "everything-sdk.md"}
DECL = re.compile(r"\b(Everything3?_[A-Za-z0-9_]+)\s*\(")


def parse_header(path):
    lines = open(path, encoding="utf-8", errors="replace").read().split("\n")
    out = collections.OrderedDict()
    comment = []
    i = 0
    while i < len(lines):
        raw = lines[i]
        s = raw.strip()
        if s.startswith("//"):
            comment.append(s.lstrip("/ ").strip())
            i += 1
            continue
        if s.startswith("#define") or not s or s.startswith("/*") or s.startswith("*"):
            if not s.startswith("#define"):
                comment = [] if not s else comment
            i += 1
            continue
        joined = s
        j = i
        while ";" not in joined and j + 1 < len(lines) and j - i < 6:
            j += 1
            joined += " " + lines[j].strip()
        m = DECL.search(joined)
        if m and not joined.startswith("#define") and "API" in joined[:m.start(1)]:
            name = m.group(1)
            if name not in out:
                out[name] = {"function": name, "header_line": i + 1,
                             "returns": " ".join(joined[:m.start(1)].replace("EVERYTHING3_USERAPI", "").replace("EVERYTHING3_API", "").replace("EVERYTHINGUSERAPI", "").replace("EVERYTHINGAPI", "").split()),
                             "args": (joined[joined.find("(") + 1: joined.rfind(")")].rstrip(";") if "(" in joined else ""),
                             "comment": " ".join(comment)[:300]}
        comment = []
        i = j + 1 if j > i else i + 1
    return out


def doc_groups(doc_path):
    groups = collections.OrderedDict()
    if not os.path.exists(doc_path):
        return groups
    cur = "(ungrouped)"
    for line in open(doc_path, encoding="utf-8").read().split("\n"):
        m = re.match(r"^\*\*(.+?)\*\*$", line)
        if m:
            cur = m.group(1)
            continue
        mg = re.match(r"^(Everything3?_\w+)$", line)
        if mg:
            groups.setdefault(re.sub(r"(UTF8|W|A)$", "", mg.group(1)), cur)
    return groups


def main():
    root = sys.argv[1]
    smap = load_tolerant(os.path.join(root, "SOURCE-MAP.json"))
    rows = []
    for header, doc in DOC_GROUP_FILE.items():
        fns = parse_header(os.path.join(smap["repo"], header))
        groups = doc_groups(os.path.join(root, "docs", doc))
        usage = smap["headers"].get(header, {})
        for name, f in fns.items():
            u = usage.get(name, {})
            prod = u.get("production_uses", [])
            tests = u.get("test_uses", [])
            rows.append({"sdk": "SDK3" if header.endswith("3.h") else "SDK2", "header": header,
                         "group": groups.get(re.sub(r"(UTF8|W|A)$", "", name), "(ungrouped)"),
                         "function": name, "header_line": f["header_line"], "returns": f["returns"], "args": f["args"],
                         "description": f["comment"], "toolbar_use": "used" if prod else "unused",
                         "production_references": prod, "test_reference_count": len(tests),
                         "files": sorted({p.split(":")[0].split("/")[-1] for p in prod})})
    json.dump({"generated": "2026-11-24", "note": "Facts extracted from the vendored headers and a regex scan of tracked C#. "
               "A function counts as used when its identifier appears in non-test C#; read the reference before citing it.",
               "functions": rows},
              open(os.path.join(root, "SDK-CAPABILITY-MATRIX.json"), "w", encoding="utf-8", newline="\n"), indent=1, ensure_ascii=False)
    L = ["# SDK capability matrix (deterministic part)", "",
         "Generated 2026-11-24 from the vendored headers and a regex scan of tracked C#. `used` means the function identifier appears in non-test code; confirm by reading the reference.", ""]
    for sdk in ("SDK3", "SDK2"):
        part = [r for r in rows if r["sdk"] == sdk]
        used = sum(1 for r in part if r["toolbar_use"] == "used")
        L += ["## %s: %d functions declared, %d used by the toolbar, %d unused" % (sdk, len(part), used, len(part) - used), "",
              "| Group | Declared | Used |", "| --- | ---: | ---: |"]
        by = collections.OrderedDict()
        for r in part:
            by.setdefault(r["group"], []).append(r)
        for g, rs in by.items():
            L.append("| %s | %d | %d |" % (g, len(rs), sum(1 for r in rs if r["toolbar_use"] == "used")))
        L += ["", "### Function detail", "", "| Function | Group | Used in | Header line | Description |", "| --- | --- | --- | ---: | --- |"]
        for r in part:
            L.append("| `%s` | %s | %s | %d | %s |" % (r["function"], r["group"], ", ".join(r["files"]) or "-", r["header_line"],
                                                    (r["description"] or "").replace("|", "/")[:150]))
    open(os.path.join(root, "SDK-CAPABILITY-MATRIX.md"), "w", encoding="utf-8", newline="\n").write("\n".join(L) + "\n")
    for sdk in ("SDK3", "SDK2"):
        part = [r for r in rows if r["sdk"] == sdk]
        print(sdk, "declared", len(part), "used", sum(1 for r in part if r["toolbar_use"] == "used"))
        by = collections.Counter(r["group"] for r in part)
        for g, n in by.items():
            print("   %-46s %3d  used %d" % (g, n, sum(1 for r in part if r["group"] == g and r["toolbar_use"] == "used")))


if __name__ == "__main__":
    main()
