using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using NLog;

namespace EverythingToolbar.Services
{
    public sealed class SearchWindowController : ObservableObject, ISearchWindowController
    {
        private enum WindowState
        {
            Hidden,
            Visible,
            HidingAnimation,
        }

        private const double DebounceMs = 500;
        private static readonly ILogger Logger = ToolbarLogger.GetLogger<SearchWindowController>();
        private readonly IServiceProvider _primaryServices;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly Dictionary<Window, Action> _focusSelectedByWindow = new();
        private readonly ConcurrentDictionary<ExpandedSearchWindow, IServiceScope> _independentWindowScopes = new();

        private SearchWindow? _window;
        private WindowState _state = WindowState.Hidden;
        private bool _structuralIconMode;
        private bool _temporaryPopupMode;
        private DateTime _lastHideStart = DateTime.MinValue;

        private Func<bool>? _toolbarBoxIsFocused;
        private Action? _toolbarBoxFocus;
        private Func<bool>? _defaultToWindowMode;
        private Window? _activeResultsWindow;
        private RelayCommand? _openNewExpandedWindowCommand;
        private int _activeUiOperations;
        private int _disposeStarted;
        private int _disposeScheduled;
        private int _disposeCompleted;
        private readonly object _disposeCallbacksLock = new();
        private readonly List<Action> _disposeCallbacks = new();
        private Action? _onDeferredCleanupAborted;
        private volatile bool _disposed;

        public SearchWindowController(PrimaryWindowServices primaryServices, IServiceScopeFactory scopeFactory)
        {
            _primaryServices = primaryServices.Provider;
            _scopeFactory = scopeFactory;
        }

        public event EventHandler? Showing;
        public event EventHandler? Hiding;
        public event EventHandler? Hidden;
        public event EventHandler<bool>? ActiveChanged;
        public event EventHandler? SearchBoxFocused;

        public bool IsIconMode => _structuralIconMode || _temporaryPopupMode;

        /// <summary>True after owned-window disposal begins, before its windows are closed.</summary>
        public bool IsDisposing => _disposed;

        private SearchWindow Window
        {
            get
            {
                if (_window == null)
                {
                    _window = _primaryServices.GetRequiredService<SearchWindow>();
                    _window.Activated += OnWindowActivated;
                    _window.Deactivated += OnWindowDeactivated;
                    _window.Showing += OnWindowShowing;
                    _window.Hidden += OnWindowHidden;
                }

                return _window;
            }
        }

        public void SetIconMode(bool isIcon)
        {
            if (_structuralIconMode == isIcon)
                return;

            _structuralIconMode = isIcon;
            OnPropertyChanged(nameof(IsIconMode));
        }

        public void Show() => RunOnUi(() => ShowInternal(atCursor: false));

        public void Hide() => RunOnUi(HideInternal);

        public void Toggle() => RunOnUi(ToggleInternal);

        public void ShowExpanded() => RunOnUi(ShowExpandedInternal);

        public void ToggleExpanded() => RunOnUi(ToggleExpandedInternal);

        public void Dismiss() =>
            RunOnUi(() =>
            {
                NativeMethods.FocusTaskbarWindow();
                HideInternal();
            });

        public void ToggleSearchUi() =>
            RunOnUi(() =>
            {
                if (IsDefaultToWindowMode)
                    ApplyWindowActivation();
                else if (IsIconMode)
                    ToggleInternal();
                else if (_toolbarBoxIsFocused?.Invoke() == true)
                    HideInternal();
                else
                    _toolbarBoxFocus?.Invoke();
            });

        /// <summary>
        /// "Default to window mode" path: drive the expanded window per the resolver. Opening uses
        /// the same restore/focus semantics as the existing expand command; closing reuses the
        /// owned-window close mechanism rather than inventing a new one.
        /// </summary>
        private void ApplyWindowActivation()
        {
            var activation = SearchWindowActivationResolver.ResolveToggle(
                IsDefaultToWindowMode,
                _expandedWindow is not null && ReferenceEquals(_activeResultsWindow, _expandedWindow),
                _expandedWindow is { IsVisible: true }
            );

            switch (activation)
            {
                case SearchWindowActivationResolver.Activation.ActivateWindow:
                    ShowExpandedInternal();
                    break;
                case SearchWindowActivationResolver.Activation.CloseWindow:
                    ToggleExpandedInternal();
                    break;
                default:
                    // OpenWindow (and the impossible LegacyBehavior here) open a fresh window.
                    ShowExpandedInternal();
                    break;
            }
        }

        public void TogglePopupAtCursor() =>
            RunOnUi(() =>
            {
                if (_state == WindowState.Visible)
                {
                    HideInternal();
                    return;
                }

                // Ignore a toggle arriving right after a hide (e.g. clicking the icon to close reopens otherwise).
                if ((DateTime.Now - _lastHideStart).TotalMilliseconds < DebounceMs)
                    return;

                ShowStandaloneInternal();
            });

        public void ShowStandalone() => RunOnUi(ShowStandaloneInternal);

        /// <summary>
        /// "Default to window mode" entry point used by SearchHost's start-menu trigger. When the
        /// setting is off this is byte-identical to ShowStandalone; when on it opens or focuses the
        /// expanded window per the resolver (a closed window always opens).
        /// </summary>
        public void ShowStandaloneOrWindow() =>
            RunOnUi(() =>
            {
                if (!IsDefaultToWindowMode)
                {
                    ShowStandaloneInternal();
                    return;
                }

                var activation = SearchWindowActivationResolver.ResolveToggle(
                    IsDefaultToWindowMode,
                    _expandedWindow is not null && ReferenceEquals(_activeResultsWindow, _expandedWindow),
                    _expandedWindow is { IsVisible: true }
                );

                // The start-menu trigger never closes the window; an already-open window is focused.
                if (
                    activation == SearchWindowActivationResolver.Activation.ActivateWindow
                    || activation == SearchWindowActivationResolver.Activation.OpenWindow
                )
                    ShowExpandedInternal();
            });

        public void FocusSearchBox() =>
            RunOnUi(() =>
            {
                if (IsIconMode)
                    Window.FocusSearchBox();
                else
                    _toolbarBoxFocus?.Invoke();
            });

        public void FocusSelectedResult() =>
            RunOnUi(() =>
            {
                if (
                    _activeResultsWindow != null
                    && _focusSelectedByWindow.TryGetValue(_activeResultsWindow, out var activeFocus)
                )
                {
                    activeFocus();
                    return;
                }

                if (_window != null && _focusSelectedByWindow.TryGetValue(_window, out var primaryFocus))
                    primaryFocus();
            });

        public void PreWarm() => RunOnUi(() => Window.PreWarm());

        public void NotifyFocusLostToOutside() =>
            RunOnUi(() =>
            {
                // Keyboard focus leaving the window reports NewFocus == null even when it moves to our own
                // attached toolbar box, which lives in a separate top-level window. Defer the hide so focus
                // can settle (the box's GotKeyboardFocus runs right after this), then skip it if focus landed
                // in the toolbar box — the user is still interacting with us, so the window must stay open.
                Window.Dispatcher.BeginInvoke(
                    new Action(() =>
                    {
                        if (_disposed)
                            return;

                        if (_toolbarBoxIsFocused?.Invoke() == true)
                            return;

                        HideInternal();
                    }),
                    DispatcherPriority.Input
                );
            });

        public void NotifySearchBoxFocused() => SearchBoxFocused?.Invoke(this, EventArgs.Empty);

        public void RegisterToolbarSearchBox(Func<bool> isFocused, Action focus)
        {
            if (_toolbarBoxFocus != null)
                Logger.Warn("A toolbar search box is already registered; overwriting.");

            _toolbarBoxIsFocused = isFocused;
            _toolbarBoxFocus = focus;
        }

        /// <summary>
        /// Supplies the "Default to window mode" setting so the controller can route the global
        /// shortcut and start-menu trigger to the expanded window. Set once by SearchHost, which
        /// already owns ISettings.
        /// </summary>
        public void ConfigureDefaultToWindowMode(Func<bool> isDefaultToWindowMode)
        {
            _defaultToWindowMode = isDefaultToWindowMode;
        }

        private bool IsDefaultToWindowMode => _defaultToWindowMode?.Invoke() == true;

        public void UnregisterToolbarSearchBox(Action focus)
        {
            if (!ReferenceEquals(_toolbarBoxFocus, focus))
                return;

            _toolbarBoxIsFocused = null;
            _toolbarBoxFocus = null;
        }

        public void RegisterResultsList(Window owner, Action focusSelected)
        {
            _focusSelectedByWindow[owner] = focusSelected;
        }

        public void UnregisterResultsList(Window owner, Action focusSelected)
        {
            if (
                _focusSelectedByWindow.TryGetValue(owner, out var registered)
                && ReferenceEquals(registered, focusSelected)
            )
                _focusSelectedByWindow.Remove(owner);
        }

        private void ShowInternal(bool atCursor)
        {
            Window.Show(new ShowOptions(IsIconMode, atCursor));
            _state = WindowState.Visible;
        }

        private void ShowStandaloneInternal()
        {
            if (!_structuralIconMode)
                SetTemporaryPopupMode(true);

            ShowInternal(atCursor: true);
        }

        private void HideInternal()
        {
            if (_state != WindowState.Visible)
                return;

            _state = WindowState.HidingAnimation;
            _lastHideStart = DateTime.Now;
            Window.HideAnimated();
            Hiding?.Invoke(this, EventArgs.Empty);
        }

        private void ToggleInternal()
        {
            if (_state == WindowState.Hidden)
                ShowInternal(atCursor: false);
            else
                HideInternal();
        }

        private ExpandedSearchWindow? _expandedWindow;

        private void ShowExpandedInternal()
        {
            if (_expandedWindow is { IsVisible: true })
            {
                // A request while the full window is open focuses it (restoring a minimized
                // window first) instead of stacking duplicates — one reliable full window.
                if (_expandedWindow.WindowState == System.Windows.WindowState.Minimized)
                    _expandedWindow.WindowState = System.Windows.WindowState.Normal;
                _expandedWindow.Activate();
                _expandedWindow.FocusSearchBox();
                return;
            }

            if (_expandedWindow != null)
                _expandedWindow.Closed -= OnExpandedWindowClosed;

            // Transient registration: a closed window can never be re-shown, so every open
            // builds a fresh instance carrying the (re)loaded tab state.
            _expandedWindow = ActivatorUtilities.CreateInstance<ExpandedSearchWindow>(
                _primaryServices,
                new ExpandedWindowOptions(PersistTabsSnapshot: true, PersistWindowPlacement: true)
            );
            AttachExpandedWindow(_expandedWindow);
            _expandedWindow.Closed += OnExpandedWindowClosed;

            _expandedWindow.Show();
            if (_expandedWindow.WindowState == System.Windows.WindowState.Minimized)
                _expandedWindow.WindowState = System.Windows.WindowState.Normal;
            _expandedWindow.Activate();
            _expandedWindow.FocusSearchBox();
        }

        /// <summary>Opens an independent expanded search window with its own scoped search state.</summary>
        public void OpenNewExpandedWindow() => RunOnUi(OpenNewExpandedWindowInternal);

        public RelayCommand OpenNewExpandedWindowCommand =>
            _openNewExpandedWindowCommand ??= new RelayCommand(OpenNewExpandedWindow);

        private void OpenNewExpandedWindowInternal()
        {
            if (_disposed)
                return;

            Interlocked.Increment(ref _activeUiOperations);
            try
            {
                if (_disposed)
                    return;

                var scope = _scopeFactory.CreateScope();
                ExpandedSearchWindow? window = null;
                var registered = false;
                try
                {
                    window = ActivatorUtilities.CreateInstance<ExpandedSearchWindow>(
                        scope.ServiceProvider,
                        new ExpandedWindowOptions(PersistTabsSnapshot: false, PersistWindowPlacement: false)
                    );
                    if (!_independentWindowScopes.TryAdd(window, scope))
                        throw new InvalidOperationException("The independent window is already registered.");
                    registered = true;
                    if (_disposed)
                    {
                        if (_independentWindowScopes.TryRemove(window, out var canceledScope))
                            canceledScope.Dispose();
                        return;
                    }
                    AttachExpandedWindow(window);
                    window.Closed += OnIndependentExpandedWindowClosed;
                    ShowAndActivateExpandedWindow(window);
                }
                catch
                {
                    var ownsScope =
                        !registered || (window != null && _independentWindowScopes.TryRemove(window, out _));
                    try
                    {
                        if (window != null)
                        {
                            window.Closed -= OnIndependentExpandedWindowClosed;
                            DetachExpandedWindow(window);
                            if (window.IsVisible)
                                window.Close();
                        }
                    }
                    finally
                    {
                        if (ownsScope)
                            scope.Dispose();
                    }
                    throw;
                }
            }
            finally
            {
                if (Interlocked.Decrement(ref _activeUiOperations) == 0)
                    RetryDeferredCleanupAfterUiOperations();
            }
        }

        private void ToggleExpandedInternal()
        {
            if (_expandedWindow is { IsVisible: true })
                _expandedWindow.Close();
            else
                ShowExpandedInternal();
        }

        private void OnExpandedWindowClosed(object? sender, EventArgs e)
        {
            if (sender is not ExpandedSearchWindow window)
                return;

            window.Closed -= OnExpandedWindowClosed;
            DetachExpandedWindow(window);
            if (ReferenceEquals(_expandedWindow, window))
                _expandedWindow = null;
        }

        private void OnIndependentExpandedWindowClosed(object? sender, EventArgs e)
        {
            if (sender is not ExpandedSearchWindow window)
                return;

            window.Closed -= OnIndependentExpandedWindowClosed;
            DetachExpandedWindow(window);
            if (_independentWindowScopes.TryRemove(window, out var scope))
                scope.Dispose();
        }

        private static void ShowAndActivateExpandedWindow(ExpandedSearchWindow window)
        {
            window.Show();
            if (window.WindowState == System.Windows.WindowState.Minimized)
                window.WindowState = System.Windows.WindowState.Normal;
            window.Activate();
            window.FocusSearchBox();
        }

        private void AttachExpandedWindow(ExpandedSearchWindow window)
        {
            window.Activated += OnExpandedWindowActivated;
            window.Deactivated += OnExpandedWindowDeactivated;
        }

        private void DetachExpandedWindow(ExpandedSearchWindow window)
        {
            window.Activated -= OnExpandedWindowActivated;
            window.Deactivated -= OnExpandedWindowDeactivated;
            _focusSelectedByWindow.Remove(window);
            if (ReferenceEquals(_activeResultsWindow, window))
                _activeResultsWindow = null;
        }

        private void OnExpandedWindowActivated(object? sender, EventArgs e)
        {
            if (sender is Window window)
                _activeResultsWindow = window;
        }

        private void OnExpandedWindowDeactivated(object? sender, EventArgs e)
        {
            if (ReferenceEquals(_activeResultsWindow, sender))
                _activeResultsWindow = null;
        }

        /// <summary>
        /// Closes owned windows and disposes their scopes before invoking completion callbacks.
        /// If the dispatcher is busy, cleanup is deferred at ContextIdle and the caller can return.
        /// </summary>
        public bool DisposeOwnedWindowScopes(Action? afterCleanup = null, Action? onDeferredCleanupAborted = null)
        {
            // Stop new opens before attempting to reach the dispatcher. An open already past its
            // second check may still be in Show/Loaded, so its provider must stay alive until the
            // dispatcher can close the window and finish its current event route.
            _disposed = true;

            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null)
            {
                // With no Application there can be no dispatcher-owned windows. Still check the
                // controller's own ownership state so a constructor/open operation cannot race
                // root-provider disposal.
                if (
                    Volatile.Read(ref _disposeCompleted) == 0
                    && (Volatile.Read(ref _disposeScheduled) != 0 || !HasNoOwnedWindowWork())
                )
                    return false;
            }
            else if (dispatcher.HasShutdownStarted || dispatcher.HasShutdownFinished)
            {
                return false;
            }

            bool runCallbackAfterCompletion = false;
            bool shouldScheduleCleanup = false;
            lock (_disposeCallbacksLock)
            {
                if (afterCleanup != null)
                {
                    if (Volatile.Read(ref _disposeCompleted) != 0)
                        runCallbackAfterCompletion = true;
                    else if (!_disposeCallbacks.Contains(afterCleanup))
                        _disposeCallbacks.Add(afterCleanup);
                }

                if (onDeferredCleanupAborted != null)
                    _onDeferredCleanupAborted ??= onDeferredCleanupAborted;

                shouldScheduleCleanup =
                    Volatile.Read(ref _disposeCompleted) == 0
                    && Interlocked.CompareExchange(ref _disposeScheduled, 1, 0) == 0;
            }

            if (runCallbackAfterCompletion)
                return dispatcher == null
                    ? InvokeDisposalCallbackAndReturn(afterCleanup!)
                    : ScheduleCompletionCallback(dispatcher, afterCleanup!);

            if (!shouldScheduleCleanup)
                return true;

            if (dispatcher == null || dispatcher.CheckAccess())
            {
                if (dispatcher != null && Volatile.Read(ref _activeUiOperations) != 0)
                {
                    // Dispose can be called reentrantly from a Loaded handler while the window-open
                    // stack still has later Loaded handlers to run. Let the dispatcher unwind it.
                    return QueueDeferredOwnedWindowScopeDisposal(dispatcher, onDeferredCleanupAborted);
                }

                CompleteOwnedWindowScopeDisposal();
                return true;
            }

            try
            {
                // WPF aborts the operation on timeout if it has not started. If it has started,
                // Invoke waits for it to finish, preventing a late execution from racing the
                // deferred cleanup below.
                dispatcher.Invoke(
                    new Action(RunOwnedWindowScopeDisposalOnDispatcher),
                    DispatcherPriority.Send,
                    CancellationToken.None,
                    TimeSpan.FromSeconds(2)
                );
                return true;
            }
            catch (TimeoutException)
            {
                Logger.Warn(
                    "UI dispatcher did not close search windows before the shutdown timeout; cleanup is deferred."
                );
                return QueueDeferredOwnedWindowScopeDisposal(dispatcher, onDeferredCleanupAborted);
            }
            catch (InvalidOperationException)
            {
                Logger.Debug("UI dispatcher stopped while search windows were shutting down.");
                ResetUnscheduledDisposal();
                return false;
            }
            catch (OperationCanceledException)
            {
                Logger.Debug("UI dispatcher canceled the search-window shutdown operation.");
                ResetUnscheduledDisposal();
                return false;
            }
        }

        private bool QueueDeferredOwnedWindowScopeDisposal(Dispatcher dispatcher, Action? onDeferredCleanupAborted)
        {
            if (dispatcher.HasShutdownStarted || dispatcher.HasShutdownFinished)
            {
                ResetUnscheduledDisposal();
                return false;
            }

            try
            {
                var operation = dispatcher.BeginInvoke(
                    DispatcherPriority.ContextIdle,
                    new Action(RunOwnedWindowScopeDisposalOnDispatcher)
                );
                var abortHandled = 0;
                void HandleAbort()
                {
                    if (Interlocked.Exchange(ref abortHandled, 1) == 0)
                        OnDeferredWindowScopeCleanupAborted(onDeferredCleanupAborted);
                }

                // Subscribe before checking Status so shutdown between BeginInvoke and this point
                // cannot be missed. The status check handles operations already aborted on return.
                operation.Aborted += (_, _) => HandleAbort();
                if (operation.Status == DispatcherOperationStatus.Aborted)
                    HandleAbort();

                if (Volatile.Read(ref abortHandled) != 0)
                    return false;

                return true;
            }
            catch (InvalidOperationException)
            {
                Logger.Warn(
                    "UI dispatcher could not queue deferred search-window cleanup; service scopes remain alive until process exit."
                );
                ResetUnscheduledDisposal();
                if (onDeferredCleanupAborted != null)
                    InvokeDisposalCallback(onDeferredCleanupAborted);
                return false;
            }
        }

        private void OnDeferredWindowScopeCleanupAborted(Action? onDeferredCleanupAborted)
        {
            bool canRetry;
            lock (_disposeCallbacksLock)
            {
                canRetry = Volatile.Read(ref _disposeCompleted) == 0;
                if (canRetry)
                    Interlocked.Exchange(ref _disposeScheduled, 0);
            }

            if (!canRetry)
                return;

            Logger.Warn(
                "UI dispatcher shut down before deferred search-window cleanup ran; service scopes remain alive until cleanup can be retried or process exit."
            );
            if (onDeferredCleanupAborted != null)
                InvokeDisposalCallback(onDeferredCleanupAborted);
        }

        private void RunOwnedWindowScopeDisposalOnDispatcher()
        {
            // A Send-priority invoke or ContextIdle operation can run inside a nested dispatcher
            // frame while Show/Loaded is still on the stack. Leave the providers alive and let the
            // open-operation finally block queue cleanup again after the event route unwinds.
            if (Volatile.Read(ref _activeUiOperations) != 0)
                return;

            CompleteOwnedWindowScopeDisposal();
        }

        private void RetryDeferredCleanupAfterUiOperations()
        {
            if (!_disposed || Volatile.Read(ref _disposeScheduled) == 0 || Volatile.Read(ref _disposeCompleted) != 0)
                return;

            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null || dispatcher.HasShutdownStarted || dispatcher.HasShutdownFinished)
            {
                Action? abortedCallback;
                lock (_disposeCallbacksLock)
                    abortedCallback = _onDeferredCleanupAborted;
                OnDeferredWindowScopeCleanupAborted(abortedCallback);
                return;
            }

            Action? onAborted;
            lock (_disposeCallbacksLock)
                onAborted = _onDeferredCleanupAborted;

            Logger.Debug("In-flight search-window UI work completed; retrying deferred shutdown cleanup.");
            QueueDeferredOwnedWindowScopeDisposal(dispatcher, onAborted);
        }

        private bool ScheduleCompletionCallback(Dispatcher dispatcher, Action callback)
        {
            if (dispatcher.CheckAccess())
            {
                InvokeDisposalCallback(callback);
                return true;
            }

            void CompleteNotificationAfterAbort()
            {
                Logger.Warn(
                    "UI dispatcher stopped before application-service completion notification ran; completing the non-UI notification directly."
                );
                InvokeDisposalCallback(callback);
            }

            if (dispatcher.HasShutdownStarted || dispatcher.HasShutdownFinished)
            {
                CompleteNotificationAfterAbort();
                return true;
            }

            try
            {
                var operation = dispatcher.BeginInvoke(
                    DispatcherPriority.ContextIdle,
                    new Action(() => InvokeDisposalCallback(callback))
                );
                var abortHandled = 0;
                void HandleAbort()
                {
                    if (Interlocked.Exchange(ref abortHandled, 1) == 0)
                        CompleteNotificationAfterAbort();
                }

                operation.Aborted += (_, _) => HandleAbort();
                if (operation.Status == DispatcherOperationStatus.Aborted)
                    HandleAbort();

                return true;
            }
            catch (InvalidOperationException)
            {
                CompleteNotificationAfterAbort();
                return true;
            }
        }

        private bool HasNoOwnedWindowWork() =>
            _window == null
            && _expandedWindow == null
            && _independentWindowScopes.IsEmpty
            && Volatile.Read(ref _activeUiOperations) == 0;

        private bool InvokeDisposalCallbackAndReturn(Action callback)
        {
            InvokeDisposalCallback(callback);
            return true;
        }

        private void ResetUnscheduledDisposal()
        {
            lock (_disposeCallbacksLock)
            {
                if (Volatile.Read(ref _disposeCompleted) == 0)
                    Interlocked.Exchange(ref _disposeScheduled, 0);
            }
        }

        private void CompleteOwnedWindowScopeDisposal()
        {
            if (Interlocked.Exchange(ref _disposeStarted, 1) != 0)
                return;

            try
            {
                DisposeOwnedWindowScopesCore();
            }
            finally
            {
                Action[] callbacks;
                lock (_disposeCallbacksLock)
                {
                    Volatile.Write(ref _disposeCompleted, 1);
                    callbacks = _disposeCallbacks.ToArray();
                    _disposeCallbacks.Clear();
                }

                foreach (var callback in callbacks)
                    InvokeDisposalCallback(callback);
            }
        }

        private static void InvokeDisposalCallback(Action callback)
        {
            try
            {
                callback();
            }
            catch (Exception exception)
            {
                Logger.Error(exception, "Could not complete search-window service cleanup.");
            }
        }

        private void DisposeOwnedWindowScopesCore()
        {
            foreach (var (window, _) in _independentWindowScopes.ToArray())
            {
                if (!_independentWindowScopes.TryRemove(window, out var claimedScope))
                    continue;
                try
                {
                    window.Closed -= OnIndependentExpandedWindowClosed;
                    DetachExpandedWindow(window);
                    window.Close();
                }
                catch (Exception exception)
                {
                    Logger.Warn(exception, "Could not close an independent expanded search window during shutdown.");
                }
                finally
                {
                    try
                    {
                        claimedScope.Dispose();
                    }
                    catch (Exception exception)
                    {
                        Logger.Error(exception, "Could not dispose an independent expanded search window scope.");
                    }
                }
            }

            if (_expandedWindow is { } primaryExpanded)
            {
                primaryExpanded.Closed -= OnExpandedWindowClosed;
                DetachExpandedWindow(primaryExpanded);
                try
                {
                    primaryExpanded.Close();
                }
                catch (Exception exception)
                {
                    Logger.Warn(exception, "Could not close the primary expanded search window during shutdown.");
                }
                _expandedWindow = null;
            }

            if (_window is { } compactWindow)
            {
                compactWindow.Activated -= OnWindowActivated;
                compactWindow.Deactivated -= OnWindowDeactivated;
                compactWindow.Showing -= OnWindowShowing;
                compactWindow.Hidden -= OnWindowHidden;
                try
                {
                    compactWindow.Close();
                }
                catch (Exception exception)
                {
                    Logger.Warn(exception, "Could not close the compact search window during shutdown.");
                }
                _window = null;
            }

            _focusSelectedByWindow.Clear();
        }

        private void SetTemporaryPopupMode(bool value)
        {
            if (_temporaryPopupMode == value)
                return;

            _temporaryPopupMode = value;
            OnPropertyChanged(nameof(IsIconMode));
        }

        private void OnWindowActivated(object? sender, EventArgs e)
        {
            _activeResultsWindow = _window;
            ActiveChanged?.Invoke(this, true);

            if (IsIconMode)
                FocusSearchBox();
        }

        private void OnWindowDeactivated(object? sender, EventArgs e)
        {
            if (ReferenceEquals(_activeResultsWindow, _window))
                _activeResultsWindow = null;
            ActiveChanged?.Invoke(this, false);
        }

        private void OnWindowShowing(object? sender, ShowingEventArgs e)
        {
            Showing?.Invoke(this, EventArgs.Empty);
        }

        private void OnWindowHidden(object? sender, EventArgs e)
        {
            _state = WindowState.Hidden;
            SetTemporaryPopupMode(false);
            Hidden?.Invoke(this, EventArgs.Empty);
        }

        private void RunOnUi(Action action)
        {
            if (_disposed)
                return;

            var dispatcher = _window?.Dispatcher ?? Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher;
            if (dispatcher.CheckAccess())
            {
                RunUiAction(action);
            }
            else
                dispatcher.BeginInvoke(new Action(() => RunUiAction(action)));
        }

        private void RunUiAction(Action action)
        {
            Interlocked.Increment(ref _activeUiOperations);
            try
            {
                if (!_disposed)
                    action();
            }
            finally
            {
                if (Interlocked.Decrement(ref _activeUiOperations) == 0)
                    RetryDeferredCleanupAfterUiOperations();
            }
        }
    }
}
