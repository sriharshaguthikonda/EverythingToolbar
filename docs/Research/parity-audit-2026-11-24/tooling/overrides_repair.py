#!/usr/bin/env python3
"""Repair supervisor override entries that a later batch replaced instead of merging (2026-11-26).
Usage: python -I overrides_repair.py AUDIT_DIR"""
import json
import os
import sys

root = sys.argv[1]


def update(name, area, features):
    """Deep-merge: a feature entry keeps keys it already has unless the new entry sets them."""
    path = os.path.join(root, "override", name)
    data = json.load(open(path, encoding="utf-8")) if os.path.exists(path) else {"area": area, "worker": "supervisor", "features": {}}
    for fid, fields in features.items():
        data["features"].setdefault(fid, {}).update(fields)
    open(path, "w", encoding="utf-8", newline="\n").write(json.dumps(data, indent=1, ensure_ascii=False) + "\n")
    print(name, len(data["features"]), "features")


update("property.json", "property", {
    "PROPERTY-002": {"implementation_status": "FULL", "backend_support": "NATIVE", "frontend_exposure": "FULL", "ownership": "Shared",
                     "known_limitations": "The path is shown only with the detailed item templates; the plain Compact and Normal templates show name and date modified only."},
    "PROPERTY-003": {"implementation_status": "FULL", "backend_support": "NATIVE", "frontend_exposure": "FULL", "ownership": "Shared"},
    "PROPERTY-004": {"implementation_status": "FULL", "backend_support": "NATIVE", "frontend_exposure": "FULL", "ownership": "Shared"},
    "PROPERTY-010": {"implementation_status": "FULL", "backend_support": "NATIVE", "frontend_exposure": "FULL", "ownership": "Shared",
                      "known_limitations": "Columns only; run-count behaviours are tracked under ACTION-018, ACTION-028 and BOOKMARK-015."},
    "PROPERTY-013": {"implementation_status": "DELEGATED", "backend_support": "NATIVE", "frontend_exposure": "DELEGATED", "ownership": "Shared",
                      "known_limitations": "Works only when typed; no property picker builds the search."},
    "PROPERTY-019": {"implementation_status": "DELEGATED", "backend_support": "N/A", "frontend_exposure": "DELEGATED"},
})
update("ui.json", "ui", {
    "UI-035": {"implementation_status": "FULL", "backend_support": "N/A", "frontend_exposure": "FULL", "ownership": "Frontend"},
})
update("search.json", "search", {
    "SEARCH-047": {"ownership": "Frontend"},
    "SEARCH-048": {"ownership": "Frontend"},
    "SEARCH-055": {"ownership": "Shared"},
})
update("results.json", "results", {
    "RESULTS-007": {"ownership": "Shared"},
})
update("action.json", "action", {
    "ACTION-028": {"ownership": "Shared"},
})
