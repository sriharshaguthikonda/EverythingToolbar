# Supervisor log — 2026-11-05

## Recovery

Baseline graph and origin heads verified read-only; no fetch, push, reset, stash or production replacement. One pre-existing toolbar launcher runs from the canonical Release build. Everything runs from `C:/Program Files/Everything/Everything.exe`; a service process is also present. One LM Studio desktop instance is resident. No extra worktrees existed before the campaign.

## Delegation ledger

| ID | Lane | Scope | Result | Root review |
|---|---|---|---|---|
| P0 | shell `bash` | Ornith read-only probe | WSL bash missing | Retried through explicit Git Bash |
| P1 | local.sh generalist | Matrix title + 3 rows | rc 0, 14 s, 2 turns; exact rows match source | Accepted as transport proof only; model route local.jsonl |
| Z0 | zcode.sh | ZCODE_OK probe | rc 1, 15 s, project_token_login_failed | No Flash execution credited; do not change account identity |
| A1 | local.sh generalist | Search/window audit A/B | rc 124, 480 s, zero output | No audit findings credited; narrowed retry A2 |
| A2 | local.sh generalist | One question: expanded flag handlers | rc 0, 153 s, 11 turns | Verified settings-write/reactive-copy finding; worker located corrected paths itself. Root found the all-flags overwrite consequence |
| I1 | local.sh devops-engineer | Public local flag setters, individual default change propagation | rc 124, 420 s, zero output/edits | No implementation credited; narrowed exact retry I1R |
| I1R | local.sh devops-engineer | SearchState.cs exact public setters and individual default propagation | rc 0, 107 s, 9 turns; FIFO wait 1166 s | Exact diff reviewed and integrated; worker 18 tests; root full regression passes. Reject worker's unsupported 'no remaining risk' conclusion |
| I2 | local.sh devops-engineer | AdvancedSearchQuery.cs exact size parser and range validation | rc 0, 45 s, 7 turns; FIFO wait 1241 s | Exact diff reviewed and integrated; worker Core build; root parser/dialog/full regression passes |
| B0 | public model_bridge | Sanitized architecture critique | Completed job 20261105T085040Z_05b45bce417cec62 | Advisory risks only: state leakage, paging/sort scope, SDK instance/version, preview isolation. No private source sent; SDK-version claims not accepted as evidence |
| B1 | public model_bridge | Public preview-host architecture | Completed job 20261105T092022Z_31dedead63f21dff | Advises OS surrogate, pumped STA, generation guards, stream-first, frame site, fallback. Microsoft host/lifecycle documentation independently checked; no local execution credited |

## Baseline verification

- Ordinary suite: 537 passed, 0 failed. Existing benchmark analyzer warnings.
- Live suite: 2 passed, 1 failed (`Probe_RangeViewportBehaviour`, initial fixture count zero). Typo distances 1–7 passed; observed corrected-query latency 48.6–101.7 ms on this run. Fixture race diagnosed by reading the test: no indexing wait before count assertion; other live tests have bounded waits.
- Theme fix present in ThemeService.ApplyTo/ApplyCustomLayers and GridViewColumnHeader styling. Earlier 08-light-theme.png and 09-dark-theme-fixed.png inspected; they show readable result/header text. Earlier 04-popup-toggle.png is dark only. No new screenshots credited.
- GUI helper current-window binding failed through both supported entry points; do not treat screenshot history or automated tests as fresh interactive proof.

## Implementation in progress

- Root reused the existing pinned WPF-UI 4.0.3 VirtualizingWrapPanel (MIT); inspected upstream panel and base source. No new package or custom panel. Resource load tests initially failed as expected, then the host lacked an HWND. An offscreen disposable WPF host now runs the real layout: two tests pass, covering 100,000 results, bounded containers, wrap geometry, spatial Down navigation, far ScrollIntoView, resize and details switch selection.
- Root integration preserves the ListView and its drag/context/edit handlers, uses native spatial grid navigation, and returns expanded-window search-box shortcuts to the search box only (I1).
- Root added a failing flag setter regression harness (CS0200 before I1). SearchBox toggles now bind to local state, with keyboard-accessible status ToggleButtons replacing double-click-only text indicators.
- Root corrected the live diagnostic's index race with a bounded ten-second poll and assertions for both generated fixture files and range contents. Live rerun is pending the implementation build.
- Root added Advanced Search unit/range validation tests (parser not implemented yet), unit selectors, visible validation feedback, initialization guards, and filename/path label spacing. Pure parser is next bounded Ornith task.
- Full Release build must run in an isolated verification worktree: the owner launcher runs from the canonical Release output. Do not overwrite its binaries by building the solution there.
- Root added secondary/tertiary sort persistence to tabs/named sessions with legacy JSON compatibility, plus native command-line handoff of these sorts and documented negative flag switches. App project builds; regression suite awaits queued dependencies.
- Root added optional attributes/accessed/recently-changed/run-date/run-count columns using existing SDK3 property interfaces and null-safe FILETIME conversion. Columns default hidden. App project builds; live property proof remains pending.

## Verified checkpoint

- Ordinary regression: 566 passed, zero failed. This includes environment-gated tests that do no live work unless enabled; do not credit their ordinary pass as live proof.
- Explicit live run: four passed. Paging fixtures use `file: parent:` and a bounded index-arrival wait. The first rerun exposed the generated directory as a third `path:` match; corrected the test query, not the backend. Latest fixture values include attributes 32, accessed/recent-change dates, unknown run-date, and run-count zero.
- Typo sweep distances 1–7: 42.4–90.2 ms latest run, exact/syntax safety passes. These runs differ from baseline and are not a controlled startup or scrolling benchmark.
- Root authored registered preview adaptation from official contracts after prior-art gate: OS surrogate only, pumped STA, stream-first/file/item initialization, frame/site, generation guards, pending render/resize coalescing, serialized unload/release, metadata fallback. No registration/security modification or new renderer/helper process.
- Live TXT/RTF preview lifecycle passes, including resize, switching, unsupported extension, exclusive-open after unload and rapid superseded selections. CUA document text and fresh screenshot show generated RTF contents. First obscured screenshot was rejected and not saved; a subsequent raised fixture screenshot is `evidence/registered-rtf-preview.png`.
- PDF/Office documents/MSG, hung-handler recovery, preview keys and full integrated theme acceptance remain open. An STA keeps WPF responsive but does not forcibly cancel synchronous COM calls.
- XAML Styler: 80/80. Full Release x64 solution build passes in `EverythingToolbar-verify-20261105`, with existing nullable/event/tuple/analyzer/DPI warnings. Final scoped refresh after coalescing is next.
- Rebuilt 55-row deduplicated matrix: FULL 1, PARTIAL 39, MISSING 5, DELEGATED 8, BLOCKED 2. This is a source-grounded checkpoint, not proof all seven independent Ornith audits ran. Only the narrow A2 audit succeeded.
- Campaign remains active. Next: checkpoint locally; independent preview review; thumbnail extraction cap; contrast resources; scoped windows and missing sidebar/view/import work.

### Preview lifetime review correction
Root found and fixed a per-HWND ownership hazard before the first checkpoint: delayed cleanup on an old preview STA could otherwise touch shared COM fields after a rebuilt host started. Each native host lifetime now captures its own PreviewSession. Live coverage moves the active TXT/RTF control between presentation sources and closes the old window. Latest full suite: 566 passed with LIVE_SHELL_PREVIEW=1 (other environment-gated cases remain ordinary passes). Final isolated Release solution refresh passed. Logs: artifacts/parity-session-checkpoint-tests-20261105.log and artifacts/parity-session-checkpoint-build-20261105.log.

### Thumbnail admission checkpoint
Root extended the existing shell thumbnail provider with two active extractions and 128 queued asynchronous waits. Overflow retains the extension icon; removed the outer per-tile Task.Run. Cache insertion is serialized to keep its 500-item bound under concurrent writers. Deterministic injected blocking-extractor tests prove burst admission, concurrency, draining and queued cancellation. Red compile (missing constructor) recorded before implementation; 11 thumbnail tests then pass, full ordinary suite 568 passes. This does not establish GUI scroll latency or hung-shell recovery. Logs: artifacts/parity-thumbnail-{red,green,regression}-20261105.log. Commit 9345bfd was local only; push skipped under the task's explicit prohibition.

### Independent preview review and primary-sort isolation
A3 Ornith generalist: rc 0, 244 s, 4 turns, 6,862 input / 10,194 output tokens. Read-only two-file review found no demonstrated cross-lifetime release/display problem. Root verified the captured sessions and generation guards. Observation retained: HWND destruction precedes asynchronous COM unload; this is not proof of hung-handler recovery.
I3 Ornith devops-engineer: rc 0, 59 s, 7 turns, 7,846 input / 1,878 output tokens. Four exact SearchState edits add nullable local primary-sort overrides and reset them explicitly; worker App build passes. Root reviewed the delta, preserved newer canonical comments, integrated and changed compact sort controls to use local state. New regression failed on settings mutation before integration; full suite then 569 passes. Explicit sorts survive default changes until ResetSort; tab restore no longer writes primary-sort defaults. Full independent window scopes remain missing. Logs: artifacts/parity-local-sort-{red,green}-20261105.log.
Commit bcca150 local only; push skipped under the task prohibition.

### Contrast checkpoint — 2026-11-06
I4 Ornith devops-engineer: rc 0, 156 s, 13 turns, 11,030 input / 4,678 output tokens; exact eight ThemeService edits and worker app build passed. Root reviewed and integrated the bounded changes. Runtime tests rejected the initially designed `ThemesDictionary.HighContrast` path: WPF-UI 4.0.3 exposes the enum but does not ship HighContrast.xaml. Its shipped HCWhite palette also has fixed colors and invalid forward StaticResource references when loaded alone. Root rejected both loading approaches, reused the pinned contrast roles with Windows dynamic system keys in HighContrastWpfUi.xaml, and retained the upstream MIT notice. See WPF-UI-CONTRAST-NOTICE.md.

The final implementation observes system parameter changes, replaces tracked dictionaries without accumulation, avoids computed translucent/accent overlays in contrast mode, disables acrylic and outlines selected results. Three new cases verify theme selection/inheritance and materialize all resources with custom four-profile coverage and legible button/disabled pairs. Full ordinary suite: 572 passed, 0 failed. Isolated Release x64 solution build passed with existing warnings. XAML: 82/82. Logs: artifacts/parity-contrast-{green,regression}-20261106.log, parity-release-20261106.log, parity-xaml-20261106.log. Actual OS contrast toggling and integrated GUI acceptance remain unverified; matrix row is PARTIAL.

B2 public model_bridge: completed job 20261106T062910Z_cc36b8d189c028bd. Advisory recommends explicit per-window DI scopes and inherited context for deferred views; rejects ambient current-provider/AsyncLocal as a primary routing mechanism. No private sources sent, no implementation credited. Window scopes remain outstanding.
Commit 90a169e local only; push skipped under the task prohibition.
