# CODEX MASTER TASK — EVERYTHINGTOOLBAR 1.5 BETA PARITY

## YOUR ROLE

You are **Codex, the lead software engineer, technical orchestrator, integration owner and final reviewer**.

Your primary delegated coding worker is **Ornith**, running locally through the existing AI setup.

**Use Ornith wherever its capabilities can safely complete useful work.**

Your goal is to transform:

`sriharshaguthikonda/EverythingToolbar`

into a **near-complete native Windows frontend for voidtools Everything 1.5 Beta**, while preserving our typo-tolerant search and existing taskbar integration.

### CRITICAL DIRECTIVES

1. **Do the work. Do not stop after producing a plan.**
2. **Delegate substantial independent work to Ornith wherever possible.**
3. **Do not duplicate features already developed.**
4. **Do not accept Ornith's conclusions without verification.**
5. **Keep implementing until all feasible feature gaps are addressed.**
6. **Preserve existing local code, settings, indexed data and user files.**
7. **Never create a second filesystem index.**
8. **Push each commit to the existing origin after the required private-data review. Install tested builds as directed in the repository AGENTS.md. Obtain owner approval before merging or uninstalling.**

Continue through multiple implementation phases during this execution. Preserve checkpoints so future sessions can resume precisely.

---

# PHASE 0 — RECOVER AND VERIFY CURRENT STATE

Repository:

`C:\Tools\Search_everything_Levenshtein\EverythingToolbar`

GitHub:

`https://github.com/sriharshaguthikonda/EverythingToolbar`

Latest reported local development:

| Commit | Feature |
|---|---|
| `615a94b` | Standalone desktop window |
| `5d77532` | Theme and contrast fixes |
| `4c6142f` | Folder sizes in results |
| `a5f832b` | Updated parity documentation |

Reported local branch:

`feat/standalone-window`

Reported verification:

- **537/537 automated tests passed**
- **79/79 XAML checks passed**
- CSharpier clean
- Release x64 build passed
- Dark and light themes tested
- Everything Beta connection reached approximately 9.1 million indexed objects
- Folder sizes visible in the results table

### Your first actions

Inspect:

- Current branch and HEAD
- Local and remote refs
- Commit graph and reachability
- Dirty files
- Worktrees
- Stashes
- Untracked project files
- Running EverythingToolbar and Everything processes
- Running agents and their worktree ownership

The reported commits may not all be ancestors of the reported branch HEAD. **Verify the actual graph and preserve every valid change.**

Do not reset or overwrite anything.

Read:

- `docs/everything-1.5-parity-matrix.md`
- `docs/ROADMAP.md`
- Relevant prior-art research
- Local acceptance screenshots
- Current implementation and tests

Establish a verified baseline before editing.

---

# PHASE 1 — ORNITH DELEGATION ARCHITECTURE

## Codex responsibilities

Codex owns:

- Overall architecture
- Feature selection
- Delegation planning
- Worktree coordination
- Independent review
- Integration
- GUI acceptance
- Regression testing
- Release readiness
- Final reporting

## Ornith responsibilities

Ornith should perform as much of the following as possible:

- Source-code analysis
- Call-chain tracing
- Research and documentation
- Feature-gap analysis
- Bounded implementation tasks
- C# and WPF code changes
- Unit and integration tests
- Benchmarking
- Static analysis
- Independent review
- Bug investigation
- Documentation updates

**Do not reserve every implementation task for Codex.**

Before implementing a feature directly, ask:

> Can Ornith safely implement or investigate this in an isolated scope while Codex handles another useful task?

If yes, delegate.

### Discover the actual delegation interface

Identify which tools currently expose Ornith.

Use the available local agent, CLI or model-server interface.

Verify the tool works with a small read-only task before assigning edits.

Do not assume that invoking a named agent succeeded merely because a command returned without an error.

If Ornith is inaccessible, document the exact failure and continue with Codex rather than abandoning the project.

### Parallel execution

Use parallel delegation when tasks are independent.

Examples:

| Worker | Task |
|---|---|
| Ornith A | Search and backend feature audit |
| Ornith B | UI and window feature audit |
| Codex | Inspect local GUI and review screenshots |

For implementation:

| Worker | Task |
|---|---|
| Ornith A | Independent feature implementation |
| Ornith B | Tests or review of a separate component |
| Codex | Integration and GUI verification |

Do not create more workers than local hardware and model capacity can support reliably.

Avoid context and memory oversubscription.

**Use isolated worktrees and explicit file ownership.**

Never let multiple agents make uncontrolled writes to the same files.

---

# PHASE 2 — VERIFY THE THEME REPAIR

The previous developer reported fixing the black-on-black text problem.

Root cause:

`ExpandedSearchWindow` used the `AppWindow` theme surface, but its theme registration did not merge the application-specific resource dictionaries containing the search result brushes.

The fix reportedly corrected this and added dark-mode column-header styling.

### Do not repeat completed work unnecessarily.

First verify that the repair is present.

Then finish the remaining acceptance tests:

- Compact toolbar popup in dark mode
- Compact toolbar popup in light mode
- Settings window
- Dropdowns and menus
- Context menus
- Selected and focused rows
- Dialogs
- Theme switching while running
- Windows high-contrast mode
- 100%, 125% and 150% display scaling
- Multi-monitor rendering

Inspect actual screenshots.

Acceptance screenshots are reportedly stored in:

`C:\Tools\Search_everything_Levenshtein\acceptance-evidence\`

Capture fresh images where required.

### Important lesson from the previous Ornith audit

Ornith previously proposed duplicate XAML resource keys and unused resources.

Codex identified and rejected these before committing.

Therefore, for all future Ornith patches:

- Verify that every allegedly missing resource is actually absent.
- Detect duplicate `x:Key` declarations.
- Detect newly added resource keys without consumers.
- Check WPF resource lookup and runtime loading.
- Verify that XAML parses in the real application.
- Independently review the diff.

Passing XAML Styler does not prove that resources load correctly.

**Do not mark GUI behaviour complete without real GUI evidence.**

---

# PHASE 3 — COMPLETE EVERYTHING 1.5 FEATURE INVENTORY

The existing parity matrix contains stale and duplicate entries.

It must be rebuilt against the actual source, current installed Everything Beta and official documentation.

Delegate independent audits to Ornith.

### Audit A — Search and query engine

Inspect:

- SDK3 integration
- SDK2 fallback
- Query syntax
- Advanced search
- Regex
- Match flags
- Filters
- Aliases
- Query history
- Typo-tolerant search
- Dynamic results
- Search interruption and cancellation

### Audit B — Desktop windows

Inspect:

- Standalone launch
- Single-instance routing
- Multiple windows
- Per-window tabs
- Session restoration
- Window layout
- Keyboard shortcuts
- Taskbar integration
- Focus and activation
- Multi-monitor behaviour
- DPI handling

### Audit C — Results and views

Inspect:

- Property columns
- Sorting
- Secondary and tertiary sorting
- Details view
- List view
- Icons
- Thumbnails
- Multiple thumbnail columns
- Grouping
- Selection
- Preview handlers
- Virtualisation
- File size and folder size
- Search status and timing

### Audit D — Navigation and saved state

Inspect:

- Folder tree
- Filter sidebar
- Bookmark sidebar
- Bookmark bar
- Search bookmarks
- Sessions
- Search history
- Import/export
- Layout persistence
- Saved searches

### Audit E — File operations

Inspect:

- Open/Open With
- Open Path
- Properties
- Shell context menus
- Rename
- Batch rename
- Copy
- Cut
- Paste
- Delete
- Undo
- Recycle Bin
- Drag-and-drop
- Progress reporting
- Error recovery

### Audit F — Everything 1.5 Beta-specific features

Inspect the real Beta feature set, including:

- Advanced file properties
- Property indexing
- Index Journal
- Virtual folders
- Result omissions
- Duplicate detection
- Undo features
- Index tools
- Plugins
- Everything Server
- ReFS/FAT features
- Hard-link handling
- Filters and custom columns
- Any newer Beta features

Distinguish features that belong in the frontend from features correctly owned by the native Everything backend.

### Audit G — Reliability and performance

Inspect:

- Startup latency
- Search latency
- Result paging
- Memory use
- Large result sets
- Sleep and hibernate
- Explorer restart
- Backend process restart
- Elevation mismatch
- Index availability
- Error handling
- Accessibility and visual contrast

### Audit output

Each feature must have:

| Field | Required value |
|---|---|
| Feature | Exact feature name |
| Native behaviour | What Everything Beta does |
| Current implementation | Existing code or missing |
| Status | FULL / PARTIAL / MISSING / DELEGATED / BLOCKED |
| Source evidence | File and relevant function |
| Missing work | Exact gap |
| Priority | Critical / High / Medium / Low |
| Complexity | Estimated relative effort |
| Tests | Existing and required |
| GUI proof | Verified or unverified |
| Delegation | Suitable Ornith task |

Codex must independently review the audit before accepting it.

---

# PHASE 4 — CONTINUOUS IMPLEMENTATION

**Do not stop after the audit.**

Turn the verified feature gaps into an implementation queue.

Prioritise high-value frontend gaps, but include all technically feasible features.

Initial candidates include:

1. Full thumbnail and icon views, including a virtualised multi-column thumbnail grid.
2. Independent search state for multiple expanded windows.
3. Complete Windows preview-handler integration.
4. Missing filter and bookmark sidebar functions.
5. More native Everything property columns.
6. Additional sorting and grouping controls.
7. Remaining bookmark and session functions.
8. Native Everything history, filters and session import.
9. File operation progress and undo handling.
10. Missing advanced search controls.
11. Accessibility and keyboard parity.
12. Remaining Beta-specific frontend controls.

**These are candidates, not confirmed gaps. Verify each against the actual code before implementing.**

## Required development loop

For each feasible feature:

### Step 1 — Codex plans

Determine the smallest complete implementation slice.

Identify dependencies and likely risks.

### Step 2 — Delegate

Send Ornith a bounded task with:

- Objective
- Exact source files
- Allowed changes
- Required tests
- Reference behaviour
- Acceptance criteria
- Explicit prohibited actions
- Expected handoff format

### Step 3 — Ornith implements

Ornith writes code, tests and supporting documentation in its assigned isolated worktree.

### Step 4 — Codex reviews

Independently inspect:

- Correctness
- Existing functionality
- Duplicate implementations
- Resource handling
- Thread safety
- IPC handling
- Error paths
- Performance
- Licence compliance
- Test coverage
- Risk to user files

### Step 5 — Integrate and test

Run:

- Focused tests
- Full relevant regression tests
- CSharpier
- XAML Styler
- Release x64 build
- Real Windows tests where applicable

### Step 6 — Preserve progress

Commit verified changes locally.

Update the feature matrix.

Record the accepted Ornith contribution.

### Step 7 — Continue

**Select the next feasible feature immediately.**

Repeat the cycle through the full parity backlog.

If a feature cannot be completed safely, record the specific blocker and proceed to another independent feature.

Do not report completion merely because a large number of tests pass.

---

# PHASE 5 — PRESERVE THE EVERYTHING ARCHITECTURE

Everything remains the sole source of indexed filesystem data.

Architecture:

Everything 1.5 Beta index  
→ Existing SDK3 client  
→ SDK2 fallback where appropriate  
→ Existing search/session layer  
→ Typo correction and aliases  
→ Desktop window / compact toolbar

Do not add:

- A second filesystem crawler
- A parallel full-path index
- Another NTFS monitoring service
- A replacement for native Everything indexing
- An unnecessary persistent copy of the complete index

Reuse the native backend for indexing, journals and other backend-owned functions.

Expose these capabilities through the frontend where supported.

---

# PHASE 6 — QUALITY GATES

### Visual acceptance

Inspect screenshots in light and dark modes.

No black-on-black, white-on-white, invisible controls or unreadable selected states.

### Search acceptance

Verify real searches against the intended Everything Beta instance.

Check exact results, typo correction, query flags and sorting.

### File safety

Use generated test fixtures for rename, delete, copy, move and undo tests.

Never test destructive operations on personal files.

### Performance

Measure changes against the existing implementation.

Avoid regressions in search latency, startup time, memory and scrolling.

### Reliability

Check backend restarts, disconnections, sleep/hibernate, Explorer restart and application recovery.

Do not claim a feature is live-verified from a mock or unit test.

---

# PHASE 7 — WORK CONTINUITY

This is an extended development campaign.

Maintain durable checkpoints containing:

- Current branch and commit
- Worktree ownership
- Accepted patches
- Active delegates
- Test results
- Known defects
- Feature matrix
- Next tasks
- Exact commands needed to resume

Use a clear supervisor log and machine-readable progress state.

If context limits or the current execution session interrupt progress, save a clean handoff for the next Codex session.

Do not claim that the agents continue working after their execution has ended.

**Do not voluntarily stop at another small milestone while feasible, authorised work remains.**

---

# PHASE 8 — OWNER APPROVAL GATES

Codex and Ornith may perform non-destructive local development, builds, tests, reviews and scoped local commits.

The following require explicit owner approval:

- Pushing branches to GitHub
- Merging into `main`
- Installing or replacing the production application
- Uninstalling native Everything or Listary
- Deleting user data or index files
- Altering elevation or security configuration
- Destructive migrations or history changes

Keep the native Everything Beta application as a working fallback.

Do not bypass owner approval through a delegated worker.

---

# FINAL DEFINITION OF DONE

The campaign is ready for owner review only when:

1. All feasible frontend features from the verified Everything 1.5 Beta inventory are implemented or correctly delegated.
2. Remaining blockers are specific and evidence-backed.
3. Standalone and taskbar search both work.
4. Dark/light themes and accessibility are verified.
5. The intended Everything Beta backend is used reliably.
6. All automated and required live tests pass.
7. No serious file-safety or performance regression remains.
8. Every accepted change is preserved in a local commit.
9. A release and rollback plan is ready.

## Required final report

Include:

- Final branch and commit SHA
- Full feature-parity matrix
- FULL / PARTIAL / MISSING / DELEGATED / BLOCKED counts
- Ornith delegation ledger
- Features implemented by each agent
- Rejected Ornith patches and reasons
- Test counts and build results
- Before/after screenshots
- Search and performance benchmarks
- Remaining limitations
- Release-readiness assessment

## START NOW

1. Recover and verify the latest local branch.
2. Confirm the theme fix and remaining popup checks.
3. Delegate the feature-parity audit to Ornith.
4. Independently review its findings.
5. Begin implementing the highest-value missing feature.
6. Continue through subsequent feasible features without waiting for another planning prompt.

**Codex leads. Ornith executes where possible. Codex verifies everything. The objective is maximum feasible Everything 1.5 Beta parity—not another short milestone.**
