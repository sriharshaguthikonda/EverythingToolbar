# Release and rollback preparation

This campaign is not release-ready. Local development and scoped commits are authorized; push, merge, installation and replacement of the owner's running toolbar require explicit approval. No approval is requested while implementation and acceptance remain incomplete.

The owner launcher continues from the canonical Release output. Full solution builds use `../EverythingToolbar-verify-20261105`; never copy its launcher or native DLLs over the running application automatically. Native Everything Beta remains the fallback. No index/service/security migration is part of this patch.

Before release: finish the feature inventory backlog, inspect actual expanded/compact UI in light/dark/high contrast and 100/125/150 percent scaling, check multiple monitors and actual shortcut query delivery, run file operations only on generated fixtures, check backend restart/resume/Explorer recovery, and assess scrolling/startup/memory. Required live tests must be explicitly enabled, not inferred from ordinary regression counts.

Reproducible checks from the canonical repo:

```powershell
dotnet test EverythingToolbar.FuzzySearch.Tests/EverythingToolbar.FuzzySearch.Tests.csproj -c Release -p:Platform=x64 -p:SignAssembly=false -p:FuzzyManagedOnlyBuild=true
$env:LIVE_EVERYTHING='1'; $env:LIVE_SHELL_PREVIEW='1'
dotnet test EverythingToolbar.FuzzySearch.Tests/EverythingToolbar.FuzzySearch.Tests.csproj -c Release -p:Platform=x64 -p:SignAssembly=false -p:FuzzyManagedOnlyBuild=true --filter 'Category=LiveEverything|Category=LiveShellPreview'
dotnet xstyler -r -d . -c Settings.XamlStyler -p
```

Build from the verification worktree using VS2022 MSBuild, `/restore /m:2 /p:Configuration=Release /p:Platform=x64 /p:SignAssembly=false`. Record the exact reviewed commit and build manifest before seeking production approval. Preserve owner settings and the separate migration backups.

Rollback during local development: preserve the current patch/commit evidence and revert only the campaign commits on a separate named branch, review the resulting diff, and rerun checks. Do not reset the canonical branch, remove owner untracked files, or rewrite history. No production rollback is currently necessary because production binaries were not replaced. Saved JSON additions are optional; legacy tab/session files continue to load. Rolling back a frontend version must preserve the original configuration backup before older code can rewrite newer fields.

Release artifacts must include the matrix/counts, delegation ledger, checks, accepted/rejected evidence, known blockers and a concrete installation/rollback proposal for owner review.
