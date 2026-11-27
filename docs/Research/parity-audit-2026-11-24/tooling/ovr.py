"""Helper for supervisor override scripts: deep-merge entries into override/<area>.json without dropping earlier keys."""
import json
import os


def update(root, name, area, features):
    path = os.path.join(root, "override", name)
    data = json.load(open(path, encoding="utf-8")) if os.path.exists(path) else {"area": area, "worker": "supervisor", "features": {}}
    for fid, fields in features.items():
        data["features"].setdefault(fid, {}).update(fields)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    open(path, "w", encoding="utf-8", newline="\n").write(json.dumps(data, indent=1, ensure_ascii=False) + "\n")
    return len(data["features"])
