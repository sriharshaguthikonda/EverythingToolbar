# Parity Audit Baseline (Agent 0 — repository + environment preflight)

Date: 2026-11-24. Author: Agent 0 (read-only preflight). Purpose: shared factual baseline for the 13-agent EverythingToolbar fork vs Voidtools Everything 1.5 parity audit. Every source statement below cites a path+line actually read or Glob-confirmed; claims not verifiable from source are marked UNVERIFIED. No git, no build, no application touch. Audit reference HEAD per task brief: `403d6c9` (docs internally cite `57814bf` as the 2026-11-12 matrix HEAD — see open questions).

## 1. Environment baseline

| Item | Value | Evidence / note |
| --- | --- | --- |
| Primary working dir | `C:/Tools/Search_everything_Levenshtein` | environment metadata |
| Project under audit | `.../EverythingToolbar` (fork) | Glob-confirmed tree |
| Platform / shell | win32, Git Bash; **no shell/git available** | environment metadata: "Is a git repository: false" — cannot run any git command; kept that way |
| OS | Windows 10.0.26200 x64 | environment metadata |
| Everything installed (file/product version) | **1.5.0.1424b** (native EXE); live SDK reports **1.5.0** | supervisor-verified 2026-11-24; matrix header line 3 |
| Installed toolbar build | **3.5.2.0** installed per ROADMAP/matrix (`54895cd` build chain) | ROADMAP.md:16; matrix:110 — contradicts HANDOFF.md (stale, see §7) |
| Fork canonical repo | `sriharshaguthikonda/EverythingToolbar`, default branch `main` | typo-tolerant-search.md:144 |
| Upstream remote | `srwi/EverythingToolbar` (`develop`) — never force-pushed | typo-tolerant-search.md:144-145 |
| Branch under audit | `feat/standalone-window` | matrix:3; PLAN.md:10 |
| Base upstream commit (typo design) | `srwi/EverythingToolbar develop @ 4752441` | typo-tolerant-search-design.md:4; typo-tolerant-search.md:213 |
| TFM / toolchain | net8.0-windows10.0.17763.0; LangVersion 12; Nullable enable; Platforms x64;ARM64; SignAssembly true (EverythingToolbar.snk); PublishReadyToRun true | Directory.Build.props:1-24 |
| Central package management | `Directory.Packages.props`, ManagePackageVersionsCentrally | summary + typo-tolerant-search-design.md:10 |

## 2. Repository state

Solution layout (all under `.../EverythingToolbar/`), confirmed by Glob of `**/*.csproj`:

- `Directory.Build.props` — global version 3.5.2.0, TFM, signing, style enforcement (`GenerateDocumentationFile`, `EnforceCodeStyleInBuild`).
- `Directory.Packages.props` — Central Package Management (SymSpell 6.7.3, Config.Net 5.2.1, Microsoft.Extensions.DependencyInjection 8.0.1, NLog 5.5.1, WPF-UI 4.0.3, xunit 2.9.2, etc.).
- `EverythingSDK/` — C++ DynamicLibrary → `Everything64.dll` (SDK2 / Everything 1.4 IPC); sources `src/Everything.c`, headers `include/Everything.h` + `Everything_IPC.h`.
- `EverythingSDK3/` — C++ DynamicLibrary → `Everything3.dll` (SDK3 / Everything 1.5 named-pipe API); `src/Everything3.c`, `include/Everything3.h`.
- `EverythingToolbar.Core/` — library, no packages, no project refs (base). Search: `Search/SearchQuery.cs`, `Search/IEverythingClient.cs`, `Search/IItemsProvider.cs`, `Data/SearchResult.cs`, `Data/BatchRenameEngine.cs`, `Search/ResultExporter.cs`. Services + Platform interfaces.
- `EverythingToolbar.Platform/` — library, UseWPF, AllowUnsafeBlocks; refs SDK+SDK3+Core; packages NLog, CsWin32. Search: `Search/EverythingClientRouter.cs`, `Search/EverythingPipeClient.cs`, `Search/EverythingIpcClient.cs`. Shell: `Shell/FileOperationsService.cs`, `Shell/RegisteredPreviewHost.cs`, `Shell/ShellContextMenuService.cs`. Helpers: `SystemSettings`, `RegistryValueWatcher`, `NativeMethods`.
- `EverythingToolbar.App/` — library; refs Core+FuzzySearch+Platform; packages CommunityToolkit.Mvvm, Config.Net. Key: `ToolbarSettings.cs` (IToolbarsettings), `ISettings.cs`, `SettingsProxy.cs`, `Helpers/ConfigPaths.cs`, `Search/{SearchSession,SearchState,TypoFallbackClient,EverythingItemsProvider,SearchTabManager,SearchBookmarkStore,SearchSessionStore,VirtualizingCollection,...}.cs`, `Services/SearchHistory.cs`, `SettingsSearch/SettingsSearchCatalog.cs`.
- `EverythingToolbar.FuzzySearch/` — library; **only** SymSpell package; no project refs; SignAssembly=false. Types: `SymSpellCandidateProvider.cs`, `FallbackQueryPlanner.cs`, `TokenVocabulary.cs`, `AliasStore.cs`, `FilenameTokenizer.cs`, `EditDistancePolicy.cs`, `SafeLiteralClassifier.cs`.
- `EverythingToolbar.FuzzySearch.Tests/` — xUnit test project; refs FuzzySearch+App+main; copies native DLLs for live integration. InternalsVisibleTo includes FuzzySearch.Tests.
- `EverythingToolbar.Launcher/` — WinExe entry point (`Launcher.cs:Main`); refs Deskband+main+Core+Platform; packages NativeTray, Xaml.Behaviors. COM refs IWshRuntimeLibrary + Shell32.
- `EverythingToolbar.Deskband/` — COM-hostable WPF library (EnableComHosting); refs main+Core+Platform. Types: `ToolbarControl.xaml.cs`, `Server.cs`, `ThirdParty/CSDeskBand.cs`.
- `EverythingToolbar/` — main UI library; refs SDK+App+Core+Platform; packages CommunityToolkit.Mvvm, Config.Net, DI, WPF-UI, NHotkey, NLog, CsWin32. Types: `AppServices.cs`, `SearchWindow.xaml.cs` (:AcrylicWindow), `ExpandedSearchWindow.xaml.cs`, `Controls/SearchResultsView.xaml.cs`, `Controls/SearchResultsDataView.xaml.cs`, `Search/SearchCommands.cs`, `Services/SearchHost.cs`, `Services/SearchWindowController.cs` (:ISearchWindowController), `App/BatchRenameDialog.xaml`.

Dependency direction (lowest to highest): SDK/SDK3 → Core → {FuzzySearch, Platform} → App → {Deskband, main} → Launcher. FuzzySearch is a leaf logic project (no internal refs).

## 3. Upstream and fork divergence

Fork delta over upstream `develop @ 4752441` (typo-tolerant-search.md:214-216):
- New project `EverythingToolbar.FuzzySearch` + `.Tests`.
- One decorator `TypoFallbackClient` implementing `IEverythingClient` around the router.
- One refresher `VocabularyRefresher`.
- Settings/UX additions (`IsTypoTolerantSearchEnabled`, typo distance options in `ToolbarSettings.cs:184-196`).
- Two csproj conditions: `FuzzyManagedOnlyBuild` (local-dev escape hatch that skips the .vcxproj SDK refs under dotnet CLI) and `.gitattributes`.
- Batch rename engine (`BatchRenameEngine.cs`, PowerRename-modeled) + `BatchRenameDialog.xaml` — fork additions layered on shell ops.
- Expanded-window work: tabs, sidebars (folder/filter/bookmark), 5 result view modes, column persistence, per-window DI scopes, advanced-search drafts, bookmarks import, grouping.

## 4. Architecture and project boundaries

### Project table
| Project | Role | TargetFramework | Project refs | Notable packages | Owns |
| --- | --- | --- | --- | --- | --- |
| EverythingSDK / SDK3 | Native IPC bridges | C++ DLL | — | — | `Everything64.dll` (1.4), `Everything3.dll` (1.5) |
| Core | Framework-agnostic library | net8.0-windows | none | none | Search model (`IEverythingClient`, `SearchQuery`, `IItemsProvider`), `BatchRenameEngine` |
| FuzzySearch | Pure typo logic leaf | net8.0-windows | none | SymSpell only | SymSpell candidate provider, planner, vocabulary, aliases |
| Platform | WPF/native adapters | net8.0-windows (WPF) | SDK+SDK3+Core | NLog, CsWin32 | Router + pipe/ipc clients, shell ops, preview host, registry/system helpers |
| App | Search engine wiring + settings | net8.0-windows | Core+FuzzySearch+Platform | CommunityToolkit.Mvvm, Config.Net | `SearchSession`, `SearchState`, `TypoFallbackClient`, stores, `ToolbarSettings`/`ISettings` |
| main (EverythingToolbar) | UI shell | net8.0-windows (WPF) | SDK+App+Core+Platform | DI, WPF-UI, NHotkey | Windows, controls, commands, `SearchWindowController`, BatchRenameDialog |
| Deskband | COM deskband host | net8.0-windows (WPF) | main+Core+Platform | Xaml.Behaviors, NLog | `ToolbarControl`, CSDeskBand server |
| Launcher | Entry point / tray / setup | net8.0-windows (WinExe) | Deskband+main+Core+Platform | NativeTray, Xaml.Behaviors | `Launcher.Main`, TrayIcon, TaskbarWindowHost, SetupAssistant |

### Dependency list (third-party, from Directory.Packages.props)
CommunityToolkit.Mvvm 8.4.2, Config.Net 5.2.1, Microsoft.Extensions.DependencyInjection 8.0.1, Microsoft.NET.Test.Sdk 17.11.1, Microsoft.Windows.CsWin32 0.3.335, Microsoft.Xaml.Behaviors.Wpf 1.1.161, NHotkey.Wpf 4.0.0, NLog 5.5.1, SymSpell 6.7.3, NativeTray 2.2.3, WPF-UI 4.0.3, xunit 2.9.2, xunit.runner.visualstudio 2.8.2.

## 5. Search pipeline data flow

### Typo-tolerant path (numbered), ≤15 steps
1. `SearchWindow.xaml` search box captures keystroke → `SearchState.SearchTerm` (`EverythingToolbar.App/Search/SearchState.cs`, ObservableProperty).
2. `SearchState.BuildSearchTerm()` applies filter prefix + global modifiers (diacritics:/prefix:/suffix:/ignore-punctuation:/ignore-whitespace:) then `ApplyMacros` (`.../App/Search/SearchState.cs`).
3. `SearchState.BuildSearchQuery()` wraps into `Core.Search.SearchQuery` sealed record (`.../Core/Search/SearchQuery.cs:6-22`).
4. `SearchSession.OnSearchStateChanged` → `Rebuild()` (`.../App/Search/SearchSession.cs:274-293`, `177-217`).
5. `Rebuild()` calls `BuildSearchQuery()`, constructs `new EverythingItemsProvider(...)` with `_everythingClient` + query (`.../App/Search/SearchSession.cs:193-207`).
6. `EverythingItemsProvider` implements `IItemsProvider<SearchResult>`; `FetchCount`→`QueryCount*`, `FetchRange`→`QueryRange*`, cached first page → `TryReadCachedFirstPage` (`.../App/Search/EverythingItemsProvider.cs:11`).
7. Call lands on the registered `IEverythingClient`, which is `TypoFallbackClient` (decorator, wired as `IEverythingClient` in DI) (`.../App/Search/TypoFallbackClient.cs`; AppServices registers it at [289]).
8. `TypoFallbackClient`: if raw count >= 1 return raw untouched; only on count == 0 && `IsTypoTolerantSearchEnabled` && !regex does it plan a fallback via `FallbackQueryPlanner` (`.../App/Search/TypoFallbackClient.cs:19`).
9. Planner uses `ITypoCandidateProvider` (SymSpell over `TokenVocabulary`), `AliasStore`, `SafeLiteralClassifier` in `EverythingToolbar.FuzzySearch`.
10. Fallback query is an OR group around the raw term; results never displace exact matches; correction hint surfaced via `SearchSession.FallbackHint` (`.../App/Search/SearchSession.cs:61, 251-254`).
11. Decorator delegates to `EverythingClientRouter` (`.../Platform/Search/EverythingClientRouter.cs:10`).
12. Router prefers `EverythingPipeClient` (SDK3, `Everything3.dll`, instance "1.5a" fallback) else falls back to `EverythingIpcClient` (SDK2, `Everything64.dll`, requires >= 1.4.1); retries every 5s (`.../Platform/Search/EverythingClientRouter.cs`; design doc `docs/typo-tolerant-search-design.md:26-28`).
13. `EverythingPipeClient.MaxSortCount=>3`, `SupportsExtensionGrouping=>true` (`.../Platform/Search/EverythingPipeClient.cs:12`).
14. Results stream back through `VirtualizingCollection<SearchResult>` (PageSize=256) to the WPF view.
15. `IEverythingClient` default contract: `MaxSortCount=>1`, `SupportsExtensionGrouping=>false`; pipe client overrides (`.../Core/Search/IEverythingClient.cs:9-46`).

### Raw (non-typo) path — same pipeline, steps 8-10 short-circuit on raw count >= 1; no planner involvement. Single engine rule: everything flows through `SearchSession` + `IEverythingClient`; no second index/backend (`ROADMAP.md:19`).

## 6. Existing documentation inventory

| File | Size (approx.) | Last-dated content | Purpose | Current vs stale @ HEAD |
| --- | --- | --- | --- | --- |
| `docs/everything-1.5-parity-matrix.md` | large (~136 lines) | updated 2026-11-12 to `57814bf` | canonical parity matrix (56 rows) | Maintained; header counts verified consistent (§7). Internal stale claim at line 110 (DefaultToWindowMode) and addendum duplicate at line 127 (batch rename) — see §7. |
| `docs/ROADMAP.md` | medium (~35 lines) | updated 2026-11-12 | phase plan + update log | Current; lists batch rename DONE (Phase E:13), DefaultToWindowMode landed (G:15), 3.5.2.0 installed (H:16). |
| `docs/handoff/HANDOFF.md` | medium (~48 lines) | ~2026-11-07/08 | codex handoff | STALE vs HEAD: claims installed 3.5.0.0 / 3.5.1.0 not installed (line 6) and `57814bf` = 3.5.1.0 (line 13); both superseded by 3.5.2.0. |
| `docs/typo-tolerant-search-design.md` | large (~143 lines) | 2026-09-29 | working design of typo layer | Design-history; baseline upstream `4752441`, Local Everything `1.5.0.1396a`. Not updated to current HEAD/installed build — UNVERIFIED as current. |
| `docs/typo-tolerant-search.md` | large (~217 lines) | ~2026-10-01 (BenchmarkG) | user guide + perf + CI | Current feature-wise; references older baseline `4752441` / `1.5.0.1396a`. |
| `docs/parity/2026-11-05/SUPERVISOR.md` | very large (~165 lines) | entries through 2026-11-08 | supervisor log + delegation ledger | Header says "2026-11-05" but runs to 2026-11-08; matrix later updated 2026-11-12 — header date misleading. Confirms batch rename live passes (lines 148/150). |
| `docs/parity/2026-11-05/PLAN.md` | medium (~52 lines) | 2026-11-06 checkpoint | implementation plan + queue | Historical; queue checkboxes partially done. |
| `docs/parity/2026-11-05/progress.json` | small (~169 lines) | 2026-11-06 | machine progress state | STALE counts (PARTIAL 43, MISSING 1, total 55) vs matrix header (PARTIAL 45, MISSING 0, total 56); `productionReplacementAuthorized:true` (line 8) conflicts with repeated no-production-replacement gating. |
| `docs/parity/2026-11-05/feature-inventory.json` | medium | 2026-11-06 | canonical JSON inventory referenced by matrix | STALE vs current matrix: counts differ (see above). Referenced as "Canonical inventory" by matrix line 3. |
| `docs/parity/2026-11-05/MASTER-TASK.md` | unknown | UNVERIFIED | master task brief | NOT READ in full — enumerated only. |
| `docs/parity/2026-11-05/{BOOKMARK-IMPORT,I5-BOOKMARK-RENAME,GROUPING,WINDOW-SCOPES,WPF-UI-CONTRAST-NOTICE,ORNITH-SIZE-BRIEF}.md` | unknown | UNVERIFIED | per-feature notes | NOT READ — enumerated only. |
| `docs/parity/2026-11-05/{RELEASE-AND-ROLLBACK,WIN32-ERROR-1400-DIAGNOSTIC}.md` + `.cs.txt` | unknown | UNVERIFIED | rollback / crash diagnostic | NOT READ — enumerated only. |
| `docs/Research/{landscape.yaml,prior-art-expanded-ui.md,preview-host-2026-11-05.md}` | unknown | UNVERIFIED | prior-art gate, preview architecture | NOT READ — enumerated only. |
| `docs/migration/everything-beta-2026-11-04/README.md` | unknown | 2026-11-04 | migration notes | NOT READ — enumerated only. |
| `AGENTS.md` | tiny (~6 lines) | UNVERIFIED | repo agent instructions | References `Q and A.qanda` (which audit rules forbid reading). |
| `README.md`, `README.zh-CN.md`, `FAQ.md`, `CONTRIBUTING.md` | medium | upstream-generic | user-facing docs | Upstream README; not fork-parity-specific. Enumerated, not fully re-read. |

## 7. Stale claims / duplicates / contradictions

| File:line | Exact quote | Problem | Evidence | Recommended correction |
| --- | --- | --- | --- | --- |
| matrix:127 | "Multi-file rename dialog … **Basic rename only** … PowerRename prior-art required before build" | False — batch rename fully implemented in fork. | `Core/Data/BatchRenameEngine.cs:17` (FileNameCase enum), `:53` (BatchRenameOptions record), `:140` (Plan), `:355` (ApplyCaseTransform); `EverythingToolbar/App/BatchRenameDialog.xaml` (x:Class EverythingToolbar.App.BatchRenameDialog; search/replace, regex, counter `${start=…,increment=…,padding=…}`, case transforms). Unit tests in FuzzySearch.Tests (`BatchRenameEngineTests.cs`, `BatchRenameApplyTests.cs`). ROADMAP.md:13 lists batch rename DONE. | Change status to PARTIAL/FULL and remove "prior-art required" note; cite BatchRenameEngine as evidence. |
| matrix:110 | "`DefaultToWindowMode` does not exist yet" | Stale — setting exists and is wired. | `EverythingToolbar.App/ToolbarSettings.cs:202` (`bool DefaultToWindowMode`); `EverythingToolbar/Services/SearchWindowController.cs:114,132,178,185,263,268` (IsDefaultToWindowMode routing). Matrix row 34 already shows it implemented; ROADMAP.md:15 confirms e0dda2f. | Correct the audit-line claim to "exists (e0dda2f), default off"; keep as settings-exposure gap only. |
| HANDOFF.md:6 | "Installed per-user version remains **3.5.0.0**; 3.5.1.0 has not been installed or verified." | Stale vs current install. | ROADMAP.md:16 ("3.5.1.0 AND 3.5.2.0 INSTALLED"); matrix:110 (3.5.2.0 installed). Directory.Build.props = 3.5.2.0. | Update HANDOFF status or mark STALE with correction to 3.5.2.0. |
| HANDOFF.md:13 | "`57814bf` bumps file and assembly versions to **3.5.1.0**" | Stale version. | `Directory.Build.props:3-4` FileVersion/AssemblyVersion = 3.5.2.0. | Correct to 3.5.2.0 (version bumped again after 57814bf). |
| feature-inventory.json:4-9 vs matrix:7 | counts FULL 1 / PARTIAL **43** / MISSING **1** / DELEGATED 8 / BLOCKED 2 = **55** | Canonical inventory no longer matches matrix header. | Matrix header line 7 (verified by grep): FULL **1**, PARTIAL **45**, MISSING **0**, DELEGATED **8**, BLOCKED **2**, total **56**. Grep counts of `\| (FULL|PARTIAL|MISSING|DELEGATED|BLOCKED) \|` = 56, with per-category 1/45/0/8/2. | Regenerate feature-inventory.json to HEAD or annotate divergence date. |
| matrix:127 vs matrix addendum:127 | "Multi-file rename dialog … Basic rename only" appears in BOTH the File-operations table and the voidtools-documentation gap addendum | Duplicate capability row across two tables (same claim, same stale status). | Same text at matrix:127 and in the addendum table (line 127) — both cite PowerRename prior-art. | De-duplicate; point addendum to the File-operations row as already-covered. |
| ROADMAP.md:23 / typo-tolerant-search.md | "PR #2 (head 500e3b5) stays **unmerged**" | Needs git verification; fork GitHub PR #2 reported closed by supervisor. | Cannot verify — no shell/git, and WebFetch/WebSearch forbidden. Supervisor note flags PR #2 closed. | Mark UNVERIFIED; later agent with git must confirm merge/closed state before trusting this line. |
| SUPERVISOR.md:1 (title) | "Supervisor log — **2026-11-05**" | Header date misleading; content runs to 2026-11-08, matrix later at 2026-11-12. | Body entries dated through 2026-11-07/08 (lines 3-164). | Add "last updated" marker; do not rely on title date. |
| progress.json:8 vs matrix/ROADMAP/handoff | `"productionReplacementAuthorized": true` | Conflicts with repeated owner-gating of production replacement / push. | Matrix:3 ("No backend install, instance or security changes"), ROADMAP.md:23 (no push/merge without approval), HANDOFF.md:44-47 (never push private history). | Treat as stale flag from 2026-11-06; reconcile to current no-production-replacement gating. |
| SearchHistory.cs:18-22 vs ConfigPaths.cs:6-15 | `history.xml` written to **LocalApplicationData**\EverythingToolbar while all other config uses **AppData (Roaming)**\EverythingToolbar | Inconsistent persistence location; also progress.json:164 installedPath = LocalApplicationData. | `App/Services/SearchHistory.cs:18-22` (`GetFolderPath(LocalApplicationData)`); `ConfigPaths.cs` GetConfigDirectory = `%AppData%\EverythingToolbar`. | Verify intent (roaming vs local) and document; flag for later agent. |

Verified matrix header counts (grep, exact token `\| <STATUS> \|`): FULL 1, PARTIAL 45, MISSING 0, DELEGATED 8, BLOCKED 2, total 56 — internally consistent.

## 8. Available tooling and skills

The verbatim supervisor agent roster was **not supplied** to me in this session; recorded here as UNVERIFIED. Evidenced delegation lanes from `SUPERVISOR.md:19-32` (Delegation ledger):
- Ornith workers via `local.sh` — two roles: **generalist** (audits/locate) and **devops-engineer** (exact edits); run in isolated named worktrees with **no git writes**; root reviews/integrates diffs. IDs I1R, I2, I3, I4, I5/I5R, I6 observed.
- `public model_bridge` — read-only advisory/architecture critique; no private source sent, no implementation credited (B0-B5).
- `zcode.sh` / Z Code — read-only probes only; encountered `project_token_login_failed` (no Flash execution credited).
- Supervisor/root — owns source reads, diff integration, full-suite regression, acceptance decisions.

Cross-cutting constraints observed: workers never commit/push/install/alter the canonical checkout; Release builds run in isolated verification worktrees to avoid overwriting the owner's production launcher; live/GUI tests are environment-gated (`LIVE_EVERYTHING=1`, `LIVE_EVERYTHING_LEGACY=1`, `LIVE_SHELL_FILE_OPERATIONS=1`) and computer-use is UIPI-blocked against the elevated process.

## 9. Open questions for later agents

- **Authoritative HEAD**: task brief says `403d6c9`; matrix/ROADMAP cite `57814bf` (2026-11-12). Which is current? UNVERIFIED without git.
- **PR #2 status**: "unmerged" per ROADMAP vs supervisor-reported closed — needs git verification.
- **Push gating**: private path in `14b5ecd` (`progress.json`) + possible machine id in `615a94b` (`Installer/SharedInstaller.iss`) still block push; privacy-safe publication approach unresolved; do not force-push.
- **Batch-rename matrix status**: source proves it exists; who reconciles matrix:127 (and the addendum duplicate)?
- **DefaultToWindowMode runtime drift**: default is off in source, but `settings.ini` set `true` as owner end state — document expected runtime config.
- **Persistence location divergence**: SearchHistory → LocalApplicationData vs everything else → Roaming AppData; intended?
- **Live acceptance gaps**: many matrix rows PARTIAL with "GUI proof unverified"; computer-use blocked by UIPI against the elevated launcher. Which rows can be accepted non-elevated?
- **HEAD commit reachability / PR #2 merge**: requires git (no shell here).

## 10. What I did not finish

- Did **not** read in full: `MASTER-TASK.md`, all `docs/parity/2026-11-05/*.md` per-feature notes, `docs/Research/{landscape.yaml,prior-art-expanded-ui.md,preview-host-2026-11-05.md}`, `docs/migration/.../README.md`, `README.zh-CN.md`, `FAQ.md`, `CONTRIBUTING.md`. Listed in §6 as enumerated-only / UNVERIFIED content-depth.
- Did **not** verify the feature-inventory.json per-section row breakdown (only matrix header counts confirmed by grep; JSON total not counted).
- Could **not** run git: environment reports non-git repo and no shell; HEAD `403d6c9`, PR #2 state, and commit reachability remain UNVERIFIED.
- Did **not** read `Q and A.qanda` (forbidden by audit rules), though AGENTS.md references it.
- Could not independently confirm the supervisor-supplied external facts (Everything 1.5.0.1424b install, fork/upstream repo identity) — recorded as verified-by-supervisor per task rules.

## 11. Supervisor verification (added 2026-11-24, shell available)

The supervisor re-checked the baseline's open questions and load-bearing claims against git and source. Corrections and confirmations:

| Claim in this baseline | Result | Evidence |
| --- | --- | --- |
| Authoritative HEAD | Confirmed `403d6c9` | `git rev-parse HEAD` = `403d6c92bd4f9148f6964469586630ab3c0069e5`; matrix and ROADMAP text citing `57814bf` is dated narrative, not the audited commit |
| PR #2 "stays unmerged" (ROADMAP:23) | Stale: merged | `500e3b5` is an ancestor of `origin/main`; merge commit `a26d86b` "Merge pull request #2" |
| Upstream position | Fork is 133 commits ahead of merge-base `4752441` and 7 behind upstream develop `1260a08` (2026-11-01) | `git rev-list --count` both ways; GitHub compare API |
| Batch rename exists | Confirmed | `EverythingToolbar.Core/Data/BatchRenameEngine.cs`, `EverythingToolbar/App/BatchRenameDialog.xaml`, `BatchRenameApply.cs`; tests `BatchRenameEngineTests.cs`, `BatchRenameApplyTests.cs` |
| SearchHistory stored under LocalApplicationData | Confirmed | `EverythingToolbar.App/Services/SearchHistory.cs:18-21`; other configuration uses `ApplicationData` (`EverythingToolbar.App/Helpers/ConfigPaths.cs:10-11`) |
| Typo fallback trigger | Confirmed: only when the raw count is 0, the setting is on and regex is off | `EverythingToolbar.App/Search/TypoFallbackClient.cs:142` |
| Router retry | Confirmed 5 seconds | `EverythingToolbar.Platform/Search/EverythingClientRouter.cs:18` |
| Pipe instance | The client connects with the constant `1.5a` when no instance name is set | `EverythingToolbar.Platform/Search/EverythingPipeClient.cs:24,77` — works with the installed 1.5.0.1424b, but a named-instance or renamed-default future would need a check |
| Search text is rewritten before it reaches the backend | New finding | `SearchState.ApplyMacros` replaces every `macro:` prefix and every `apos:` / `amp:` substring in the user's text; `GetGlobalModifierPrefix` wraps the whole search as `modifiers<...>` when 1.5-only match options are on (`EverythingToolbar.App/Search/SearchState.cs:350-397`). Audited in the search slice |
| Not verified | `AppServices` registration line, `VirtualizingCollection` page size, `docs/parity/2026-11-05/*` per-feature notes | Left as stated by Agent 0; not relied on by the registry |

Environment facts the baseline could not see: installed Everything `1.5.0.1424b` (`C:\Program Files\Everything\Everything.exe`), latest 1.5 on voidtools.com the same build, stable `1.4.1.1032`, ES `1.1.1.40`.
