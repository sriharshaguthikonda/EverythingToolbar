# Independent window scopes: implementation decision

Status: researched, not implemented or accepted. Existing global state remains the current behavior. No production setting or service change.

Reuse the installed Microsoft.Extensions.DependencyInjection container. Its [scope implementation](https://raw.githubusercontent.com/dotnet/runtime/main/src/libraries/Microsoft.Extensions.DependencyInjection/src/ServiceLookup/ServiceProviderEngineScope.cs) resolves services through the root with a separate scoped cache, captures disposable objects, and disposes them in reverse order. `CreateScope` calls the root; scopes are not a hierarchical override mechanism. Code inspected on 2026-11-06. [Caliburn's child container](https://raw.githubusercontent.com/Caliburn-Micro/Caliburn.Micro/master/src/Caliburn.Micro.Core/SimpleContainer.cs) copies container entries; adopting that API would replace existing registrations. [Prism's local region manager](https://raw.githubusercontent.com/PrismLibrary/Prism/master/src/Wpf/Prism.Wpf/Navigation/Regions/RegionManager.cs) is useful ownership precedent but does not convert this application's global service resolutions. Five verified candidates and reasons for reuse/reference are in landscape.yaml. No new DI package is justified. Local acceptance is required before closing the build decision.

Public ChatGPT advisory B2 recommends explicit scopes and factories plus an inherited context for views created after the root. It rejects ambient AsyncLocal/current-provider routing. This is advice, not tested implementation evidence.

## Required change

- Keep backend/router, vocabulary, shell adapters, settings defaults, filter/bookmark/session stores, global hooks and theme service shared.
- Scope mutable query state, SearchSession, SearchTabManager, search commands and any action/controller that captures those services. Audit singleton-to-scoped dependencies before changing registrations.
- Create and dispose one explicit scope per expanded window. Resolve the window from that scope. A root compact search lane must also have an explicit lifetime; enabling ValidateScopes cannot leave old root resolutions of scoped services.
- Route children through explicit constructors/factories. Current parameterless constructors and ServiceExtension resolve Ioc.Default before the visual parent exists. Setting an inherited provider after construction cannot retroactively fix those calls. Deferred templates, tooltips and popups require owner context too.
- Remove global field initializers from window-specific controls. Either build those controls explicitly with injected dependencies, or defer context-dependent setup until inherited context exists and undo subscriptions on unload. Avoid resolving a global view model then replacing it with a scoped one: the discarded object may retain subscriptions.
- Keep default shortcuts focusing the existing primary expanded window. Expose an explicit New Window action for another independent scope; closing one window must not clear a different active window reference.
- Restore persisted tabs once per appropriate window session and avoid last-closed-window overwriting another window's snapshot without a clear policy.

## Acceptance gates

Two simultaneously open windows must have different query/session/tab/selection objects and the same backend. Exercise different terms, flags, filters and sorts. Create A's deferred view after B opens and verify it resolves A. Test popup context. Closing A must cancel only A, unsubscribe/dispose once, and permit collection. B must still page and preview. Validate registrations, actual XAML creation and HWND lifetime; pure DI tests alone are insufficient.

No owner decision is currently needed. This record does not mark independent windows complete.