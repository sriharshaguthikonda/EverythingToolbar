import json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant
reg = load_tolerant(os.path.join(sys.argv[1], 'REGISTRY-MERGED.json'))
for fid in sys.argv[2].split(','):
    f = next(x for x in reg['features'] if x['id'] == fid)
    print('==', fid, f['name'], '| FINAL', f.get('implementation_status'))
    for p in f.get('passes', []):
        print('   pass %s [%s] status=%s changed=%s :: %s' % (p['pass'], p['worker'], p['status'], p.get('status_changed'), (p.get('note') or '')[:260]))
    print('   final limits: %s' % (f.get('known_limitations') or '-')[:300])
    print('   final missing: %s' % (f.get('missing_functionality') or '-')[:300])
