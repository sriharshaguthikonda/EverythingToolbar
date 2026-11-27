#!/usr/bin/env python3
"""Convert snapshotted HTML to markdown-ish text plus a structural skeleton (stdlib only).

Subcommands:
  support SNAPSHOT_DIR   convert every page in SNAPSHOT_DIR/manifest.json -> text/*.md + skeleton.json
  forum   SNAPSHOT_DIR   convert phpBB topics -> text/<topic>.md + forum-skeleton.json

Text conventions:
  `#`..`######`   real <h1>..<h6> headings, suffixed with their HTML id: {#id}
  **text**        a standalone bold/underlined line (definition term or forum pseudo-heading)
  {{#id}}         HTML id of the element that follows (anchor for citations)
  > NOTE: text    a voidtools "wikiwarn" box, e.g. "Requires Everything 1.5"
"""
import argparse
import datetime
import hashlib
import json
import os
import re
import sys
from html.parser import HTMLParser

HEADINGS = {"h1", "h2", "h3", "h4", "h5", "h6"}
VOID = {"br", "hr", "img", "input", "meta", "link", "col", "wbr", "area", "base", "embed", "source", "track", "param"}
SKIP = {"script", "style", "noscript", "template", "button", "select", "svg"}
INLINE = {"a", "code", "span", "strong", "b", "em", "i", "u", "small", "sup", "sub", "font", "label", "abbr", "cite",
          "mark", "s", "time", "big", "tt", "kbd", "var", "nobr"}
EMPH = {"strong", "b"}
BLANK_AFTER = {"p", "blockquote", "dl", "table", "pre", "ul", "ol", "center", "form", "section", "article"}
MARKER = re.compile(r"\{\{#[^}]*\}\}\s*")


def collapse(text):
    return " ".join(text.split())


def clean(text):
    return collapse(MARKER.sub(" ", text))


def extract_div(html, start_idx):
    """Inner HTML of the <div ...> whose opening tag starts at start_idx."""
    i = html.find(">", start_idx) + 1
    depth = 1
    for m in re.finditer(r"<div\b|</div>", html[i:]):
        if m.group(0) == "</div>":
            depth -= 1
            if depth == 0:
                return html[i:i + m.start()]
        else:
            depth += 1
    return html[i:]


class Converter(HTMLParser):
    """Turns one HTML fragment into markdown-ish lines and a structural skeleton."""

    def __init__(self):
        super().__init__(convert_charrefs=True)
        self.lines = []
        self.buf = []              # [text, is_emph]
        self.stack = []
        self.emph = 0
        self.list_stack = []
        self.tables = []
        self.pre = None
        self.head = None
        self.in_skip = 0
        self.path = []             # [(level, text, id)]
        self.dt = None
        self.li = None
        self.warn = None
        self.warn_depth = None
        self.pending_prefix = None
        self.dl_classes = []
        self.pending_note = None
        self.sk = {"headings": [], "bold_lines": [], "definitions": [], "tables": [], "code_blocks": [],
                   "list_items": [], "notes": [], "anchors": []}

    # -- helpers -------------------------------------------------------
    def section(self):
        return self.path[-1][1] if self.path else ""

    def tag_item(self, item):
        if self.pending_note:
            item["note"] = self.pending_note
            self.pending_note = None
        return item

    def flush(self):
        text = collapse("".join(c[0] for c in self.buf))
        emph_all = any(c[1] for c in self.buf) and all(c[1] or not c[0].strip() for c in self.buf)
        self.buf = []
        if text:
            prefix = self.pending_prefix or ""
            self.pending_prefix = None
            if emph_all and len(text) <= 120:
                self.lines.append(prefix + "**" + text + "**")
                m = re.search(r"\{\{#([^}]*)\}\}", text)
                self.sk["bold_lines"].append({"text": clean(text), "anchor": m.group(1) if m else None,
                                              "section": self.section()})
            else:
                self.lines.append(prefix + text)

    def emit(self, line=""):
        self.flush()
        self.lines.append(line)

    def finish_pre(self):
        text = "".join(self.pre).strip("\n")
        self.pre = None
        self.lines.extend(["```"] + text.splitlines() + ["```", ""])
        self.sk["code_blocks"].append(self.tag_item({"section": self.section(), "text": text[:6000]}))

    def finish_heading(self):
        level, hid, parts = self.head
        self.head = None
        text = collapse("".join(parts))
        while self.path and self.path[-1][0] >= level:
            self.path.pop()
        self.path.append((level, text, hid))
        self.lines.append("")
        self.lines.append("#" * level + " " + text + (" {#%s}" % hid if hid else ""))
        self.sk["headings"].append(self.tag_item({"level": level, "id": hid, "text": text}))

    def finish_li(self):
        if self.li is not None:
            text = clean("".join(self.li["parts"]))
            if text:
                self.sk["list_items"].append(self.tag_item({"section": self.li["section"], "text": text[:500],
                                                            "depth": self.li["depth"]}))
            self.li = None

    def finish_table(self):
        t = self.tables.pop()
        rows = [[clean(c) for c in r] for r in t["rows"] if r]
        self.lines.append("")
        ncol = max((len(r) for r in rows), default=0)
        if ncol > 1:
            for n, r in enumerate(rows):
                cells = [c.replace("|", "\\|") for c in r] + [""] * (ncol - len(r))
                self.lines.append("| " + " | ".join(cells) + " |")
                if n == 0:
                    self.lines.append("|" + "---|" * ncol)
        else:
            for r in rows:
                self.lines.append("- " + r[0])
        self.lines.append("")
        self.sk["tables"].append(self.tag_item({"section": self.section(), "ncols": ncol, "rows": rows}))

    def finish_warn(self):
        text = collapse("".join(self.warn))
        self.warn = None
        self.lines.append("> NOTE: " + text)
        self.sk["notes"].append({"section": self.section(), "text": text})
        if re.match(r"Requires Everything 1\.5", text):
            self.pending_note = text

    def implicit_close(self, tag):
        stops = {"li": {"ul", "ol"}, "dt": {"dl"}, "dd": {"dl"}, "tr": {"table", "tbody", "thead", "tfoot"},
                 "td": {"tr"}, "th": {"tr"}}
        stop = stops.get(tag, set())
        while self.stack and self.stack[-1][0] not in stop:
            t, e = self.stack.pop()
            self._end(t, e)

    def div_depth(self):
        return sum(1 for t, _ in self.stack if t == "div")

    def text(self, data, emph=None):
        """Route one chunk of text to whichever sink is active."""
        if self.in_skip or not data:
            return
        if emph is None:
            emph = self.emph > 0
        if self.pre is not None:
            self.pre.append(data)
            return
        if self.head is not None:
            self.head[2].append(data)
            return
        if self.dt is not None:
            self.dt[1].append(data)
            return
        if self.warn is not None and self.div_depth() > self.warn_depth:
            self.warn.append(data)
            return
        if self.tables and self.tables[-1]["cell"] is not None:
            self.tables[-1]["cell"].append(data)
            return
        if self.li is not None and len(self.list_stack) == self.li["depth"]:
            self.li["parts"].append(data)
        self.buf.append([data, bool(emph)])

    # -- parser events -------------------------------------------------
    def handle_starttag(self, tag, attrs):
        a = dict(attrs)
        cls = a.get("class") or ""
        style = a.get("style") or ""
        if tag in SKIP:
            self.flush()
            self.in_skip += 1
            self.stack.append((tag, False))
            return
        if tag in VOID:
            if tag == "br":
                if self.tables and self.tables[-1]["cell"] is not None:
                    self.tables[-1]["cell"].append(" / ")
                else:
                    self.flush()
            elif tag == "hr":
                self.emit("---")
            elif tag == "img":
                alt = a.get("alt") or ""
                if alt and "smilies" not in cls:
                    self.text("[image: %s]" % alt, False)
            return
        if tag in ("li", "dt", "dd", "tr", "td", "th"):
            self.implicit_close(tag)
        if tag not in INLINE:
            self.flush()
        eflag = tag in EMPH or (tag == "span" and "underline" in style)
        self.stack.append((tag, eflag))
        if eflag:
            self.emph += 1
        hid = a.get("id")
        if hid and tag not in HEADINGS:
            self.sk["anchors"].append({"tag": tag, "id": hid, "section": self.section()})
            self.text("{{#%s}} " % hid, False)
        if tag in HEADINGS:
            self.head = [int(tag[1]), hid, []]
        elif tag in ("ul", "ol"):
            self.list_stack.append([tag, 0])
        elif tag == "li":
            if not self.list_stack:  # stray <li> outside any list
                self.list_stack.append(["ul", 0])
            self.list_stack[-1][1] += 1
            kind, n = self.list_stack[-1]
            depth = len(self.list_stack)
            self.pending_prefix = "  " * (depth - 1) + ("- " if kind == "ul" else "%d. " % n)
            self.li = {"section": self.section(), "depth": depth, "parts": []}
        elif tag == "pre":
            self.pre = []
        elif tag == "code" and self.dl_classes and self.dl_classes[-1] == "codebox":
            self.pre = []
        elif tag == "code":
            self.text("`", False)
        elif tag == "table":
            self.tables.append({"rows": [], "row": None, "cell": None})
        elif tag == "tr" and self.tables:
            self.tables[-1]["row"] = []
        elif tag in ("td", "th") and self.tables:
            if self.tables[-1]["row"] is None:
                self.tables[-1]["row"] = []
            self.tables[-1]["cell"] = []
        elif tag == "dl":
            self.dl_classes.append("codebox" if "codebox" in cls else "")
        elif tag == "dt" and (not self.dl_classes or self.dl_classes[-1] != "codebox"):
            self.dt = [hid, []]
        elif tag == "div" and "wikiwarn" in cls:
            self.warn = []
            self.warn_depth = self.div_depth() - 1

    def handle_endtag(self, tag):
        if tag in VOID:
            return
        if any(t == tag for t, _ in self.stack):
            while self.stack:
                t, e = self.stack.pop()
                self._end(t, e)
                if t == tag:
                    break
        # stray end tags are ignored

    def _end(self, tag, eflag=False):
        if tag in SKIP:
            self.in_skip -= 1
            return
        if tag in INLINE:
            if eflag:
                self.emph -= 1
            if tag == "code":
                if self.pre is not None:
                    self.finish_pre()
                else:
                    self.text("`", False)
            return
        self.flush()
        if tag in HEADINGS and self.head is not None:
            self.finish_heading()
        elif tag in ("ul", "ol"):
            self.finish_li()
            if self.list_stack:
                self.list_stack.pop()
        elif tag == "li":
            self.finish_li()
        elif tag == "pre" and self.pre is not None:
            self.finish_pre()
        elif tag == "table" and self.tables:
            self.finish_table()
        elif tag == "tr" and self.tables:
            t = self.tables[-1]
            if t["cell"] is not None:
                t["row"].append("".join(t["cell"]))
                t["cell"] = None
            if t["row"]:
                t["rows"].append(t["row"])
            t["row"] = None
        elif tag in ("td", "th") and self.tables and self.tables[-1]["cell"] is not None:
            t = self.tables[-1]
            t["row"].append("".join(t["cell"]))
            t["cell"] = None
        elif tag == "dt" and self.dt is not None:
            hid, parts = self.dt
            self.dt = None
            text = collapse("".join(parts))
            if text:
                self.lines.append("**%s**%s" % (text, " {#%s}" % hid if hid else ""))
                self.sk["definitions"].append(self.tag_item({"id": hid, "term": clean(text), "section": self.section()}))
        elif tag == "dd":
            self.lines.append("")
        elif tag == "dl":
            if self.dl_classes:
                self.dl_classes.pop()
        elif tag == "div" and self.warn is not None and self.div_depth() == self.warn_depth:
            self.finish_warn()
        if tag in BLANK_AFTER:
            self.lines.append("")

    def handle_data(self, data):
        self.text(data)

    def result(self):
        self.close()
        while self.stack:
            t, e = self.stack.pop()
            self._end(t, e)
        self.flush()
        lines = [ln.rstrip() for ln in self.lines]
        out = []
        for ln in lines:  # squeeze runs of blank lines
            if ln == "" and (not out or out[-1] == ""):
                continue
            out.append(ln)
        return "\n".join(out).strip() + "\n", self.sk


def convert_fragment(html):
    c = Converter()
    c.feed(html)
    return c.result()


def main_region(html):
    m = re.search(r'<div class="wikicontent"', html)
    if m:
        return extract_div(html, m.start()), "wikicontent"
    b = re.search(r"<body[^>]*>", html, re.I)
    if not b:
        return html, "no-body"
    body = html[b.end():]
    end = body.lower().rfind("</body>")
    if end >= 0:
        body = body[:end]
    # strip repeated site chrome when there is no wikicontent container
    body = re.sub(r'<div class="top">.*?<div class="endmenuitem"></div>', '', body, count=1, flags=re.S)
    body = re.sub(r'<div class="bot">.*$', '', body, count=1, flags=re.S)
    return body, "body"


def cmd_support(d):
    manifest = json.load(open(os.path.join(d, "manifest.json"), encoding="utf-8"))
    os.makedirs(os.path.join(d, "text"), exist_ok=True)
    # canonical URL per identical body: prefer the trailing-slash variant
    by_hash = {}
    for p in manifest["pages"]:
        by_hash.setdefault(p["sha256"], []).append(p)
    pages, dups, errors = [], [], []
    for h, group in by_hash.items():
        group.sort(key=lambda p: (not p["url"].endswith("/"), p["url"]))
        canon, rest = group[0], group[1:]
        try:
            html = open(os.path.join(d, canon["file"]), encoding="utf-8", errors="replace").read()
            region, how = main_region(html)
            text, sk = convert_fragment(region)
        except Exception as e:  # keep going; report the page instead of losing the whole run
            errors.append({"url": canon["url"], "error": "%s: %s" % (type(e).__name__, e)})
            continue
        name = hashlib.sha1(canon["url"].encode()).hexdigest()[:16] + ".md"
        with open(os.path.join(d, "text", name), "w", encoding="utf-8", newline="\n") as fh:
            fh.write("<!-- source-url: %s -->\n<!-- fetched-at: %s -->\n<!-- title: %s -->\n\n" %
                     (canon["url"], canon["fetched_at"], canon["title"]))
            fh.write(text)
        sk.update({"url": canon["url"], "title": canon["title"], "text_file": "text/" + name, "region": how,
                   "html_sha256": h, "text_chars": len(text), "fetched_at": canon["fetched_at"],
                   "depth": canon["depth"], "discovered_from": canon["discovered_from"]})
        pages.append(sk)
        for r in rest:
            dups.append({"url": r["url"], "same_as": canon["url"]})
    pages.sort(key=lambda p: p["url"])
    out = {"generated_at": datetime.datetime.now(datetime.timezone.utc).isoformat(timespec="seconds"),
           "pages": pages, "duplicate_urls": dups,
           "skipped": manifest["skipped"], "failed": manifest["failed"], "convert_errors": errors}
    with open(os.path.join(d, "skeleton.json"), "w", encoding="utf-8", newline="\n") as fh:
        json.dump(out, fh, indent=1, ensure_ascii=False)
    tot = lambda k: sum(len(p[k]) for p in pages)
    print("support pages=%d dups=%d headings=%d bold=%d definitions=%d tables=%d list_items=%d code=%d notes=%d "
          "anchors=%d errors=%d" % (
              len(pages), len(dups), tot("headings"), tot("bold_lines"), tot("definitions"), tot("tables"),
              tot("list_items"), tot("code_blocks"), tot("notes"), tot("anchors"), len(errors)))
    for e in errors:
        print("CONVERT_ERROR", e["url"], e["error"])


POST_SPLIT = re.compile(r'<div id="p(\d+)" class="post has-profile')


def cmd_forum(d):
    manifest = json.load(open(os.path.join(d, "manifest.json"), encoding="utf-8"))
    os.makedirs(os.path.join(d, "text"), exist_ok=True)
    topics = {}
    for p in manifest["pages"]:
        m = re.search(r"[?&]t=(\d+)", p["url"])
        start = re.search(r"[?&]start=(\d+)", p["url"])
        tid = m.group(1) if m else re.sub(r"\W", "_", p["url"])
        topics.setdefault(tid, {"title": p["title"], "pages": []})["pages"].append(
            (int(start.group(1)) if start else 0, p))
    out = []
    for tid, t in sorted(topics.items(), key=lambda kv: kv[1]["pages"][0][1]["discovered_from"] or ""):
        posts, page_urls = [], []
        for _, p in sorted(t["pages"]):
            page_urls.append(p["url"])
            html = open(os.path.join(d, p["file"]), encoding="utf-8", errors="replace").read()
            parts = POST_SPLIT.split(html)
            for i in range(1, len(parts), 2):
                pid, chunk = parts[i], parts[i + 1]
                am = re.search(r'class="username[^"]*"[^>]*>([^<]+)</a>', chunk)
                tm = re.search(r'<time datetime="([^"]+)"', chunk)
                ci = chunk.find('<div class="content">')
                content_html = extract_div(chunk, ci) if ci >= 0 else ""
                text, sk = convert_fragment(content_html)
                posts.append({"id": pid, "author": collapse(am.group(1)) if am else "",
                              "time": tm.group(1) if tm else "", "text": text, "skeleton": sk, "chars": len(text)})
        name = "t%s.md" % tid
        with open(os.path.join(d, "text", name), "w", encoding="utf-8", newline="\n") as fh:
            for n, post in enumerate(posts, 1):
                fh.write("\n\n<!-- post %d id=%s author=%s time=%s -->\n\n## Post %d - %s - %s\n\n" % (
                    n, post["id"], post["author"], post["time"], n, post["author"], post["time"]))
                fh.write(post["text"])
        authors = {}
        for post in posts:
            authors[post["author"]] = authors.get(post["author"], 0) + 1
        out.append({"topic_id": tid, "title": t["title"], "text_file": "text/" + name, "page_urls": page_urls,
                    "authors": authors,
                    "posts": [{k: v for k, v in post.items() if k != "text"} for post in posts]})
    with open(os.path.join(d, "forum-skeleton.json"), "w", encoding="utf-8", newline="\n") as fh:
        json.dump({"generated_at": datetime.datetime.now(datetime.timezone.utc).isoformat(timespec="seconds"),
                   "topics": out}, fh, indent=1, ensure_ascii=False)
    for t in out:
        print("t=%s posts=%d chars=%d authors=%s | %s" % (
            t["topic_id"], len(t["posts"]), sum(p["chars"] for p in t["posts"]),
            sorted(t["authors"].items(), key=lambda kv: -kv[1])[:4], t["title"]))


if __name__ == "__main__":
    ap = argparse.ArgumentParser()
    ap.add_argument("mode", choices=["support", "forum"])
    ap.add_argument("dir")
    args = ap.parse_args()
    (cmd_support if args.mode == "support" else cmd_forum)(args.dir)
