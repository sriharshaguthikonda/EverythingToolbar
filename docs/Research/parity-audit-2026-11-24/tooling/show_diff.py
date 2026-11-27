import json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant
reg = load_tolerant(os.path.join(sys.argv[1], 'REGISTRY-MERGED.json')); fam = sys.argv[2]
short = {'FULL':'FULL','PARTIAL':'PART','MISSING':'MISS','BACKEND_SUPPORTED':'BCKSUP','DELEGATED':'DELEG','BLOCKED':'BLOCK','NOT_APPLICABLE':'NA','UNKNOWN':'UNK'}
n = 0
for f in reg['features']:
    if f['family'] != fam or not f.get('passes'): continue
    ps = f['passes']
    if len(ps) >= 2:
        n += 1
        a, b = ps[0], ps[1]
        if a.get('status') != b.get('status'):
            print('%-11s ornith=%-7s flash/supervisor=%-7s (final %s) %s' % (f['id'], short.get(a.get('status')), short.get(b.get('status')), short.get(f.get('implementation_status')), f['name'][:50]))
print('features with 2+ passes:', n)
