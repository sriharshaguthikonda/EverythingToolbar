<!-- codex-handoff session_id=01a1b551-c7ae-71f3-9fd6-15306425d139 -->
# Handoff

## Status
- Everything 1.5 Beta parity and crash investigation remain in progress. The owner requests continued development, atomic commits, Ornith-first delegation, installation of tested builds, and pushes to the existing origin subject to privacy review.
- Branch `feat/standalone-window`, last known HEAD `57814bf`; commits are local and unpushed. Installed per-user version remains 3.5.0.0; 3.5.1.0 has not been installed or verified.
- Computer Use reported the physical Escape key and explicitly instructed the agent to stop Computer Use for that turn. Do not assume GUI acceptance or installation succeeded.
- Usage at handoff: 5-hour 95.0%; weekly 88.0%; context 31.5%.

## What changed
- Prior local commits added search window and parity improvements including independent window scopes, tabs, bookmark import, grouping, history menu, shell operation fixes, and shutdown/theme fixes. See `git log` and the parity records for details.
- `dff8d48` prevents cleared or disabled search history from returning via pending queries across windows. Full ordinary suite passed 692 tests with the current changes.
- `57814bf` bumps file and assembly versions to 3.5.1.0 and records the versioning rule; `4694b48` updates the older no-push instruction to reflect the owner's current authorization.
- A fresh Release solution build from `57814bf` started in `C:/Tools/Search_everything_Levenshtein/EverythingToolbar-install-57814bf`; completion and exit status were not observed. The older 3.5.0 installer was rejected as already installed; do not use it.

## Current files
- Active Q&A: `Q and A.qanda`; the question `legacy-7a29ef7d` asking the owner to quit the elevated launcher remains unresolved. Owner later authorized the agent to operate the installer elevated.
- Parity and deployment records: `docs/parity/2026-11-05/MASTER-TASK.md`, `SUPERVISOR.md`, `RELEASE-AND-ROLLBACK.md`, `progress.json`, and `docs/everything-1.5-parity-matrix.md`; some historical status entries are stale.
- Preserve owner untracked `.serena/`, `docs/migration/`, and existing handoff content; inspect `git status` before edits. Prior installed binaries are backed up under `C:/Tools/Search_everything_Levenshtein/backups/toolbar-window-20261108-preupdate/installed`; four roaming configuration files were hash-verified in `C:/Tools/Search_everything_Levenshtein/backups/toolbar-window-20261108-preinstaller-latest`.
- Existing AutoHotkey shortcut configuration was changed in an earlier session; do not overwrite it. Physical hotkey and selected-text delivery remain unverified.

## Open issues
- The outgoing history privacy review found a private installation path in `14b5ecd` (`docs/parity/2026-11-05/progress.json`) and a possible machine identifier in `615a94b` (`Installer/SharedInstaller.iss`). No push was made. Removing a value in a later commit does not remove it from outgoing history.
- A WPF invalid-window-handle failure remains unresolved; an earlier theme crash fix and shutdown-race hardening must not be represented as proof that all crashes are fixed. Check Windows Application/WER events and reproduce before changing behavior.
- Installer/update, live GUI acceptance, physical Ctrl+Alt+F, selected text, high contrast/DPI and other remaining parity gaps are not fully verified. Existing source tests do not establish installed-app acceptance.
- Ornith had returned `[claude-code:unrecognized_model]` on the latest queued attempt; inspect actual worker outcomes and follow the owner's local-first routing without claiming failed work.

## Next steps
1. Read Q&A and current git/process state. Check whether the detached-worktree Release build completed and validate its outputs; rebuild if its result cannot be established.
2. Build the 3.5.1.0 Inno installer from committed code. The owner authorized GUI installation and elevation. Preserve per-user mode and existing settings, verify backups, inspect the installer behavior, and verify installed version and binary hashes after update. Resolve Q&A question only after the update actually succeeds.
3. Continue crash investigation and remaining feasible parity features with focused tests and atomic commits. Record results and acceptance gaps.
4. Do not push the current outgoing history while private data is present. Find a privacy-safe publication approach that preserves existing history and owner work; re-audit every outgoing commit and image before any push. Do not force-push.

## Resume commands
```powershell
cd C:\Tools\Search_everything_Levenshtein\EverythingToolbar
git status --short
git log -8 --oneline
Get-Content 'Q and A.qanda'
Get-Process -Name EverythingToolbar.Launcher,MSBuild -ErrorAction SilentlyContinue | Select-Object Id,ProcessName,Responding
dotnet test EverythingToolbar.FuzzySearch.Tests/EverythingToolbar.FuzzySearch.Tests.csproj -c Release -p:Platform=x64 -p:SignAssembly=false -p:FuzzyManagedOnlyBuild=true
```

## Risks
- Never push the private path or any other private history. Git history rewriting can disturb existing work and must be handled carefully; do not force-push or erase the original branch.
- The launcher was running elevated. The installer and launcher pre-build event can force-terminate matching launcher processes; check the process list and preserve unsaved state. Previous legacy WiX registration checks found none, but recheck before unattended installation because that path can invoke a restart.
- Backups contain user configuration; preserve them. Do not uninstall Everything, alter its index/security settings, clean up unrelated processes, or claim a successful release without direct evidence.
