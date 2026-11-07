using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using EverythingToolbar;
using EverythingToolbar.App;
using EverythingToolbar.App.Search;
using EverythingToolbar.FuzzySearch.Tests.Support;
using EverythingToolbar.Markup;
using EverythingToolbar.Services;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests;

[Collection("WPF window scopes")]
public sealed class WindowShutdownRaceTests
{
    private static ShutdownRaceGate? _activeRaceGate;
    private static int _loadedHandlerRegistered;

    [Fact]
    public void Windowless_services_dispose_synchronously_without_an_application()
    {
        // Run this fact by itself to exercise the no-Application branch. In a full suite, another
        // WPF collection may already have created the process-wide test Application.
        if (Application.Current != null)
            return;

        var configDirectory = CreateConfigDirectory();
        SearchApplicationServices? services = null;

        try
        {
            services = AppServices.CreateApplicationServices(
                configDirectory,
                new FakeEverythingClient(),
                Path.Combine(configDirectory, "history.xml")
            );
            var primarySession = services.PrimaryServices.GetRequiredService<SearchSession>();
            var rootProvider = WindowServiceContext.GetSharedServiceProvider()!;

            services.Dispose();

            Assert.True(primarySession.IsDisposed);
            Assert.Equal(1, primarySession.DisposeCount);
            Assert.Null(WindowServiceContext.GetSharedServiceProvider());
            Assert.True(IsProviderDisposed(rootProvider));
        }
        finally
        {
            services?.Dispose();
            DeleteConfigDirectory(configDirectory);
        }
    }

    [Fact]
    public void Ordinary_disposal_closes_windows_and_disposes_child_primary_and_root_once()
    {
        var configDirectory = CreateConfigDirectory();
        SearchApplicationServices? services = null;
        IServiceProvider? rootProvider = null;
        SearchSession? primarySession = null;
        SearchSession? windowSession = null;
        ExpandedSearchWindow? window = null;

        try
        {
            WpfTestHost.Run(
                () =>
                {
                    services = AppServices.CreateApplicationServices(
                        configDirectory,
                        new FakeEverythingClient(),
                        Path.Combine(configDirectory, "history.xml")
                    );
                    services.PrimaryServices.GetRequiredService<ISettings>().IsImportFilters = false;
                    rootProvider = WindowServiceContext.GetSharedServiceProvider();
                    primarySession = services.PrimaryServices.GetRequiredService<SearchSession>();

                    var controller = services.PrimaryServices.GetRequiredService<SearchWindowController>();
                    controller.OpenNewExpandedWindow();
                    window = Application.Current!.Windows.OfType<ExpandedSearchWindow>().Single();
                    windowSession = WindowServiceContext
                        .GetRequiredProvider(window)
                        .GetRequiredService<SearchSession>();

                    services.Dispose();
                    services.Dispose();

                    Assert.False(window.IsVisible);
                    Assert.True(windowSession.IsDisposed);
                    Assert.Equal(1, windowSession.DisposeCount);
                    Assert.True(primarySession.IsDisposed);
                    Assert.Equal(1, primarySession.DisposeCount);
                    Assert.Null(WindowServiceContext.GetSharedServiceProvider());
                    Assert.True(IsProviderDisposed(rootProvider!));
                },
                TimeSpan.FromSeconds(30)
            );
        }
        finally
        {
            WpfTestHost.Run(
                () =>
                {
                    if (window is { IsVisible: true })
                        window.Close();
                    services?.Dispose();
                },
                TimeSpan.FromSeconds(15)
            );
            DeleteConfigDirectory(configDirectory);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Reentrant_loaded_disposal_defers_until_remaining_loaded_handlers_finish(bool primaryWindow)
    {
        var configDirectory = CreateConfigDirectory();
        SearchApplicationServices? services = null;
        ShutdownRaceGate? raceGate = null;
        Dispatcher? dispatcher = null;
        DispatcherUnhandledExceptionEventHandler? unhandledHandler = null;
        Exception? openFailure = null;

        try
        {
            WpfTestHost.Run(
                () =>
                {
                    var appServices = AppServices.CreateApplicationServices(
                        configDirectory,
                        new FakeEverythingClient(),
                        Path.Combine(configDirectory, "history.xml")
                    );
                    services = appServices;
                    appServices.PrimaryServices.GetRequiredService<ISettings>().IsImportFilters = false;

                    var gate = new ShutdownRaceGate(
                        appServices.PrimaryServices,
                        reentrantShutdown: appServices.Dispose,
                        allowPrimaryWindow: primaryWindow
                    );
                    raceGate = gate;
                    EnsureLoadedHandlerRegistered();
                    Volatile.Write(ref _activeRaceGate, gate);

                    dispatcher = Application.Current!.Dispatcher;
                    unhandledHandler = gate.OnDispatcherUnhandledException;
                    dispatcher.UnhandledException += unhandledHandler;

                    var controller = appServices.PrimaryServices.GetRequiredService<SearchWindowController>();
                    try
                    {
                        if (primaryWindow)
                            controller.ShowExpanded();
                        else
                            controller.OpenNewExpandedWindow();
                    }
                    catch (Exception exception)
                    {
                        openFailure = exception;
                    }
                },
                TimeSpan.FromSeconds(30)
            );

            Assert.NotNull(raceGate);
            Assert.True(raceGate.LoadedEntered.IsSet);
            Assert.True(raceGate.ReentrantShutdownReturned);
            Assert.True(raceGate.ScopesAndRootStayedAliveAfterDisposeReturns);
            Assert.Null(openFailure);
            Assert.True(
                raceGate.DisposedProviderFailure is null,
                raceGate.DisposedProviderFailure?.ToString()
                    ?? "The remaining Loaded handlers must run before deferred service cleanup."
            );

            await WaitForContextIdleAsync(dispatcher!, TimeSpan.FromSeconds(10));
            Assert.True(raceGate.DisposedProviderFailure is null, raceGate.DisposedProviderFailure?.ToString());

            var finalSnapshot = new WindowShutdownSnapshot();
            WpfTestHost.Run(
                () =>
                {
                    finalSnapshot.OpenExpandedWindowCount = Application
                        .Current!.Windows.OfType<ExpandedSearchWindow>()
                        .Count(window => window.IsVisible);
                    finalSnapshot.OpenedWindowIsVisible = raceGate.Window!.IsVisible;
                    finalSnapshot.WindowScopeDisposed = raceGate.WindowSession!.IsDisposed;
                    finalSnapshot.WindowScopeDisposeCount = raceGate.WindowSession.DisposeCount;
                    finalSnapshot.PrimaryScopeDisposed = raceGate.PrimarySession.IsDisposed;
                    finalSnapshot.PrimaryScopeDisposeCount = raceGate.PrimarySession.DisposeCount;
                    finalSnapshot.RootProviderCleared = WindowServiceContext.GetSharedServiceProvider() == null;
                    finalSnapshot.RootProviderDisposed = IsProviderDisposed(raceGate.RootProvider);
                },
                TimeSpan.FromSeconds(10)
            );

            Assert.Equal(0, finalSnapshot.OpenExpandedWindowCount);
            Assert.False(finalSnapshot.OpenedWindowIsVisible);
            Assert.True(finalSnapshot.WindowScopeDisposed);
            Assert.Equal(1, finalSnapshot.WindowScopeDisposeCount);
            Assert.True(finalSnapshot.PrimaryScopeDisposed);
            Assert.Equal(1, finalSnapshot.PrimaryScopeDisposeCount);
            Assert.True(finalSnapshot.RootProviderCleared);
            Assert.True(finalSnapshot.RootProviderDisposed);
        }
        finally
        {
            if (dispatcher != null)
            {
                try
                {
                    await WaitForContextIdleAsync(dispatcher, TimeSpan.FromSeconds(5));
                }
                catch
                {
                    // Keep cleanup bounded if the test dispatcher is shutting down.
                }
            }

            WpfTestHost.Run(
                () =>
                {
                    if (dispatcher != null && unhandledHandler != null)
                        dispatcher.UnhandledException -= unhandledHandler;
                    Volatile.Write(ref _activeRaceGate, null);

                    foreach (var window in Application.Current!.Windows.OfType<ExpandedSearchWindow>().ToArray())
                    {
                        if (window.IsVisible)
                            window.Close();
                    }

                    services?.Dispose();
                },
                TimeSpan.FromSeconds(15)
            );

            if (dispatcher != null)
            {
                try
                {
                    await WaitForContextIdleAsync(dispatcher, TimeSpan.FromSeconds(5));
                }
                catch
                {
                    // Do not strand the shared test dispatcher on cleanup barriers.
                }
            }

            DeleteConfigDirectory(configDirectory);
            raceGate?.Dispose();
        }
    }

    [Fact]
    public async Task Timeout_during_independent_window_loaded_defers_child_primary_and_root_cleanup_until_dispatcher_resumes()
    {
        var configDirectory = CreateConfigDirectory();
        SearchApplicationServices? services = null;
        ShutdownRaceGate? raceGate = null;
        Task? shutdownTask = null;
        Dispatcher? dispatcher = null;
        DispatcherUnhandledExceptionEventHandler? unhandledHandler = null;
        SearchWindowController? controller = null;
        Exception? openFailure = null;

        try
        {
            WpfTestHost.Run(
                () =>
                {
                    var appServices = AppServices.CreateApplicationServices(
                        configDirectory,
                        new FakeEverythingClient(),
                        Path.Combine(configDirectory, "history.xml")
                    );
                    services = appServices;
                    appServices.PrimaryServices.GetRequiredService<ISettings>().IsImportFilters = false;

                    var windowController = appServices.PrimaryServices.GetRequiredService<SearchWindowController>();
                    controller = windowController;
                    var gate = new ShutdownRaceGate(appServices.PrimaryServices);
                    raceGate = gate;
                    EnsureLoadedHandlerRegistered();
                    Volatile.Write(ref _activeRaceGate, gate);

                    dispatcher = Application.Current!.Dispatcher;
                    unhandledHandler = gate.OnDispatcherUnhandledException;
                    dispatcher.UnhandledException += unhandledHandler;

                    shutdownTask = Task.Run(() =>
                    {
                        try
                        {
                            if (!gate.LoadedEntered.Wait(TimeSpan.FromSeconds(10)))
                                throw new TimeoutException(
                                    "The independent search window did not enter its Loaded event."
                                );

                            appServices.Dispose();
                            gate.CaptureProviderStateAfterDisposeReturns();
                            gate.ShutdownReturned.Set();

                            // This queues a later open at Normal priority. It must observe the
                            // controller's stopping flag and do nothing when the dispatcher resumes.
                            windowController.OpenNewExpandedWindow();
                            gate.QueuedOpenPosted.Set();
                        }
                        catch (Exception exception)
                        {
                            gate.ShutdownFailure = exception;
                        }
                        finally
                        {
                            gate.ReleaseLoadedHandler();
                        }
                    });

                    try
                    {
                        windowController.OpenNewExpandedWindow();
                    }
                    catch (Exception exception)
                    {
                        openFailure = exception;
                    }
                },
                TimeSpan.FromSeconds(30)
            );

            Assert.NotNull(shutdownTask);
            await shutdownTask.WaitAsync(TimeSpan.FromSeconds(15));
            await WaitForContextIdleAsync(dispatcher!, TimeSpan.FromSeconds(15));
            Assert.True(raceGate!.DisposedProviderFailure is null, raceGate.DisposedProviderFailure?.ToString());

            Assert.NotNull(raceGate);
            Assert.True(raceGate.LoadedEntered.IsSet);
            Assert.True(raceGate.ShutdownReturned.IsSet);
            Assert.True(raceGate.QueuedOpenPosted.IsSet);
            Assert.Null(raceGate.ShutdownFailure);
            Assert.Null(openFailure);
            Assert.True(
                raceGate.DisposedProviderFailure is null,
                raceGate.DisposedProviderFailure?.ToString()
                    ?? "Loaded must finish with its child, primary, and root providers alive before deferred cleanup runs."
            );
            Assert.True(raceGate.ScopesAndRootStayedAliveAfterDisposeReturns);

            var finalSnapshot = new WindowShutdownSnapshot();
            WpfTestHost.Run(
                () =>
                {
                    finalSnapshot.OpenExpandedWindowCount = Application
                        .Current!.Windows.OfType<ExpandedSearchWindow>()
                        .Count(window => window.IsVisible);
                    finalSnapshot.OpenedWindowIsVisible = raceGate.Window!.IsVisible;
                    finalSnapshot.WindowScopeDisposed = raceGate.WindowSession!.IsDisposed;
                    finalSnapshot.WindowScopeDisposeCount = raceGate.WindowSession.DisposeCount;
                    finalSnapshot.PrimaryScopeDisposed = raceGate.PrimarySession.IsDisposed;
                    finalSnapshot.PrimaryScopeDisposeCount = raceGate.PrimarySession.DisposeCount;
                    finalSnapshot.RootProviderCleared = WindowServiceContext.GetSharedServiceProvider() == null;
                    finalSnapshot.RootProviderDisposed = IsProviderDisposed(raceGate.RootProvider);
                },
                TimeSpan.FromSeconds(10)
            );

            Assert.Equal(0, finalSnapshot.OpenExpandedWindowCount);
            Assert.False(finalSnapshot.OpenedWindowIsVisible);
            Assert.True(finalSnapshot.WindowScopeDisposed);
            Assert.Equal(1, finalSnapshot.WindowScopeDisposeCount);
            Assert.True(finalSnapshot.PrimaryScopeDisposed);
            Assert.Equal(1, finalSnapshot.PrimaryScopeDisposeCount);
            Assert.True(finalSnapshot.RootProviderCleared);
            Assert.True(finalSnapshot.RootProviderDisposed);
        }
        finally
        {
            raceGate?.ReleaseLoadedHandler();
            if (shutdownTask is { IsCompleted: false })
            {
                try
                {
                    await shutdownTask.WaitAsync(TimeSpan.FromSeconds(5));
                }
                catch
                {
                    // Keep cleanup bounded if the shutdown worker itself faulted or timed out.
                }
            }

            if (dispatcher != null)
            {
                try
                {
                    await WaitForContextIdleAsync(dispatcher, TimeSpan.FromSeconds(5));
                }
                catch
                {
                    // The test dispatcher may already be shutting down after an infrastructure failure.
                }
            }

            WpfTestHost.Run(
                () =>
                {
                    if (dispatcher != null && unhandledHandler != null)
                        dispatcher.UnhandledException -= unhandledHandler;
                    Volatile.Write(ref _activeRaceGate, null);

                    foreach (var window in Application.Current!.Windows.OfType<ExpandedSearchWindow>().ToArray())
                    {
                        if (window.IsVisible)
                            window.Close();
                    }

                    services?.Dispose();
                },
                TimeSpan.FromSeconds(15)
            );

            if (dispatcher != null)
            {
                try
                {
                    await WaitForContextIdleAsync(dispatcher, TimeSpan.FromSeconds(5));
                }
                catch
                {
                    // Do not let an idle barrier failure strand the shared test dispatcher.
                }
            }

            DeleteConfigDirectory(configDirectory);
            raceGate?.Dispose();
        }
    }

    private static string CreateConfigDirectory()
    {
        var configDirectory = Path.Combine(
            Path.GetTempPath(),
            "EverythingToolbar-WindowShutdownRace-" + Guid.NewGuid().ToString("N")
        );
        Directory.CreateDirectory(configDirectory);
        return configDirectory;
    }

    private static void DeleteConfigDirectory(string configDirectory)
    {
        if (Directory.Exists(configDirectory))
            Directory.Delete(configDirectory, recursive: true);
    }

    private static bool IsProviderDisposed(IServiceProvider provider)
    {
        try
        {
            _ = provider.GetRequiredService<ISettings>();
            return false;
        }
        catch (ObjectDisposedException)
        {
            return true;
        }
    }

    private static async Task WaitForContextIdleAsync(Dispatcher dispatcher, TimeSpan timeout)
    {
        var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var operation = dispatcher.BeginInvoke(
            DispatcherPriority.ContextIdle,
            new Action(() => completion.TrySetResult(true))
        );
        if (operation.Status == DispatcherOperationStatus.Aborted)
            throw new InvalidOperationException("The test dispatcher aborted its ContextIdle barrier.");

        await completion.Task.WaitAsync(timeout);
    }

    private static void EnsureLoadedHandlerRegistered()
    {
        if (Interlocked.Exchange(ref _loadedHandlerRegistered, 1) != 0)
            return;

        EventManager.RegisterClassHandler(
            typeof(ExpandedSearchWindow),
            FrameworkElement.LoadedEvent,
            new RoutedEventHandler(OnExpandedWindowLoaded),
            handledEventsToo: true
        );
    }

    private static void OnExpandedWindowLoaded(object? sender, RoutedEventArgs e)
    {
        if (sender is ExpandedSearchWindow window)
            Volatile.Read(ref _activeRaceGate)?.BlockShow(window);
    }

    private sealed class ShutdownRaceGate(
        IServiceProvider primaryServices,
        Action? reentrantShutdown = null,
        bool allowPrimaryWindow = false
    ) : IDisposable
    {
        private int _showBlocked;
        private readonly ManualResetEventSlim _showReleased = new(false);

        public ManualResetEventSlim LoadedEntered { get; } = new(false);
        public ManualResetEventSlim ShutdownReturned { get; } = new(false);
        public ManualResetEventSlim QueuedOpenPosted { get; } = new(false);
        public ExpandedSearchWindow? Window { get; private set; }
        public IServiceProvider? WindowProvider { get; private set; }
        public IServiceProvider RootProvider { get; } = WindowServiceContext.GetSharedServiceProvider()!;
        public SearchSession? WindowSession { get; private set; }
        public SearchSession PrimarySession { get; } = primaryServices.GetRequiredService<SearchSession>();
        public Exception? ShutdownFailure { get; set; }
        public Exception? DisposedProviderFailure { get; private set; }
        public bool ScopesAndRootStayedAliveAfterDisposeReturns { get; private set; }
        public bool ReentrantShutdownReturned { get; private set; }

        public void BlockShow(ExpandedSearchWindow window)
        {
            var windowServices = WindowServiceContext.GetRequiredProvider(window);
            if (
                (!allowPrimaryWindow && ReferenceEquals(primaryServices, windowServices))
                || Interlocked.Exchange(ref _showBlocked, 1) != 0
            )
                return;

            Window = window;
            WindowProvider = windowServices;
            WindowSession = windowServices.GetRequiredService<SearchSession>();
            LoadedEntered.Set();

            if (reentrantShutdown != null)
            {
                reentrantShutdown();
                CaptureProviderStateAfterDisposeReturns();
                ReentrantShutdownReturned = true;
                return;
            }

            if (!_showReleased.Wait(TimeSpan.FromSeconds(12)))
                throw new TimeoutException("The shutdown worker did not release the Loaded event.");
        }

        public void CaptureProviderStateAfterDisposeReturns()
        {
            var primaryAlive = !PrimarySession.IsDisposed;
            var windowAlive = WindowSession is { IsDisposed: false };
            var rootAlive = ReferenceEquals(RootProvider, WindowServiceContext.GetSharedServiceProvider());
            try
            {
                _ = RootProvider.GetRequiredService<ISettings>();
            }
            catch (ObjectDisposedException)
            {
                rootAlive = false;
            }

            ScopesAndRootStayedAliveAfterDisposeReturns = primaryAlive && windowAlive && rootAlive;
        }

        public void OnDispatcherUnhandledException(object? sender, DispatcherUnhandledExceptionEventArgs e)
        {
            DisposedProviderFailure ??= e.Exception;
            e.Handled = true;
        }

        public void ReleaseLoadedHandler() => _showReleased.Set();

        public void Dispose()
        {
            LoadedEntered.Dispose();
            ShutdownReturned.Dispose();
            QueuedOpenPosted.Dispose();
            _showReleased.Dispose();
        }
    }

    private sealed class WindowShutdownSnapshot
    {
        public int OpenExpandedWindowCount { get; set; }
        public bool OpenedWindowIsVisible { get; set; }
        public bool WindowScopeDisposed { get; set; }
        public int WindowScopeDisposeCount { get; set; }
        public bool PrimaryScopeDisposed { get; set; }
        public int PrimaryScopeDisposeCount { get; set; }
        public bool RootProviderCleared { get; set; }
        public bool RootProviderDisposed { get; set; }
    }
}
