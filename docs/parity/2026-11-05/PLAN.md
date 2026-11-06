# Everything Beta parity implementation plan

**Goal:** Execute the owner brief in MASTER-TASK.md against the existing WPF frontend, preserving Everything as the sole filesystem index and the typo fallback.
**Architecture:** Extend existing search state, tabs, result view, shell adapters and settings. Reuse platform controls and the existing paging/client layer. Do not fork indexing or replace production binaries.
**Tech stack:** .NET 8, C# 12, WPF, SDK3/SDK2, xUnit, CSharpier, XAML Styler.
**Execution:** Owner explicitly requested continuous execution with Ornith and local commits. No further design approval round is required. Push, merge, install, uninstall, security changes and destructive migrations remain owner-gated.

## Baseline and ownership

- Canonical checkout: `feat/standalone-window`, `4c6142f0c488a8ca833fa8aea0671f33aa60c14f`.
- All four reported commits are reachable: 615a94b → 5d77532 → a5f832b → 4c6142f.
- Existing untracked `.serena/` and `docs/migration/` belong to the owner; preserve.
- Ornith worktree: `C:/Tools/Search_everything_Levenshtein/EverythingToolbar-ornith-20261105`, branch `codex/parity-ornith-20261105`. Workers never commit/push/install or alter the canonical checkout. Root reviews and integrates named files.
- Baseline: 537/537 ordinary tests pass; the suite includes environment-gated tests that return without running when unset. Actual LIVE_EVERYTHING run: 2 pass, range diagnostic fails before index catch-up. Logs in canonical `artifacts/`.
- Z Code probe failed authentication: `project_token_login_failed`; no Flash work credited.
- Windows GUI helper fails current toolbar binding with contradictory "no longer belongs ... current owner is ..." error. Existing acceptance screenshots inspected; fresh interactive acceptance remains open.

## Review focus

1. Search flags, sorts and result generations must not leak across tabs or overwrite user defaults.
2. All live tests must wait for asynchronous index updates using bounded polling and unique disposable fixtures.
3. Thumbnail grids must bound realized containers and retain selection, keyboard navigation, paging, context menu and drag operations.
4. Every resource key must have consumers, be unique within its dictionary and load through WPF; formatting is insufficient.
5. File operations use shell semantics and fixtures only; failed or cancelled operations must remain observable.

## Queue (refined as audits return)

- [x] Recover refs, worktrees, processes, dirty files and baseline tests.
- [x] Verify Ornith transport with a read-only title/rows probe; verify model route from local.jsonl.
- [ ] Audit A/B: search pipeline, cancellation, flags, window/tab/session ownership (Ornith).
- [ ] Audit C/D/E: result views, navigation, bookmarks, imports and shell operations (Ornith, serial).
- [ ] Audit F/G: compare official Beta inventory, backend ownership, reliability and performance (root + Ornith review).
- [x] Fix live range diagnostic indexing race, verify the full live category.
- [x] Implement verified search/tab persistence gaps; add failing tests before changes.
- [x] Complete advanced-search units/validation and keyboard accessibility within existing dialog.
- [x] Reuse an existing virtualizing wrap implementation if licence, source and machine-run gates permit; otherwise document exact blocker and continue independent features.
- [ ] Address remaining feasible sidebar/property/preview/window gaps in bounded reviewed slices.
- [x] Persist Details column widths/order through the existing settings and view, preserving hidden columns and rejecting invalid saved values. Temporary configuration and real WPF lifecycle fixtures cover restoration, reset, debounce and unload flush; interactive resize/reorder acceptance remains open.
- [x] Rebuild parity matrix with exact status, evidence, tests, GUI proof, priority, complexity and delegation fields; remove duplicate claims.
- [x] Run full tests, real SDK3 tests, formatting, XAML and Release x64 build; record actual limitations.
- [ ] Preserve scoped local commits; refresh repo context; release/rollback and precise handoff.

## Resume

Read `progress.json`, `SUPERVISOR.md`, this plan and the canonical parity matrix. Check `git status`, `git worktree list`, running processes and delegate ledger before writing. Never infer that a prior delegate is still running. Rerun checks after integrating changes.

## 2026-11-06 checkpoint

Local commits 9345bfd, bcca150, 90a169e, a584750, 8989528 and 5f6b6cc preserve the earlier slices, including five result modes, navigation sidebars and full bookmark state. The current integration adds independent window scopes and column persistence. Real WPF acceptance covers deferred owner context, isolated state/tabs, shared backend, disposal and session restore without overwriting primary tabs.json. A generated bookmark-click probe checks dispatcher responsiveness and query isolation.

The first enabled Shell operation fixture exposed a pre-existing fatal COM ABI mismatch. Ornith I6 applied the exact SDK slot repair; root verified the red/green ABI contract and actual copy/move/single/batch rename. Direct SDK2 and automatic initial fallback also pass live. These checks do not establish clipboard, Delete/Undo, conflict/cancel or reconnect acceptance. Generated full-window CUA checks rendered all five views and bookmark navigation; production shortcut, contrast/DPI, performance and broader GUI acceptance remain open. Grouping and native import semantics remain unresolved. See progress.json and SUPERVISOR.md for final counts/build logs. No push or production replacement.
