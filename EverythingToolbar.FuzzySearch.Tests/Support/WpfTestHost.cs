using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace EverythingToolbar.FuzzySearch.Tests.Support
{
    /// <summary>Runs WPF test actions on one process-wide STA dispatcher and Application.</summary>
    public static class WpfTestHost
    {
        private static readonly Lazy<DispatcherHost> Host = new(
            static () => new DispatcherHost(),
            LazyThreadSafetyMode.ExecutionAndPublication
        );

        public static void Run(Action action, TimeSpan? timeout = null)
        {
            ArgumentNullException.ThrowIfNull(action);
            Host.Value.Invoke(action, timeout ?? TimeSpan.FromSeconds(30));
        }

        private sealed class DispatcherHost
        {
            private static readonly TimeSpan StartupTimeout = TimeSpan.FromSeconds(10);

            private readonly ManualResetEventSlim _ready = new(false);
            private readonly Thread _thread;
            private Dispatcher? _dispatcher;
            private ExceptionDispatchInfo? _startupFailure;
            private Application? _application;

            public DispatcherHost()
            {
                _thread = new Thread(RunDispatcher)
                {
                    IsBackground = true,
                    Name = "EverythingToolbar WPF test dispatcher",
                };
                _thread.SetApartmentState(ApartmentState.STA);
                _thread.Start();

                if (!_ready.Wait(StartupTimeout))
                    throw new TimeoutException("The shared WPF test dispatcher did not start in time.");

                _startupFailure?.Throw();
            }

            public void Invoke(Action action, TimeSpan timeout)
            {
                if (Thread.CurrentThread == _thread)
                {
                    action();
                    return;
                }

                var completion = new TaskCompletionSource<ExceptionDispatchInfo?>(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
                var operation = _dispatcher!.BeginInvoke(
                    DispatcherPriority.Normal,
                    new Action(() =>
                    {
                        try
                        {
                            action();
                            completion.TrySetResult(null);
                        }
                        catch (Exception exception)
                        {
                            completion.TrySetResult(ExceptionDispatchInfo.Capture(exception));
                        }
                    })
                );

                if (!completion.Task.Wait(timeout))
                {
                    operation.Abort();
                    throw new TimeoutException($"The WPF test action exceeded its {timeout} timeout.");
                }

                completion.Task.GetAwaiter().GetResult()?.Throw();
            }

            private void RunDispatcher()
            {
                try
                {
                    _dispatcher = Dispatcher.CurrentDispatcher;
                    _application = Application.Current ?? new Application();
                    _application.ShutdownMode = ShutdownMode.OnExplicitShutdown;
                    _ready.Set();
                    Dispatcher.Run();
                }
                catch (Exception exception)
                {
                    _startupFailure = ExceptionDispatchInfo.Capture(exception);
                    _ready.Set();
                }
            }
        }
    }
}
