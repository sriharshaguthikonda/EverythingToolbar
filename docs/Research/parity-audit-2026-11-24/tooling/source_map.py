#!/usr/bin/env python3
"""Deterministic structural map of the tracked source tree (stdlib only, regex heuristics).

Usage: python -I source_map.py REPO OUT_DIR
Writes OUT_DIR/SOURCE-MAP.json and OUT_DIR/SOURCE-MAP.md. Nothing in the repository is modified.
"""
import collections
import json
import os
import re
import subprocess
import sys
import xml.etree.ElementTree as ET

MOD = r"(?:(?:public|internal|private|protected|static|async|virtual|override|abstract|sealed|partial|new|extern|unsafe|file|required|readonly|ref)\s+)*"
TYPE_RX = re.compile(r"^\s*" + MOD + r"(class|struct|interface|record(?:\s+(?:class|struct))?|enum)\s+([A-Za-z_]\w*)")
METHOD_RX = re.compile(r"^\s*(?:\[[^\]]*\]\s*)*(public|internal|private|protected)\s+(?:(?:static|async|virtual|override|abstract|sealed|extern|partial|new|unsafe)\s+)*"
                       r"([A-Za-z_][\w<>\[\],\.?]*)\s+([A-Za-z_]\w*)\s*(?:<[^>(]+>)?\s*\(")
CTOR_RX = re.compile(r"^\s*(?:\[[^\]]*\]\s*)*(public|internal|private|protected)\s+([A-Za-z_]\w*)\s*\(")
PROP_RX = re.compile(r"^\s*(?:\[[^\]]*\]\s*)*(public|internal|private|protected)\s+(?:(?:static|async|virtual|override|abstract|sealed|new|partial|required)\s+)*"
                     r"([A-Za-z_][\w<>\[\],\.?]*)\s+([A-Za-z_]\w*)\s*(?:\{|=>)")
EVENT_RX = re.compile(r"^\s*(?:\[[^\]]*\]\s*)*(public|internal|private|protected)\s+(?:static\s+|virtual\s+|override\s+|abstract\s+|new\s+)*event\s+([\w<>]+)\s+([A-Za-z_]\w*)")
NOT_METHOD = {"if", "for", "foreach", "while", "switch", "lock", "using", "catch", "return", "throw", "else", "do", "fixed"}
TEST_ATTR = re.compile(r"\[(Fact|Theory|TestMethod|StaFact|WpfFact|SkippableFact|SkippableTheory)\b")
ASSERT_RX = re.compile(r"\bAssert\.\w+|\bAssert\.That|\.Should\(\)|\bVerify\(|\bExpect\(|\bThrows\b|\bExpectAny")
STRING_RX = re.compile(r'@"(?:[^"]|"")*"|"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'|"""[\s\S]*?"""')
HYGIENE_RX = re.compile(r"\b(TODO|FIXME|HACK|XXX|NotImplementedException|NotSupportedException)\b|#pragma warning disable|SuppressMessage")
PRAGMA_DISABLE = re.compile(r"#pragma warning disable\s+([\w, ]+)")
EMPTY_CATCH_RX = re.compile(r"catch\s*(?:\([^)]*\))?\s*\{\s*\}", re.S)


def strip_strings(line):
    return STRING_RX.sub('""', line)


def read(path):
    with open(path, encoding="utf-8-sig", errors="replace") as fh:
        return fh.read()


def balanced(lines, idx, open_ch="(", close_ch=")"):
    """Return (start_idx, end_idx) covering the bracket group that opens on lines[idx]."""
    depth, seen = 0, False
    for j in range(idx, min(idx + 12, len(lines))):
        s = strip_strings(lines[j])
        for ch in s:
            if ch == open_ch:
                depth += 1
                seen = True
            elif ch == close_ch and seen:
                depth -= 1
        if seen and depth <= 0:
            return idx, j
    return idx, min(idx + 5, len(lines) - 1)


def body_extent(lines, idx):
    """Line range of the block body that follows a declaration starting at lines[idx]."""
    depth, started, j = 0, False, idx
    limit = min(idx + 4000, len(lines))
    while j < limit:
        s = strip_strings(lines[j])
        if "=>" in s and not started:
            # expression-bodied member: ends at the first ';' at depth 0
            k = j
            while k < limit and ";" not in strip_strings(lines[k]):
                k += 1
            return idx, k
        for ch in s:
            if ch == "{":
                depth += 1
                started = True
            elif ch == "}":
                depth -= 1
        if started and depth <= 0:
            return idx, j
        if not started and s.rstrip().endswith(";") and j > idx:  # abstract / interface member
            return idx, j
        j += 1
    return idx, idx


def parse_cs(rel, text):
    lines = text.split("\n")
    out = {"types": [], "members": [], "tests": [], "hygiene": [], "todo": []}
    attrs = collections.deque(maxlen=12)
    attr_line = -10
    ctx = []  # (kind, name, depth)
    depth = 0
    pending_type = None
    enum_ctx = None
    for n, raw in enumerate(lines):
        s = strip_strings(raw)
        st = s.strip()
        if st.startswith("[") and st.endswith("]"):
            if n - attr_line > 1:
                attrs.clear()
            attrs.append(st)
            attr_line = n
        if not st or st.startswith("//"):
            pass
        elif pending_type is None:
            m = TYPE_RX.match(s)
            if m and " new " not in st.split(m.group(2))[0][-6:]:
                base = s[m.end():].split("{")[0].strip()
                rec = {"kind": m.group(1).split()[0], "name": m.group(2), "line": n + 1, "base": base.rstrip(": \t"),
                       "attrs": list(attrs)}
                out["types"].append(rec)
                pending_type = (rec, depth)
                enum_ctx = rec if rec["kind"] == "enum" else None
            else:
                is_test = any(TEST_ATTR.search(a) for a in attrs)
                mm = METHOD_RX.match(s)
                if mm and mm.group(3) not in NOT_METHOD and not (ctx and ctx[-1][0] == "interface" and mm.group(3) == ctx[-1][1]):
                    a, b = balanced(lines, n)
                    sig = " ".join(x.strip() for x in lines[n:b + 1])
                    e0, e1 = body_extent(lines, b)
                    body = "\n".join(lines[e0:e1 + 1])
                    rec = {"kind": "method", "access": mm.group(1), "returns": mm.group(2), "name": mm.group(3),
                           "line": n + 1, "end_line": e1 + 1, "signature": sig[:300], "attrs": list(attrs),
                           "type": ctx[-1][1] if ctx else None}
                    out["members"].append(rec)
                    if is_test:
                        out["tests"].append({"name": rec["name"], "line": rec["line"], "class": rec["type"],
                                             "attrs": rec["attrs"], "asserts": len(ASSERT_RX.findall(body)),
                                             "body_lines": e1 - e0, "lines": n + 1})
                    if b > n:
                        # skip signature continuation lines
                        for k in range(n + 1, b + 1):
                            depth += strip_strings(lines[k]).count("{") - strip_strings(lines[k]).count("}")
                        if "{" in strip_strings(lines[b]):
                            depth += strip_strings(lines[b]).count("{") - strip_strings(lines[b]).count("}")
                    attrs.clear()
                elif CTOR_RX.match(s) and ctx and ctx[-1][1] == CTOR_RX.match(s).group(2):
                    out["members"].append({"kind": "ctor", "name": CTOR_RX.match(s).group(2), "line": n + 1,
                                           "attrs": list(attrs), "type": ctx[-1][1], "signature": s.strip()[:200]})
                    attrs.clear()
                else:
                    mp = PROP_RX.match(s)
                    if mp and mp.group(3) not in NOT_METHOD:
                        out["members"].append({"kind": "prop", "access": mp.group(1), "type": mp.group(2),
                                               "name": mp.group(3), "line": n + 1, "attrs": list(attrs),
                                               "type_owner": ctx[-1][1] if ctx else None, "decl": s.strip()[:200]})
                        attrs.clear()
                    else:
                        me = EVENT_RX.match(s)
                        if me:
                            out["members"].append({"kind": "event", "name": me.group(3), "line": n + 1, "attrs": list(attrs),
                                                   "type_owner": ctx[-1][1] if ctx else None})
                            attrs.clear()
                if ctx and ctx[-1][0] == "interface" and not METHOD_RX.match(s) and not CTOR_RX.match(s):
                    # interface members carry no access modifier
                    im = re.match(r"^\s*(?:\[[^\]]*\]\s*)*([\w<>\[\],\.?]+)\s+([A-Za-z_]\w*)\s*(?:<[^>(]+>)?\s*\(", s)
                    ip = re.match(r"^\s*(?:\[[^\]]*\]\s*)*([\w<>\[\],\.?]+)\s+([A-Za-z_]\w*)\s*(?:\{|=>)", s)
                    if im and im.group(2) not in NOT_METHOD:
                        a, b = balanced(lines, n)
                        out["members"].append({"kind": "method", "access": "interface", "returns": im.group(1), "name": im.group(2),
                                               "line": n + 1, "signature": " ".join(x.strip() for x in lines[n:b + 1])[:300],
                                               "attrs": list(attrs), "type": ctx[-1][1]})
                        attrs.clear()
                    elif ip and ip.group(2) not in NOT_METHOD and not st.startswith("event"):
                        out["members"].append({"kind": "prop", "access": "interface", "type": ip.group(1), "name": ip.group(2),
                                               "line": n + 1, "attrs": list(attrs), "type_owner": ctx[-1][1],
                                               "decl": st[:200]})
                        attrs.clear()
                if enum_ctx and "(" not in st:
                    em = re.match(r"^\s*([A-Za-z_]\w*)\s*(?:=\s*[^,]+)?\s*,?\s*$", st)
                    if em and not st.startswith("//"):
                        enum_ctx.setdefault("members", []).append(em.group(1))
        if pending_type is not None and "{" in s:
            rec, d0 = pending_type
            depth = d0 + s.count("{") - s.count("}")
            ctx.append((rec["kind"], rec["name"], d0))
            pending_type = None
        else:
            opens, closes = s.count("{"), s.count("}")
            if opens:
                depth += opens
            if closes:
                depth -= closes
                while ctx and depth <= ctx[-1][2] and closes:
                    k, nm, d0 = ctx.pop()
                    for t in out["types"]:
                        if t["name"] == nm and "end_line" not in t:
                            t["end_line"] = n + 1
                            break
                    if k == "enum":
                        enum_ctx = None
        if not st.startswith("//") and ";" in st and n - attr_line >= 1 and not st.startswith("["):
            if st.endswith(";") or st.endswith("}"):
                attrs.clear()
        for h in HYGIENE_RX.finditer(raw):
            out["hygiene"].append({"line": n + 1, "text": st[:160]})
        if EMPTY_CATCH_RX.search(text):
            pass
    out["line_count"] = len(lines)
    out["empty_catch"] = [text[:m.start()].count("\n") + 1 for m in EMPTY_CATCH_RX.finditer(text)]
    out["pragma_disable"] = sorted({w for m in PRAGMA_DISABLE.finditer(text) for w in m.group(1).split(",")})
    return out


def local(tag):
    return tag.split("}")[-1]


def parse_xaml(rel, text):
    out = {"xclass": None, "root": None, "elements": collections.Counter(), "menus": [], "labels": [],
           "keys": [], "gestures": [], "bindings": collections.Counter(), "handlers": [], "parse_error": None}
    try:
        root = ET.fromstring(text.encode("utf-8") if not text.startswith("\ufeff") else text[1:].encode("utf-8"))
    except Exception as e:
        out["parse_error"] = str(e)[:200]
        m = re.search(r'x:Class="([^"]+)"', text)
        out["xclass"] = m.group(1) if m else None
        return out
    out["root"] = local(root.tag)
    xclass = [v for k, v in root.attrib.items() if k.endswith("Class")]
    out["xclass"] = xclass[0] if xclass else None

    def walk(el, path):
        name = local(el.tag)
        out["elements"][name] += 1
        a = {local(k): v for k, v in el.attrib.items()}
        if "Key" in a and any(k.endswith("Key") for k in el.attrib):
            out["keys"].append(a["Key"])
        for attr in ("Key", "KeyGesture", "Gesture", "Modifiers", "AccessKey", "InputGestureText"):
            if attr in a:
                out["gestures"].append({"element": name, "attr": attr, "value": a[attr], "header": a.get("Header")})
        for attr in ("Header", "Content", "Text", "ToolTip", "Title", "Label"):
            if attr in a and isinstance(a[attr], str):
                out["labels"].append({"element": name, "attr": attr, "value": a[attr][:160]})
        for attr in ("Click", "MouseDown", "MouseUp", "PreviewKeyDown", "KeyDown", "PreviewMouseRightButtonDown",
                     "MouseDoubleClick", "SelectionChanged", "Checked", "Unchecked", "Loaded", "Closing", "Closed"):
            if attr in a:
                out["handlers"].append({"element": name, "attr": attr, "value": a[attr]})
        for k, v in a.items():
            for b in re.findall(r"\{Binding\s+(?:Path=)?([A-Za-z_]\w*)", v):
                out["bindings"][b] += 1
        if name in ("MenuItem", "TabItem"):
            header = a.get("Header")
            item = {"path": " > ".join(path + [header]) if header else " > ".join(path), "command": a.get("Command"),
                    "click": a.get("Click"), "gesture": a.get("InputGestureText") or a.get("KeyGesture"),
                    "items_source": a.get("ItemsSource"), "is_checkable": a.get("IsCheckable"),
                    "command_parameter": a.get("CommandParameter")}
            out["menus"].append(item)
            new_path = path + ([header] if header else [])
        else:
            new_path = path
        for ch in el:
            walk(ch, new_path)

    walk(root, [])
    out["elements"] = dict(out["elements"])
    out["bindings"] = dict(out["bindings"])
    return out


def header_functions(path):
    text = read(path)
    text = re.sub(r"/\*[\s\S]*?\*/", "", text)
    text = re.sub(r"//[^\n]*", "", text)
    fns = {}
    for m in re.finditer(r"\b(Everything3?_\w+|[A-Z]\w+_Everything3?_\w+)\s*\(", text):
        line = text[:m.start()].count("\n") + 1
        # keep declarations: preceded on the same statement by EVERYTHING*_API or a return type
        start = text.rfind(";", 0, m.start()) + 1
        decl = " ".join(text[start:m.start()].split())
        if "API" in decl or re.match(r"^(void|int|DWORD|BOOL|ULONGLONG|LONGLONG|HANDLE|const|struct|unsigned|char|wchar_t|SIZE_T|UINT|ULONG|LONG|WORD|BYTE|float|double)\b", decl):
            fns.setdefault(m.group(1), {"line": line, "decl": (decl[-140:] + m.group(1) + "(").strip()})
    return fns


def main():
    repo, out_dir = sys.argv[1], sys.argv[2]
    os.makedirs(out_dir, exist_ok=True)
    files = subprocess.run(["git", "-C", repo, "ls-files"], capture_output=True, text=True).stdout.splitlines()
    cs = [f for f in files if f.endswith(".cs") and "/bin/" not in f and "/obj/" not in f]
    xaml = [f for f in files if f.endswith(".xaml")]
    resx = [f for f in files if f.endswith(".resx") and not re.search(r"\.[a-z]{2}(-[A-Za-z]{2,4})?\.resx$", f)]
    headers = [f for f in files if f.endswith(("Everything3.h", "Everything.h"))]
    result = {"repo": repo, "head": subprocess.run(["git", "-C", repo, "rev-parse", "HEAD"], capture_output=True,
                                                   text=True).stdout.strip(), "files": {"cs": cs, "xaml": xaml},
              "projects": {}, "cs": {}, "xaml": {}, "resx": {}, "headers": {}}
    all_text = {f: read(os.path.join(repo, f)) for f in cs + xaml}
    proj = collections.defaultdict(lambda: {"cs": 0, "cs_lines": 0, "xaml": 0, "xaml_lines": 0, "tests": 0})
    for f, text in all_text.items():
        top = f.split("/")[0]
        p = proj[top]
        if f.endswith(".cs"):
            parsed = parse_cs(f, text)
            result["cs"][f] = parsed
            p["cs"] += 1
            p["cs_lines"] += parsed["line_count"]
            p["tests"] += len(parsed["tests"])
        else:
            result["xaml"][f] = parse_xaml(f, text)
            p["xaml"] += 1
            p["xaml_lines"] += text.count("\n") + 1
    result["projects"] = dict(proj)

    # ---- resources -----------------------------------------------------------
    blob = "\n".join(all_text.values())
    for f in resx:
        try:
            root = ET.fromstring(read(os.path.join(repo, f)).encode("utf-8"))
            data = {d.get("name"): (d.findtext("value") or "") for d in root.iter("data")}
        except Exception as e:
            result["resx"][f] = {"error": str(e)[:200]}
            continue
        items = []
        for k, v in data.items():
            uses = len(re.findall(r"Resources\." + re.escape(k) + r"\b|\bresources\." + re.escape(k) + r"\b", blob))
            items.append({"key": k, "value": v[:200], "uses": uses})
        result["resx"][f] = {"count": len(items), "items": items,
                             "unused": [i["key"] for i in items if i["uses"] == 0]}

    # ---- theme / resource dictionary keys ------------------------------------
    defined, used = collections.Counter(), collections.Counter()
    for f, x in result["xaml"].items():
        for k in x["keys"]:
            defined[k] += 1
    for f, text in all_text.items():
        for k in re.findall(r"(?:StaticResource|DynamicResource)\s+([A-Za-z_]\w*)", text):
            used[(f.split("/")[0], k)] += 1
        for k in re.findall(r"SetResourceReference\(\s*[^,]+,\s*\"([A-Za-z_]\w*)\"", text):
            used[(f.split("/")[0], k)] += 1
    used_keys = collections.Counter()
    for (_, k), n in used.items():
        used_keys[k] += n
    result["resource_keys"] = {
        "defined": dict(defined), "referenced": dict(used_keys),
        "referenced_but_never_defined_in_tracked_xaml": sorted(k for k in used_keys if k not in defined),
        "defined_but_never_referenced": sorted(k for k in defined if used_keys[k] == 0)}

    # ---- SDK usage -----------------------------------------------------------
    sdk = {}
    for h in headers:
        fns = header_functions(os.path.join(repo, h))
        for name, info in fns.items():
            uses = []
            pat = re.compile(r"\b" + re.escape(name) + r"\b")
            for f, text in all_text.items():
                if f.endswith(".cs") and ".Tests/" not in f and "/Deskband/" not in f:
                    for m in pat.finditer(text):
                        uses.append("%s:%d" % (f, text[:m.start()].count("\n") + 1))
            test_uses = []
            for f, text in all_text.items():
                if ".Tests/" in f and f.endswith(".cs"):
                    test_uses += ["%s:%d" % (f, text[:m.start()].count("\n") + 1) for m in re.finditer(r"\b" + re.escape(name) + r"\b", text)]
            sdk.setdefault(h, {})[name] = {"line": info["line"], "decl": info["decl"], "production_uses": uses,
                                           "test_uses": test_uses}
    result["headers"] = sdk
    result["sdk_cs_files"] = [f for f in cs if "/Platform/" in f and "/Search/" in f]

    # ---- shortcuts / commands ------------------------------------------------
    shortcuts = []
    sc_rx = re.compile(r"KeyGesture|KeyBinding|InputBindings?\b|ModifierKeys|RegisterHotKey|RoutedUICommand|CommandBinding|"
                       r"AccessKey|AccessText|\bKey=\"[A-Za-z0-9_.]+\"|Modifiers=\"|ShortcutKey|ShortcutModifiers|\bKey\.[A-Z]\w+|\bModifiers\.[A-Z]\w+")
    for f, text in all_text.items():
        for n, line in enumerate(text.split("\n"), 1):
            if sc_rx.search(line) and "x:Key=" not in line and "x:Static" not in line.split("Key=")[0][-40:]:
                shortcuts.append({"file": f, "line": n, "text": line.strip()[:170]})
    result["shortcut_lines"] = shortcuts

    # ---- settings ------------------------------------------------------------
    settings = []
    for f, parsed in result["cs"].items():
        if f.endswith("ToolbarSettings.cs"):
            for m in parsed["members"]:
                if m["kind"] == "prop" and m.get("type_owner") == "IToolbarSettings":
                    attr = " ".join(m["attrs"])
                    dm = re.search(r"DefaultValue\s*=\s*([^\)\]]+)", attr)
                    pat = re.compile(r"\b" + re.escape(m["name"]) + r"\b")
                    prod = sum(len(pat.findall(t)) for ff, t in all_text.items() if not ff.endswith(".resx") and "/FuzzySearch.Tests/" not in ff)
                    tests = sum(len(pat.findall(t)) for ff, t in all_text.items() if ".Tests/" in ff and ff.endswith(".cs"))
                    settings.append({"name": m["name"], "type": m["type"], "default": dm.group(1).strip() if dm else None,
                                     "attrs": m["attrs"], "line": m["line"], "production_refs": prod, "test_refs": tests})
    result["settings"] = settings

    with open(os.path.join(out_dir, "SOURCE-MAP.json"), "w", encoding="utf-8", newline="\n") as fh:
        json.dump(result, fh, indent=1, ensure_ascii=False)

    # ---- markdown ------------------------------------------------------------
    L = ["# Source map (generated %s) - HEAD %s" % ("2026-11-24", result["head"][:10]), "",
         "Generated by `source_map.py` from tracked files with regex heuristics. Line numbers are 1-based. "
         "Use it to locate code; read the file before citing it as evidence.", "",
         "## Projects", "", "| Project | .cs files | .cs lines | .xaml files | .xaml lines | test methods |", "| --- | ---: | ---: | ---: | ---: | ---: |"]
    for top, p in sorted(proj.items()):
        L.append("| %s | %d | %d | %d | %d | %d |" % (top, p["cs"], p["cs_lines"], p["xaml"], p["xaml_lines"], p["tests"]))
    L += ["", "## Source files by project (lines · types · members · tests)"]
    for top in sorted(proj):
        L += ["", "### %s" % top, "", "| File | Lines | Types (line) | Methods/props | Tests |", "| --- | ---: | --- | ---: | ---: |"]
        for f in sorted(result["cs"]):
            if f.split("/")[0] != top:
                continue
            p = result["cs"][f]
            types = ", ".join("%s[%s]@%d" % (t["name"], t["kind"], t["line"]) for t in p["types"])[:400]
            L.append("| %s | %d | %s | %d | %d |" % (f[len(top) + 1:], p["line_count"], types, len(p["members"]), len(p["tests"])))
        for f in sorted(result["xaml"]):
            if f.split("/")[0] != top:
                continue
            x = result["xaml"][f]
            L.append("| %s (xaml) | %d | root=%s x:Class=%s | elements=%d | - |" % (
                f[len(top) + 1:], all_text[f].count("\n") + 1, x["root"], x["xclass"], sum(x["elements"].values())))
    L += ["", "## Members by file (production projects; name@line)"]
    for f in sorted(result["cs"]):
        p = result["cs"][f]
        if ".Tests/" in f or not p["members"]:
            continue
        L += ["", "**%s** (%d lines)" % (f, p["line_count"]), ""]
        cur = None
        for m in p["members"]:
            owner = m.get("type_owner") or m.get("type")
            if owner != cur:
                L.append("- %s: " % owner if owner else "- (global): ")
                cur = owner
            mark = {"method": "()", "prop": "", "ctor": "()", "event": "event "}.get(m["kind"], "")
            L[-1] += "`%s%s@%d` " % (m["name"], mark, m["line"])
    L += ["", "## XAML menus and tab items", ""]
    for f in sorted(result["xaml"]):
        x = result["xaml"][f]
        if x["menus"]:
            L += ["", "### %s" % f]
            for m in x["menus"]:
                L.append("- `%s`%s%s%s" % (m["path"], (" command=`%s`" % m["command"]) if m["command"] else "",
                                          (" click=`%s`" % m["click"]) if m["click"] else "",
                                          (" gesture=`%s`" % m["gesture"]) if m["gesture"] else ""))
    L += ["", "## Settings (`IToolbarSettings`) - name · type · default · production refs · test refs", ""]
    for s in settings:
        L.append("- `%s` : %s = %s — refs %d, tests %d (line %d)" % (s["name"], s["type"], s["default"], s["production_refs"], s["test_refs"], s["line"]))
    L += ["", "## SDK header functions - declared vs used in production code", ""]
    for h, fns in sdk.items():
        used_n = sum(1 for v in fns.values() if v["production_uses"])
        L += ["", "### %s — %d functions declared, %d referenced in production C#" % (h, len(fns), used_n)]
        for name, v in fns.items():
            L.append("- `%s` (h:%d) — %s" % (name, v["line"], "; ".join(v["production_uses"][:6]) or "NOT USED"))
    L += ["", "## Shortcut / command related lines (cs + xaml)", ""]
    for s in shortcuts:
        L.append("- `%s:%d` %s" % (s["file"], s["line"], s["text"].replace("|", "\\|")))
    L += ["", "## Resource strings (.resx default culture)", ""]
    for f, r in result["resx"].items():
        if "error" in r:
            L.append("- %s: parse error %s" % (f, r["error"]))
            continue
        L.append("- %s: %d strings, %d never referenced: %s" % (f, r["count"], len(r["unused"]), ", ".join(r["unused"][:80])))
    rk = result["resource_keys"]
    L += ["", "## XAML resource keys", "",
          "- defined in tracked XAML: %d" % len(rk["defined"]),
          "- referenced but never defined in tracked XAML (framework/WPF-UI keys or bugs - verify): %d: %s" % (
              len(rk["referenced_but_never_defined_in_tracked_xaml"]), ", ".join(rk["referenced_but_never_defined_in_tracked_xaml"][:120])),
          "- defined but never referenced: %d: %s" % (len(rk["defined_but_never_referenced"]), ", ".join(rk["defined_but_never_referenced"][:120]))]
    tests = [(f, t) for f, p in result["cs"].items() for t in p["tests"]]
    L += ["", "## Tests", ""]
    L.append("- test methods (Fact/Theory/... attributes): %d in %d files" % (len(tests), len({f for f, _ in tests})))
    zero = [(f, t["name"], t["line"]) for f, t in tests if t["asserts"] == 0]
    L.append("- test methods with zero assertion-like calls in the body (verify by reading): %d" % len(zero))
    for f, n, ln in zero:
        L.append("  - `%s:%d` %s" % (f, ln, n))
    L += ["", "| Test file | Test methods | Theories | Zero-assert |", "| --- | ---: | ---: | ---: |"]
    byfile = collections.defaultdict(list)
    for f, t in tests:
        byfile[f].append(t)
    for f in sorted(byfile):
        ts = byfile[f]
        L.append("| %s | %d | %d | %d |" % (f, len(ts), sum(any("Theory" in a for a in t["attrs"]) for t in ts),
                                            sum(1 for t in ts if t["asserts"] == 0)))
    L += ["", "## Hygiene markers (TODO/FIXME/NotImplemented/pragmas)", ""]
    for f, p in sorted(result["cs"].items()):
        for h in p["hygiene"]:
            L.append("- `%s:%d` %s" % (f, h["line"], h["text"].replace("|", "\\|")))
        for ln in p["empty_catch"]:
            L.append("- `%s:%d` empty catch block" % (f, ln))
        if p["pragma_disable"]:
            L.append("- `%s` pragma warning disable: %s" % (f, ", ".join(p["pragma_disable"])))
    with open(os.path.join(out_dir, "SOURCE-MAP.md"), "w", encoding="utf-8", newline="\n") as fh:
        fh.write("\n".join(L) + "\n")
    print("cs=%d xaml=%d resx=%d headers=%s settings=%d tests=%d shortcuts_lines=%d" % (
        len(cs), len(xaml), len(resx), [os.path.basename(h) for h in headers], len(settings), len(tests), len(shortcuts)))
    for h, fns in sdk.items():
        print("  %s: declared=%d used=%d" % (h, len(fns), sum(1 for v in fns.values() if v["production_uses"])))


if __name__ == "__main__":
    sys.exit(main())
