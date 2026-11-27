import json, os, sys, re, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant, feature_list
root = sys.argv[1]; wanted = sys.argv[2].split(',')
forms = collections.Counter(); lens = []
for name in sorted(os.listdir(os.path.join(root, 'findings'))):
    if not name.startswith('search-'): continue
    d = load_tolerant(os.path.join(root, 'findings', name))
    for fid, f in feature_list(d):
        ev = f.get('implementation_evidence')
        s = ev if isinstance(ev, str) else json.dumps(ev, ensure_ascii=False)
        forms[type(ev).__name__] += 1; lens.append(len(s))
        if re.search(r'\.(cs|xaml)[:@]\d', s): forms['has file.cs:@N'] += 1
        if re.search(r'\w+\.\w+@\d+', s): forms['has Type.Member@N'] += 1
        if re.search(r'\w+@\d+', s): forms['has word@N'] += 1
        if fid in wanted:
            print('== %s [%s] %s' % (fid, f.get('implementation_status'), f.get('name')))
            print('   EV:', s[:700])
            te = f.get('test_evidence')
            print('   TE:', (te if isinstance(te, str) else json.dumps(te, ensure_ascii=False))[:300])
            for k in ('known_limitations', 'missing_functionality', 'recommended_approach', 'audit_note'):
                if f.get(k): print('   %s: %s' % (k, str(f.get(k))[:360]))
print('evidence forms:', dict(forms), 'avg len', sum(lens) // max(1, len(lens)))
