// Control-level regression: FluentWindow chrome + WPF-UI NavigationView + ThemeService.
// It does not instantiate the full SettingsWindow, which resolves Ioc.Default eagerly.

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Config.Net;
using EverythingToolbar.App;
using EverythingToolbar.Behaviors;
using EverythingToolbar.Core.Data;
using EverythingToolbar.FuzzySearch.Tests.Support;
using EverythingToolbar.Markup;
using EverythingToolbar.Services;
using Microsoft.Xaml.Behaviors;
using Wpf.Ui.Abstractions;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;
using Wpf.Ui.Markup;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests;

[Collection("WPF window scopes")]
public sealed class ThemeServiceNavigationViewTransitionTests
{
    private const int TransitionCycles = 12;

    [Fact]
    public void ReapplyingAppWindowThemeDuringFluentWindowNavigationViewTransitionsDoesNotRaiseDispatcherError()
    {
        var settingsDirectory = Path.Combine(
            Path.GetTempPath(),
            "EverythingToolbar-ThemeTransition-" + Guid.NewGuid().ToString("N")
        );
        Directory.CreateDirectory(settingsDirectory);
        var settingsPath = Path.Combine(settingsDirectory, "settings.ini");
        File.WriteAllText(settingsPath, "ThemeOverride=light" + Environment.NewLine);

        var wpfTimedOut = false;
        try
        {
            var settings = SettingsProxy.Create(
                new ConfigurationBuilder<IToolbarSettings>().UseIniFile(settingsPath).Build()
            );

            WpfTestHost.Run(() => RunTransitionStress(settings), TimeSpan.FromSeconds(25));
        }
        catch (TimeoutException)
        {
            // WpfTestHost aborts a queued operation, but an executing dispatcher callback may
            // still be using this file. Leave the unique settings directory in place on timeout.
            wpfTimedOut = true;
            throw;
        }
        finally
        {
            if (!wpfTimedOut)
            {
                if (File.Exists(settingsPath))
                    File.Delete(settingsPath);
                if (Directory.Exists(settingsDirectory))
                    Directory.Delete(settingsDirectory, recursive: false);
            }
        }
    }

    private static void RunTransitionStress(ISettings settings)
    {
        var application =
            Application.Current ?? throw new InvalidOperationException("The WPF test host is not running.");
        var dispatcher = application.Dispatcher;

        // AppWindow registration changes application-level WPF-UI dictionaries. Save the test
        // process state so this diagnostic does not contaminate the shared WpfTestHost.
        var previousApplicationTheme = ApplicationThemeManager.GetAppTheme();
        var previousApplicationDictionaries = application
            .Resources.MergedDictionaries.Cast<ResourceDictionary>()
            .ToArray();
        if (
            previousApplicationTheme == ApplicationTheme.Unknown
            && previousApplicationDictionaries.Any(dictionary => dictionary is ThemesDictionary)
        )
        {
            throw new InvalidOperationException(
                "Cannot safely snapshot pre-existing WPF-UI theme resources when the application theme is Unknown."
            );
        }

        var windowsPolicy = new WindowsPolicy(settings);
        var themeService = new ThemeService(settings, windowsPolicy);
        var taskbarSurface = new Border();
        var unrelatedOwnerResources = new ResourceDictionary
        {
            ["AccentColor"] = System.Windows.Media.Brushes.Magenta,
            ["SearchWindowBackground"] = System.Windows.Media.Brushes.Cyan,
            ["AcrylicWindowBackgroundFallback"] = System.Windows.Media.Colors.Lime,
        };
        taskbarSurface.Resources.MergedDictionaries.Add(unrelatedOwnerResources);
        var window = new FluentWindow
        {
            Width = 1100,
            Height = 620,
            Left = -20000,
            Top = -20000,
            Opacity = 0,
            ShowActivated = false,
            ShowInTaskbar = false,
            WindowStartupLocation = WindowStartupLocation.Manual,
            ExtendsContentIntoTitleBar = true,
            WindowBackdropType = Wpf.Ui.Controls.WindowBackdropType.Mica,
            WindowCornerPreference = Wpf.Ui.Controls.WindowCornerPreference.Round,
        };
        window.SetResourceReference(Control.BackgroundProperty, "ApplicationBackgroundBrush");
        window.SetResourceReference(Control.ForegroundProperty, "TextFillColorPrimaryBrush");

        var navigationView = new NavigationView
        {
            IsBackButtonVisible = Wpf.Ui.Controls.NavigationViewBackButtonVisible.Collapsed,
            IsPaneToggleVisible = true,
            PaneTitle = "Preferences",
        };
        navigationView.MenuItems.Add(
            new NavigationViewItem { Content = "Search", TargetPageType = typeof(TransitionPageOne) }
        );
        navigationView.MenuItems.Add(
            new NavigationViewItem { Content = "Appearance", TargetPageType = typeof(TransitionPageTwo) }
        );
        navigationView.SetPageProviderService(new TransitionPageProvider());
        window.Content = navigationView;

        var ownerProvider = new ThemeServiceProvider(themeService);
        WindowServiceContext.SetProvider(window, ownerProvider);
        var themedBehavior = new Themed { Surface = ThemedSurface.AppWindow };
        Interaction.GetBehaviors(window).Add(themedBehavior);

        Exception? dispatcherException = null;
        Exception? stateRestoreException = null;
        var frame = new DispatcherFrame();
        var overallClock = Stopwatch.StartNew();
        var cycleClock = new Stopwatch();
        var loaded = false;
        var initialLightThemeVerified = false;
        var navigationStarted = false;
        var waitingForThemeChange = false;
        var repeatedRegistrationCompleted = false;
        var targetTheme = Theme.Dark;
        var completedCycles = 0;
        var timedOut = false;

        DispatcherUnhandledExceptionEventHandler dispatcherErrorHandler = (_, eventArgs) =>
        {
            dispatcherException ??= eventArgs.Exception;
            eventArgs.Handled = true;
            frame.Continue = false;
        };
        application.DispatcherUnhandledException += dispatcherErrorHandler;

        EventHandler<ThemeChangedEventArgs> themeChangedHandler = (_, eventArgs) =>
        {
            if (waitingForThemeChange && eventArgs.AppTheme == targetTheme)
            {
                waitingForThemeChange = false;

                // A detach/attach or repeated registration must reuse this root's exact owned
                // dictionaries instead of adding another copy of WPF-UI's control styles.
                if (completedCycles == 2 && !repeatedRegistrationCompleted)
                {
                    themeService.Register(window, ThemedSurface.AppWindow);
                    repeatedRegistrationCompleted = true;
                }
            }
        };
        themeService.ThemeChanged += themeChangedHandler;

        RoutedEventHandler loadedHandler = (_, _) =>
        {
            loaded = true;

            // SettingsWindow queues its first page navigation after Loaded. Keep that ordering so
            // the pane/page visuals are live while the theme service replaces their dictionaries.
            dispatcher.BeginInvoke(
                DispatcherPriority.Loaded,
                new Action(() => navigationView.Navigate(typeof(TransitionPageOne)))
            );
        };
        window.Loaded += loadedHandler;

        var timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(15) };
        timer.Tick += (_, _) =>
        {
            if (dispatcherException != null)
            {
                frame.Continue = false;
                return;
            }

            if (loaded && !initialLightThemeVerified)
            {
                initialLightThemeVerified = ContainsThemeLayer(window, "Light");
                if (initialLightThemeVerified && !navigationStarted)
                {
                    navigationStarted = true;
                    StartNextCycle();
                }
            }

            if (waitingForThemeChange && !cycleClock.IsRunning)
                cycleClock.Restart();

            if (!waitingForThemeChange && cycleClock.IsRunning && cycleClock.Elapsed >= TimeSpan.FromMilliseconds(240))
            {
                cycleClock.Stop();
                completedCycles++;
                if (completedCycles == TransitionCycles)
                {
                    frame.Continue = false;
                    return;
                }

                StartNextCycle();
            }

            if (overallClock.Elapsed >= TimeSpan.FromSeconds(12))
            {
                timedOut = true;
                frame.Continue = false;
            }
        };

        void StartNextCycle()
        {
            targetTheme = completedCycles % 2 == 0 ? Theme.Dark : Theme.Light;
            navigationView.IsPaneOpen = !navigationView.IsPaneOpen;
            navigationView.Navigate(completedCycles % 2 == 0 ? typeof(TransitionPageTwo) : typeof(TransitionPageOne));

            waitingForThemeChange = true;
            cycleClock.Restart();
            settings.ThemeOverride = targetTheme == Theme.Light ? "light" : "dark";
        }

        try
        {
            themeService.Register(taskbarSurface, ThemedSurface.TaskbarSurface);
            window.Show();
            timer.Start();
            Dispatcher.PushFrame(frame);
        }
        finally
        {
            timer.Stop();
            window.Loaded -= loadedHandler;
            themeService.ThemeChanged -= themeChangedHandler;
            themeService.Unregister(taskbarSurface);
            try
            {
                Interaction.GetBehaviors(window).Remove(themedBehavior);
                if (window.IsVisible)
                    window.Close();
            }
            catch (Exception exception)
            {
                stateRestoreException ??= exception;
            }
            finally
            {
                window.ClearValue(WindowServiceContext.ProviderProperty);

                try
                {
                    dispatcher.Invoke(DispatcherPriority.ContextIdle, new Action(() => { }));
                }
                catch (Exception exception)
                {
                    stateRestoreException ??= exception;
                }

                try
                {
                    themeService.Dispose();
                }
                catch (Exception exception)
                {
                    stateRestoreException ??= exception;
                }

                try
                {
                    windowsPolicy.Dispose();
                }
                catch (Exception exception)
                {
                    stateRestoreException ??= exception;
                }

                try
                {
                    if (previousApplicationTheme != ApplicationTheme.Unknown)
                        ApplicationThemeManager.Apply(previousApplicationTheme);

                    application.Resources.MergedDictionaries.Clear();
                    foreach (var dictionary in previousApplicationDictionaries)
                        application.Resources.MergedDictionaries.Add(dictionary);

                    if (ApplicationThemeManager.GetAppTheme() != previousApplicationTheme)
                    {
                        throw new InvalidOperationException(
                            "The WPF-UI application theme was not restored to its pre-test value."
                        );
                    }
                }
                catch (Exception exception)
                {
                    stateRestoreException ??= exception;
                }
                finally
                {
                    application.DispatcherUnhandledException -= dispatcherErrorHandler;
                }
            }
        }

        Assert.True(dispatcherException is null, dispatcherException?.ToString());
        Assert.False(timedOut, "The navigation/theme stress loop did not finish within twelve seconds.");
        Assert.True(initialLightThemeVerified, "The production-style Loaded registration did not apply Light.xaml.");
        Assert.Equal(TransitionCycles, completedCycles);
        Assert.True(
            repeatedRegistrationCompleted,
            "The same root was not registered a second time during the stress run."
        );
        Assert.Contains(
            window.Resources.MergedDictionaries,
            dictionary =>
                dictionary.Source?.OriginalString.Contains("/Light.xaml", StringComparison.OrdinalIgnoreCase) == true
        );
        Assert.Single(window.Resources.MergedDictionaries.OfType<ControlsDictionary>());
        Assert.Single(window.Resources.MergedDictionaries.OfType<ThemesDictionary>());
        Assert.Single(
            window.Resources.MergedDictionaries,
            dictionary =>
                dictionary.Source?.OriginalString.Contains("/Controls.xaml", StringComparison.OrdinalIgnoreCase) == true
        );
        Assert.Single(window.Resources.MergedDictionaries, dictionary => dictionary.Contains("SearchWindowBackground"));
        Assert.Equal(
            SystemParameters.HighContrast ? 1 : 0,
            window.Resources.MergedDictionaries.Count(dictionary => dictionary.Contains("AccentColor"))
        );
        Assert.Single(taskbarSurface.Resources.MergedDictionaries.OfType<ControlsDictionary>());
        Assert.Single(taskbarSurface.Resources.MergedDictionaries.OfType<ThemesDictionary>());
        Assert.Single(
            taskbarSurface.Resources.MergedDictionaries,
            dictionary =>
                dictionary.Source?.OriginalString.Contains("/Controls.xaml", StringComparison.OrdinalIgnoreCase) == true
        );
        Assert.Single(
            taskbarSurface.Resources.MergedDictionaries,
            dictionary =>
                !ReferenceEquals(dictionary, unrelatedOwnerResources) && dictionary.Contains("SearchWindowBackground")
        );
        Assert.Single(
            taskbarSurface.Resources.MergedDictionaries,
            dictionary => !ReferenceEquals(dictionary, unrelatedOwnerResources) && dictionary.Contains("AccentColor")
        );
        Assert.Contains(
            taskbarSurface.Resources.MergedDictionaries,
            dictionary => ReferenceEquals(dictionary, unrelatedOwnerResources)
        );
        Assert.Equal(System.Windows.Media.Brushes.Magenta, unrelatedOwnerResources["AccentColor"]);
        Assert.Equal(System.Windows.Media.Brushes.Cyan, unrelatedOwnerResources["SearchWindowBackground"]);
        Assert.True(stateRestoreException is null, stateRestoreException?.ToString());
    }

    private static bool ContainsThemeLayer(FrameworkElement root, string variant) =>
        root.Resources.MergedDictionaries.Any(dictionary =>
            dictionary.Source?.OriginalString.Contains("/" + variant + ".xaml", StringComparison.OrdinalIgnoreCase)
            == true
        );

    private sealed class ThemeServiceProvider(ThemeService themeService) : IServiceProvider
    {
        public object? GetService(Type serviceType) => serviceType == typeof(ThemeService) ? themeService : null;
    }

    private sealed class TransitionPageProvider : INavigationViewPageProvider
    {
        public object? GetPage(Type pageType) =>
            pageType == typeof(TransitionPageOne) ? new TransitionPageOne()
            : pageType == typeof(TransitionPageTwo) ? new TransitionPageTwo()
            : null;
    }

    private sealed class TransitionPageOne : Page
    {
        public TransitionPageOne() =>
            Content = new Border
            {
                Padding = new Thickness(24),
                Child = new System.Windows.Controls.TextBlock { Text = "Search settings", FontSize = 20 },
            };
    }

    private sealed class TransitionPageTwo : Page
    {
        public TransitionPageTwo() =>
            Content = new Border
            {
                Padding = new Thickness(24),
                Child = new System.Windows.Controls.TextBlock { Text = "Appearance settings", FontSize = 20 },
            };
    }
}
