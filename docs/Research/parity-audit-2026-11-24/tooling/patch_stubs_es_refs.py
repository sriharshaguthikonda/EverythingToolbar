#!/usr/bin/env python3
"""One-off: link the ES 1.5 reference topic (forum 5762) to the ES command-line stubs. Idempotent."""
import os
import sys

root = sys.argv[1]
full = os.path.join(root, "registry-src", "08-sdk.txt")
lines = open(full, encoding="utf-8").read().split("\n")
C = "support/everything-command_line_interface"
plan = {
    "ES command line: search options": ("#search_options | defs:%s#Search options |" % C, "#search_options, forum/t5762 | defs:%s#Search options+esopts15:Search Options |" % C),
    "ES command line: sort options": ("#sort | defs:%s#Sort options |" % C, "#sort, forum/t5762 | defs:%s#Sort options+esopts15:Sort Options |" % C),
    "ES command line: display options": ("#display | defs:%s#Display options |" % C, "#display, forum/t5762 | defs:%s#Display options+esopts15:Display Options |" % C),
    "ES command line: journal options": ("#journal | defs:%s#Journal options |" % C, "#journal, forum/t5762 | defs:%s#Journal options+esopts15:Journal Options |" % C),
    "ES command line: export options": ("#export | defs:%s#Export options |" % C, "#export, forum/t5762 | defs:%s#Export options+esopts15:Export Options |" % C),
}
done = 0
for i, line in enumerate(lines):
    parts = line.split(" | ")
    if len(parts) != 7:
        continue
    name = parts[1]
    if name in plan:
        old, new = plan[name]
        if new not in line:
            assert old in line, name
            lines[i] = line.replace(old, new)
            done += 1
    elif name == "ES command line: general options and exit codes":
        new_docs = "%s#general, %s#exitcode, forum/t5762" % (C, C)
        if new_docs not in line:
            assert ("%s#general, %s#exitcode" % (C, C)) in line
            line = line.replace("%s#general, %s#exitcode" % (C, C), new_docs)
            line = line.replace("defs:%s#General options |" % C, "defs:%s#General options+esopts15:General Options,Return Codes,Advanced |" % C)
            lines[i] = line
            done += 1
    elif name == "ES command line client notes (1.5)":
        lines[i] = "SDK | ES command line: notes, advanced usage and 1.5 changes | 1.5 | n/a | forum/t5762 | esopts15:Notes,Everything 1.5 Changes,Examples | ES notes, advanced usage, the documented changes for Everything 1.5 and examples."
        done += 1
open(full, "w", encoding="utf-8", newline="\n").write("\n".join(lines))
print("patched", done, "ES stubs")
