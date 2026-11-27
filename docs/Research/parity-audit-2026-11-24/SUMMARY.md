# Parity audit summary: EverythingToolbar against Everything 1.5

Audit run 2026-11-24 to 2026-11-27. Scope: audit, gap analysis and development planning only. No feature was implemented.

## What was audited

| Item | Value |
| --- | --- |
| Toolbar commit | `403d6c92bd4f9148f6964469586630ab3c0069e5` on branch `feat/standalone-window` (fork version 3.5.2.0) |
| Everything versions | 1.5 reference 1.5.0.1424b Beta (the installed build, used for version facts only; the application was not run by this audit); stable line 1.4.1.1032; ES 1.1.1.40 |
| Upstream | `srwi/EverythingToolbar` develop `1260a08 (2026-11-01)`; fork 133 ahead and 7 behind merge-base `4752441` |
| Official documentation | 211 documents (support pages and forum topics authored by the voidtools developer), 202 audited, 0 pending; 389 community threads indexed as secondary evidence |
| Registry | 349 features with stable IDs in ten families; 6027 documented items in 14 item tables; 4320 extracted documentation rows mapped to features (exact 3444, strong 753, weak default 123, unmapped 0) |
| Command reconciliation | 604 Everything commands after collapsing variants of 1287 command IDs: present 173, delegated 7, name match 0, see-feature 140, absent 169, variant 36, surface 41, backend 38, not found by name 0 |
| Tests | 534 test methods inventoried; 11 without an assertion; 62 using a fake or stub; 8 live-gated |
| Method | deterministic inventories (scripts), then two independent passes per slice (local ornith worker, cloud flash worker) and a supervisor decision for every disagreement, with every citation checked mechanically against the audited commit |

## Coverage

Measured on 308 applicable parity features. Fork enhancements and requirements (29) and justified exclusions (12) are not in the denominator; blocked and unknown features would stay in it (there are none).

| Measure | Count | Percent |
| --- | ---: | ---: |
| FULL (all documented behaviour implemented) | 42 | 13.6% |
| PARTIAL (some behaviour, gaps remain) | 103 | 33.4% |
| DELEGATED (reached by passing the search to Everything, starting a task in Everything, or handing a step to the Windows shell) | 43 | 14.0% |
| BACKEND_SUPPORTED (Everything offers it, the toolbar does not use it) | 74 | 24.0% |
| MISSING | 46 | 14.9% |
| Fully implemented natively (FULL) | 42 | 13.6% |
| Implemented natively in whole or part (FULL + PARTIAL) | 145 | 47.1% |
| Accessible from the toolbar, native or by deliberate hand-off (FULL + PARTIAL + DELEGATED) | 188 | 61.0% |
| Not accessible (MISSING + BACKEND_SUPPORTED) | 120 | 39.0% |
| Verified live on Windows | 0 | 0.0% |
| Awaiting a live Windows run (FULL or PARTIAL) | 145 | 47.1% |
| With at least one named unit test | 73 | 23.7% |

| Category | Applicable | FULL | PARTIAL | DELEGATED | BACKEND_SUPPORTED | MISSING | Native full | Accessible |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Search | 63 | 12 | 10 | 37 | 1 | 3 | 19.0% | 93.7% |
| Results and sorting | 35 | 3 | 19 | 1 | 0 | 12 | 8.6% | 65.7% |
| Properties | 28 | 10 | 5 | 2 | 10 | 1 | 35.7% | 60.7% |
| File operations | 26 | 8 | 9 | 2 | 2 | 5 | 30.8% | 73.1% |
| User interface | 56 | 4 | 33 | 0 | 1 | 18 | 7.1% | 66.1% |
| Settings, indexing and backend | 61 | 0 | 6 | 1 | 49 | 5 | 0.0% | 11.5% |
| Bookmarks, filters, sessions and history | 20 | 4 | 12 | 0 | 2 | 2 | 20.0% | 80.0% |
| SDK, IPC and command line | 19 | 1 | 9 | 0 | 9 | 0 | 5.3% | 52.6% |

## The most significant gaps

- **Dynamic property columns** (PROPERTY-012, RESULTS-003, RESULTS-030, PROPERTY-021): The toolbar shows a fixed set of twelve columns. Everything 1.5 can show any of several hundred properties as a column, sorted and searched from the column header. Status: PROPERTY-012 MISSING; RESULTS-003 PARTIAL; RESULTS-030 PARTIAL; PROPERTY-021 PARTIAL.
- **Sorting options** (RESULTS-006, RESULTS-007, RESULTS-008, PROPERTY-014, RESULTS-009): Sorting is limited to thirteen fixed keys. Missing: sort by any property, the Advanced Sort dialog, mix files and folders, folders first and randomize (the last two have unused SDK3 calls). Status: RESULTS-006 PARTIAL; RESULTS-007 PARTIAL; RESULTS-008 MISSING; PROPERTY-014 PARTIAL; RESULTS-009 PARTIAL.
- **Result list commands** (RESULTS-016, RESULTS-017, RESULTS-018, RESULTS-026, RESULTS-027, UI-051, RESULTS-025): No select all, find in results, go to, jump to by typing, select special result or refresh command. Status: RESULTS-016 PARTIAL; RESULTS-017 MISSING; RESULTS-018 MISSING; RESULTS-026 MISSING; RESULTS-027 MISSING; UI-051 MISSING; RESULTS-025 MISSING.
- **Window modes** (UI-006, UI-007, UI-008, UI-009, UI-010, UI-011, UI-013, UI-014, UI-024, UI-052): No size presets, zoom or interface scale, fullscreen, always on top, frame styles, drag from the toolbar, hideable menu bar, Window menu or frame cycling. Status: UI-006 MISSING; UI-007 MISSING; UI-008 MISSING; UI-009 MISSING; UI-010 MISSING; UI-011 MISSING; UI-013 MISSING; UI-014 MISSING; UI-024 MISSING; UI-052 MISSING.
- **Search box completion and editing** (UI-056, UI-043, UI-044, SEARCH-047, UI-026): No Complete Word, clear button, drop on the search box, Insert Function dialog or paste variants; search completion is partial. Status: UI-056 MISSING; UI-043 MISSING; UI-044 MISSING; SEARCH-047 MISSING; UI-026 PARTIAL.
- **Menu and command coverage** (UI-016, UI-017, UI-018, UI-019, UI-020, UI-021, UI-022, UI-023, UI-025, UI-029, UI-054): The command reconciliation finds 169 Everything commands without a toolbar counterpart; 36 of 55 expanded-window menu items have no keyboard gesture and no menu has access keys. Status: UI-016 PARTIAL; UI-017 PARTIAL; UI-018 PARTIAL; UI-019 PARTIAL; UI-020 MISSING; UI-021 PARTIAL; UI-022 PARTIAL; UI-023 PARTIAL; UI-025 PARTIAL; UI-029 PARTIAL; UI-054 PARTIAL.
- **File operation safety and tools** (ACTION-009, ACTION-012, ACTION-013, ACTION-025, ACTION-008, ACTION-015): No copy to or move to dialog, no undo or redo, no set file time, no toolbar progress reporting, no permanent delete, and the expanded window has no toolbar context menu of its own. Status: ACTION-009 MISSING; ACTION-012 MISSING; ACTION-013 MISSING; ACTION-025 PARTIAL; ACTION-008 PARTIAL; ACTION-015 PARTIAL.
- **View and display options** (RESULTS-002, RESULTS-010, RESULTS-011, RESULTS-012, RESULTS-013, RESULTS-014, RESULTS-029, RESULTS-033, RESULTS-034, RESULTS-035, RESULTS-036): Several documented options exist only as fixed behaviour (highlighting, mouseover, full row select, single click open, size and date formats); thumbnails have one size; no alternate row colour. Status: RESULTS-002 PARTIAL; RESULTS-010 PARTIAL; RESULTS-011 MISSING; RESULTS-012 PARTIAL; RESULTS-013 PARTIAL; RESULTS-014 PARTIAL; RESULTS-029 PARTIAL; RESULTS-033 MISSING; RESULTS-034 PARTIAL; RESULTS-035 MISSING; RESULTS-036 PARTIAL.
- **Status bar** (UI-031, UI-032, RESULTS-019): The status bar shows only the result count and latency; no selectable parts, format strings or selection size. Status: UI-031 PARTIAL; UI-032 MISSING; RESULTS-019 PARTIAL.
- **Themes, colours and icons** (UI-038, UI-039, UI-041, UI-053): Light, dark and system themes exist; per-control fonts and colours, accent colours, theme packs and icon customization do not. Status: UI-038 PARTIAL; UI-039 PARTIAL; UI-041 PARTIAL; UI-053 PARTIAL.
- **Export** (RESULTS-028): CSV, TXT and EFU only; no M3U, TSV or JSON and no export of the selection only. Status: RESULTS-028 PARTIAL.
- **Find bar** (SEARCH-048, RESULTS-026): No find bar over the results. Status: SEARCH-048 MISSING; RESULTS-026 MISSING.

## Backend limitations and boundaries

- Everything is the only engine. The toolbar requests a fixed set of 13 properties per query; everything else the index knows is reachable only through typed search syntax, not through columns or pickers.
- SDK3 (171 functions declared in the vendored header) is used for 39 functions; 132 are unused, among them property discovery, typed property readers, live result monitoring, sort mix and folders first, total size and run count get and set. The SDK2 fallback reads size and date modified only.
- The SDK3 header declares no function for randomize, word completion, property writes or reading extended information as a command; these need a front-end implementation or a hand-off to Everything.
- 95 features are owned by the Everything engine (indexing, property stores, its own options and tools). The audit records them as backend-supported or delegated; none should be rebuilt in the toolbar.
- Whether Everything's own sort options (natural sort, Unicode sort) apply to toolbar queries is unverified.

## Recommended next phase

Phase 1 (search correctness) with the two small phase 2 items other phases depend on (property discovery and the SDK2 fallback columns), then the phase 3 command table. The roadmap in `docs/ROADMAP.md` lists every feature per phase with its acceptance gate.

## Features awaiting live verification

145 features are FULL or PARTIAL by source inspection. None was run in this audit. They form the phase 9 acceptance queue and are listed by family in the parity matrix.

## Files created or modified by the audit

All paths are inside the repository. Application source, tests, installer and backend configuration were not touched.

```
M docs/ROADMAP.md
 M docs/Research/landscape.yaml
 M docs/everything-1.5-parity-matrix.md
?? .serena/
?? _hydrate.err
?? _hydrate.json
?? docs/Research/parity-audit-2026-11-24/
?? docs/everything-1.5-feature-items.json
?? docs/everything-1.5-feature-registry.json
?? docs/feature-items.json
?? docs/feature-registry.json
?? docs/handoff/
?? docs/migration/
?? docs/parity-matrix.md
```

Modified tracked files (`M`): 3. New untracked paths (`??`): 11. Nothing is staged, committed or pushed.

## Remaining uncertainties

- No live run: every status comes from reading source and tests at the audited commit.
- Documentation coverage is relative to the discovered inventory (211 official documents); undocumented Everything behaviour can be missing from the registry.
- Worker findings were corrected by a second pass and by the supervisor, but 123 documentation rows are mapped to features only by a default assignment and were reviewed per document, not per row.
- Everything 1.5 is a beta: its SDK and documentation can change after this audit.
- Licences and activity of prior-art candidates were read from repository pages on 2026-11-27; a live trial on the target machine is still required before any reuse decision is closed.

## Prior-art record

20 capability groups researched, 148 candidates verified (HTTP 200 on recheck, 0 discarded). 20 of 20 groups meet the repository gate of five implementations found and two inspected at code level; the others are listed as incomplete in `prior-art-recommendations.md`.

## Independent review (workstream 12)

A read-only red-team pass reconciled the matrix, the registry, this summary and the coverage metrics (identical counts; denominators 308 applicable + 12 not-applicable + 29 fork features = 349; backend-owned 95 = 31 DELEGATED + 64 BACKEND_SUPPORTED), confirmed no feature is marked live-verified and found no parity overclaim. Its one finding (an evidence entry for BOOKMARK-008 without line numbers) was fixed before publication. Full record: `findings-redteam.md`.

## Fork enhancements (kept separate from parity)

29 features: FULL 28, PARTIAL 1. They are architectural requirements, not parity items: typo-tolerant search with its edit distance policy, vocabulary and cache, settings search, standalone window mode, extension grouping, recent search menu, custom actions, taskbar and launcher integration, named instances and the setup assistant, plus the stability requirements.

