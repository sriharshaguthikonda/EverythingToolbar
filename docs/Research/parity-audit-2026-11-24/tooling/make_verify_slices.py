#!/usr/bin/env python3
"""Build second-pass verification batches: first-pass worker claims that another worker must confirm or correct.

Usage: python -I make_verify_slices.py AUDIT_DIR AREA [BATCH_SIZE]
Writes AUDIT_DIR/verify-slices/<area>-NN.json
"""
import glob
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant, normalise_evidence, feature_list  # noqa: E402

TEST_KEYWORDS = {
    "search": ["Search", "Filter", "Typo", "SafeLiteral", "Fallback", "History", "AdvancedSearch", "Session", "Sort", "Alias", "SymSpell",
               "TokenVocabulary", "Vocabulary", "LongWord", "FilenameTokenizer", "ItemsProvider", "ExtendedResult", "PipeProperty"],
    "sdk": ["Everything", "Pipe", "Launcher", "Ipc", "Legacy", "ItemsProvider", "ExtendedResult", "Live"],
    "ui": ["Window", "Tab", "Theme", "Settings", "Placement", "Activation", "LaunchRequest", "Shutdown", "Column", "BookmarkBar", "HighContrast"],
    "results": ["Column", "Thumbnail", "Preview", "Export", "ItemsProvider", "Grouping", "Sort", "HumanSize", "Icon", "DragSelection",
                "ExtendedResult", "PipeProperty", "StatusBar", "DetailsSelection"],
    "action": ["BatchRename", "EditOperation", "FileOperation", "ShellContextMenu", "ShellFileOperation", "WindowsPathValidator", "DragSelection"],
    "settings": ["Settings", "DefaultToWindowMode", "ColumnLayout", "Launch", "Launcher"],
    "bookmark": ["Bookmark", "Importer", "SearchHistory", "SearchTab", "Session", "Filter"],
    "stability": ["Shutdown", "Typo", "Vocabulary", "SymSpell", "Fallback", "SafeLiteral", "Session", "Everything", "Performance",
                  "WindowScope", "Placement", "PipeProperty"],
}


def main():
    root, area = sys.argv[1], sys.argv[2]
    size = int(sys.argv[3]) if len(sys.argv) > 3 else 8
    reg = load_tolerant(os.path.join(root, "REGISTRY-SKELETON.json"))
    sl = load_tolerant(os.path.join(root, "slices", area + ".json"))
    first = {}
    for path in sorted(glob.glob(os.path.join(root, "findings", area + "-*.json"))):
        try:
            for fid, fields in feature_list(load_tolerant(path)):
                first[fid] = fields
        except ValueError:
            continue
    feats = {f["id"]: f for f in reg["features"]}
    kws = TEST_KEYWORDS.get(area, [])
    tests = {f: names for f, names in sl["test_methods"].items() if any(k in f for k in kws)}
    rows = []
    for s in sl["features"]:
        fid = s["id"]
        f = feats.get(fid, {})
        rows.append({"id": fid, "name": s["name"], "description": s["description"], "everything_version": s["everything_version"],
                     "surfaces_expected": s["surfaces_expected"],
                     "expected_behavior": (s.get("expected_behavior") or "")[:700],
                     "items": ({"table": s["items"]["table"], "count": s["items"]["count"], "sample": s["items"]["sample"][:40]}
                               if s.get("items") else None),
                     "first_pass": first.get(fid)})
    os.makedirs(os.path.join(root, "verify-slices"), exist_ok=True)
    n = 0
    for i in range(0, len(rows), size):
        n += 1
        batch = rows[i:i + size]
        out = {"area": area, "batch": n, "repo": sl["repo"], "features": batch,
               "key_source_members": sl["key_source_members"], "test_methods": tests, "xaml_menus": sl.get("xaml_menus")}
        path = os.path.join(root, "verify-slices", "%s-%02d.json" % (area, n))
        with open(path, "w", encoding="utf-8", newline="\n") as fh:
            json.dump(out, fh, indent=1, ensure_ascii=False)
        print("%-28s features=%d chars=%d first_pass=%d" % (os.path.basename(path), len(batch), os.path.getsize(path),
                                                           sum(1 for b in batch if b["first_pass"])))


if __name__ == "__main__":
    main()
