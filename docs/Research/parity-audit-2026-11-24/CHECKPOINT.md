# Parity audit checkpoint

Status: CLOSED 2026-11-27 22:20 IST. All 12 workstreams finished, the red-team pass merged (one cosmetic citation fix), every renderer re-run with zero validation errors. The audit is complete and entirely local; nothing is committed or pushed.

## Scope reminder

Audit only. Authorised writes: `docs/everything-1.5-parity-matrix.md`, `docs/ROADMAP.md`, `docs/Research/parity-audit-2026-11-24/**`, the machine-readable registry under `docs/`. No application code, tests, backend, install, index, git commit, push, merge or GitHub issue changes. All of those constraints were respected: the audit touched only the files listed at the end of `SUMMARY.md`.

## What is finished

- Registry: 349 features (SEARCH 64, UI 56, RESULTS 36, PROPERTY 28, ACTION 28, SETTINGS 64, BOOKMARK 21, SDK 23, STABILITY 15, EXTRA 14) with 6,027 documented items in 14 tables. Validation: zero errors.
- Coverage: 308 applicable parity features: FULL 42 (13.6%), PARTIAL 103, MISSING 46, BACKEND_SUPPORTED 74, DELEGATED 43, NOT_APPLICABLE 12; native-any 47.1%, accessible 61.0%. No BLOCKED, no UNKNOWN, nothing live-verified.
- Documentation: 211 official documents captured (202 audited with features or item tables, 12 lookup/landing/support pages), 4,320 extracted rows mapped (exact 3,444, strong 753, weak 123, unmapped 0).
- Command reconciliation: 604 Everything commands classified (173 present, 169 absent, 0 unresolved) — `ui-command-reconciliation.md`.
- SDK matrix: SDK3 171 functions (39 used) and SDK2 87 functions (24 used) with 18 supervisor recommendations — `sdk-capability-matrix.md`.
- Test inventory: 534 tests (11 zero-assert, 62 fake/stub, 8 live-gated) — `test-inventory.md`.
- Prior art: 20 capability groups, 130 verified candidates, the five-found/two-inspected gate met for all 20; every URL returned 200 on recheck — `prior-art-recommendations.md`, `VERIFIED.md`, and appended to `docs/Research/landscape.yaml`.
- Roadmap: phases 0–9 rendered from the registry into `docs/ROADMAP.md` with the phases A–H history kept.
- Independent passes: every slice audited twice (ornith first, flash second) plus supervisor decisions; the red-team pass (workstream 12) is running.

## Order of work from here

Nothing owed. The red-team record is `findings-redteam.md`; the final report is `SUMMARY.md`; the owner reviews the working-tree diff before anything is committed. If the audit is ever re-run: the renderers are `tooling/render_docs.py` (matrix, registry, metrics), `tooling/render_extra.py` (SDK matrix, test inventory, command reconciliation, per-family findings), `tooling/render_roadmap.py` and `tooling/prior_art_render.py`, all driven from `REGISTRY-MERGED.json` in the scratch workspace.

## Unresolved questions

- Live Windows acceptance has not been run for any feature: every FULL and PARTIAL status is by source inspection. The live queue is phase 9 of the roadmap (123 features).
- Whether Everything applies its own sort options (natural sort, Unicode sort) to toolbar queries is not verified (RESULTS-008).
- Eight features (SEARCH-054, SEARCH-056, SEARCH-057, SEARCH-063, ACTION-021, BOOKMARK-018, BOOKMARK-020, STABILITY-010) have no symbol-matched citation; their evidence names the right files but the cited symbol text did not occur in the cited line window. Spot-checked by the supervisor; the red-team pass re-checks them.
- `docs/parity/2026-11-05/progress.json` reports different counts than the old matrix header; it stays as history only.
