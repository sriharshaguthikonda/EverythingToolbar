# Workstream 12 findings: independent red-team review

Reviewer: ornith `software-architect` (read-only), 2026-11-27. Inputs: the rendered parity matrix, `REGISTRY-MERGED.json`, `SUMMARY.md` and the coverage metrics. Output: `override/redteam.json` (scratch); the one actionable finding was applied as a supervisor correction and is recorded below.

**Verdict: no parity overclaim found.** The reviewer reconciled the matrix, the registry, the summary and the metrics (identical counts, denominators 308 applicable + 12 not-applicable + 29 fork features = 349; backend-owned 95 = 31 DELEGATED + 64 BACKEND_SUPPORTED), and confirmed that no feature is marked live-verified anywhere.

- The reviewer's initial "stale matrix" hypothesis was withdrawn as wrong after re-reading the matrix header (commit `403d6c9`, FULL 42 / PARTIAL 103 / MISSING 46 / BACKEND_SUPPORTED 74 / DELEGATED 43 over 308 applicable — identical to the registry).
- One finding (cosmetic, fixed): BOOKMARK-008 carried an evidence entry citing `SearchBox.xaml` without line numbers, which overstates the summary's claim that every citation was mechanically checked. Fixed by replacing it with two concrete citations (`EverythingToolbar/Search/SearchCommands.cs:90-101`, `EverythingToolbar.App/Search/SearchState.cs:253-272`) and relabelling the shared-control statement as an explanatory note.
- Counts and totals of the command reconciliation (604 commands from 1,287 collapsed IDs) were recomputed and confirmed.
- Reviewer summary: `TOTAL challenges=1 spot_checks=5 findings=1`.
