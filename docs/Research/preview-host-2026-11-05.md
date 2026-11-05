# Registered Windows preview host research

Verified 2026-11-05. This is a build-decision record, not a claim of live handler acceptance.

Capability searches used `IPreviewHandler`, `WPF preview handler`, and code search for `PreviewHandlerHost.cs` in C#. The first vocabulary returned no repositories; the interface query and filename search found additional classes of solutions. Findings cover WPF hosts, WinForms hosts, general COM interop, and handler implementations. Do not interpret the first empty query as absence.

| Existing implementation | License | Reuse assessment |
|---|---|---|
| [Lertaro](https://github.com/Lertaro/Lertaro) | MIT | Best WPF reference: HwndHost, separate pumped STA, generation guards, local-server activation. Adapt the host/interop pattern; its pool, focus guard, plugin SDK and topmost-window integration are application-specific. |
| [Rmg.Windows.ShellControls](https://github.com/mgaffigan/Rmg.Windows.ShellControls) | MIT | Existing WinForms control uses Shell association lookup and LOCAL_SERVER activation. Its synchronous UI-thread lifecycle and WinForms inheritance need adaptation. |
| [ShellBat](https://github.com/smourier/ShellBat) | MIT | Active Shell host reference; integrating the entire Shell/browser application would duplicate existing frontend infrastructure. Recheck individual host code before copying. |
| [Vanara](https://github.com/dahall/Vanara) | MIT | Reusable interop library, not a ready-made WPF preview pane. Existing CsWin32/COM interop is already present; avoid adding a second broad interop dependency for a small interface surface. |
| [PowerToys](https://github.com/microsoft/PowerToys) | MIT | Maintained preview-handler implementations and preview architecture reference; not a drop-in general WPF host. Reuse documented COM contracts rather than importing the application. |

All five repository URLs returned HTTP 200 through an independent HEAD request. One guessed candidate URL, RTD2016/PreviewHandler, returned 404 and was discarded (discard count: 1). The no-license arabasso candidate was not selected. QuickLook is GPL and remains reference-only; no code copied.

Two implementations inspected at code level:

- Lertaro `Plugins/CoreExtensions/Preview/Handlers/PreviewHandlerHost.cs`, `PreviewHandlerInterop.cs`, `PreviewHandlerPool.cs`: child HWND on WPF thread; serialized COM on another STA; version guards; local-server-only activation; unload before content change. Its file-first initialization differs from Microsoft's stream-first recommendation; its stream/item lifetime handling must be reviewed rather than copied blindly.
- Rmg `Rmg.Windows.ShellControls/ShellPreviewControl.cs`: AssocQueryString resolves the extension handler; TypedPreviewerHandle activates LOCAL_SERVER; SetWindow/DoPreview/SetRect/Unload lifecycle; COM and open stream released on disposal. This older synchronous host is not suitable unchanged for a responsive WPF window.

Decision: reuse the existing OS surrogate and the WPF host/STA patterns, with a small adapted boundary. Do not build a new renderer, install a handler, modify registrations, disable low-integrity isolation, activate third-party handlers in-process, or terminate shared prevhost processes. No claim that none can be reused: several can, with the above adaptation. Any copied MIT source must retain attribution/license.

[Microsoft's host architecture](https://learn.microsoft.com/en-us/windows/win32/shell/preview-handlers) independently confirms the host frame/site, out-of-process model, stream preference, and window/resize/unload sequence. An STA prevents blocking the WPF dispatcher but cannot forcibly cancel a stuck COM call. A generation guard suppresses stale publication; it is not a timeout. Keep metadata/icon fallback.

Advisory: public-only ChatGPT model bridge job `20261105T092022Z_31dedead63f21dff` reviewed the general architecture. It inspected no private code and ran no local tests. Suggestions are not machine evidence.

Adoption gate remains open until a generated fixture renders through an already registered handler on this machine, including resize, switch, no-handler fallback and unload. PDF/Office/MSG acceptance depends on handlers actually installed. No production replacement is authorized.

Local outcome: `RegisteredPreviewHost` adapts the documented COM/HwndHost/STA pattern without copying implementation source. A dedicated generated-fixture run passed TXT and RTF activation, DoPreview, resize, switching, unsupported-extension fallback, prior-file exclusive-open after unload, and 40 superseded selections. The opt-in `LiveShellPreview` regression passed independently. Computer-use accessibility exposed the fixture document text and the screenshot `../parity/2026-11-05/evidence/registered-rtf-preview.png` visibly shows its three generated lines. Adoption is supported for these handlers on this machine; PDF/DOCX/MSG, keyboard forwarding, handler hangs and full production-pane theme acceptance remain open. No claim of full preview parity.
