using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace EverythingToolbar.Platform.Shell
{
    /// <summary>
    /// Hosts only out-of-process registered Shell preview handlers. COM calls and releases are
    /// serialized on one pumped STA per live host. A blocked handler cannot freeze WPF, but cannot
    /// be forcibly cancelled here; failures leave the existing metadata/icon pane available.
    /// </summary>
    public sealed class RegisteredPreviewHost : HwndHost
    {
        public static readonly DependencyProperty FilePathProperty = DependencyProperty.Register(
            nameof(FilePath),
            typeof(string),
            typeof(RegisteredPreviewHost),
            new PropertyMetadata(null, (d, _) => ((RegisteredPreviewHost)d).SchedulePreview())
        );

        private static readonly DependencyPropertyKey IsPreviewAvailablePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(IsPreviewAvailable),
                typeof(bool),
                typeof(RegisteredPreviewHost),
                new PropertyMetadata(false)
            );
        public static readonly DependencyProperty IsPreviewAvailableProperty =
            IsPreviewAvailablePropertyKey.DependencyProperty;

        public string? FilePath
        {
            get => (string?)GetValue(FilePathProperty);
            set => SetValue(FilePathProperty, value);
        }

        public bool IsPreviewAvailable => (bool)GetValue(IsPreviewAvailableProperty);

        private Dispatcher? _worker;
        private DispatcherOperation? _pendingRender;
        private DispatcherOperation? _pendingResize;
        private IntPtr _window;
        private int _generation;
        private volatile bool _destroyed;

        // Each HWND lifetime owns its COM objects. Old-STA cleanup must never release objects
        // created after WPF rebuilds the host on a different presentation source.
        private sealed class PreviewSession
        {
            public object? ComObject;
            public object? Input;
            public readonly PreviewHostFrame Site = new();
        }

        private PreviewSession? _session;

        public RegisteredPreviewHost()
        {
            IsVisibleChanged += (_, _) => SchedulePreview();
        }

        protected override HandleRef BuildWindowCore(HandleRef hwndParent)
        {
            _destroyed = false;
            _session = new PreviewSession();
            _window = PreviewHandlerInterop.CreateWindowEx(
                0,
                "static",
                null,
                0x50000000,
                0,
                0,
                0,
                0,
                hwndParent.Handle,
                IntPtr.Zero,
                IntPtr.Zero,
                IntPtr.Zero
            );
            if (_window == IntPtr.Zero)
                throw new Win32Exception(Marshal.GetLastWin32Error());
            PreviewHandlerInterop.ShowWindow(_window, 0);

            // A bounded initialization handshake only creates the dispatcher; no Shell/COM call
            // occurs before it completes. All potentially slow activation happens asynchronously.
            using var ready = new ManualResetEventSlim();
            var worker = new Thread(() =>
            {
                _worker = Dispatcher.CurrentDispatcher;
                ready.Set();
                Dispatcher.Run();
            })
            {
                IsBackground = true,
                Name = "Registered preview STA",
            };
            worker.SetApartmentState(ApartmentState.STA);
            worker.Start();
            ready.Wait();
            SchedulePreview();
            return new HandleRef(this, _window);
        }

        private void SchedulePreview()
        {
            var generation = Interlocked.Increment(ref _generation);
            SetValue(IsPreviewAvailablePropertyKey, false);
            var path = IsVisible ? FilePath : null;
            var window = _window;
            if (window != IntPtr.Zero)
                PreviewHandlerInterop.ShowWindow(window, 0);
            var session = _session;
            if (_destroyed || window == IntPtr.Zero || _worker == null || session == null)
                return;
            _pendingRender?.Abort();
            _pendingRender = _worker.BeginInvoke(() => Render(session, generation, path, window));
        }

        private void Render(PreviewSession session, int generation, string? path, IntPtr window)
        {
            if (_destroyed || generation != Volatile.Read(ref _generation))
                return;
            ReleasePreview(session);
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return;
            try
            {
                var clsid = FindHandler(path);
                if (!clsid.HasValue)
                    return;
                // LOCAL_SERVER | NO_CODE_DOWNLOAD: never fall back to INPROC_SERVER and never
                // modify a handler's AppID, DllSurrogate or low-integrity registration.
                Marshal.ThrowExceptionForHR(
                    PreviewHandlerInterop.CoCreateInstance(
                        clsid.Value,
                        IntPtr.Zero,
                        0x4 | 0x400,
                        PreviewHandlerInterop.HandlerId,
                        out var instance
                    )
                );
                session.ComObject = instance;
                if (instance is not IRegisteredPreviewHandler handler)
                    throw new InvalidOperationException("Registered object is not a preview handler.");
                if (instance is IPreviewObjectWithSite withSite)
                    withSite.SetSite(session.Site);

                Initialize(session, instance, path);
                if (_destroyed || generation != Volatile.Read(ref _generation))
                {
                    ReleasePreview(session);
                    return;
                }
                PreviewHandlerInterop.GetClientRect(window, out var rect);
                handler.SetWindow(window, rect);
                handler.DoPreview();
                if (_destroyed || generation != Volatile.Read(ref _generation))
                {
                    ReleasePreview(session);
                    return;
                }
                Dispatcher.BeginInvoke(() =>
                {
                    if (!_destroyed && generation == Volatile.Read(ref _generation))
                    {
                        PreviewHandlerInterop.ShowWindow(window, 5);
                        SetValue(IsPreviewAvailablePropertyKey, true);
                    }
                });
            }
            catch (Exception)
            {
                ReleasePreview(session);
                // Unsupported/missing/failed handler: metadata and file actions remain usable.
            }
        }

        public static Guid? FindHandler(string path)
        {
            var extension = Path.GetExtension(path);
            if (string.IsNullOrEmpty(extension))
                return null;
            var output = new StringBuilder(128);
            uint length = (uint)output.Capacity;
            // ASSOCF_INIT_DEFAULTTOSTAR; ASSOCSTR_SHELLEXTENSION follows ProgID associations.
            var hr = PreviewHandlerInterop.AssocQueryString(
                0x4,
                16,
                extension,
                PreviewHandlerInterop.HandlerId.ToString("B"),
                output,
                ref length
            );
            return hr >= 0 && Guid.TryParse(output.ToString(), out var clsid) ? clsid : null;
        }

        private static void Initialize(PreviewSession session, object instance, string path)
        {
            if (instance is IPreviewInitializeWithStream streamHandler)
            {
                // STGM_READ | STGM_SHARE_DENY_NONE. Keep the stream alive until after Unload.
                Marshal.ThrowExceptionForHR(
                    PreviewHandlerInterop.SHCreateStreamOnFileEx(path, 0x40, 0, false, IntPtr.Zero, out var stream)
                );
                session.Input = stream;
                streamHandler.Initialize(stream, 0);
            }
            else if (instance is IPreviewInitializeWithFile fileHandler)
                fileHandler.Initialize(path, 0);
            else if (instance is IPreviewInitializeWithItem itemHandler)
            {
                var iid = new Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe");
                Marshal.ThrowExceptionForHR(
                    PreviewHandlerInterop.SHCreateItemFromParsingName(path, IntPtr.Zero, iid, out var item)
                );
                session.Input = item;
                itemHandler.Initialize(item, 0);
            }
            else
                throw new NotSupportedException("Preview handler has no supported initialization interface.");
        }

        protected override void OnWindowPositionChanged(Rect rcBoundingBox)
        {
            base.OnWindowPositionChanged(rcBoundingBox);
            if (_worker == null || _window == IntPtr.Zero || _destroyed)
                return;
            var generation = Volatile.Read(ref _generation);
            var session = _session;
            if (session == null)
                return;
            PreviewHandlerInterop.GetClientRect(_window, out var rect);
            _pendingResize?.Abort();
            _pendingResize = _worker.BeginInvoke(() =>
            {
                if (_destroyed || generation != Volatile.Read(ref _generation))
                    return;
                try
                {
                    (session.ComObject as IRegisteredPreviewHandler)?.SetRect(rect);
                }
                catch (Exception)
                {
                    ReleasePreview(session);
                    Dispatcher.BeginInvoke(() =>
                    {
                        if (!_destroyed && generation == Volatile.Read(ref _generation))
                        {
                            PreviewHandlerInterop.ShowWindow(_window, 0);
                            SetValue(IsPreviewAvailablePropertyKey, false);
                        }
                    });
                }
            });
        }

        private static void ReleasePreview(PreviewSession session)
        {
            try
            {
                (session.ComObject as IRegisteredPreviewHandler)?.Unload();
            }
            catch (Exception) { }
            try
            {
                (session.ComObject as IPreviewObjectWithSite)?.SetSite(null);
            }
            catch (Exception) { }
            ReleaseComObject(session.ComObject);
            session.ComObject = null;
            ReleaseComObject(session.Input);
            session.Input = null;
        }

        private static void ReleaseComObject(object? instance)
        {
            try
            {
                if (instance != null && Marshal.IsComObject(instance))
                    Marshal.FinalReleaseComObject(instance);
            }
            catch (Exception) { }
        }

        protected override void DestroyWindowCore(HandleRef hwnd)
        {
            _destroyed = true;
            Interlocked.Increment(ref _generation);
            _pendingRender?.Abort();
            _pendingResize?.Abort();
            PreviewHandlerInterop.DestroyWindow(hwnd.Handle);
            _window = IntPtr.Zero;
            var worker = _worker;
            var session = _session;
            _worker = null;
            _session = null;
            worker?.BeginInvoke(() =>
            {
                if (session != null)
                    ReleasePreview(session);
                worker.BeginInvokeShutdown(DispatcherPriority.Background);
            });
        }
    }
}
