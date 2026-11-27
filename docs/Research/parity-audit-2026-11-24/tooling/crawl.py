#!/usr/bin/env python3
"""Bounded BFS crawl that stores an HTML snapshot and a link graph (stdlib only).

Usage:
  python -I crawl.py --out DIR --start URL [--start URL...]
                    --allow REGEX [--allow REGEX...] [--deny REGEX...]
                    [--max-pages N] [--delay SECONDS] [--depth N]

Output:
  DIR/raw/<sha1[:16]>.html      raw bytes as fetched
  DIR/manifest.json             pages + skipped + failed, with provenance
"""
import argparse
import datetime
import hashlib
import json
import re
import subprocess
import sys
import time
import urllib.error
import urllib.parse
import urllib.request
from html.parser import HTMLParser

UA = "Mozilla/5.0 (compatible; EverythingToolbar-parity-audit/1.0; documentation snapshot)"


class LinkParser(HTMLParser):
    def __init__(self):
        super().__init__(convert_charrefs=True)
        self.links = []
        self.title = ""
        self._href = None
        self._text = []
        self._in_title = False

    def handle_starttag(self, tag, attrs):
        a = dict(attrs)
        if tag == "a" and a.get("href"):
            self._href = a["href"]
            self._text = []
        elif tag == "title":
            self._in_title = True

    def handle_endtag(self, tag):
        if tag == "a" and self._href is not None:
            self.links.append((self._href, " ".join("".join(self._text).split())))
            self._href = None
        elif tag == "title":
            self._in_title = False

    def handle_data(self, data):
        if self._href is not None:
            self._text.append(data)
        if self._in_title:
            self.title += data


def normalize(url):
    url = url.strip()
    parts = urllib.parse.urlsplit(url)
    scheme = parts.scheme.lower()
    netloc = parts.netloc.lower()
    path = urllib.parse.quote(urllib.parse.unquote(parts.path), safe="/~:@!$&'()*+,;=.-_")
    # drop phpBB session ids and the redundant forum id so one topic page has exactly one canonical URL
    query = "&".join(kv for kv in parts.query.split("&") if kv and not kv.startswith("sid=") and kv != "f=12")
    return urllib.parse.urlunsplit((scheme, netloc, path, query, ""))


def fetch(url, timeout):
    # curl is used instead of urllib because the local Python SSL store rejects the site chain
    # ("certificate has expired") while curl's bundle verifies it.
    cmd = ["curl", "-sS", "-L", "-m", str(timeout), "-A", UA, "-o", "-",
           "-w", "\n@@META@@%{http_code}\t%{content_type}\t%{url_effective}", url]
    proc = subprocess.run(cmd, capture_output=True)
    if proc.returncode != 0:
        raise RuntimeError("curl exit %s: %s" % (proc.returncode, proc.stderr.decode("utf-8", "replace")[:200]))
    body, _, meta = proc.stdout.rpartition(b"\n@@META@@")
    parts = meta.decode("utf-8", "replace").strip("\r").split("\t")
    if len(parts) != 3:
        raise RuntimeError("unexpected curl metadata: %r" % meta[:120])
    status = int(parts[0])
    if status >= 400:
        raise urllib.error.HTTPError(url, status, "HTTP %s" % status, None, None)
    return status, parts[1], body, parts[2]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--out", required=True)
    ap.add_argument("--start", action="append", default=[])
    ap.add_argument("--start-file", action="append", default=[])
    ap.add_argument("--allow", action="append", default=[])
    ap.add_argument("--deny", action="append", default=[])
    ap.add_argument("--max-pages", type=int, default=400)
    ap.add_argument("--delay", type=float, default=0.4)
    ap.add_argument("--depth", type=int, default=6)
    ap.add_argument("--timeout", type=int, default=30)
    args = ap.parse_args()
    for path in args.start_file or []:  # one URL per line; avoids the Windows command-line length limit
        with open(path, encoding="utf-8") as fh:
            for line in fh:
                line = line.strip()
                if line and not line.startswith("#"):
                    args.start.append(line)

    allow = [re.compile(p) for p in args.allow]
    deny = [re.compile(p) for p in args.deny]
    out_dir = args.out.rstrip("/\\")
    raw_dir = out_dir + "/raw"
    import os
    os.makedirs(raw_dir, exist_ok=True)

    queue = [(normalize(u), None, 0) for u in args.start]
    seen = set(u for u, _, _ in queue)
    pages, skipped, failed = [], [], []
    all_links = {}

    while queue and len(pages) < args.max_pages:
        url, src, depth = queue.pop(0)
        if not any(p.search(url) for p in allow) or any(p.search(url) for p in deny):
            skipped.append({"url": url, "from": src, "reason": "outside allow rules"})
            continue
        try:
            status, ctype, body, final = fetch(url, args.timeout)
        except urllib.error.HTTPError as e:
            failed.append({"url": url, "from": src, "error": "HTTP %s" % e.code})
            continue
        except Exception as e:  # network, timeout, decode
            failed.append({"url": url, "from": src, "error": "%s: %s" % (type(e).__name__, e)})
            continue
        time.sleep(args.delay)
        if "html" not in ctype.lower():
            skipped.append({"url": url, "from": src, "reason": "non-HTML content-type %s" % ctype})
            continue
        key = hashlib.sha1(url.encode("utf-8")).hexdigest()[:16]
        fname = key + ".html"
        with open(raw_dir + "/" + fname, "wb") as fh:
            fh.write(body)
        text = body.decode("utf-8", errors="replace")
        parser = LinkParser()
        try:
            parser.feed(text)
        except Exception as e:
            failed.append({"url": url, "from": src, "error": "parse: %s" % e})
            continue
        links = []
        for href, label in parser.links:
            links.append({"href": href, "text": label})
        all_links[url] = links
        pages.append({
            "url": url,
            "final_url": final,
            "file": "raw/" + fname,
            "status": status,
            "content_type": ctype,
            "bytes": len(body),
            "sha256": hashlib.sha256(body).hexdigest(),
            "title": " ".join(parser.title.split()),
            "fetched_at": datetime.datetime.now(datetime.timezone.utc).isoformat(timespec="seconds"),
            "depth": depth,
            "discovered_from": src,
            "link_count": len(links),
        })
        if depth >= args.depth:
            continue
        for href, _label in parser.links:
            if href.startswith(("mailto:", "javascript:", "ftp:")):
                continue
            nxt = normalize(urllib.parse.urljoin(final, href))
            if nxt in seen:
                continue
            seen.add(nxt)
            queue.append((nxt, url, depth + 1))

    manifest = {
        "generated_at": datetime.datetime.now(datetime.timezone.utc).isoformat(timespec="seconds"),
        "start_urls": [normalize(u) for u in args.start],
        "allow": args.allow,
        "deny": args.deny,
        "pages": pages,
        "skipped": skipped,
        "failed": failed,
        "links": all_links,
    }
    with open(out_dir + "/manifest.json", "w", encoding="utf-8", newline="\n") as fh:
        json.dump(manifest, fh, indent=1, ensure_ascii=False)
    print("pages=%d skipped=%d failed=%d queued_left=%d" % (len(pages), len(skipped), len(failed), len(queue)))
    for f in failed:
        print("FAILED", f["url"], f["error"])


if __name__ == "__main__":
    sys.exit(main())
