#!/usr/bin/env python3
"""Reconcile the Everything 1.5 command inventory with the toolbar's own commands (workstream 3).

Usage: python -I command_reconcile.py AUDIT_DIR OUT_JSON OUT_MD
Inputs: UI-COMMAND-MAP.json (deduplicated Everything commands from the official Command IDs list),
        SOURCE-MAP.json (every MenuItem in the toolbar's XAML), command_rules.py (supervisor decisions),
        REGISTRY-MERGED.json (status of the registry feature that owns each command).
Decision order for each command: supervisor decision in command_rules.py; name equal to a toolbar menu item
(`matched`); names sharing most words with a toolbar leaf item (`strong`); menu default from command_rules.py;
otherwise `not found by name`, which is a lead for review and not proof that the toolbar lacks the command.
"""
import collections
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant  # noqa: E402
import command_rules as R  # noqa: E402

MENU_FEATURE = {"file": "UI-016", "edit": "UI-017", "view": "UI-018", "search": "UI-019", "index": "UI-020", "history": "UI-021",
                "bookmarks": "UI-022", "tools": "UI-023", "window": "UI-024", "help": "UI-025", "search box": "UI-026",
                "result list": "UI-027", "folders": "UI-034", "filters": "UI-035", "tabcontrol": "UI-003", "findbar": "SEARCH-048",
                "status": "UI-031", "preview": "UI-037", "tray": "UI-046", "other": "UI-015"}
SURFACE_OF_FILE = {"SearchBox.xaml": "both", "SearchResultsView.xaml": "compact", "ExpandedSearchWindow.xaml": "expanded",
                   "SettingsControl.xaml": "both"}
DROP = {"selected", "items", "item", "the", "a", "an", "and", "all", "current", "window", "with", "for", "to", "of", "new", "…"}


def toks(text):
    return {t for t in re.split(r"[^a-z0-9]+", text.lower()) if t and t not in DROP}


def pattern_decision(menu, cmd, overrides):
    """Decisions that follow from the command's wording (variants and mouse-target copies of other commands)."""
    for prefix in ("hot item parent folder ", "parent folder ", "hot item "):
        if cmd.startswith(prefix):
            base = cmd[len(prefix):]
            d = overrides.get("file|%s" % base) or overrides.get("%s|%s" % (menu, base))
            if d:
                d = dict(d)
                d["note"] = ((d.get("note") or "") + " Same command applied to the item under the mouse or its parent folder.").strip()
                return d
            return R.V("UI-027", "Mouse-target copy of the command '%s'; no separate decision." % base)
    if menu == "bookmarks" and cmd.startswith("sidebar "):
        return R.F("UI-036")
    if menu == "folders" and cmd.startswith("sidebar "):
        return R.F("UI-034")
    if menu == "help":
        return R.A("UI-050")
    if menu == "search" and cmd.startswith("filter "):
        return R.P("Ctrl+D0 to Ctrl+D9, FilterSelector and the imported Everything filters (SearchCommands.cs:90-96)", R.BOTH, "SEARCH-056")
    if menu == "other" and cmd.startswith("cancel "):
        return R.B("UI-001")
    return None


def main():
    root, out_json, out_md = sys.argv[1], sys.argv[2], sys.argv[3]
    inv = load_tolerant(os.path.join(root, "UI-COMMAND-MAP.json"))
    overrides = R.OVERRIDES
    reg = load_tolerant(os.path.join(root, "REGISTRY-MERGED.json"))
    by_id = {f["id"]: f for f in reg["features"]}
    all_items = inv["toolbar_menu_items"]
    parents = {" > ".join(it["path"].split(" > ")[:-1]) for it in all_items}
    toolbar = []
    for it in all_items:
        leaf = it["path"].split(" > ")[-1]
        if leaf.startswith("(") or it["path"] in parents:
            continue  # placeholder rows and menus that only contain other items
        toolbar.append({"file": it["file"].replace("EverythingToolbar/", ""), "leaf": leaf, "path": it["path"], "gesture": it.get("gesture"),
                        "tokens": toks(leaf), "surface": SURFACE_OF_FILE.get(it["file"].split("/")[-1], "expanded")})
    rows = []
    for c in inv["everything_commands"]:
        menu, cmd, kind = c["menu"], c["command"], c["kind"]
        if kind == "menu":
            continue
        t = toks(cmd)
        ov = overrides.get("%s|%s" % (menu, cmd)) or pattern_decision(menu, cmd, overrides)
        hit = None
        if not (ov and ov.get("toolbar")):
            for tb in toolbar:
                if tb["leaf"].lower() == cmd.lower() or (t and tb["tokens"] == t):
                    hit = ("matched", tb)
                    break
            if not hit and len(t) >= 2:
                best, best_j = None, 0.0
                for tb in toolbar:
                    inter = len(t & tb["tokens"])
                    j = inter / float(len(t | tb["tokens"]) or 1)
                    if inter >= 2 and j > best_j:
                        best, best_j = tb, j
                if best and best_j >= 0.6:
                    hit = ("strong", best)
        if ov and ov.get("toolbar"):
            how, counterpart, surface, fid = "override", ov["toolbar"], ov.get("surface"), ov.get("feature")
        elif ov and ov.get("class") in ("absent", "variant", "surface", "backend", "see-feature", "delegated"):
            how, counterpart, surface, fid = "decision", ov.get("toolbar"), ov.get("surface"), ov.get("feature")
        elif hit:
            how, tb = hit
            counterpart, surface, fid = "%s (%s)" % (tb["path"], tb["file"]), tb["surface"], None
        else:
            how, counterpart, surface, fid = "not found by name", None, None, None
        owner = fid or (ov or {}).get("feature") or MENU_FEATURE.get(menu)
        f = by_id.get(owner, {})
        rows.append({"menu": menu, "command": cmd, "kind": kind, "command_ids": c["variants"], "match": how,
                     "toolbar_counterpart": counterpart, "surface": surface, "registry_feature": owner,
                     "feature_status": f.get("implementation_status"), "feature_name": f.get("name"),
                     "decision": (ov or {}).get("note"), "decision_class": (ov or {}).get("class")})
    summary = collections.OrderedDict()
    for menu in sorted({r["menu"] for r in rows}, key=lambda m: -sum(1 for r in rows if r["menu"] == m)):
        rs = [r for r in rows if r["menu"] == menu]
        cnt = collections.Counter(r["decision_class"] if r["decision_class"] else ("name match" if r["match"] in ("matched", "strong") else r["match"]) for r in rs)
        summary[menu] = {"commands": len(rs), "command_ids": sum(r["command_ids"] for r in rs), "by_class": dict(cnt)}
    classes = ("present", "delegated", "name match", "see-feature", "absent", "variant", "surface", "backend", "not found by name")
    total = collections.Counter()
    for r in rows:
        k = r["decision_class"] if r["decision_class"] else ("name match" if r["match"] in ("matched", "strong") else r["match"])
        total[k] += 1
    out = {"generated_from": "UI-COMMAND-MAP.json, SOURCE-MAP.json, command_rules.py, REGISTRY-MERGED.json",
           "everything_commands": len(rows), "collapsed_command_ids": sum(r["command_ids"] for r in rows),
           "toolbar_menu_items": len(toolbar), "by_menu": summary, "commands": rows,
           "totals": {k: total.get(k, 0) for k in classes},
           "class_meaning": {
               "present": "a toolbar command, menu item or key gesture does this (or the toolbar's own equivalent)",
               "delegated": "the toolbar hands the step to Everything or the Windows shell",
               "name match": "a toolbar menu item has the same or nearly the same name; reviewed in the matrix through the owning feature",
               "see-feature": "covered by the registry feature named in the decision; its status is the verdict",
               "absent": "no toolbar counterpart",
               "variant": "numbered, positional or per-property variant of a command counted elsewhere",
               "surface": "a named part of the Everything window (pane, divider, scrollbar), not a command",
               "backend": "Everything-internal command (index maintenance, cancellations, service debugging)",
               "not found by name": "automatic comparison found nothing and no decision was recorded"}}
    json.dump(out, open(out_json, "w", encoding="utf-8", newline="\n"), indent=1, ensure_ascii=False)
    L = ["# Everything 1.5 command inventory reconciliation", "",
         "Generated from the official Command IDs list (forum/t14491): %d commands after collapsing numbered, show/hide, enable/disable, new-window/new-tab and per-property variants of %d command IDs. They are compared with the %d leaf menu items the toolbar defines in XAML, the key gestures handled in code and the supervisor decisions in `tooling/command_rules.py`." % (
             len(rows), out["collapsed_command_ids"], len(toolbar)), "",
         "| Class | Meaning | Commands |", "| --- | --- | ---: |"]
    for k in classes:
        L.append("| `%s` | %s | %d |" % (k, out["class_meaning"][k], total.get(k, 0)))
    L += ["", "**Not found by name** is a lead for review, not proof that a command is absent. **Name match** and **see-feature** commands are judged through the registry feature that owns them; that feature's status in the parity matrix is the verdict.", "",
          "| Everything menu | Commands | Command IDs | Present | Delegated | Name match | See feature | Absent | Variant | Surface | Backend | Not found | Owning registry feature | Feature status |",
          "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- | --- |"]
    for menu, s in summary.items():
        b = s["by_class"]
        f = by_id.get(MENU_FEATURE.get(menu), {})
        L.append("| %s | %d | %d | %s | %s %s | %s |" % (
            menu, s["commands"], s["command_ids"], " | ".join(str(b.get(k, 0)) for k in classes), MENU_FEATURE.get(menu, "-"),
            f.get("name", ""), f.get("implementation_status") or "-"))
    L.append("| **Total** | **%d** | **%d** | %s | | |" % (
        len(rows), out["collapsed_command_ids"], " | ".join("**%d**" % total.get(k, 0) for k in classes)))
    L += ["", "## Commands per Everything menu", ""]
    for menu in summary:
        L += ["### %s" % menu, "", "| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |", "| --- | --- | --- | --- | --- | --- |"]
        for r in rows:
            if r["menu"] != menu:
                continue
            k = r["decision_class"] if r["decision_class"] else ("name match" if r["match"] in ("matched", "strong") else r["match"])
            L.append("| %s | `%s` | %s | %s | %s | %s |" % (
                r["command"].replace("|", "/"), k, r["toolbar_counterpart"] or "-", r["surface"] or "-", r["registry_feature"] or "-",
                (r["decision"] or "").replace("|", "/") or "-"))
        L.append("")
    open(out_md, "w", encoding="utf-8", newline="\n").write("\n".join(L) + "\n")
    print("commands %d | %s" % (len(rows), dict(total)))
    for menu, s in summary.items():
        nf = [r["command"] for r in rows if r["menu"] == menu and r["match"] == "not found by name"]
        nm = ["%s=%s" % (r["command"], (r["toolbar_counterpart"] or "").split(" (")[0]) for r in rows if r["menu"] == menu and r["match"] in ("matched", "strong")]
        print("  %-12s %3d  not-found %3d %s | name-match %s" % (menu, s["commands"], len(nf), nf if nf else "", nm))


if __name__ == "__main__":
    main()
