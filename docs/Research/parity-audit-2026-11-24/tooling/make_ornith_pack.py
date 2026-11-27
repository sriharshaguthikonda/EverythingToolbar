#!/usr/bin/env python3
"""Write compact markdown audit packs for ornith workers (one area, several parts).

Usage: python -I make_ornith_pack.py AUDIT_DIR AREA PARTS
Writes AUDIT_DIR/ornith-packs/<area>-<letter>.md (a = part 1, b = part 2, ...).
A pack lists the features of its part with documentation excerpts, the key source files with member names and
line numbers, the tests that look relevant, and the exact output format.
"""
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402

TEST_KEYWORDS = {
    "ui": ["Window", "Tab", "Theme", "Settings", "Placement", "Activation", "LaunchRequest", "Shutdown", "Column", "BookmarkBar", "HighContrast"],
    "results": ["Column", "Thumbnail", "Preview", "Export", "ItemsProvider", "Grouping", "Sort", "HumanSize", "Icon", "DragSelection",
                "ExtendedResult", "PipeProperty", "StatusBar", "DetailsSelection"],
    "action": ["BatchRename", "EditOperation", "FileOperation", "ShellContextMenu", "ShellFileOperation", "WindowsPathValidator", "DragSelection"],
    "settings": ["Settings", "DefaultToWindowMode", "ColumnLayout", "Launch", "Launcher"],
    "bookmark": ["Bookmark", "Importer", "SearchHistory", "SearchTab", "Session", "Filter"],
    "stability": ["Shutdown", "Typo", "Vocabulary", "SymSpell", "Fallback", "SafeLiteral", "Session", "Everything", "Performance",
                  "WindowScope", "Placement", "PipeProperty"],
}
PHASE = {"search": "1 (search semantics), 2 (backend interface), 8 (stability)", "ui": "3 (UI), 4 (results), 8 (stability)",
         "results": "4 (results), 2 (backend interface), 3 (UI)", "action": "6 (file operations), 3 (UI)",
         "settings": "7 (settings and backend), 2 (backend interface), 3 (UI)", "bookmark": "5 (bookmarks, sessions, history), 3 (UI)",
         "stability": "8 (stability), null when nothing is left"}


def main():
    root, area, parts = sys.argv[1], sys.argv[2], int(sys.argv[3])
    sl = load_tolerant(os.path.join(root, "slices", area + ".json"))
    feats = sl["features"]
    kws = TEST_KEYWORDS.get(area, [])
    tests = [(f, names) for f, names in sl["test_methods"].items() if any(k in f for k in kws)] if kws else list(sl["test_methods"].items())
    out_dir = os.path.join(root, "ornith-packs")
    os.makedirs(out_dir, exist_ok=True)
    size = (len(feats) + parts - 1) // parts
    for k in range(parts):
        letter = chr(ord("a") + k)
        chunk = feats[k * size:(k + 1) * size]
        first, last = chunk[0]["id"], chunk[-1]["id"]
        out_name = "%s-%s.json" % (area, letter)
        L = ["# Audit pack: %s, part %d of %d (features %s to %s)" % (area, k + 1, parts, first, last), "",
             "Repository (read-only): C:/Tools/Search_everything_Levenshtein/EverythingToolbar",
             "Your ONLY output file: C:/Tools/Search_everything_Levenshtein/.audit-2026-11-24/findings/" + out_name, "",
             "## 1. Features to audit (one entry each; every ID in this pack must appear in the output)", ""]
        for f in chunk:
            L += ["### %s — %s" % (f["id"], f["name"]),
                  "- Version: %s. Expected in surfaces: %s." % (f["everything_version"], ", ".join(f["surfaces_expected"]) or "none (no direct UI)"),
                  "- Documented behaviour: %s" % f["description"]]
            if f.get("items"):
                it = f["items"]
                L.append("- Nested documented items: table `%s`, %d items. Sample: %s" % (it["table"], it["count"], "; ".join(it["sample"][:25])))
            ex = (f.get("expected_behavior") or "").replace("\n", " ")
            L += ["- Documentation excerpt: %s" % ex[:900], ""]
        L += ["## 2. Key source files (relative to the repository; line count, then member names with @line)", ""]
        for path, mem in sl["key_source_members"].items():
            L.append("- `%s` — %s" % (path, mem[:700]))
        if sl.get("xaml_menus"):
            L += ["", "## 3. Menu tree declared in XAML (file: menu path [gesture] {click handler})", ""]
            for path, menus in sl["xaml_menus"].items():
                L.append("- `%s`" % path)
                for m in menus[:70]:
                    L.append("    - %s" % m)
        L += ["", "## 4. Tests that may be relevant (file: method@line). Copy names exactly or write an empty list.", ""]
        for f, names in tests:
            L.append("- `%s`: %s" % (f, " ".join(names)[:900]))
        L += ["", "## 5. Output format (strict JSON, one object; escape every backslash as \\\\ and quotes inside strings as \\\")", "",
              '{"area":"%s","worker":"ornith <your role>","features":{"%s":{"implementation_status":"DELEGATED","implementation_evidence":["EverythingToolbar.Platform/Search/EverythingPipeClient.cs:279-295 RunSearchLocked: what it does"],"test_evidence":["EverythingToolbar.FuzzySearch.Tests/SearchSessionTests.cs: MethodName"],"backend_support":"NATIVE","frontend_exposure":"FULL","ownership":"Shared","verification_level":["Source verified","Unit tested"],"surfaces_implemented":["compact","expanded"],"known_limitations":null,"missing_functionality":null,"recommended_approach":null,"dependencies":[],"priority":"P2","complexity":"M","acceptance_criteria":["one concrete check"],"roadmap_phase":%s,"confidence":"high","audit_note":null}},"notes":["finding with path:line evidence"]}' % (area, first, PHASE.get(area, "null").split(" ")[0]),
              "",
              "`features` may also be a JSON list of objects that each carry an `id` field. Allowed values:",
              "- implementation_status: FULL (all documented behaviour exists in our app), PARTIAL (some exists, gaps remain), MISSING (not implemented), BACKEND_SUPPORTED (Everything supports it, our frontend does not expose it), DELEGATED (reached through pass-through or hand-off to Everything or the Windows shell), BLOCKED (verified technical limitation: name it), NOT_APPLICABLE (justified exclusion: say why), UNKNOWN (evidence insufficient: say what is missing).",
              "- backend_support: NATIVE, PARTIAL, NONE, N/A, UNKNOWN. frontend_exposure: FULL, PARTIAL, NONE, DELEGATED, N/A.",
              "- ownership: Frontend, Everything backend, Windows Shell, External integration, Shared.",
              "- verification_level: Documentation only, Source verified, Unit tested (only with a real test you name), Integration tested, Live Windows verified (never unless a test proves a live run), Regression tested.",
              "- priority P0..P3; complexity S, M, L, XL; confidence high, medium, low; roadmap_phase %s." % PHASE.get(area, "null"),
              "- implementation_evidence items are strings of the form `path/file.cs:line-line SymbolName: what the code does`. Every path and line range must be one you opened.",
              "- Before you state that something is MISSING or absent, search the repository for at least two spellings of the key words (control names, resource strings, handlers, settings) and name the searches in the evidence string or audit_note.",
              "- The toolbar has two surfaces: the compact popup (EverythingToolbar/SearchWindow.xaml, Controls/SearchBox.xaml) and the expanded window (EverythingToolbar/ExpandedSearchWindow.xaml). Say in surfaces_implemented which one has the feature.",
              ""]
        path = os.path.join(out_dir, "%s-%s.md" % (area, letter))
        with open(path, "w", encoding="utf-8", newline="\n") as fh:
            fh.write("\n".join(L) + "\n")
        print("%-16s features=%-3d chars=%d lines=%d" % (os.path.basename(path), len(chunk), os.path.getsize(path), L.__len__()))


if __name__ == "__main__":
    main()
