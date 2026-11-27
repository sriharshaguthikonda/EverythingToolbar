#!/usr/bin/env python3
"""List topics of a phpBB forum index snapshot (stdlib only).  Usage: python -I forum_index.py SNAPSHOT_DIR"""
import json
import os
import re
import sys

ROW_START = re.compile(r'<li class="row bg\d+ (?P<cls>[^"]*)">')
FIELDS = {
    "href": re.compile(r'<a href="(?P<v>[^"]+)" class="topictitle">'),
    "title": re.compile(r'class="topictitle">(?P<v>.*?)</a>', re.S),
    "author": re.compile(r'class="topic-poster[^"]*">\s*by\s*<a[^>]*class="username-coloured">(?P<v>[^<]+)</a>'),
    "posts": re.compile(r'<dd class="posts">(?P<v>\d+)</dd>'),
    "views": re.compile(r'<dd class="views">(?P<v>\d+)</dd>'),
    "last": re.compile(r'<time datetime="(?P<v>[^"]+)"'),
}


def main():
    d = sys.argv[1]
    manifest = json.load(open(os.path.join(d, "manifest.json"), encoding="utf-8"))
    html = open(os.path.join(d, manifest["pages"][0]["file"]), encoding="utf-8", errors="replace").read()
    rows = []
    marks = list(ROW_START.finditer(html))
    for n, m in enumerate(marks):
        chunk = html[m.start():marks[n + 1].start() if n + 1 < len(marks) else len(html)]
        cls = m.group("cls")
        kind = "announce" if "announce" in cls else ("sticky" if "sticky" in cls else "normal")
        f = {k: rx.search(chunk) for k, rx in FIELDS.items()}
        tid = re.search(r"[?&]t=(\d+)", f["href"].group("v")) if f["href"] else None
        rows.append({"kind": kind, "id": tid.group(1) if tid else "?",
                     "title": " ".join(f["title"].group("v").split()) if f["title"] else "?",
                     "author": f["author"].group("v") if f["author"] else "?",
                     "replies": int(f["posts"].group("v")) if f["posts"] else -1,
                     "views": int(f["views"].group("v")) if f["views"] else -1,
                     "last": f["last"].group("v")[:10] if f["last"] else "?"})
    json.dump(rows, open(os.path.join(d, "topics.json"), "w", encoding="utf-8", newline="\n"), indent=1,
              ensure_ascii=False)
    for kind in ("announce", "sticky", "normal"):
        sel = [r for r in rows if r["kind"] == kind]
        print("== %s: %d ==" % (kind, len(sel)))
        for r in sel:
            if kind == "normal" and r["author"] not in ("void", "voidtools"):
                continue
            print("t=%-6s %-8s replies=%-4d %s | %s" % (r["id"], r["author"], r["replies"], r["last"], r["title"]))


if __name__ == "__main__":
    main()
