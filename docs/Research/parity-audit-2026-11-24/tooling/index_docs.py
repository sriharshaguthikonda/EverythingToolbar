#!/usr/bin/env python3
"""Build a readable documentation index from the two snapshots (stdlib only).

Usage: python -I index_docs.py AUDIT_DIR
Reads  AUDIT_DIR/voidtools-snapshot/{manifest,skeleton}.json and text/*.md
       AUDIT_DIR/voidtools-forum/{manifest,forum-skeleton}.json and text/*.md
Writes AUDIT_DIR/docs/<slug>.md copies with readable names + DOCS-INDEX.json + DOCS-INDEX.md
"""
import datetime
import json
import os
import re
import sys

OFFICIAL = {"void", "voidtools", "David Carpenter"}


def slug(text):
    s = re.sub(r"[^A-Za-z0-9]+", "-", text).strip("-").lower()
    return s or "untitled"


def load(path):
    return json.load(open(path, encoding="utf-8"))


def main():
    root = sys.argv[1]
    out = os.path.join(root, "docs")
    os.makedirs(out, exist_ok=True)
    index = []
    sup_dir = os.path.join(root, "voidtools-snapshot")
    sup = load(os.path.join(sup_dir, "skeleton.json"))
    for p in sup["pages"]:
        path = re.sub(r"^https://www\.voidtools\.com/", "", p["url"]).strip("/")
        parts = [x for x in path.split("/") if x]
        name = "-".join(parts[1:]) if parts[:1] == ["support"] else "-".join(parts)
        fname = name + ".md"
        body = open(os.path.join(sup_dir, p["text_file"]), encoding="utf-8").read()
        with open(os.path.join(out, fname), "w", encoding="utf-8", newline="\n") as fh:
            fh.write(body)
        notes_15 = [n for n in p["notes"] if n["text"].startswith("Requires Everything 1.5")]
        index.append({
            "doc_id": "support/" + name, "kind": "support_page", "title": p["title"].replace(" - voidtools", ""),
            "url": p["url"], "accessed": p["fetched_at"][:10], "text_file": "docs/" + fname,
            "html_sha256": p["html_sha256"], "text_chars": p["text_chars"],
            "structure": {k: len(p[k]) for k in ("headings", "definitions", "tables", "list_items", "code_blocks")},
            "requires_1_5_notes": len(notes_15),
            "applicable_version": "1.5" if notes_15 and len(notes_15) >= 3 else "1.4 (+1.5 notes)",
            "official": True, "audit_status": "pending", "feature_ids": [], "needs_more_investigation": None})

    forum_dir = os.path.join(root, "voidtools-forum")
    forum = load(os.path.join(forum_dir, "forum-skeleton.json"))
    official_ids = None
    ids_path = os.path.join(root, "forum-urls.txt")
    if os.path.exists(ids_path):  # only topics started by voidtools are documentation
        official_ids = {re.search(r"t=(\d+)", l).group(1) for l in open(ids_path, encoding="utf-8") if "t=" in l}
    sep = re.compile(r"\n\n<!-- post (\d+) id=(\d+) author=(.*?) time=(.*?) -->\n\n## Post \d+ - .*?\n\n")
    for t in forum["topics"]:
        if official_ids is not None and t["topic_id"] not in official_ids:
            continue
        body = open(os.path.join(forum_dir, t["text_file"]), encoding="utf-8").read()
        chunks = sep.split(body)
        posts = []  # (n, pid, author, time, text)
        for i in range(1, len(chunks), 5):
            posts.append(chunks[i:i + 5])
        tid = t["topic_id"]
        base = "forum-t%s-%s" % (tid, slug(t["title"].replace(" - voidtools forum", "")))
        official = [p for p in posts if p[2] in OFFICIAL]
        official_authors = sorted({p[2] for p in official})
        community = [p for p in posts if p[2] not in OFFICIAL]
        void_posts = [p for p in t["posts"] if p["author"] in OFFICIAL]
        # official-only file
        fname = base + ".md"
        with open(os.path.join(out, fname), "w", encoding="utf-8", newline="\n") as fh:
            fh.write("<!-- source-url: https://www.voidtools.com/forum/viewtopic.php?t=%s -->\n" % tid)
            fh.write("<!-- access-date: 2026-11-24 -->\n")
            fh.write("<!-- title: %s -->\n" % t["title"].replace(" - voidtools forum", ""))
            fh.write("<!-- OFFICIAL posts only (author: %s). %d posts. Community replies excluded; see %s -->\n\n" % (
                ", ".join(official_authors), len(official), base + "-community.md" if community else "no community file"))
            for n, pid, author, when, text in official:
                fh.write("\n\n---\n<!-- post %s id=%s author=%s time=%s -->\n\n## Post %s - %s\n\n" % (
                    n, pid, author, when, n, when))
                fh.write(text)
        if community:
            with open(os.path.join(out, base + "-community.md"), "w", encoding="utf-8", newline="\n") as fh:
                fh.write("<!-- source-url: https://www.voidtools.com/forum/viewtopic.php?t=%s -->\n" % tid)
                fh.write("<!-- title: %s -->\n" % t["title"].replace(" - voidtools forum", ""))
                fh.write("<!-- COMMUNITY replies only - NOT official documentation. %d posts. Use only as hints to verify against official text or runtime. -->\n" % len(community))
                for n, pid, author, when, text in community:
                    fh.write("\n\n---\n<!-- post %s id=%s author=%s time=%s -->\n\n## Post %s - %s - %s\n\n" % (
                        n, pid, author, when, n, author, when))
                    fh.write(text)
        struct = {k: sum(len(vp["skeleton"][k]) for vp in void_posts)
                  for k in ("headings", "definitions", "tables", "list_items", "code_blocks")}
        index.append({
            "doc_id": "forum/t%s" % tid, "kind": "forum_topic", "title": t["title"].replace(" - voidtools forum", ""),
            "url": "https://www.voidtools.com/forum/viewtopic.php?t=%s" % tid, "accessed": "2026-11-24",
            "text_file": "docs/" + fname, "community_file": ("docs/" + base + "-community.md") if community else None,
            "page_urls": t["page_urls"], "official_posts": len(official), "community_posts": len(community),
            "official_authors": official_authors, "text_chars": sum(vp["chars"] for vp in void_posts),
            "structure": struct, "applicable_version": "1.5", "official": True,
            "audit_status": "pending", "feature_ids": [], "needs_more_investigation": None})

    community_dir = os.path.join(root, "forum-refs")
    cls_path = os.path.join(community_dir, "classification.json")
    if os.path.isdir(os.path.join(community_dir, "text")) and os.path.exists(cls_path):
        fsk = load(os.path.join(community_dir, "forum-skeleton.json"))
        community_ids = {t["topic_id"] for t in load(cls_path)["community"]}
        os.makedirs(os.path.join(out, "community"), exist_ok=True)
        for t in fsk["topics"]:
            if t["topic_id"] not in community_ids:
                continue  # official topics are taken from the main forum snapshot
            body = open(os.path.join(forum_dir, "..", "forum-refs", t["text_file"]), encoding="utf-8").read()
            chunks = sep.split(body)
            posts = [chunks[i:i + 5] for i in range(1, len(chunks), 5)]
            kept = [p for p in posts if p[2] in OFFICIAL]
            if not kept:
                continue
            tid = t["topic_id"]
            base = "community-t%s-%s" % (tid, slug(t["title"].replace(" - voidtools forum", "")))
            with open(os.path.join(out, "community", base + ".md"), "w", encoding="utf-8", newline="\n") as fh:
                fh.write("<!-- source-url: https://www.voidtools.com/forum/viewtopic.php?t=%s -->\n" % tid)
                fh.write("<!-- title: %s -->\n" % t["title"].replace(" - voidtools forum", ""))
                fh.write("<!-- COMMUNITY THREAD - not documentation. Question by %s + %d developer (void) replies of %d posts. "
                         "Developer replies are authoritative clarifications; verify anything else against official docs or runtime. -->\n" % (
                             posts[0][2] if posts else "?", len(kept), len(posts)))
                if posts:
                    fh.write("\n\n---\n<!-- question author=%s time=%s -->\n\n## Question - %s\n\n" % (
                        posts[0][2], posts[0][3], posts[0][2]))
                    fh.write(posts[0][4])
                for n, pid, author, when, text in kept:
                    fh.write("\n\n---\n<!-- reply id=%s time=%s -->\n\n## Developer reply - %s\n\n" % (pid, when, when))
                    fh.write(text)
            index.append({
                "doc_id": "community/t%s" % tid, "kind": "community_thread",
                "title": t["title"].replace(" - voidtools forum", ""),
                "url": "https://www.voidtools.com/forum/viewtopic.php?t=%s" % tid, "accessed": "2026-11-24",
                "text_file": "docs/community/" + base + ".md", "developer_replies": len(kept), "posts_fetched": len(posts),
                "official_authors": sorted({p[2] for p in kept}), "text_chars": sum(len(p[4]) for p in kept),
                "structure": {k: 0 for k in ("headings", "definitions", "tables", "list_items", "code_blocks")},
                "applicable_version": "1.5", "official": False, "audit_status": "not-applicable",
                "audit_note": "community thread with developer replies: indexed for clarification lookup, not a specification page",
                "feature_ids": [], "needs_more_investigation": None})

    json.dump({"generated_at": datetime.datetime.now(datetime.timezone.utc).isoformat(timespec="seconds"),
               "documents": index}, open(os.path.join(root, "DOCS-INDEX.json"), "w", encoding="utf-8", newline="\n"),
              indent=1, ensure_ascii=False)
    kinds = {}
    for d in index:
        kinds[d["kind"]] = kinds.get(d["kind"], 0) + 1
    lines = ["# Everything official documentation index (snapshot %s)" % "2026-11-24", "",
             "Local text copies of every official page fetched on 2026-11-24. Cite the URL and the heading, not the local file.", "",
             "| doc_id | Title | Version | Chars | H | Def | Tbl | Li | Code | File |", "| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |"]
    for d in sorted(index, key=lambda x: (x["kind"], x["doc_id"])):
        if d["kind"] == "community_thread":
            continue
        s = d["structure"]
        lines.append("| %s | %s | %s | %d | %d | %d | %d | %d | %d | %s |" % (
            d["doc_id"], d["title"], d["applicable_version"], d["text_chars"], s["headings"], s["definitions"],
            s["tables"], s["list_items"], s["code_blocks"], d["text_file"]))
    with open(os.path.join(root, "DOCS-INDEX.md"), "w", encoding="utf-8", newline="\n") as fh:
        fh.write("\n".join(lines) + "\n")
    print("documents=%d %s total_chars=%d" % (len(index), kinds, sum(d["text_chars"] for d in index)))
    for d in sorted(index, key=lambda x: -x["text_chars"])[:25]:
        s = d["structure"]
        print("%7d  %-52s H%-4d D%-5d T%-4d L%-5d C%-4d %s" % (d["text_chars"], d["doc_id"], s["headings"],
              s["definitions"], s["tables"], s["list_items"], s["code_blocks"], d["title"]))


if __name__ == "__main__":
    main()
