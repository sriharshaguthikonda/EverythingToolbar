import json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant
root, wanted = sys.argv[1], sys.argv[2].split(',')
for name in sorted(os.listdir(os.path.join(root, 'findings'))):
    d = load_tolerant(os.path.join(root, 'findings', name))
    feats = d.get('features')
    feats = feats if isinstance(feats, list) else [dict(v, id=k) for k, v in feats.items()]
    print('=====', name, '| worker:', d.get('worker'), '| range:', d.get('range'))
    if d.get('architecture_summary'):
        print('ARCHITECTURE SUMMARY:', str(d['architecture_summary'])[:1800])
    for f in feats:
        if f.get('id') in wanted or wanted == ['*']:
            ev = '; '.join('%s:%s %s' % (e.get('file', '').split('/')[-1], e.get('lines', ''), (e.get('symbol') or '')) for e in (f.get('implementation_evidence') or [])[:4])
            te = '; '.join('%s::%s' % (t.get('file', '').split('/')[-1], t.get('test', '')) for t in (f.get('test_evidence') or [])[:3])
            print('-- %s %s [%s] be=%s fe=%s own=%s ver=%s prio=%s cx=%s ph=%s' % (f.get('id'), f.get('name'), f.get('implementation_status'), f.get('backend_support'), f.get('frontend_exposure'), f.get('ownership'), ','.join(f.get('verification_level') or []), f.get('priority'), f.get('complexity'), f.get('roadmap_phase')))
            print('     evidence: %s' % ev[:330])
            print('     tests: %s' % te[:220])
            for k in ('known_limitations', 'missing_functionality', 'recommended_approach', 'audit_note'):
                if f.get(k):
                    print('     %s: %s' % (k, str(f.get(k))[:300]))
    for n in d.get('notes', [])[:12]:
        print('NOTE:', str(n)[:500])
