#!/usr/bin/env python3
"""Map extracted documentation rows to registry features (completeness check).

Usage: python -I map_rows.py AUDIT_DIR [--rebuild-index]
Writes AUDIT_DIR/ROW-MAP.json and AUDIT_DIR/ROW-MAP-UNMAPPED.md.

A row is never sent outside its own document while that document has registry features, unless a manual override
or a distinctive item name says so. Mapping order:
  manual override -> excluded document -> item anchored at the row's anchor -> feature anchored at the row's anchor ->
  single (whole-document) feature of the document -> same-document lexical overlap -> document default override ->
  distinctive item name (same document first, then any) -> generic item name -> first feature of the document.
Documents without registry features (release threads, how-to topics) use the item-name chain or stay UNMAPPED.
Confidence: exact (override, excluded document, anchor, single-feature document), strong (lexical, distinctive item
name, document default), weak (generic item name, first feature of the document).
Overrides live in AUDIT_DIR/ROW-MAP-OVERRIDES*.json: {"doc#row": "SEARCH-001" | "EXCLUDED: reason", "doc": "default for the doc"}.
"""
import collections
import difflib
import glob
import json
import os
import pickle
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402

STOP = {"the", "a", "an", "and", "or", "to", "of", "in", "for", "on", "with", "when", "is", "are", "be", "by", "from", "that", "this",
        "it", "as", "at", "into", "not", "can", "use", "used", "using", "everything"}


def toks(text):
    out = []
    for t in re.split(r"[^a-z0-9]+", text.lower()):
        if not t or t in STOP:
            continue
        out.append(t[:-1] if len(t) > 4 and t.endswith("s") else t)
    return out


def overlap(a, b):
    ta, tb = toks(a), toks(b)
    if not ta or not tb:
        return 0.0
    sa, sb = set(ta), set(tb)
    inter = len(sa & sb)
    return inter / float(len(sa)) * 0.5 + inter / float(len(sb)) * 0.5 + 0.15 * difflib.SequenceMatcher(None, " ".join(ta), " ".join(tb)).ratio()


def specific(needle):
    """An item name that is unlikely to appear by accident in unrelated prose."""
    return len(needle) >= 8 or " " in needle.strip() or bool(re.search(r"[:/_$<>().=|]", needle))


def confidence(how):
    if how in ("override", "excluded-doc", "item-anchor", "anchor", "whole-doc", "only-feature-for-doc"):
        return "exact"
    if how in ("item-text", "lexical", "override-doc", "lexical-weak"):
        return "strong"
    return "weak"  # generic item name, or the first feature of the document


def build_index(root, items, key_owner):
    cache = os.path.join(root, "ROW-MAP-INDEX.pkl")
    if os.path.exists(cache) and "--rebuild-index" not in sys.argv:
        return pickle.load(open(cache, "rb"))
    item_index = []  # (needle, owner)
    for table, rows in items.items():
        for r in rows:
            owner = key_owner.get((table, r["key"]))
            if not owner:
                continue
            if table in ("ini_keys", "search_syntax", "search_modifiers", "search_modifiers_15", "search_commands_15", "search_commands_14"):
                needle = r["key"].split()[0].rstrip(":")
            elif table in ("cli_everything_options", "cli_everything_options_15", "cli_es_options"):
                needle = r["key"].split()[0].split(",")[0]
            elif table == "property_catalogue":
                continue  # property names are too short to match safely
            else:
                needle = r["name"]
            if len(needle) >= 4 and not needle.startswith("<"):
                item_index.append((needle, owner))
    item_index.sort(key=lambda x: -len(x[0]))
    gram_index = collections.defaultdict(list)  # first 4 characters -> needles (keeps the scan cheap)
    for needle, owner in item_index:
        gram_index[needle.lower()[:4]].append((needle, owner))
    pickle.dump(gram_index, open(cache, "wb"))
    return gram_index


def main():
    root = sys.argv[1]
    reg = load_tolerant(os.path.join(root, "REGISTRY-SKELETON.json"))
    items = load_tolerant(os.path.join(root, "REGISTRY-ITEMS.json"))
    overrides = {}
    for opath in sorted(glob.glob(os.path.join(root, "ROW-MAP-OVERRIDES*.json"))):
        overrides.update(load_tolerant(opath))
    by_anchor = collections.defaultdict(list)
    by_doc = collections.defaultdict(list)
    key_owner = {}
    for f in reg["features"]:
        text = f["name"] + " " + f["description"]
        for d in f["docs"]:
            by_doc[d["doc_id"]].append((f["id"], d.get("anchor"), text))
            if d.get("anchor"):
                by_anchor[(d["doc_id"], d["anchor"])].append(f["id"])
        if f["items"]:
            for k in f["items"]["keys"]:
                key_owner[(f["items"]["table"], k)] = f["id"]
    gram_index = build_index(root, items, key_owner)
    item_anchor = collections.defaultdict(set)
    for table, rows in items.items():
        for r in rows:
            if r.get("anchor"):
                owner = key_owner.get((table, r["key"]))
                if owner:
                    item_anchor[(r.get("doc_id"), r["anchor"])].add(owner)
    out, unmapped = [], []
    per_doc = collections.defaultdict(lambda: [0, 0, 0])
    for path in sorted(glob.glob(os.path.join(root, "extract", "*.json"))):
        try:
            data = load_tolerant(path)
        except ValueError as e:
            print("SKIP", os.path.basename(path), str(e)[:80])
            continue
        for o in (data if isinstance(data, list) else [data]):
            did = o.get("doc_id")
            for n, r in enumerate(o.get("rows", [])):
                anchor = (r.get("anchor") or "").strip(" {}#") or None
                key = "%s#%d" % (did, n)
                rowtext = "%s %s %s" % (r.get("feature", ""), r.get("behaviour", ""), r.get("menu_or_shortcut", ""))
                docfeats = by_doc.get(did, [])
                docids = {c[0] for c in docfeats}
                fid, how, score, needle = None, None, 0.0, None
                if key in overrides:
                    fid, how = overrides[key], "override"
                elif did in overrides and overrides[did].startswith("EXCLUDED"):
                    fid, how = overrides[did], "excluded-doc"
                elif anchor and (did, anchor) in item_anchor:
                    fid, how, score = sorted(item_anchor[(did, anchor)])[0], "item-anchor", 1.0
                if not fid and anchor and by_anchor.get((did, anchor)):
                    cands = by_anchor[(did, anchor)]
                    texts = {i: t for i, a, t in by_doc[did]}
                    best = max(cands, key=lambda c: overlap(rowtext, texts[c]))
                    fid, how, score = best, "anchor", overlap(rowtext, texts[best])
                hits = {}  # slot -> (needle, owner); slots: same (specific, same document), spec (specific), gen (generic)
                if not fid:
                    low = rowtext.lower()
                    grams = {low[i:i + 4] for i in range(max(1, len(low) - 3))}
                    cands = sorted({(nd, o) for g in grams for nd, o in gram_index.get(g, ())}, key=lambda x: -len(x[0]))
                    for nd, owner in cands:
                        if re.search(r"(?<![a-z0-9_-])" + re.escape(nd.lower()) + r"(?![a-z0-9_])", low):
                            slot = ("same" if owner in docids else "spec") if specific(nd) else "gen"
                            hits.setdefault(slot, (nd, owner))
                            if len(hits) == (3 if docfeats else 2):
                                break
                if not fid and docfeats:
                    whole = [c for c in docfeats if c[1] is None]
                    if not anchor and len(whole) == 1:
                        fid, how, score = whole[0][0], "whole-doc", 0.6
                    elif len(docfeats) == 1:
                        fid, how, score = docfeats[0][0], "only-feature-for-doc", 0.5
                    else:
                        best = max(docfeats, key=lambda c: overlap(rowtext, c[2]))
                        s = overlap(rowtext, best[2])
                        if s >= 0.42:
                            fid, how, score = best[0], "lexical", s
                        elif did in overrides:
                            fid, how, score = overrides[did], "override-doc", 0.4
                        elif "same" in hits:
                            fid, how, score, needle = hits["same"][1], "item-text", 0.8, hits["same"][0]
                        elif s >= 0.27:
                            fid, how, score = best[0], "lexical-weak", s
                        elif "gen" in hits and hits["gen"][1] in docids:
                            fid, how, score, needle = hits["gen"][1], "item-text-generic", 0.3, hits["gen"][0]
                        elif "spec" in hits:
                            fid, how, score, needle = hits["spec"][1], "item-text", 0.75, hits["spec"][0]
                        else:
                            fid, how, score = docfeats[0][0], "doc-primary", 0.25
                elif not fid and did in overrides and not str(overrides[did]).startswith("EXCLUDED"):
                    fid, how, score = overrides[did], "override-doc", 0.4
                elif not fid and "spec" in hits:
                    fid, how, score, needle = hits["spec"][1], "item-text", 0.75, hits["spec"][0]
                elif not fid and "gen" in hits:
                    fid, how, score, needle = hits["gen"][1], "item-text-generic", 0.3, hits["gen"][0]
                rec = {"row": key, "doc_id": did, "anchor": anchor, "feature": r.get("feature"), "kind": r.get("kind"),
                       "in_development": bool(r.get("in_development")), "mapped_to": fid, "how": how, "score": round(score, 2),
                       "confidence": confidence(how) if fid else None}
                if fid and not str(fid).startswith("EXCLUDED"):
                    rec["same_doc"] = fid in docids
                if needle:
                    rec["needle"] = needle
                out.append(rec)
                per_doc[did][0 if fid else 1] += 1
                if how in ("doc-primary", "item-text-generic", "lexical-weak"):
                    per_doc[did][2] += 1
                if not fid:
                    unmapped.append(rec)
    json.dump({"generated": "2026-11-26", "rows": out}, open(os.path.join(root, "ROW-MAP.json"), "w", encoding="utf-8", newline="\n"),
              indent=1, ensure_ascii=False)
    hows = collections.Counter(r["how"] for r in out)
    conf = collections.Counter(r["confidence"] for r in out if r["mapped_to"])
    weak_docs = collections.Counter(r["doc_id"] for r in out if r["confidence"] == "weak")
    cross = sum(1 for r in out if r.get("same_doc") is False)
    print("confidence:", dict(conf), "| rows mapped outside their own document:", cross)
    print("weak rows by document:", ", ".join("%s %d" % kv for kv in weak_docs.most_common(25)))
    L = ["# Extracted documentation rows without a registry feature", "",
         "Each row below is a documented item that no registry feature covers by override, item, anchor, lexical or default mapping. "
         "Decide for each: add a registry feature, map it manually in ROW-MAP-OVERRIDES*.json, or justify exclusion.", "",
         "Rows total %d, mapped %d (%s), unmapped %d." % (len(out), len(out) - len(unmapped),
                                                         ", ".join("%s %d" % kv for kv in hows.most_common()), len(unmapped)), ""]
    byd = collections.defaultdict(list)
    for r in unmapped:
        byd[r["doc_id"]].append(r)
    for did in sorted(byd, key=lambda d: -len(byd[d])):
        L += ["## %s (%d unmapped of %d)" % (did, len(byd[did]), sum(per_doc[did])), ""]
        for r in byd[did]:
            L.append("- `%s` [%s%s] %s" % (r["row"], r["kind"], ", in development" if r["in_development"] else "", r["feature"]))
    open(os.path.join(root, "ROW-MAP-UNMAPPED.md"), "w", encoding="utf-8", newline="\n").write("\n".join(L) + "\n")
    print("rows=%d mapped=%d unmapped=%d  by method: %s" % (len(out), len(out) - len(unmapped), len(unmapped), dict(hows)))


if __name__ == "__main__":
    main()
