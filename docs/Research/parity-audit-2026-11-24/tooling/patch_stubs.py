import sys
base = sys.argv[1]
edits = {
 '02-ui.txt': [('support/everything-options#language, support/everything-supported_languages |', 'support/everything-options#language, support/everything-supported_languages, forum/t17448 |'),
               ('UI | Custom open commands | 1.5 | both | forum/t13720 |', 'UI | Custom open commands | 1.5 | both | forum/t13720, forum/t11399 |')],
 '06-settings.txt': [('support/everything-installing_everything, forum/t5673, forum/t16868 |', 'support/everything-installing_everything, forum/t5673, forum/t16868, forum/t17663 |')],
 '01-search.txt': [('support/everything-searching#simple, support/everything-search_syntax#syntax |', 'support/everything-searching#simple, support/everything-search_syntax#syntax, forum/t16895 |')],
}
for name, pairs in edits.items():
    p = base + '/' + name
    t = open(p, encoding='utf-8').read()
    for old, new in pairs:
        n = t.count(old)
        print(name, 'replace count', n, '|', old[:50])
        t = t.replace(old, new)
    open(p, 'w', encoding='utf-8', newline='\n').write(t)
