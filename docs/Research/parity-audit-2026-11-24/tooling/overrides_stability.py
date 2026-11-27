#!/usr/bin/env python3
"""Supervisor decisions for the stability and fork-enhancement slice (2026-11-27).

Rule applied: implementation status and verification are separate. The second pass lowered seven requirements to
PARTIAL only because they have no tests or no live run; that belongs to verification. One finding of the second pass
was checked in the source and is real (STABILITY-001).
Usage: python -I overrides_stability.py AUDIT_DIR"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ovr import update  # noqa: E402

SV = ["Source verified"]
update(sys.argv[1], "stability.json", "stability", {
    "STABILITY-001": {"implementation_status": "PARTIAL", "backend_support": "N/A", "frontend_exposure": "FULL", "ownership": "Frontend",
                      "audit_note": "Supervisor decision 2026-11-27: the first pass marked this FULL. The second pass reported that the previously displayed item is returned as a placeholder while a new page loads; this was checked in the source and holds: UpdateProvider resets the pages but not the placeholder dictionary (EverythingToolbar.App/Search/VirtualizingCollection.cs:70-88), and the indexer returns the stored item for an index while its page is loading (lines 257-260 and 273-274). An abandoned fetch cannot deliver (cancellation token, lines 181-182), but items of the previous query stay visible at the same positions until the first page of the new query arrives. Abandoned-fetch cancellation is correct; the placeholder behaviour is what makes the requirement incomplete.",
                      "known_limitations": "After a new keystroke, the items of the previous query remain visible at their positions until the first page of the new query arrives (placeholder lookups in VirtualizingCollection.cs:257-260 and 273-274; the placeholder dictionary is not cleared in UpdateProvider, lines 70-88). With a slow query the old results can be read as if they were the answer. No unit test covers cancellation or stale-result prevention.",
                      "missing_functionality": "Drop placeholders of the previous query when the provider is replaced; unit tests for cancellation and stale-result prevention",
                      "recommended_approach": "Clear the placeholder dictionary in UpdateProvider and keep placeholders only for page loads caused by scrolling (provider unchanged). Add unit tests: a superseded fetch cannot write into the collection; after UpdateProvider the indexer returns no item of the previous provider.",
                      "priority": "P1", "complexity": "S", "roadmap_phase": 8,
                      "acceptance_criteria": ["A test proves that after the provider is replaced no item of the old provider is returned at any index", "A test cancels an in-flight page load and proves its items are discarded", "Live: typing a slow query never shows the previous answer under the new search text"]},
    "STABILITY-003": {"implementation_status": "FULL", "backend_support": "N/A", "frontend_exposure": "FULL", "ownership": "Frontend", "verification_level": SV,
                      "audit_note": "Supervisor decision 2026-11-27: the second pass lowered this to PARTIAL because the page trim has no unit test. That is a verification gap, not an implementation gap: pages are bounded (MaxResidentPages) and trimmed least-recently-used first (EverythingToolbar.App/Search/VirtualizingCollection.cs:315-329), and enumeration returns nothing so a view cannot realise the whole list (lines 337-340).",
                      "known_limitations": "Page trimming (TrimPages, TouchPage) and container realisation have no unit test and no measurement on the production index.",
                      "missing_functionality": None},
    "STABILITY-004": {"implementation_status": "FULL", "backend_support": "N/A", "frontend_exposure": "FULL", "ownership": "Frontend", "verification_level": SV,
                      "audit_note": "Supervisor decision 2026-11-27: bounds are implemented for the vocabulary (tokens and frequencies only), the thumbnail cache (fixed capacity) and the resident pages; the plan cache drops all entries when it is full instead of evicting the oldest. Memory was not measured.",
                      "known_limitations": "No memory measurement of the spelling index on the production vocabulary; the plan cache clears completely when full, which discards warm plans after a burst of distinct zero-result queries.",
                      "missing_functionality": None},
    "STABILITY-006": {"implementation_status": "FULL", "backend_support": "N/A", "frontend_exposure": "FULL", "ownership": "Frontend", "verification_level": SV,
                      "audit_note": "Supervisor decision 2026-11-27: the router retries every five seconds until a client resolves (EverythingToolbar.Platform/Search/EverythingClientRouter.cs:89-113) and the pipe client reconnects and retries once when the pipe breaks between queries (EverythingPipeClient.cs:231-260). The second pass lowered the status for the missing tests; that is a verification gap.",
                      "known_limitations": "No unit test: the router has none and the reconnect path is exercised only by the live-gated tests. Until the pipe client resolves, queries go through the SDK2 client. A real engine crash and restart was not run in this audit.",
                      "missing_functionality": None},
    "STABILITY-007": {"implementation_status": "FULL", "backend_support": "N/A", "frontend_exposure": "FULL", "ownership": "Frontend", "verification_level": SV,
                      "audit_note": "Supervisor decision 2026-11-27: on resume the service drops the pipe and the cached results and rebuilds after a one second grace delay (EverythingToolbar.Services/ResumeRecoveryService.cs:44-74). The grace delay is a heuristic; recovery at the next keystroke covers a slower wake. Not verified live.",
                      "known_limitations": "No test at all for resume recovery; the one second grace delay is not derived from the engine's state; suspend and resume were not run in this audit.",
                      "missing_functionality": None},
    "STABILITY-008": {"implementation_status": "FULL", "backend_support": "N/A", "frontend_exposure": "FULL", "ownership": "Frontend", "verification_level": SV,
                      "audit_note": "Supervisor decision 2026-11-27: a broken pipe after an engine restart is treated as reconnectable (EverythingToolbar.Platform/Search/EverythingPipeClient.cs:240-256) and the router keeps retrying. The retry is single-shot per query, so a query issued inside the restart window returns empty until the next keystroke. Not verified live.",
                      "known_limitations": "No test kills and restarts Everything; only the live-gated tests touch the path. A query sent during the restart window returns no results until the user types again.",
                      "missing_functionality": None},
})
update(sys.argv[1], "extra.json", "extra", {
    "EXTRA-006": {"implementation_status": "FULL", "ownership": "Frontend", "verification_level": SV,
                  "audit_note": "Supervisor decision 2026-11-27: the settings page reports readiness and offers refresh and rebuild (EverythingToolbar/Settings/Search.xaml.cs:32-118). The second pass lowered the status for the missing UI tests; that is a verification gap.",
                  "known_limitations": "The settings page wiring (refresh and rebuild buttons, status text) has no automated test.", "missing_functionality": None},
    "EXTRA-007": {"implementation_status": "FULL", "ownership": "Frontend", "verification_level": SV,
                  "audit_note": "Supervisor decision 2026-11-27: the catalog and the filter exist (EverythingToolbar.App/SettingsSearch/SettingsSearchCatalog.cs:30-63, EverythingToolbar/Settings/SettingsWindow.xaml.cs:58-72). The second pass lowered the status for the missing tests.",
                  "known_limitations": "The filter has no test; the catalog is maintained by hand, so a new setting is searchable only when an entry is added.",
                  "missing_functionality": None, "test_evidence": []},
    "EXTRA-008": {"implementation_status": "FULL", "ownership": "Frontend", "verification_level": SV + ["Unit tested"],
                  "audit_note": "Supervisor decision 2026-11-27: DefaultToWindowMode routes the shortcut to the expanded window (EverythingToolbar/Services/SearchWindowController.cs:168-196, 263-268) and was live-verified in the 2026-11-12 session; that live run predates this audit, so the registry keeps it as source and unit verified only.",
                  "known_limitations": "No test pins that the setting routes the shortcut to the expanded window.", "missing_functionality": None},
    "EXTRA-009": {"implementation_status": "FULL", "ownership": "Frontend", "verification_level": SV + ["Unit tested"],
                  "audit_note": "Supervisor decision 2026-11-27: extension grouping is implemented for the SDK3 path (EverythingToolbar.App/Search/SearchState.cs:133, EverythingItemsProvider.cs:127-153). It is unavailable on the Everything 1.4 path because the legacy client reports no support for it.",
                  "known_limitations": "Requires Everything 1.5 (SDK3): the legacy client reports SupportsExtensionGrouping as false. The boundary decoration and the header converter have no dedicated tests.",
                  "missing_functionality": None},
    "EXTRA-011": {"implementation_status": "FULL", "ownership": "Frontend", "verification_level": SV,
                  "audit_note": "Supervisor decision 2026-11-27: custom actions run user-defined commands on selected results, also automatically when enabled (EverythingToolbar.App/Services/CustomActionService.cs:62-97). The second pass lowered the status for the missing tests.",
                  "known_limitations": "No unit test for rule matching, token substitution, auto-apply conditions or the failure path.", "missing_functionality": None},
    "EXTRA-012": {"implementation_status": "FULL", "ownership": "Frontend", "verification_level": SV,
                  "audit_note": "Supervisor decision 2026-11-27: the deskband and the launcher host the compact popup (EverythingToolbar.Deskband/Server.cs:13-118, EverythingToolbar.Launcher/Launcher.cs:302). Native shell hosting has no automated test; it was installed and live-verified in earlier sessions, not in this audit.",
                  "known_limitations": "No tests: deskband activation, taskbar attachment and retry after an Explorer restart, alignment and the toggle shortcut.",
                  "missing_functionality": None},
    "EXTRA-014": {"implementation_status": "FULL", "ownership": "Frontend", "verification_level": SV,
                  "audit_note": "Supervisor decision 2026-11-27: the first-run assistant and the autostart setting exist (EverythingToolbar.Launcher/SetupAssistant.xaml.cs:81-270, EverythingToolbar/Services/AutostartAdapter.cs). The second pass lowered the status for the missing tests.",
                  "known_limitations": "No tests for the assistant flow, the registry autostart read and write, or the helper that hides the Windows search box; failures in the registry path are only logged.",
                  "missing_functionality": None},
})
