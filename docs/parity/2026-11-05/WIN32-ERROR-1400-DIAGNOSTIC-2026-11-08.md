# WPF invalid-window-handle diagnostic — 2026-11-08

This note follows the unresolved production event described in [the supervisor investigation](SUPERVISOR.md). The original event reported Win32Exception 1400 in WPF's text-input move/size callback, without an application frame that identifies the window or handle. The `--window` launch request occurred nearby, but that timing does not establish causation.

## Controlled test

An opt-in diagnostic was run in a detached worktree at commit `83ea990`. Its [source is preserved here](WpfMoveSizeWinEventLifecycleDiagnosticTests.cs.txt), outside the test project. It uses an isolated filtered testhost and four opacity-zero, offscreen WPF windows containing focused `TextBox` controls. It confirms that WPF registered `MoveSizeWinEventHandler` and text stores, closes each subject window, records each text store's `CriticalSourceWnd`, and invokes the current test process's WPF `WinEventProc(EVENT_SYSTEM_MOVESIZEEND)` against a separate live probe HWND immediately after `Close()` and after dispatcher pumping.

The fixture invokes WPF's private callback by reflection. It does not broadcast a synthetic WinEvent, alter OS settings, use user settings, or launch the installed application. Its source-window and text-store observations are control-level evidence only.

## Result

The filtered Release test passed 1/1 on Windows 10.0.26200.0 with .NET 8.0.31 (`PresentationFramework` assembly 8.0.0.0). A live text-store source HWND was observed before each close. Immediately after close, WPF reported the source HWND as zero; it remained zero after dispatcher pumping. Direct callback invocations returned normally, and the fixture captured no Win32Exception 1400 or other exception.

The handler's text-store count rose from one to four across the repeated cycles while closed stores reported a zero source HWND. The diagnostic did not force garbage collection, so this observation does not establish a leak or an application defect. An initial run failed only because a fixture assertion treated the zero HWND sentinel as an invalid nonzero source; the corrected filtered run passed.

To reproduce, use a separate worktree and copy the preserved source into its test project as `EverythingToolbar.FuzzySearch.Tests/WpfMoveSizeWinEventLifecycleDiagnosticTests.cs`. Run only this fixture in a disposable testhost: it reflects into private WPF internals, and a dispatcher timeout or cleanup exception can leave its broad exception handler active until the testhost exits. Do not opt it into a shared full-suite run. Command used from that worktree root:

```powershell
$env:ETB_RUN_WIN32_1400_DIAGNOSTIC = '1'
dotnet test EverythingToolbar.FuzzySearch.Tests/EverythingToolbar.FuzzySearch.Tests.csproj -c Release -p:Platform=x64 -p:SignAssembly=false -p:FuzzyManagedOnlyBuild=true --nologo --filter 'FullyQualifiedName~WpfMoveSizeWinEventLifecycleDiagnosticTests' --logger 'console;verbosity=detailed' --blame-hang-timeout 45s --blame-hang-dump-type none
```

## Limits and next evidence

This did not reproduce the straightforward close-then-callback sequence for a plain WPF `Window`/`TextBox` in this testhost. It does not reproduce the production timing, deliver a real system move/size event, exercise the toolbar's `SearchBox` or `ExpandedSearchWindow`, or identify the HWND involved in the logged event. No production fix is justified by this result.

The next useful evidence is the complete exception stack and failing HWND from a controlled testhost using the application's actual search window and text box. That can determine whether the failing call is the parent-window walk or another step in the callback. The event's proximity to `--window` remains a correlation only.
