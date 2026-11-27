import json, os, sys, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant
root = sys.argv[1]; doc = sys.argv[2] if len(sys.argv) > 2 else None
rm = load_tolerant(os.path.join(root, 'ROW-MAP.json'))['rows']
rows = {r['row']: r for r in rm}
texts = {}
import glob
for p in glob.glob(os.path.join(root, 'extract', '*.json')):
    d = load_tolerant(p)
    for o in (d if isinstance(d, list) else [d]):
        for n, r in enumerate(o.get('rows', [])):
            texts['%s#%d' % (o.get('doc_id'), n)] = r
print('UNMAPPED:')
for r in rm:
    if not r['mapped_to']:
        t = texts.get(r['row'], {})
        print('  ', r['row'], '[%s]' % r['kind'], '|', t.get('feature'), '::', (t.get('behaviour') or '')[:120])
if doc:
    print('WEAK (doc-primary) rows for', doc)
    for r in rm:
        if r['doc_id'] == doc and r['how'] == 'doc-primary':
            t = texts.get(r['row'], {})
            print('  ', r['row'], '->', r['mapped_to'], '|', t.get('feature'), '::', (t.get('behaviour') or '')[:110])
