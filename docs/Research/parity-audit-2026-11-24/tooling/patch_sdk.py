import sys
p = sys.argv[1]
t = open(p, encoding='utf-8').read()
old_decl = 'DECL = re.compile(r"\b(EVERYTHING3_USERAPI\s+)?EVERYTHING3?_API\s+[\w\s\*]*?\b(Everything3?_\w+)\s*\(")'
new_decl = 'DECL = re.compile(r"\b(Everything3?_[A-Za-z0-9_]+)\s*\(")'
assert old_decl in t, 'decl pattern not found'
t = t.replace(old_decl, new_decl)
old_m = '        m = DECL.search(joined)\n        if m and not joined.startswith("#define"):'
new_m = '        m = DECL.search(joined)\n        if m and not joined.startswith("#define") and "API" in joined[:m.start(1)]:'
assert old_m in t, 'match block not found'
t = t.replace(old_m, new_m)
old_g = '        if re.match(r"^Everything3?_\w+$", line):\n            groups.setdefault(line, cur)'
new_g = '        mg = re.match(r"^(Everything3?_\w+)$", line)\n        if mg:\n            groups.setdefault(re.sub(r"(UTF8|W|A)$", "", mg.group(1)), cur)'
assert old_g in t, 'group block not found: ' + repr(old_g)
t = t.replace(old_g, new_g)
old_u = '"group": groups.get(name, "(ungrouped)"),'
new_u = '"group": groups.get(re.sub(r"(UTF8|W|A)$", "", name), "(ungrouped)"),'
assert old_u in t
t = t.replace(old_u, new_u)
open(p, 'w', encoding='utf-8', newline='\n').write(t)
print('patched')
