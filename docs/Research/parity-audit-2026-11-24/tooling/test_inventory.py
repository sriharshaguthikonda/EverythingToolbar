#!/usr/bin/env python3
"""Test inventory: every test method with assertion counts, fake/live/WPF markers (deterministic, regex based).

Usage: python -I test_inventory.py AUDIT_DIR
Writes AUDIT_DIR/TEST-INVENTORY.json and AUDIT_DIR/TEST-INVENTORY.md.
"""
import collections
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402

AREA = [("TypoFallback", "STABILITY/EXTRA typo search"), ("SafeLiteralClassifier", "SEARCH syntax protection"),
        ("FallbackQueryPlanner", "STABILITY/EXTRA typo search"), ("SymSpell", "EXTRA typo search"), ("TokenVocabulary", "EXTRA typo search"),
        ("VocabularyRefresher", "EXTRA typo search"), ("AliasStore", "EXTRA typo search"), ("LongWordDistance", "EXTRA typo search"),
        ("FilenameTokenizer", "EXTRA typo search"), ("SearchSession", "SEARCH/UI pipeline"), ("SearchState", "SEARCH"),
        ("SearchTab", "UI tabs"), ("WindowScope", "UI windows"), ("WindowPlacement", "UI windows"), ("WindowShutdownRace", "STABILITY"),
        ("SearchWindowActivation", "EXTRA window mode"), ("LaunchRequest", "EXTRA window mode"), ("AdvancedSearch", "SEARCH advanced search"),
        ("MultiSort", "RESULTS sorting"), ("SortCycle", "RESULTS sorting"), ("SortMenuItems", "RESULTS sorting"), ("StatusBarText", "RESULTS status"),
        ("ColumnLayout", "RESULTS columns"), ("ColumnVisibility", "RESULTS columns"), ("DetailsSelectionTheme", "UI themes"),
        ("HighContrastResource", "UI themes"), ("ThemeService", "UI themes"), ("Thumbnail", "RESULTS thumbnails/preview"),
        ("ResultIconLifecycle", "RESULTS icons"), ("RegisteredPreview", "RESULTS preview"), ("PagedExtensionGrouping", "EXTRA grouping"),
        ("EverythingItemsProvider", "RESULTS pipeline"), ("ResultsExport", "RESULTS export"), ("SearchResultHumanSize", "PROPERTY size"),
        ("PipePropertyValueMapping", "SDK properties"), ("ExtendedResultProperty", "PROPERTY"), ("SearchBookmark", "BOOKMARK"),
        ("BookmarkBarInfo", "BOOKMARK"), ("EverythingBookmarkImport", "BOOKMARK import"), ("EverythingImporter", "BOOKMARK import"),
        ("SearchHistoryMenu", "BOOKMARK history"), ("SearchResultHuman", "PROPERTY size"), ("EditOperationPlanner", "ACTION"),
        ("FileOperationOutcome", "ACTION"), ("ShellContextMenuSelection", "ACTION context menu"), ("ShellFileOperationInterop", "ACTION"),
        ("ShellFileOperationsLive", "ACTION live"), ("BatchRename", "ACTION rename"), ("WindowsPathValidator", "ACTION rename"),
        ("DragSelectionBuilder", "RESULTS selection"), ("FolderQueryFactory", "UI folder sidebar"), ("EverythingLauncherArguments", "SDK launch"),
        ("SettingsPersistence", "SETTINGS"), ("SettingsSearch", "EXTRA settings search"), ("DefaultToWindowMode", "EXTRA window mode"),
        ("ColumnLayoutSettings", "SETTINGS/RESULTS"), ("EverythingLiveIntegration", "SDK live"), ("EverythingLegacyLive", "SDK live"),
        ("EverythingLiveRange", "SDK live"), ("PerformanceBenchmarks", "STABILITY performance")]
FAKE = re.compile(r"FakeEverythingClient|FakeCandidateProvider|TestSettingsFactory|Mock<|Substitute\.|Mock\.|ITypoCandidateProvider|Stub")
LIVE = re.compile(r"LIVE_EVERYTHING|LIVE_SHELL|LIVE_|LiveEverything|SkippableFact|SkipUnless|WindowsOnly")
WPF = re.compile(r"StaFact|WpfFact|WpfTestHost|Dispatcher|new Window|new SearchResultsDataView|new SearchResultsView|Application\.LoadComponent|XamlReader")


def main():
    root = sys.argv[1]
    smap = load_tolerant(os.path.join(root, "SOURCE-MAP.json"))
    repo = smap["repo"]
    rows = []
    for f, p in sorted(smap["cs"].items()):
        if ".Tests/" not in f or not p["tests"]:
            continue
        lines = open(os.path.join(repo, f), encoding="utf-8-sig", errors="replace").read().split("\n")
        tests = sorted(p["tests"], key=lambda t: t["line"])
        for n, t in enumerate(tests):
            start = t["line"] - 1
            end = tests[n + 1]["line"] - 1 if n + 1 < len(tests) else min(len(lines), start + 120)
            body = "\n".join(lines[start:end])
            rows.append({"file": f.split("/", 1)[1], "class": t["class"], "test": t["name"], "line": t["line"],
                         "theory": any("Theory" in a for a in t["attrs"]), "asserts": t["asserts"], "body_lines": end - start,
                         "uses_fake": bool(FAKE.search(body)), "live_gated": bool(LIVE.search(body)),
                         "wpf": bool(WPF.search(body))})
    by_file = collections.defaultdict(list)
    for r in rows:
        by_file[r["file"]].append(r)
    L = ["# Test inventory (deterministic)", "",
         "Generated 2026-11-24 by scanning tracked test sources. `asserts` counts assertion-like calls between a test's first line and the next test's first line; read the test before judging it.", "",
         "Test methods: %d (theories %d) in %d files. Zero-assert tests: %d. Tests using a fake or stub: %d. Live-gated tests: %d. WPF-dependent tests: %d." % (
             len(rows), sum(r["theory"] for r in rows), len(by_file), sum(1 for r in rows if r["asserts"] == 0),
             sum(r["uses_fake"] for r in rows), sum(r["live_gated"] for r in rows), sum(r["wpf"] for r in rows)), "",
         "| Test file | Area (by name) | Tests | Asserts | Zero-assert | Fake/stub | Live-gated | WPF |", "| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for f in sorted(by_file):
        rs = by_file[f]
        area = next((a for k, a in AREA if k in f), "-")
        L.append("| %s | %s | %d | %d | %d | %d | %d | %d |" % (
            f, area, len(rs), sum(r["asserts"] for r in rs), sum(1 for r in rs if r["asserts"] == 0),
            sum(r["uses_fake"] for r in rs), sum(r["live_gated"] for r in rs), sum(r["wpf"] for r in rs)))
    zero = [r for r in rows if r["asserts"] == 0]
    L += ["", "## Zero-assert test methods (verify by reading)", ""] + ["- `%s:%d` %s" % (r["file"], r["line"], r["test"]) for r in zero]
    gated = [r for r in rows if r["live_gated"]]
    L += ["", "## Live-gated test methods (need a real Everything or shell)", ""] + ["- `%s:%d` %s" % (r["file"], r["line"], r["test"]) for r in gated]
    json.dump({"generated": "2026-11-24", "tests": rows}, open(os.path.join(root, "TEST-INVENTORY.json"), "w", encoding="utf-8", newline="\n"),
              indent=1, ensure_ascii=False)
    open(os.path.join(root, "TEST-INVENTORY.md"), "w", encoding="utf-8", newline="\n").write("\n".join(L) + "\n")
    print("tests=%d zero_assert=%d fake=%d live=%d wpf=%d" % (len(rows), len(zero), sum(r["uses_fake"] for r in rows),
                                                          sum(r["live_gated"] for r in rows), sum(r["wpf"] for r in rows)))
    print("zero-assert:", ["%s:%d %s" % (r["file"], r["line"], r["test"]) for r in zero])
    print("live-gated files:", collections.Counter(r["file"] for r in gated))


if __name__ == "__main__":
    main()
