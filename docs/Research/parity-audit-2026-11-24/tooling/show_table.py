import json, os, sys, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant
reg = load_tolerant(os.path.join(sys.argv[1], 'REGISTRY-MERGED.json'))
fams = sys.argv[2].split(',')
short = {'FULL': 'FULL', 'PARTIAL': 'PART', 'MISSING': 'MISS', 'BACKEND_SUPPORTED': 'BCKSUP', 'DELEGATED': 'DELEG', 'BLOCKED': 'BLOCK', 'NOT_APPLICABLE': 'NA', 'UNKNOWN': 'UNK'}
for fam in fams:
    rows = [f for f in reg['features'] if f['family'] == fam]
    print('==', fam, len(rows), dict(collections.Counter(short.get(f.get('implementation_status'), '-') for f in rows)))
    line = []
    for f in rows:
        st = short.get(f.get('implementation_status'), '-')
        extra = ''
        ps = f.get('passes') or []
        if len(ps) > 1 and any(p.get('status_changed') for p in ps):
            extra = '(was %s)' % short.get(ps[0].get('status'), '-')
        tests = len(f.get('test_evidence') or [])
        line.append('%s %s%s%s' % (f['id'].split('-')[1], st, extra, ' T%d' % tests if tests else ''))
    for i in range(0, len(line), 8):
        print('   ' + ' | '.join(line[i:i+8]))
if len(sys.argv) > 3 and sys.argv[3] == 'notes':
    for n in reg.get('worker_notes', []):
        if n['pass'] != 'first' and n['file'].startswith(tuple(fams)):
            print('----', n['file'])
            for x in n['notes'][:6]:
                print('  * ' + str(x)[:420])
