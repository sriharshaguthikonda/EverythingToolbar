# Paged grouping design and prior art

Status: research/design, not an implemented feature. Verified 2026-11-06; recheck 2026-12-06.

The frontend must not feed millions of virtual rows into client-side collection grouping. Backend sorting must establish the order for the whole result set; grouping only cached pages would give false global semantics. Everything remains the sole index.

## Existing implementations inspected

Five candidates and verified source URLs are recorded in `docs/Research/landscape.yaml` under `paged_grouping_20261106`.

- WPF `ListCollectionView.PrepareGroups` loops from zero to `InternalList.Count` and adds each item to subgroups. UI container virtualization does not remove this data traversal. Reuse WPF rendering, but do not enable `GroupDescriptions` over the paged source.
- Swordfish's virtual collection is a page-backed `IList`; its enumerator walks every index up to Count. Its source header identifies MS-PL provenance despite repository metadata reporting CC0. It does not supply backend group ranks or counts. Do not copy or replace the existing collection with it.
- DynamicData `GroupOn` keeps both a group cache and an item cache and regroups those known items. It supports live in-memory collections, but cannot discover unrequested backend pages. No new reactive collection dependency is justified.
- lvaleriu's Virtualization and Bea Stollnitz's filtering/sorting example demonstrate page-backed collection patterns. Existing local paging already provides that capability; neither is accepted as a proven drop-in backend grouping implementation.

Searches covered `wpf data virtualization grouping`, `VirtualizingCollection`, broader `wpf virtualization`, code-level `VirtualizingCollection`, framework grouping, and observable grouping. Empty repository queries were broadened, not treated as absence. Different vocabulary yielded eager grouping and paged collections, with no new class providing Everything group ranks. Stop this research round here; reconsider if the backend contract changes.

## Proposed bounded scope

Folder or extension grouping can use a backend primary sort by the same key, then annotate actual result rows at key transitions. Each nonzero page needs its predecessor from the same query generation to decide its first boundary. Keep the existing selector and result count; headers should not become fake selectable results. Query changes invalidate boundary metadata together with pages. Avoid per-visible-row backend requests.

Keep the user's within-group primary/secondary sorts distinct from the effective backend group-first ordering. Snapshot and bookmark restoration must preserve both, without changing global defaults. A backend with a three-sort limit needs explicit truncation or an unavailable grouping choice; do not silently discard an active sort.

Collapsing groups requires trustworthy global group counts/ranks or independent backend subqueries. Do not label boundary decoration as collapsible grouping. Date/size buckets also require a documented global order and stable bucketing rules before implementation.

Acceptance needs page boundaries, disjoint groups with identical keys, reversed order, cancellation/result-generation changes, saved state, selection, and bounded page/container counts. A machine run remains required before closing the build decision.

## Native evidence

The [native developer's grouping discussion](https://voidtools.com/forum/viewtopic.php?p=59670) distinguishes requested collapsible groups from sorting by extension. [Native duplicate documentation](https://www.voidtools.com/forum/viewtopic.php?f=12&t=12733) documents duplicate dividing lines and hashed group colors. These are different capabilities; older discussions do not prove the current Beta lacks every group feature. The vendored SDK3 header contains no group/rank API symbol. A current native UI check remains necessary.
