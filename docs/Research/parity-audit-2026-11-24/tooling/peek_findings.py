import json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant
root = sys.argv[1]
for name in sorted(os.listdir(os.path.join(root, 'findings'))):
    p = os.path.join(root, 'findings', name)
    try:
        d = load_tolerant(p)
    except ValueError as e:
        print(name, 'FAIL', str(e)[:150]); continue
    print('==', name, type(d).__name__, list(d.keys())[:8] if isinstance(d, dict) else len(d))
    f = d.get('features') if isinstance(d, dict) else None
    print('   features type:', type(f).__name__, 'len', len(f) if f is not None else None)
    if isinstance(f, list):
        print('   first keys:', list(f[0].keys())[:14]); print('   first id:', f[0].get('id'), '| status:', f[0].get('implementation_status'))
        print('   ids:', [x.get('id') for x in f])
    elif isinstance(f, dict):
        k = list(f.keys()); print('   ids:', k)
    print('   notes:', len(d.get('notes', [])) if isinstance(d, dict) else 0)
