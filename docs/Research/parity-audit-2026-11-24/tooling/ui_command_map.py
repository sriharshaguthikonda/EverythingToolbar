#!/usr/bin/env python3
"""Derive a deduplicated Everything command inventory from the Command IDs list and propose toolbar counterparts.

Usage: python -I ui_command_map.py AUDIT_DIR
Writes AUDIT_DIR/UI-COMMAND-MAP.json and AUDIT_DIR/UI-COMMAND-MAP.md.
Proposals are hints only: every `toolbar_candidate` must be confirmed by reading the toolbar source.
"""
import collections
import json
import os
import re
import sys

PROPS = ["file list filename", "date recently changed", "date modified", "date created", "date accessed", "date run", "run count",
         "extension", "attributes", "name", "path", "size", "type"]
GROUPS = ("file", "edit", "view", "search", "index", "history", "bookmarks", "tools", "help", "window", "folders", "filters",
          "preview", "status", "tabcontrol", "findbar", "tray")
VERBS = ("open", "copy", "delete", "toggle", "sort", "show", "hide", "enable", "disable", "select", "new", "close", "export",
         "import", "rename", "cut", "paste", "undo", "redo", "find", "zoom", "set", "add", "remove", "organize", "reload", "play",
         "print", "explore", "read", "create", "clear", "resize", "focus", "scroll", "randomize", "pause", "resume", "rescan",
         "reindex", "connect", "disconnect", "start", "stop", "run", "edit", "search", "exit", "minimize", "maximize", "restore",
         "move", "increment", "decrement", "omit", "unomit", "next", "prev", "invert", "deselect", "increase", "decrease", "cycle",
         "refresh", "save", "load", "compare", "merge", "update", "rebuild", "monitor", "size", "swap", "up", "down", "left",
         "right", "page", "end", "autofit", "reset", "back", "forward", "home")
STOP = {"the", "a", "an", "and", "to", "of", "in", "for", "is", "all", "when", "shift", "key", "down", "item", "items", "menu",
        "current", "selected", "selection", "list", "column", "with", "and", "by"}
SYN = {"cut": {"cut"}, "copy": {"copy"}, "paste": {"paste"}, "delete": {"delete"}, "rename": {"rename"}, "export": {"export"},
       "close": {"close"}, "new": {"new"}, "window": {"window"}, "tab": {"tab"}, "match": {"match"}, "case": {"case"},
       "path": {"path"}, "whole": {"whole"}, "words": {"word"}, "regex": {"regex"}, "history": {"history"},
       "advanced": {"advanced"}, "bookmarks": {"bookmark"}, "bookmark": {"bookmark"}, "filters": {"filter"}, "filter": {"filter"},
       "preview": {"preview"}, "navigation": {"sidebar", "folders"}, "sidebar": {"sidebar"}, "status": {"status"},
       "details": {"details"}, "icons": {"icons"}, "thumbnails": {"thumbnail"}, "sort": {"sort"}, "sessions": {"session"},
       "session": {"session"}, "import": {"import"}, "name": {"name"}, "duplicate": {"duplicates"}, "duplicates": {"duplicates"},
       "open": {"open"}, "path": {"path"}, "with": {"with"}, "properties": {"properties"}, "run": {"run"}, "admin": {"administrator"},
       " administrator": {"administrator"}, "full": {"full"}, "clipboard": {"clipboard"}, "toggle": {"toggle"}, "bar": {"bar"}}


def normalize(name):
    toks = [re.sub(r"\d+", "", t) for t in name.split()]
    return " ".join(t for t in toks if t)


def normalize_rest(rest):
    """Collapse show/hide, enable/disable, no-toggle and target variants of the same command."""
    s = rest
    for p in PROPS:
        s = s.replace("find %s " % p, "find <property> ").replace("sort by %s" % p, "sort by <property>")
        s = s.replace("toggle %s column" % p, "toggle <property> column").replace("size %s column to fit" % p, "size <property> column to fit")
    s = re.sub(r" (new window|new tab|no focus|no toggle|scroll only)$", "", s)
    s = re.sub(r" (enable|disable)$", " toggle", s)
    s = re.sub(r"^(show|hide|enable|disable) (.+)$", r"toggle \2", s)
    return s.strip()


def tokens(text):
    return {t for t in re.split(r"[^a-z0-9]+", text.lower()) if t and t not in STOP}


def main():
    root = sys.argv[1]
    items = json.load(open(os.path.join(root, "REGISTRY-ITEMS.json"), encoding="utf-8"))
    smap = json.load(open(os.path.join(root, "SOURCE-MAP.json"), encoding="utf-8"))
    resx = {}
    for f, r in smap["resx"].items():
        for it in r.get("items", []):
            resx[it["key"]] = it["value"]
    toolbar = []
    for f, x in smap["xaml"].items():
        for m in x["menus"]:
            label = m["path"]
            if not label or label.startswith("("):
                continue
            label = re.sub(r"\{(?:DynamicResource|StaticResource|x:Static)\s+[^:]*:Resources\.(\w+)\}",
                           lambda mm: resx.get(mm.group(1), mm.group(1)), label)
            toolbar.append({"file": f.split("/")[-1], "path": label, "tokens": tokens(label), "gesture": m["gesture"]})
    dedup = collections.OrderedDict()
    for c in items["command_ids"]:
        name = normalize(c["name"])
        if not name or name.endswith(" allow mod"):
            continue
        toks = name.split()
        if toks[:2] == ["hot", "item"]:
            group, rest = "hovered item", " ".join(toks[2:])
        elif toks[:2] == ["parent", "folder"]:
            group, rest = "parent folder menu", " ".join(toks[2:])
        elif toks[:2] == ["result", "list"]:
            group, rest = "result list", " ".join(toks[2:])
        elif toks[:2] == ["search", "edit"]:
            group, rest = "search box", " ".join(toks[2:])
        elif toks[0] in GROUPS:
            group, rest = toks[0], " ".join(toks[1:])
        else:
            group, rest = "other", " ".join(toks)
        rest = normalize_rest(rest)
        kind = "menu" if rest.endswith(" menu") or rest in ("", "menu") else (
            "command" if any(v in rest.split() for v in VERBS) else "control")
        d = dedup.setdefault((group, rest), {"menu": group, "command": rest, "kind": kind, "ids": [], "variants": 0})
        d["ids"].append(c["key"])
        d["variants"] += 1
    rows = list(dedup.values())
    for d in rows:
        et = tokens(d["command"])
        best, score = None, 0.0
        for t in toolbar:
            tt = set()
            for w in t["tokens"]:
                tt |= SYN.get(w, {w})
            if not et or not tt:
                continue
            inter = len(et & tt)
            s = inter / float(len(et)) * 0.6 + inter / float(len(tt)) * 0.4
            if s > score:
                best, score = t, s
        d["toolbar_candidate"] = ("%s: %s" % (best["file"], best["path"])) if best and score >= 0.6 else None
        d["candidate_score"] = round(score, 2)
    json.dump({"generated": "2026-11-24",
               "toolbar_menu_items": [{k: t[k] for k in ("file", "path", "gesture")} for t in toolbar],
               "everything_commands": rows},
              open(os.path.join(root, "UI-COMMAND-MAP.json"), "w", encoding="utf-8", newline="\n"), indent=1, ensure_ascii=False)
    by_menu = collections.Counter(r["menu"] for r in rows)
    withc = collections.Counter(r["menu"] for r in rows if r["toolbar_candidate"])
    L = ["# Everything 1.5 command inventory (deduplicated) with proposed toolbar counterparts", "",
         "Derived from the official Command IDs list (forum/t14491). Numbered, show/hide, enable/disable, new-window/new-tab and "
         "per-property variants are collapsed. `toolbar_candidate` is a token-overlap HINT, not evidence: confirm by reading the toolbar source.", "",
         "| Menu | Commands + controls | Collapsed command IDs | With toolbar candidate |", "| --- | ---: | ---: | ---: |"]
    ids_by = collections.Counter()
    for r in rows:
        ids_by[r["menu"]] += len(r["ids"])
    for menu, n in by_menu.most_common():
        L.append("| %s | %d | %d | %d |" % (menu, n, ids_by[menu], withc[menu]))
    for menu, _ in by_menu.most_common():
        L += ["", "## %s" % menu, "", "| Command | Kind | IDs | Toolbar candidate (hint) |", "| --- | --- | ---: | --- |"]
        for r in rows:
            if r["menu"] != menu:
                continue
            L.append("| %s | %s | %d | %s |" % (r["command"] or "(menu root)", r["kind"], len(r["ids"]),
                                              (r["toolbar_candidate"] or "-").replace("|", "/")))
    open(os.path.join(root, "UI-COMMAND-MAP.md"), "w", encoding="utf-8", newline="\n").write("\n".join(L) + "\n")
    print("deduplicated commands/controls: %d (command %d, menu %d, control %d); with toolbar candidate: %d" % (
        len(rows), sum(1 for r in rows if r["kind"] == "command"), sum(1 for r in rows if r["kind"] == "menu"),
        sum(1 for r in rows if r["kind"] == "control"), sum(1 for r in rows if r["toolbar_candidate"])))
    for menu, n in by_menu.most_common():
        print("  %-20s %4d  candidates %d" % (menu, n, withc[menu]))


if __name__ == "__main__":
    main()
