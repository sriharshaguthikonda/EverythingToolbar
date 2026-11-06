# ROADMAP — Everything 1.5 parity inside EverythingToolbar

Mission: near-complete native frontend for Everything 1.5 inside the fork, preserving taskbar UX and typo-tolerant search. Full brief and status detail: `docs/everything-1.5-parity-matrix.md`.

Phases (from the 2026-10-25 run brief):

| Phase | Scope | Status (2026-10-25, session 2) |
|---|---|---|
| A Preflight | repo audit, skills (T-REX + REA), baseline build/tests | DONE — REA MCP live after restart; T-REX invoked (trace in `.investigations/toolbar-search-pipeline/`) |
| B Inventory | Everything feature inventory + parity matrix | DONE + maintained per commit (`docs/everything-1.5-parity-matrix.md`) |
| C Prior-art | inspect Lertaro, SearchLight, Flow.Launcher, Files, QuickLook, PowerToys | DONE — `docs/Research/prior-art-expanded-ui.md` (licence conflicts flagged: QuickLook GPL, Files MIT/MPL split, SearchLight no LICENSE) |
| D Expanded UI | menu bar, virtualized result table, property columns, tabs, sidebars, preview, keyboard, context menu | **5 features landed session 2** (255/255 tests): native shell context menu (a818812), tabs (f37149b), folder sidebar (f186153) + session-1 details table/expanded window (e9938d6, 1b40717). Live elevated acceptance still pending (user UAC) |
| E Advanced features | bookmarks, sessions, export, batch rename, file ops, advanced search UI | bookmarks (f88866b), export (d5879e7), sessions (bfa5ae5), Edit-menu file ops w/ undo (c578ef8), advanced search dialog (e180861) DONE; remaining: batch rename (PowerRename adapt), Index Journal / file list editor launch items |
| F Stability | IPC recovery, sleep/hibernate (issue #4), DPI, perf budgets | queued; issues #3 (file dialog) stays a separate module |

Key constraints (do not re-litigate):
- One search engine: everything goes through `SearchSession` + `IEverythingClient` (TypoFallbackClient decorator). No second index, no second backend client.
- The primary expanded window shares the compact popup's search lane. Explicit File > New Window / Ctrl+N opens an independent scope sharing the backend and settings.
- Earlier blanket elevation claims are superseded by the 2026-11-05/06 live checks against installed Beta 1.5.0.1424b. No elevation, instance or security change was needed for this campaign's SDK3/SDK2 fixtures.
- Backend-owned features (index/settings/plugins) stay Delegated — launch Everything, never rebuild.
- PR #2 (head 500e3b5) stays unmerged pending owner GUI acceptance; do not merge PRs or push to GitHub without explicit owner approval (brief §15).

## Updates

- 2026-11-04: Milestone 1 standalone window landed (615a94b, local-only): `--window` launch + single-instance forwarding, placement persistence, GridSplitters, tray "Open Search Window", FilterSelector raw-type-name fix; 527/527 tests; live-verified (acceptance-evidence/).
- 2026-11-05: PHASE 1 THEME GATE CLOSED (5d77532): expanded-window black-on-black fixed — AppWindow surface now merges the custom Themes/{profile} dictionaries (was taskbar-only), themed GridView headers, accent layers stay taskbar-only, DateCreated culture fix. Dark + light live-verified on 9.1M-object index. 532/532 tests, xstyler 79/79, csharpier clean. Branch `feat/standalone-window` remains local-only (push/merge/install owner-gated). Remaining queue: folder sizes in Size column (Everything folder-size property), true multi-column thumbnail grid, live elevated acceptance checklist (user UAC), push/PR/install (owner).

- 2026-11-06: Local checkpoint 5f6b6cc adds five virtualized result modes, folders/filters/bookmarks navigation and complete captured bookmark state. Subsequent integration adds per-window scopes, validated column order/width persistence and a saved-session disk guard for extra windows. Ornith I6 repaired a pre-existing IFileOperation vtable mismatch after a real fixture crashed; root ABI and live copy/move/rename checks pass. SDK2 direct and automatic initial fallback pass. Full-window generated fixtures provide partial visual acceptance. Current truth: docs/parity/2026-11-05/progress.json and SUPERVISOR.md; grouping, import semantics, production acceptance and reliability/performance gates remain open. No push, installation or production replacement.
