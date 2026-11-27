"""Shared helpers for the audit scripts (stdlib only)."""
import json
import os
import re
import subprocess

_BARE_BACKSLASH = re.compile(r'\\(?!["\\/bfnrt]|u[0-9a-fA-F]{4})')
_TRAILING_JUNK = ("", "}", "}}", "]", "]}", "}]", "}}}", ";", ",")
_REPO_PREFIXES = ("c:/tools/search_everything_levenshtein/everythingtoolbar/", "c:\\tools\\search_everything_levenshtein\\everythingtoolbar\\")
_EXT = r"(?:cs|xaml|h|hpp|c|cpp|json|csproj|props|iss|txt|md|resx)"
_EVID = re.compile(r"^\s*`?(?P<file>[A-Za-z]:[\\/][^\n:`]+?|[A-Za-z0-9_][A-Za-z0-9_./\\\- ]*?\." + _EXT +
                   r"|EverythingToolbar[A-Za-z0-9_.]*/[^\n:`]+?)(?:\s*:\s*(?P<lines>\d+(?:\s*[-–]\s*\d+)?(?:\s*[,，]\s*\d+(?:\s*[-–]\s*\d+)?)*))?\s*`?\s*(?P<rest>.*)$", re.S)


def repair_json_text(text):
    """Repair the two mistakes workers make: bare backslashes inside strings and one extra closing bracket."""
    return _BARE_BACKSLASH.sub(r"\\\\", text.strip())


def loads_tolerant(text):
    try:
        return json.loads(text)
    except ValueError as first:
        fixed = repair_json_text(text)
        try:
            return json.loads(fixed)
        except ValueError:
            try:
                obj, end = json.JSONDecoder().raw_decode(fixed)
            except ValueError:
                raise ValueError(str(first))
            if fixed[end:].strip() in _TRAILING_JUNK:
                return obj
            raise ValueError("%s (and trailing data after the JSON value)" % first)


def load_tolerant(path):
    """Load JSON written by hand or by workers; tolerate repairable syntax mistakes."""
    return loads_tolerant(open(path, encoding="utf-8-sig").read())


def normalise_path(path):
    """Absolute repository paths -> repository-relative forward-slash paths."""
    if not path:
        return path
    p = str(path).strip().strip("`").replace("\\", "/")
    low = p.lower()
    for pre in _REPO_PREFIXES:
        if low.startswith(pre.replace("\\", "/")):
            return p[len(pre):]
    while p.startswith("./"):
        p = p[2:]
    return p


def normalise_evidence(value):
    """Evidence lists written as objects OR as free text 'path:lines symbol ...' -> list of dicts."""
    out = []
    if value is None:
        return out
    items = value if isinstance(value, list) else [value]
    for it in items:
        if isinstance(it, dict):
            out.append({"file": normalise_path(it.get("file")), "lines": it.get("lines") or it.get("line"),
                        "symbol": it.get("symbol"), "note": it.get("note")})
        elif isinstance(it, str):
            m = _EVID.match(it)
            if m and (".cs" in m.group("file") or ".xaml" in m.group("file") or "." in os.path.basename(m.group("file"))):
                rest = (m.group("rest") or "").strip().strip("`").strip()
                out.append({"file": normalise_path(m.group("file")), "lines": m.group("lines"), "symbol": rest[:220] or None, "note": None})
            else:
                out.append({"file": None, "lines": None, "symbol": None, "note": it[:400]})
    return out


def feature_list(data):
    """Findings 'features' may be a dict keyed by id or a list of objects carrying 'id'."""
    feats = data.get("features") or {}
    if isinstance(feats, dict):
        return [(fid, fields) for fid, fields in feats.items()]
    return [(f.get("id"), f) for f in feats if isinstance(f, dict)]


def tracked_files(repo):
    out = subprocess.run(["git", "-C", repo, "ls-files"], capture_output=True, text=True).stdout.splitlines()
    return {f.replace("\\", "/") for f in out}


def file_length(repo, rel):
    try:
        with open(os.path.join(repo, rel), encoding="utf-8-sig", errors="replace") as fh:
            return sum(1 for _ in fh)
    except OSError:
        return None
