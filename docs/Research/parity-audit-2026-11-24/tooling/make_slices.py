#!/usr/bin/env python3
"""Cut the registry skeleton into per-area audit slices for workers.

Usage: python -I make_slices.py AUDIT_DIR
Writes AUDIT_DIR/slices/<area>.json and prints sizes.
"""
import collections
import json
import os
import re
import sys

AREA_FILES = {  # area -> (family prefixes, source-path keywords)
    "search": (["SEARCH"], ["App/Search/SearchState", "App/Search/SearchSession.cs", "App/Search/TypoFallbackClient", "FuzzySearch/",
                 "App/Services/FilterProvider", "App/Services/DefaultFilterProvider", "App/Services/EverythingFilterProvider",
                 "App/Services/SearchHistory.cs", "Core/Search/", "Core/Data/SortBy", "Core/Data/SearchResult", "Core/Data/Filter",
                 "Toolbar/SearchBox", "Toolbar/AdvancedSearch", "Toolbar/Controls/FilterSelector"]),
    "ui": (["UI"], ["EverythingToolbar/ExpandedSearchWindow", "EverythingToolbar/SearchWindow", "Toolbar/Controls/", "Toolbar/Settings/",
                  "Toolbar/Services/", "Toolbar/Styles/", "Toolbar/App.xaml", "Launcher/", "App/Search/WindowPlacementStore",
                  "App/Search/SearchWindowActivationResolver", "App/LaunchRequest", "App/SettingsSearch/", "Core/Services/"]),
    "results": (["RESULTS", "PROPERTY"], ["Controls/SearchResultsDataView", "Controls/SearchResultsView", "Thumbnail", "VirtualizingCollection",
                                     "EverythingItemsProvider", "Core/Data/Column", "SortCycle", "SortMenuItems", "StatusBarText", "FileSizeFormatter",
                                     "RegisteredPreviewHost", "PreviewHandlerInterop", "SearchResultPreviewPane", "ResultsExportService", "ResultExporter",
                                     "ExtendedResult", "SearchResultHumanSize"]),
    "action": (["ACTION"], ["SearchResultActions", "FileOperationsService", "EditOperationPlanner", "ShellContextMenu", "BatchRename",
                         "EditOperationsController", "RenameDialog", "ClipboardTextBuilder", "CustomActionService", "WindowsPathValidator",
                         "DragSelectionBuilder", "EverythingSearchLauncher", "IFileLauncher", "IShellDialogs", "IClipboard"]),
    "settings": (["SETTINGS"], ["ToolbarSettings.cs", "SettingsProxy", "Toolbar/Settings/", "SettingsSearch", "SystemSettings", "EverythingLauncherArguments",
                            "RegistryValueWatcher", "VocabularyRefresher"]),
    "bookmark": (["BOOKMARK"], ["SearchBookmark", "SearchSessionStore", "SearchSessionSnapshot", "SearchTab", "BookmarkBarInfo", "SearchHistory",
                            "EverythingImporter", "FilterProvider", "FilterOrderValidator"]),
    "sdk": (["SDK"], ["Platform/Search/", "EverythingSDK3", "EverythingSDK/", "IEverythingClient", "EverythingSearchLauncher",
                    "EverythingLauncherArguments", "IItemsProvider", "EverythingItemsProvider"]),
}
AREA_FILES["stability"] = (["STABILITY", "EXTRA"], sorted({k for v in AREA_FILES.values() for k in v[1]}))


def main():
    root = sys.argv[1]
    reg = json.load(open(os.path.join(root, "REGISTRY-SKELETON.json"), encoding="utf-8"))
    ex = json.load(open(os.path.join(root, "REGISTRY-EXCERPTS.json"), encoding="utf-8"))
    items = json.load(open(os.path.join(root, "REGISTRY-ITEMS.json"), encoding="utf-8"))
    smap = json.load(open(os.path.join(root, "SOURCE-MAP.json"), encoding="utf-8"))
    members = collections.defaultdict(list)
    for f, p in smap["cs"].items():
        if ".Tests/" in f:
            continue
        for m in p["members"]:
            owner = m.get("type_owner") or m.get("type")
            members[f].append("%s%s@%d" % (m["name"], {"method": "()", "ctor": "()", "event": " event"}.get(m["kind"], ""), m["line"]))
    tests = collections.defaultdict(list)
    for f, p in smap["cs"].items():
        if ".Tests/" in f:
            tests[f.split("/", 1)[1]] = ["%s@%d" % (t["name"], t["line"]) for t in p["tests"]]
    os.makedirs(os.path.join(root, "slices"), exist_ok=True)
    for area, (fams, keywords) in AREA_FILES.items():
        feats = []
        for f in reg["features"]:
            if f["family"] not in fams:
                continue
            g = {k: f[k] for k in ("id", "name", "description", "everything_version", "docs", "surfaces_expected", "parity_scope")}
            g["expected_behavior"] = ex.get(f["id"], "")
            if f["items"]:
                table = items[f["items"]["table"]]
                keys = set(f["items"]["keys"])
                rows = [it for it in table if it["key"] in keys]
                g["items"] = {"table": f["items"]["table"], "count": len(rows), "sample": [it["name"] for it in rows[:400]]}
            else:
                g["items"] = None
            feats.append(g)
        src = {}
        for f, mem in sorted(members.items()):
            if any(k in f for k in keywords):
                src[f] = "%d lines: %s" % (smap["cs"][f]["line_count"], " ".join(mem))
        tst = dict(sorted(tests.items()))  # every slice gets the full test index; test names carry the area
        xaml = {}
        for f, x in smap["xaml"].items():
            if any(k in f for k in keywords) and x["menus"]:
                xaml[f] = ["%s%s%s" % (m["path"], (" [%s]" % m["gesture"]) if m["gesture"] else "",
                                      (" {%s}" % m["click"]) if m["click"] else "") for m in x["menus"]]
        out = {"area": area, "repo": "C:/Tools/Search_everything_Levenshtein/EverythingToolbar", "feature_count": len(feats),
               "features": feats, "key_source_members": src, "test_methods": tst, "xaml_menus": xaml}
        path = os.path.join(root, "slices", area + ".json")
        with open(path, "w", encoding="utf-8", newline="\n") as fh:
            json.dump(out, fh, indent=1, ensure_ascii=False)
        print("%-10s features=%-4d chars=%-8d src_files=%-3d test_files=%-3d xaml=%d" % (
            area, len(feats), os.path.getsize(path), len(src), len(tst), len(xaml)))


if __name__ == "__main__":
    main()
