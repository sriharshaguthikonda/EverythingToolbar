# Release and rollback preparation

This campaign is not feature-complete. On 2026-11-06 the owner explicitly requested installation and the window shortcut; that installation was performed and is recorded in SUPERVISOR.md. Push and merge remain unauthorized.

The owner launcher runs from the per-user installation. Full solution builds use `../EverythingToolbar-verify-20261105`; do not replace loaded files. The pre-install backup is `C:/Tools/Search_everything_Levenshtein/backups/toolbar-window-20261106`. Native Everything Beta remains the fallback. No index/service/security migration is part of this patch.

Before release: finish the feature inventory backlog, inspect actual expanded/compact UI in light/dark/high contrast and 100/125/150 percent scaling, check multiple monitors and actual shortcut query delivery, run file operations only on generated fixtures, check backend restart/resume/Explorer recovery, and assess scrolling/startup/memory. Required live tests must be explicitly enabled, not inferred from ordinary regression counts.

Reproducible checks from the canonical repo:

```powershell
dotnet test EverythingToolbar.FuzzySearch.Tests/EverythingToolbar.FuzzySearch.Tests.csproj -c Release -p:Platform=x64 -p:SignAssembly=false -p:FuzzyManagedOnlyBuild=true
$env:LIVE_EVERYTHING='1'; $env:LIVE_SHELL_PREVIEW='1'
dotnet test EverythingToolbar.FuzzySearch.Tests/EverythingToolbar.FuzzySearch.Tests.csproj -c Release -p:Platform=x64 -p:SignAssembly=false -p:FuzzyManagedOnlyBuild=true --filter 'Category=LiveEverything|Category=LiveShellPreview'
$env:LIVE_EVERYTHING_LEGACY='1'; $env:LIVE_SHELL_FILE_OPERATIONS='1'
dotnet test EverythingToolbar.FuzzySearch.Tests/EverythingToolbar.FuzzySearch.Tests.csproj -c Release -p:Platform=x64 -p:SignAssembly=false -p:FuzzyManagedOnlyBuild=true --filter 'FullyQualifiedName~EverythingLegacyLiveIntegrationTests|FullyQualifiedName~ShellFileOperationsLiveTests'
Remove-Item Env:LIVE_EVERYTHING,Env:LIVE_SHELL_PREVIEW,Env:LIVE_EVERYTHING_LEGACY,Env:LIVE_SHELL_FILE_OPERATIONS
dotnet xstyler -r -d . -c Settings.XamlStyler -p
```

Build from the verification worktree using VS2022 MSBuild, `/restore /m:2 /p:Configuration=Release /p:Platform=x64 /p:SignAssembly=false`. Record the exact reviewed commit and build manifest before seeking production approval. Preserve owner settings and the separate migration backups.

Rollback: stop the installed launcher, restore the backed-up `installed` directory and AHK script, then restart the existing AHK scheduled task. Preserve current settings before restoring the backed-up `config` directory; saved JSON additions are optional but older code may rewrite newer fields. For source rollback, use a separate named branch and review the diff. Do not reset the canonical branch, remove owner untracked files, or rewrite history.

The older Shell declaration has a known fatal IFileOperation ABI mismatch. Do not deploy or restore a pre-repair build for file-operation use. A rollback candidate must retain the corrected SDK vtable and pass the ABI/live fixture checks. Extra windows do not persist the shared primary tabs.json snapshot; settings and named bookmark/session stores remain shared deliberately.

Release artifacts must include the matrix/counts, delegation ledger, checks, accepted/rejected evidence, known blockers and a concrete installation/rollback proposal for owner review.
