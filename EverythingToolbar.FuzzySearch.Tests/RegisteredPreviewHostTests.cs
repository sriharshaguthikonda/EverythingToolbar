using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using EverythingToolbar.Platform.Shell;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    public class RegisteredPreviewHostTests
    {
        [Fact]
        public void UnsupportedExtensionHasNoHandler_AndHostCanClose()
        {
            OnSta(() =>
            {
                Assert.Null(RegisteredPreviewHost.FindHandler("fixture.etb-no-handler"));
                using var preview = new RegisteredPreviewHost();
                var window = NewWindow(preview);
                try
                {
                    window.Show();
                    preview.FilePath = "missing.etb-no-handler";
                    PumpUntil(() => !preview.IsPreviewAvailable);
                    Assert.False(preview.IsPreviewAvailable);
                }
                finally
                {
                    window.Close();
                }
            });
        }

        [Fact]
        [Trait("Category", "LiveShellPreview")]
        public void RegisteredTxtAndRtf_RenderResizeSwitchAndReleaseFixture()
        {
            // Opt-in: ordinary regression runs do not prove registered-handler acceptance.
            if (Environment.GetEnvironmentVariable("LIVE_SHELL_PREVIEW") != "1")
                return;
            OnSta(() =>
            {
                var root = Path.Combine(Path.GetTempPath(), "etb-preview-test-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(root);
                var text = Path.Combine(root, "preview.txt");
                var rich = Path.Combine(root, "preview.rtf");
                var unknown = Path.Combine(root, "preview.etb-no-handler");
                File.WriteAllText(text, "EverythingToolbar generated preview test fixture.");
                File.WriteAllText(
                    rich,
                    @"{\rtf1\ansi\b Generated fixture\b0\par EverythingToolbar read-only preview test.}"
                );
                File.WriteAllText(unknown, "No preview handler.");
                using var preview = new RegisteredPreviewHost();
                var window = NewWindow(preview);
                try
                {
                    Assert.NotNull(RegisteredPreviewHost.FindHandler(text));
                    Assert.NotNull(RegisteredPreviewHost.FindHandler(rich));
                    window.Show();
                    preview.FilePath = text;
                    PumpUntil(() => preview.IsPreviewAvailable);
                    window.Width = 480;
                    window.Height = 340;
                    window.UpdateLayout();
                    preview.FilePath = rich;
                    PumpUntil(() => preview.IsPreviewAvailable);
                    preview.FilePath = unknown;
                    Assert.False(preview.IsPreviewAvailable);
                    PumpUntil(() => CanOpenExclusively(rich));
                    for (var i = 0; i < 40; i++)
                        preview.FilePath = i % 2 == 0 ? text : unknown;
                    preview.FilePath = rich;
                    PumpUntil(() => preview.IsPreviewAvailable);
                    // Move the same control between presentation sources while a handler owns
                    // its stream, then close the old source. Cleanup must not break the new view.
                    window.Content = null;
                    var secondWindow = NewWindow(preview);
                    secondWindow.Show();
                    window.Close();
                    window = secondWindow;
                    preview.FilePath = text;
                    PumpUntil(() => preview.IsPreviewAvailable);
                    preview.FilePath = rich;
                    PumpUntil(() => preview.IsPreviewAvailable);
                    preview.FilePath = null;
                    PumpUntil(() => CanOpenExclusively(rich));
                }
                finally
                {
                    window.Close();
                    preview.Dispose();
                    Directory.Delete(root, true);
                }
            });
        }

        private static Window NewWindow(RegisteredPreviewHost preview) =>
            new()
            {
                Content = preview,
                Width = 680,
                Height = 420,
                Left = -10000,
                Top = -10000,
                WindowStartupLocation = WindowStartupLocation.Manual,
                ShowActivated = false,
                ShowInTaskbar = false,
            };

        private static bool CanOpenExclusively(string path)
        {
            try
            {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
                return true;
            }
            catch (IOException)
            {
                return false;
            }
        }

        private static void PumpUntil(Func<bool> predicate)
        {
            var frame = new DispatcherFrame();
            var watch = Stopwatch.StartNew();
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(25) };
            timer.Tick += (_, _) =>
            {
                if (predicate() || watch.Elapsed > TimeSpan.FromSeconds(15))
                    frame.Continue = false;
            };
            try
            {
                timer.Start();
                Dispatcher.PushFrame(frame);
            }
            finally
            {
                timer.Stop();
            }
            Assert.True(predicate(), "Registered preview did not reach the expected state within 15 seconds.");
        }

        private static void OnSta(Action action)
        {
            Exception? failure = null;
            var thread = new Thread(() =>
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
                finally
                {
                    Dispatcher.CurrentDispatcher.InvokeShutdown();
                }
            })
            {
                IsBackground = true,
            };
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            Assert.True(thread.Join(TimeSpan.FromSeconds(60)), "Preview test STA did not exit.");
            if (failure != null)
                ExceptionDispatchInfo.Capture(failure).Throw();
        }
    }
}
