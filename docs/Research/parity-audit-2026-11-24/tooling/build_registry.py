#!/usr/bin/env python3
"""Build the feature-registry skeleton from hand-authored capability stubs plus documented item lists.

Usage: python -I build_registry.py AUDIT_DIR REPO
  stubs:   AUDIT_DIR/registry-src/*.txt        (pipe-separated capability stubs, one per line)
  docs:    AUDIT_DIR/DOCS-INDEX.json, docs/*.md, voidtools-snapshot/skeleton.json, forum-skeleton.json
  output:  AUDIT_DIR/REGISTRY-SKELETON.json / .md        features only (no verbatim documentation text)
           AUDIT_DIR/REGISTRY-ITEMS.json                  nested documented item tables
           AUDIT_DIR/REGISTRY-EXCERPTS.json               verbatim doc excerpts per feature (scratch, never committed)
"""
import collections
import glob
import html as HTML
import json
import os
import re
import subprocess
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402

FAMILY_TITLE = {
    "SEARCH": "Search", "UI": "User interface", "RESULTS": "Results and sorting", "PROPERTY": "Properties",
    "ACTION": "File operations", "SETTINGS": "Settings, indexing and backend",
    "BOOKMARK": "Bookmarks, filters, sessions and history", "SDK": "SDK, IPC and command line",
    "STABILITY": "Stability (fork)", "EXTRA": "Fork enhancements"}
VERSIONS = {"1.4": "1.4", "1.5": "1.5", "both": "1.4+1.5", "fork": "n/a (fork requirement)"}
SURF = {"both": ["compact", "expanded"], "compact": ["compact"], "expanded": ["expanded"], "backend": [], "n/a": []}
MARK = re.compile(r"\{\{#[^}]*\}\}\s*")
TABLE_OF = {  # item generator class -> item table name
    "search_functions": "search_functions", "search_syntax": "search_syntax", "search_modifiers": "search_modifiers",
    "search_commands_15": "search_commands_15", "search_commands_14": "search_commands_14", "preprocessor": "preprocessor",
    "options": "options_controls", "ini": "ini_keys", "cli_es": "cli_es_options", "cli_everything": "cli_everything_options",
    "sdk2": "sdk2_functions", "sdk3": "sdk3_functions", "shortcuts15": "keyboard_shortcuts_15", "commandids": "command_ids"}


def load(path):
    return json.load(open(path, encoding="utf-8"))


def text_file(root, doc):
    path = os.path.join(root, doc["text_file"])
    return open(path, encoding="utf-8").read() if os.path.exists(path) else ""


def anchor_excerpt(text, anchor, limit=700):
    if anchor is None:  # document-level reference: opening text of the document
        body = re.sub(r"<!--.*?-->\n", "", text)
        body = re.sub(r"^## Post.*\n", "", body, flags=re.M)
        return MARK.sub(" ", body).strip()[:limit]
    m = re.search(r"\{\{#" + re.escape(anchor) + r"\}\}", text) or re.search(r"\{#" + re.escape(anchor) + r"\}", text)
    if not m:
        return None
    rest = text[m.end():]
    n = re.search(r"\n\{\{#|\n#{1,6} |\n---\n", rest)
    if n and n.start() > 1:
        rest = rest[:n.start()]
    else:  # heading is followed directly by anchored definitions: keep a fixed window
        rest = rest[:1200]
    body = MARK.sub(" ", rest).strip()
    body = re.sub(r"\n{2,}", "\n", body)
    return body[:limit]


def main():
    root, repo = sys.argv[1], sys.argv[2]
    docs = {d["doc_id"]: d for d in load(os.path.join(root, "DOCS-INDEX.json"))["documents"]}
    sup = load(os.path.join(root, "voidtools-snapshot", "skeleton.json"))
    sup_pages = {}
    for p in sup["pages"]:
        name = re.sub(r"^https://www\.voidtools\.com/", "", p["url"]).strip("/")
        parts = name.split("/")
        key = "-".join(parts[1:]) if parts[:1] == ["support"] else "-".join(parts)
        sup_pages["support/" + key] = p
    fmap = load(os.path.join(root, "SOURCE-MAP.json")) if os.path.exists(os.path.join(root, "SOURCE-MAP.json")) else {}
    texts = {did: text_file(root, d) for did, d in docs.items()}
    tables = collections.OrderedDict()   # table name -> {item key: item}
    problems = []

    def add(table, key, item):
        tbl = tables.setdefault(table, collections.OrderedDict())
        if key not in tbl:
            tbl[key] = item
        return key

    def item_defs(page_key, section, table):
        page = sup_pages[page_key]
        out = []
        for d in page["definitions"]:
            if d["section"] != section:
                continue
            key = add(table, d["term"], {"key": d["term"], "name": d["term"], "doc_id": page_key, "anchor": d["id"],
                                         "everything_version": "1.5" if (d.get("note") or "").startswith("Requires Everything 1.5") else "1.4+1.5",
                                         "section": section})
            out.append(key)
        return out

    def item_anchor_lines(doc_id, table):
        out, seen = [], set()
        lines = texts[doc_id].split("\n")
        for n, line in enumerate(lines):
            m = re.match(r"^\{\{#([^}]*)\}\}\s*(.+)$", line)
            if not (m and m.group(2).strip()):
                continue
            key = m.group(2).strip()
            desc = ""
            if n + 1 < len(lines) and lines[n + 1].strip() and not lines[n + 1].startswith("{{#"):
                desc = lines[n + 1].strip()
            if key in seen:
                continue
            seen.add(key)
            add(table, key, {"key": key, "name": key, "doc_id": doc_id, "anchor": m.group(1), "everything_version": "1.5",
                             "summary": desc[:200]})
            out.append(key)
        return out

    def item_bold_lines(doc_id, table):
        out, seen = [], set()
        for line in texts[doc_id].split("\n"):
            m = re.match(r"^\*\*(.+?)\*\*$", line)
            if m and m.group(1) not in seen:
                seen.add(m.group(1))
                add(table, m.group(1), {"key": m.group(1), "name": m.group(1), "doc_id": doc_id, "anchor": None,
                                        "everything_version": "1.4"})
                out.append(m.group(1))
        return out

    def item_shortcuts_15(table):
        html_dir = os.path.join(root, "voidtools-forum")
        man = load(os.path.join(html_dir, "manifest.json"))
        page = [p for p in man["pages"] if re.search(r"[?&]t=10628(&|$)", p["url"])][0]
        html = open(os.path.join(html_dir, page["file"]), encoding="utf-8", errors="replace").read()
        out, section, keys = [], "", []
        rx = (r'<span id="([^"]*)" style="font-size:130%"><span style="text-decoration:underline">([^<]+)</span></span>|'
              r'<span style="margin-left:32px[^"]*"><span id="(\d+)" style="font-size:130%">([^<]+)</span></span>|'
              r'<span style="margin-left:32px[^"]*"><span style="margin-left:32px[^"]*">([^<]+)</span></span>')
        for m in re.finditer(rx, html):
            if m.group(2):
                section = m.group(2).strip()
            elif m.group(4):
                keys.append((m.group(4).strip(), m.group(3)))
            elif m.group(5):
                desc = m.group(5).strip()
                key = add(table, "%s | %s" % (section, desc), {
                    "key": "%s | %s" % (section, desc), "name": desc, "menu": section, "shortcuts": [k for k, _ in keys],
                    "anchor": keys[0][1] if keys else None, "doc_id": "forum/t10628", "everything_version": "1.5"})
                out.append(key)
                keys = []
        return out

    def item_command_ids(table):
        out, seen = [], set()
        for line in texts["forum/t14491"].split("\n"):
            m = re.match(r"^\|\s*(UI_ID_[A-Z0-9_]+)\s*\|\s*(\d+)\s*\|", line)
            if m and m.group(1) not in seen:
                seen.add(m.group(1))
                nm = m.group(1)[6].lower() + re.sub(r"_+", " ", m.group(1)[7:]).lower()
                key = add(table, m.group(1), {"key": m.group(1), "name": nm, "number": int(m.group(2)), "doc_id": "forum/t14491",
                                              "everything_version": "1.5"})
                out.append(key)
        return out

    def item_ini(table):
        out = []
        for n, line in enumerate(texts["forum/t9994"].split("\n")):
            m = re.match(r"^\{\{#([^}]*)\}\}\s*([a-z0-9_]+)\s*$", line)
            if m:
                key = add(table, m.group(2), {"key": m.group(2), "name": m.group(2), "doc_id": "forum/t9994", "anchor": m.group(1),
                                              "everything_version": "1.5"})
                out.append(key)
        return out

    def item_sdk(header, table):
        key = "EverythingSDK3/include/Everything3.h" if header.endswith("3.h") else "EverythingSDK/include/Everything.h"
        fns = fmap["headers"].get(key) or {}
        out = []
        for name, v in sorted(fns.items()):
            k = add(table, name, {"key": name, "name": name, "doc_id": "repo:" + key, "anchor": "L%d" % v["line"],
                                  "everything_version": "1.5" if header.endswith("3.h") else "1.4", "signature": v["decl"][-160:],
                                  "toolbar_production_references": len(v["production_uses"])})
            out.append(k)
        return out

    def forum_html(topic):
        man = load(os.path.join(root, "voidtools-forum", "manifest.json"))
        page = [p for p in man["pages"] if re.search(r"[?&]t=%d(&|$)" % topic, p["url"])][0]
        return open(os.path.join(root, "voidtools-forum", page["file"]), encoding="utf-8", errors="replace").read()

    HEADING = (r'<span id="([^"]+)" style="font-size:130%"><span style="text-decoration:underline">([^<]+)</span></span>|'
               r'<span id="([^"]+)" style="font-size:130%">([^<]+)</span>')

    def item_forum_options(topic, table, section_filter):
        """Options of an Everything 1.5 reference topic (forum) join the 1.4 option table of the same tool: new options
        are added with version 1.5, options documented on both pages keep the 1.4 item marked 1.4+1.5.
        A section heading is either a nested underlined heading or a heading whose anchor the topic's contents list links to."""
        page = forum_html(topic)
        did = "forum/t%d" % topic
        toc = collections.OrderedDict()
        first = re.search(r'<span id="[^"]+" style="font-size:130%">', page)
        for m in re.finditer(r'<a href="#([^"]+)" class="postlink">([^<]+)</a>', page[:first.start() if first else 0]):
            toc[m.group(1)] = HTML.unescape(m.group(2)).strip()
        out, section = [], None
        for m in re.finditer(HEADING, page):
            if m.group(2):
                section = m.group(2).strip()
                continue
            if m.group(3) in toc:
                section = toc[m.group(3)]
                continue
            key = HTML.unescape(m.group(4)).strip()
            if section in (None, "Syntax", "Download", "Usage"):
                continue
            existing = tables.get(table, {}).get(key)
            if existing:
                existing["everything_version"] = "1.4+1.5"
                existing.setdefault("also_documented", []).append("%s#%s" % (did, m.group(3)))
                existing.setdefault("section_1_5", section)
            else:
                add(table, key, {"key": key, "name": key, "doc_id": did, "anchor": m.group(3), "everything_version": "1.5",
                                 "section": section})
            out.append(key)
        if section_filter:
            wanted = [s.strip().lower() for s in section_filter.split(",")]
            out = [k for k in out if (tables[table][k].get("section_1_5") or tables[table][k].get("section") or "").lower() in wanted]
        return out

    def item_modifiers_15(table):
        """Everything 1.5 search modifiers (forum topic 10860); a modifier documented on both pages keeps one item marked 1.4+1.5."""
        out = []
        for m in re.finditer(HEADING, forum_html(10860)):
            if m.group(2):
                continue
            key = HTML.unescape(m.group(4)).strip()
            if not key.endswith(":") or not re.match(r"^[^\s]+$", key):
                continue  # prose headings and multi-word aliases are not modifiers
            existing = tables.get(table, {}).get(key)
            if existing:
                existing["everything_version"] = "1.4+1.5"
                existing.setdefault("also_documented", []).append("forum/t10860#" + m.group(3))
            else:
                add(table, key, {"key": key, "name": key, "doc_id": "forum/t10860", "anchor": m.group(3), "everything_version": "1.5"})
            out.append(key)
        return out

    def items_for(spec):
        """Returns (table_name, [item keys]) or (None, []). Several generators may be joined with '+'."""
        if spec in ("-", ""):
            return None, []
        table, keys = None, []
        for part in spec.split("+"):
            t, k = one_generator(part.strip())
            if table is None:
                table = t
            elif t and t != table:
                raise SystemExit("generator %s yields table %s, expected %s" % (part, t, table))
            keys += k
        return table, keys

    def one_generator(spec):
        """Returns (table_name, [item keys]) or (None, []) for one generator."""
        if spec in ("-", ""):
            return None, []
        kind, _, arg = spec.partition(":")
        if kind == "defs":
            page, section = arg.split("#", 1)
            short = re.sub(r"^support/everything-", "", page)
            table = "options_controls" if short == "options" else ("cli_es_options" if short == "command_line_interface" else
                                                                   "cli_everything_options" if short == "command_line_options" else
                                                                   "search_modifiers" if short == "search_modifiers" else "search_syntax")
            return table, item_defs(page, section, table)
        if kind == "defsall":
            return "ini_keys", item_defs_all(arg)
        if kind == "lines":
            table = "search_commands_15" if "t10091" in arg else "preprocessor"
            return table, item_anchor_lines(arg, table)
        if kind == "bold":
            return "search_commands_14", item_bold_lines(arg, "search_commands_14")
        if kind == "shortcuts15":
            keys = item_shortcuts_15("keyboard_shortcuts_15")
            if arg:
                keys = [k for k in keys if tables["keyboard_shortcuts_15"][k]["menu"].lower() == arg.lower()]
            return "keyboard_shortcuts_15", keys
        if kind == "commandids":
            return "command_ids", item_command_ids("command_ids")
        if kind == "ini15":
            return "ini_keys", item_ini("ini_keys")
        if kind == "sdk2":
            return "sdk2_functions", item_sdk("Everything.h", "sdk2_functions")
        if kind == "sdk3":
            return "sdk3_functions", item_sdk("Everything3.h", "sdk3_functions")
        if kind == "rowtable":
            return arg, item_rowtable(arg)
        if kind == "cliopts15":
            return "cli_everything_options", item_forum_options(10479, "cli_everything_options", arg)
        if kind == "esopts15":
            return "cli_es_options", item_forum_options(5762, "cli_es_options", arg)
        if kind == "mod15":
            return "search_modifiers", item_modifiers_15("search_modifiers")
        raise SystemExit("unknown item generator: " + spec)

    def item_rowtable(table):
        """Items imported from worker-extracted documentation rows (registry-src/row-items.json)."""
        specs = load(os.path.join(root, "registry-src", "row-items.json"))
        spec = next((s for s in specs if s["table"] == table), None)
        if not spec:
            raise SystemExit("no row-items spec for table " + table)
        out = []
        for path in sorted(glob.glob(os.path.join(root, "extract", "*.json"))):
            try:
                data = load_tolerant(path)
            except Exception:
                continue
            for o in (data if isinstance(data, list) else [data]):
                if o.get("doc_id") != spec["doc_id"]:
                    continue
                for r in o.get("rows", []):
                    if r.get("kind") != spec.get("kind"):
                        continue
                    name = (r.get("feature") or "").strip()
                    if not name:
                        continue
                    key = add(table, name, {"key": name, "name": name, "doc_id": spec["doc_id"], "anchor": r.get("anchor") or None,
                                            "everything_version": spec.get("everything_version", "1.5"),
                                            "summary": (r.get("behaviour") or "")[:200]})
                    out.append(key)
        return out

    def item_defs_all(page_key):
        table = "ini_keys"
        out = []
        for d in sup_pages[page_key]["definitions"]:
            key = add(table, d["term"], {"key": d["term"], "name": d["term"], "doc_id": page_key, "anchor": d["id"],
                                         "everything_version": "1.4", "section": d["section"]})
            out.append(key)
        return out

    counters = collections.Counter()
    features, excerpts = [], {}
    for path in sorted(glob.glob(os.path.join(root, "registry-src", "*.txt"))):
        for ln, raw in enumerate(open(path, encoding="utf-8"), 1):
            line = raw.strip()
            if not line or line.startswith("#"):
                continue
            parts = [p.strip() for p in line.split("|")]
            if len(parts) != 7:
                raise SystemExit("%s:%d expected 7 fields, got %d" % (path, ln, len(parts)))
            fam, name, version, surf, refs, spec, behaviour = parts
            if fam not in FAMILY_TITLE:
                raise SystemExit("%s:%d unknown family %s" % (path, ln, fam))
            if version not in VERSIONS or surf not in SURF:
                raise SystemExit("%s:%d bad version/surface: %s / %s" % (path, ln, version, surf))
            counters[fam] += 1
            fid = "%s-%03d" % (fam, counters[fam])
            docs_list, ex = [], []
            for ref in [r.strip() for r in refs.split(",") if r.strip()]:
                did, _, anchor = ref.partition("#")
                if did.startswith("repo:"):
                    docs_list.append({"doc_id": did, "kind": "source", "url": None, "anchor": anchor or None})
                    continue
                if did not in docs:
                    problems.append("%s:%d %s unknown doc id %s" % (os.path.basename(path), ln, fid, did))
                    continue
                d = docs[did]
                if d["kind"] == "community_thread":
                    problems.append("%s:%d %s refers to COMMUNITY thread %s (secondary evidence only)" % (
                        os.path.basename(path), ln, fid, did))
                url = d["url"] + (("#" + anchor) if anchor else "")
                docs_list.append({"doc_id": did, "kind": "official-documentation" if d["kind"] != "community_thread" else "community-thread",
                                  "url": url, "section": anchor or d["title"], "anchor": anchor or None, "accessed": d["accessed"]})
                text = anchor_excerpt(texts[did], anchor or None)
                if text:
                    ex.append("[%s%s]\n%s" % (did, ("#" + anchor) if anchor else "", text))
                elif anchor:
                    problems.append("%s:%d %s anchor not found: %s#%s" % (os.path.basename(path), ln, fid, did, anchor))
            table, keys = items_for(spec)
            if ex:
                excerpts[fid] = "\n\n".join(ex)
            features.append({
                "id": fid, "name": name, "category": FAMILY_TITLE[fam], "family": fam,
                "parity_scope": "fork" if fam in ("EXTRA", "STABILITY") else "everything",
                "description": behaviour, "everything_version": VERSIONS[version], "docs": docs_list,
                "runtime_observation": None, "implementation_status": None, "implementation_evidence": [],
                "test_evidence": [], "backend_support": None, "frontend_exposure": None, "ownership": None,
                "verification_level": [], "known_limitations": None, "missing_functionality": None,
                "recommended_approach": None, "dependencies": [], "priority": None, "complexity": None,
                "acceptance_criteria": [], "surfaces_expected": SURF[surf], "surfaces_implemented": [],
                "items": ({"table": table, "count": len(keys), "keys": keys} if table else None),
                "roadmap_phase": None, "audit_note": None})

    head = subprocess.run(["git", "-C", repo, "rev-parse", "HEAD"], capture_output=True, text=True).stdout.strip()
    out = {"schema_version": "1.0", "generated": "2026-11-24", "repo_commit": head, "families": FAMILY_TITLE,
           "features": features}
    with open(os.path.join(root, "REGISTRY-SKELETON.json"), "w", encoding="utf-8", newline="\n") as fh:
        json.dump(out, fh, indent=1, ensure_ascii=False)
    with open(os.path.join(root, "REGISTRY-ITEMS.json"), "w", encoding="utf-8", newline="\n") as fh:
        json.dump({t: list(v.values()) for t, v in tables.items()}, fh, indent=1, ensure_ascii=False)
    with open(os.path.join(root, "REGISTRY-EXCERPTS.json"), "w", encoding="utf-8", newline="\n") as fh:
        json.dump(excerpts, fh, indent=1, ensure_ascii=False)
    L = ["# Registry skeleton - %d features" % len(features), "",
         "| ID | Name | Ver | Surfaces | Items | Docs |", "| --- | --- | --- | --- | ---: | --- |"]
    for f in features:
        L.append("| %s | %s | %s | %s | %d | %s |" % (
            f["id"], f["name"], f["everything_version"], ",".join(f["surfaces_expected"]) or "-",
            f["items"]["count"] if f["items"] else 0,
            ", ".join(d["doc_id"].replace("support/everything-", "") + ("#" + d["anchor"] if d.get("anchor") else "")
                      for d in f["docs"])))
    with open(os.path.join(root, "REGISTRY-SKELETON.md"), "w", encoding="utf-8", newline="\n") as fh:
        fh.write("\n".join(L) + "\n")
    print("features=%d nested items=%d (tables: %s)" % (len(features), sum(len(v) for v in tables.values()),
                                                       ", ".join("%s=%d" % (t, len(v)) for t, v in tables.items())))
    for fam in FAMILY_TITLE:
        fs = [f for f in features if f["family"] == fam]
        print("  %-9s features=%-4d items=%d" % (fam, len(fs), sum(f["items"]["count"] for f in fs if f["items"])))
    print("problems: %d" % len(problems))
    for p in problems:
        print("  PROBLEM", p)
    print("features without doc excerpt: %d" % sum(1 for f in features if f["id"] not in excerpts))


if __name__ == "__main__":
    sys.exit(main())
