import json, sys, collections
it = json.load(open(sys.argv[1], encoding='utf-8')); rm = json.load(open(sys.argv[2], encoding='utf-8'))
print('property_catalogue items:', len(it.get('property_catalogue', [])), 'sample:', [x['name'] for x in it.get('property_catalogue', [])[:30]])
c = collections.Counter(r['mapped_to'] for r in rm['rows'])
print('top mapped features:', c.most_common(22))
print('UNMAPPED:')
for r in rm['rows']:
    if not r['mapped_to']:
        print('  ', r['row'], '[%s]' % r['kind'], r['feature'])
