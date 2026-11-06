# I5 — preserve bookmark contents during rename

Owner: one queued Ornith edit worker, isolated `EverythingToolbar-ornith-20261105`; no git writes. Root owns UI integration and final verification. Extend the existing store, no new subsystem or dependency.

Insert before `/// <summary>Removes the bookmark with the given name (case-insensitive). False if absent.</summary>` in `EverythingToolbar.App/Search/SearchBookmarkStore.cs`:

```csharp
public bool Rename(string currentName, string newName)
{
    var trimmedName = (newName ?? "").Trim();
    var existing = Find((currentName ?? "").Trim());
    if (trimmedName.Length == 0 || existing is null)
        return false;

    var collision = Find(trimmedName);
    if (collision is not null && !ReferenceEquals(collision, existing))
        return false;

    Bookmarks.Remove(existing);
    InsertSorted(existing with { Name = trimmedName });
    Save();
    return true;
}
```

Add focused tests in `EverythingToolbar.FuzzySearch.Tests/SearchBookmarkStoreTests.cs` using the existing temporary-path fixture. Verify renamed query/filter/sort contents and sorted order survive reload; case-only rename succeeds; blank/missing/duplicate targets fail without changing entries. Root will also verify the newer Options snapshot survives rename after merging the localized method/test delta. This older worker worktree does not contain the new Options type; do not reimplement or copy it.

Check command:

```text
dotnet test EverythingToolbar.FuzzySearch.Tests/EverythingToolbar.FuzzySearch.Tests.csproj -c Release -p:Platform=x64 -p:SignAssembly=false -p:FuzzyManagedOnlyBuild=true --filter FullyQualifiedName~SearchBookmarkStoreTests
```

Do not edit other files, delegate, commit, push, initialize production settings or launch the toolbar. Preserve all existing work in the worktree. Report actual exit/results and files changed; no speculative success claims.
