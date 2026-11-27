#!/usr/bin/env python3
"""Classify forum topics from first-page snapshots: official (started by voidtools) or community.

Usage: python -I forum_classify.py REFS_SNAPSHOT_DIR OUT_JSON
"""
import json
import os
import re
import sys

OFFICIAL = {"void", "voidtools", "David Carpenter"}
POST_SPLIT = re.compile(r'<div id="p(\d+)" class="post has-profile')
AUTHOR = re.compile(r'class="username[^"]*"[^>]*>([^<]+)</a>')


def main():
    d, out_path = sys.argv[1], sys.argv[2]
    manifest = json.load(open(os.path.join(d, "manifest.json"), encoding="utf-8"))
    rows = []
    for p in manifest["pages"]:
        m = re.search(r"[?&]t=(\d+)", p["url"])
        html = open(os.path.join(d, p["file"]), encoding="utf-8", errors="replace").read()
        parts = POST_SPLIT.split(html)
        authors = []
        for i in range(1, len(parts), 2):
            am = AUTHOR.search(parts[i + 1])
            authors.append(am.group(1).strip() if am else "?")
        starts = [int(x) for x in re.findall(r"[?&]start=(\d+)", html)]
        title = p["title"].replace(" - voidtools forum", "")
        rows.append({"topic_id": m.group(1) if m else "?", "title": title, "url": p["url"],
                     "first_author": authors[0] if authors else "?", "void_posts_on_first_page": sum(a in OFFICIAL for a in authors),
                     "posts_on_first_page": len(authors), "max_start": max(starts) if starts else 0,
                     "official": bool(authors) and authors[0] in OFFICIAL, "bytes": p["bytes"]})
    rows.sort(key=lambda r: int(r["topic_id"]) if r["topic_id"].isdigit() else 0)
    failed = [{"url": f["url"], "error": f["error"]} for f in manifest["failed"]]
    json.dump({"official": [r for r in rows if r["official"]], "community": [r for r in rows if not r["official"]],
               "failed": failed}, open(out_path, "w", encoding="utf-8", newline="\n"), indent=1, ensure_ascii=False)
    off = [r for r in rows if r["official"]]
    print("topics=%d official=%d community=%d failed=%d" % (len(rows), len(off), len(rows) - len(off), len(failed)))
    for r in off:
        print("t=%-6s pages~%-3d void=%-3d | %s" % (r["topic_id"], r["max_start"] // 50 + 1, r["void_posts_on_first_page"],
                                                    r["title"][:100]))
    with_v = [r for r in rows if not r["official"] and r["void_posts_on_first_page"] > 0]
    print("community topics with void replies: %d" % len(with_v))


if __name__ == "__main__":
    main()
