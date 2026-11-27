import json, os, sys, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant
reg = load_tolerant(os.path.join(sys.argv[1], 'REGISTRY-MERGED.json'))
fam = sys.argv[2] if len(sys.argv) > 2 else None
mode = sys.argv[3] if len(sys.argv) > 3 else 'disagree'
for f in reg['features']:
    if fam and f['family'] != fam: continue
    if f.get('implementation_status') is None: continue
    fp = f.get('first_pass') or {}
    if mode == 'disagree' and fp.get('agrees', True): continue
    if mode == 'nonfull' and f['implementation_status'] in ('DELEGATED',): continue
    ev = '; '.join('%s:%s %s' % ((e.get('file') or '?').split('/')[-1], e.get('lines') or '', (e.get('symbol') or '')[:40]) for e in (f.get('implementation_evidence') or [])[:3] if e.get('file'))
    print('-- %s [%s] (first: %s%s) %s' % (f['id'], f['implementation_status'], fp.get('status'), ' DISAGREE' if fp.get('agrees') is False else '', f['name']))
    print('     ev: %s' % ev[:300])
    te = '; '.join('%s::%s' % ((t.get('file') or '?').split('/')[-1], t.get('test')) for t in (f.get('test_evidence') or [])[:3])
    if te: print('     tests: %s' % te[:240])
    if fp.get('correction_note'): print('     correction: %s' % str(fp['correction_note'])[:300])
    for k in ('known_limitations', 'missing_functionality'):
        if f.get(k): print('     %s: %s' % (k, str(f[k])[:260]))
