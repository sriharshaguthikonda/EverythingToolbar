#!/usr/bin/env python3
"""One-off: link the Everything 1.5 reference topics (command-line options, search modifiers, SDK examples, Complete Word)
to the registry stubs. Idempotent. Usage: python -I patch_stubs_1_5_refs.py AUDIT_DIR"""
import os
import sys

root = sys.argv[1]


def patch(path, pairs, append=()):
    full = os.path.join(root, "registry-src", path)
    text = open(full, encoding="utf-8").read()
    for old, new in pairs:
        if new in text:
            continue
        if text.count(old) != 1:
            raise SystemExit("%s: expected exactly one occurrence of %r (found %d)" % (path, old, text.count(old)))
        text = text.replace(old, new)
    lines = text.rstrip("\n").split("\n")
    for row in append:
        if row not in lines:
            lines.append(row)
    open(full, "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
    print("patched", path, len(lines), "stubs")


C4 = "support/everything-command_line_options"
patch("08-sdk.txt", [
    ("%s#searching | defs:%s#Searching |" % (C4, C4), "%s#searching, forum/t10479 | defs:%s#Searching+cliopts15:Searching+cliopts15:IFilter Content |" % (C4, C4)),
    ("%s#results | defs:%s#Results |" % (C4, C4), "%s#results, forum/t10479 | defs:%s#Results+cliopts15:Results |" % (C4, C4)),
    ("%s#window | defs:%s#Window |" % (C4, C4), "%s#window, forum/t10479 | defs:%s#Window+cliopts15:Window |" % (C4, C4)),
    ("%s#general | defs:%s#General |" % (C4, C4), "%s#general, forum/t10479 | defs:%s#General+cliopts15:General |" % (C4, C4)),
    ("%s#db | defs:%s#Database |" % (C4, C4), "%s#db, forum/t10479 | defs:%s#Database+cliopts15:Database |" % (C4, C4)),
    ("%s#filelists | defs:%s#File Lists |" % (C4, C4), "%s#filelists, forum/t10479 | defs:%s#File Lists+cliopts15:File Lists |" % (C4, C4)),
    ("%s#advanced_rename | defs:%s#Advanced Rename |" % (C4, C4), "%s#advanced_rename, forum/t10479 | defs:%s#Advanced Rename |" % (C4, C4)),
    ("%s#etp | defs:%s#ETP Server |" % (C4, C4), "%s#etp, forum/t10479 | defs:%s#ETP Server+cliopts15:ETP |" % (C4, C4)),
    ("%s#installation | defs:%s#Installation |" % (C4, C4), "%s#installation, forum/t10479 | defs:%s#Installation+cliopts15:Installation |" % (C4, C4)),
    ("support/everything-sdk#executing_the_query, support/everything-sdk-ipc | sdk2 |",
     "support/everything-sdk#executing_the_query, support/everything-sdk-ipc, support/everything-sdk-csharp, "
     "support/everything-sdk-everything_query, support/everything-sdk-ipc_c_example | sdk2 |"),
])
patch("01-search.txt", [
    ("support/everything-search_modifiers#all | defs:support/everything-search_modifiers#All Modifiers |",
     "support/everything-search_modifiers#all, forum/t10860 | defs:support/everything-search_modifiers#All Modifiers+mod15 |"),
])
patch("02-ui.txt", [], append=[
    "UI | Complete Word (search box autocomplete) | 1.5 | both | forum/t15854 | - | Ctrl+Space completes the word being typed: "
    "indexed paths, search functions, modifiers, commands, /settings, filter macros, bookmark macros, macros and indexed roots.",
])
