import json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from auditlib import load_tolerant, feature_list
root = sys.argv[1]; want = set(sys.argv[2].split(',')); prefix = sys.argv[3]
for name in sorted(os.listdir(os.path.join(root, 'verify'))):
    if not name.startswith(prefix): continue
    d = load_tolerant(os.path.join(root, 'verify', name))
    for fid, f in feature_list(d):
        if fid in want:
            print(fid, json.dumps(f.get('test_evidence'), ensure_ascii=False)[:420])
