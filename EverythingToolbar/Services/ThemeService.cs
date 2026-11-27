using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using EverythingToolbar.Helpers;
using NLog;
using Windows.UI.ViewManagement;
using Wpf.Ui.Appearance;
using Wpf.Ui.Markup;
using Color = Windows.UI.Color;

namespace EverythingToolbar.Services
{
    public enum Theme
    {
        Dark,
        Light,
    }

    public enum ThemeFlavor
    {
        App,
        System,
    }

    public enum ThemedSurface
    {
        AppWindow,

        TaskbarSurface,
    }

    public sealed class ThemeChangedEventArgs : EventArgs
    {
        public Theme SystemTheme { get; init; }
        public Theme AppTheme { get; init; }
    }

    public sealed class ThemeService : IDisposable
    {
        public static readonly DependencyProperty IsHighContrastProperty = DependencyProperty.RegisterAttached(
            "IsHighContrast",
            typeof(bool),
            typeof(ThemeService),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits)
        );

        private static readonly DependencyProperty ResourceOwnershipProperty = DependencyProperty.RegisterAttached(
            "ResourceOwnership",
            typeof(ResourceOwnership),
            typeof(ThemeService),
            new FrameworkPropertyMetadata(null)
        );

        public static bool GetIsHighContrast(DependencyObject element) =>
            (bool)element.GetValue(IsHighContrastProperty);

        private const string PersonalizeSubKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

        private static readonly ILogger Logger = ToolbarLogger.GetLogger<ThemeService>();

        private static readonly RegistryEntry SystemThemeRegistryEntry = new(
            "HKEY_CURRENT_USER",
            PersonalizeSubKey,
            "SystemUsesLightTheme"
        );

        private static readonly RegistryEntry AppsThemeRegistryEntry = new(
            "HKEY_CURRENT_USER",
            PersonalizeSubKey,
            "AppsUseLightTheme"
        );

        private static readonly RegistryEntry ColorPrevalenceRegistryEntry = new(
            "HKEY_CURRENT_USER",
            PersonalizeSubKey,
            "ColorPrevalence"
        );

        private static readonly RegistryEntry StartColorMenuRegistryEntry = new(
            "HKEY_CURRENT_USER",
            @"Software\Microsoft\Windows\CurrentVersion\Explorer\Accent",
            "StartColorMenu"
        );

        private sealed class ResourceOwnership
        {
            public ControlsDictionary? ControlsDictionary { get; set; }
            public List<ResourceDictionary> AddedDictionaries { get; } = new();
        }

        private sealed class Registration
        {
            public required WeakReference<FrameworkElement> Root { get; init; }
            public ThemedSurface Surface { get; init; }
            public required ResourceOwnership Resources { get; init; }
            public List<ResourceDictionary> AddedDictionaries => Resources.AddedDictionaries;
        }

        private readonly ISettings _settings;
        private readonly WindowsPolicy _windowsPolicy;
        private readonly UISettings? _uiSettings;
        private readonly RegistryValueWatcher? _personalizeWatcher;
        private readonly Dispatcher _dispatcher;
        private readonly List<Registration> _registrations = new();
        private int _applyScheduled;
        private ResourceDictionary? _globalContrastResources;

        public event EventHandler<ThemeChangedEventArgs>? ThemeChanged;

        public ThemeService(ISettings settings, WindowsPolicy windowsPolicy)
        {
            _settings = settings;
            _windowsPolicy = windowsPolicy;
            _dispatcher = Dispatcher.CurrentDispatcher;

            try
            {
                _uiSettings = new UISettings();
                _uiSettings.ColorValuesChanged += OnColorValuesChanged;
            }
            catch
            {
                Logger.Info("Could not apply accent color automatically.");
            }

            _personalizeWatcher = new RegistryValueWatcher(PersonalizeSubKey);
            _personalizeWatcher.Changed += ScheduleApply;

            _settings.PropertyChanged += OnSettingsChanged;
            SystemParameters.StaticPropertyChanged += OnSystemParametersChanged;
        }

        public Theme GetEffectiveTheme(ThemeFlavor flavor)
        {
            switch (_settings.ThemeOverride.ToLowerInvariant())
            {
                case "light":
                    return Theme.Light;
                case "dark":
                    return Theme.Dark;
            }

            var entry = flavor == ThemeFlavor.System ? SystemThemeRegistryEntry : AppsThemeRegistryEntry;
            return (int)(entry.GetValue(0) ?? 0) == 1 ? Theme.Light : Theme.Dark;
        }

        public bool IsLightTheme() => GetEffectiveTheme(ThemeFlavor.System) == Theme.Light;

        public void Register(FrameworkElement root, ThemedSurface surface)
        {
            RemoveRegistration(root);
            var registration = new Registration
            {
                Root = new WeakReference<FrameworkElement>(root),
                Surface = surface,
                Resources = GetResourceOwnership(root),
            };
            _registrations.Add(registration);

            var systemTheme = GetEffectiveTheme(ThemeFlavor.System);
            var appTheme = GetEffectiveTheme(ThemeFlavor.App);

            if (surface == ThemedSurface.AppWindow)
                ApplyGlobalWpfUiTheme(appTheme);

            ApplyTo(registration, systemTheme);
        }

        private static ResourceOwnership GetResourceOwnership(FrameworkElement root)
        {
            if (root.GetValue(ResourceOwnershipProperty) is ResourceOwnership ownership)
                return ownership;

            ownership = new ResourceOwnership();
            root.SetValue(ResourceOwnershipProperty, ownership);
            return ownership;
        }

        public void Unregister(FrameworkElement root)
        {
            RemoveRegistration(root);
        }

        private void RemoveRegistration(FrameworkElement root)
        {
            for (var i = _registrations.Count - 1; i >= 0; i--)
            {
                if (!_registrations[i].Root.TryGetTarget(out var target) || ReferenceEquals(target, root))
                    _registrations.RemoveAt(i);
            }
        }

        private void OnSystemParametersChanged(object? sender, PropertyChangedEventArgs e) => ScheduleApply();

        private void OnColorValuesChanged(UISettings sender, object args) => ScheduleApply();

        // Coalesces bursts from watcher/UISettings background threads into one apply pass on the UI thread.
        private void ScheduleApply()
        {
            if (Interlocked.Exchange(ref _applyScheduled, 1) == 1)
                return;

            _dispatcher.BeginInvoke(
                DispatcherPriority.Background,
                () =>
                {
                    Interlocked.Exchange(ref _applyScheduled, 0);
                    ApplyAll();
                }
            );
        }

        private void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (
                e.PropertyName
                is nameof(ISettings.ThemeOverride)
                    or nameof(ISettings.ForceWin10Behavior)
                    or nameof(ISettings.SearchWindowBackground)
                    or nameof(ISettings.SearchWindowBackgroundAlpha)
                    or nameof(ISettings.SearchWindowBackgroundBrightness)
            )
            {
                ScheduleApply();
            }
        }

        private void ApplyAll()
        {
            var systemTheme = GetEffectiveTheme(ThemeFlavor.System);
            var appTheme = GetEffectiveTheme(ThemeFlavor.App);
            Logger.Debug("Applying theme (system: {system}, app: {app})", systemTheme, appTheme);

            _registrations.RemoveAll(r => !r.Root.TryGetTarget(out _));

            if (_registrations.Any(r => r.Surface == ThemedSurface.AppWindow))
                ApplyGlobalWpfUiTheme(appTheme);

            foreach (var registration in _registrations)
            {
                ApplyTo(registration, systemTheme);
            }

            ThemeChanged?.Invoke(this, new ThemeChangedEventArgs { SystemTheme = systemTheme, AppTheme = appTheme });
        }

        public static ApplicationTheme GetApplicationTheme(Theme theme, bool highContrast) =>
            // WPF-UI 4.0.3 exposes HighContrast but ships no HighContrast.xaml. Use a valid
            // base and replace its colors explicitly rather than following that broken URI.
            highContrast ? ApplicationTheme.Light
            : theme == Theme.Light ? ApplicationTheme.Light
            : ApplicationTheme.Dark;

        private void ApplyGlobalWpfUiTheme(Theme appTheme)
        {
            if (_globalContrastResources != null && Application.Current != null)
                Application.Current.Resources.MergedDictionaries.Remove(_globalContrastResources);
            _globalContrastResources = null;
            ApplicationThemeManager.Apply(GetApplicationTheme(appTheme, SystemParameters.HighContrast));
            if (SystemParameters.HighContrast && Application.Current != null)
            {
                _globalContrastResources = CreateContrastPalette();
                Application.Current.Resources.MergedDictionaries.Add(_globalContrastResources);
            }
        }

        public static ResourceDictionary CreateContrastPalette() =>
            (ResourceDictionary)
                Application.LoadComponent(
                    new Uri("/EverythingToolbar;component/Themes/HighContrastWpfUi.xaml", UriKind.Relative)
                );

        private void ApplyTo(Registration registration, Theme systemTheme)
        {
            if (!registration.Root.TryGetTarget(out var root))
                return;

            root.SetValue(IsHighContrastProperty, SystemParameters.HighContrast);

            switch (registration.Surface)
            {
                case ThemedSurface.AppWindow:
                    // Own the base dictionaries below. Apply(root) copies every application
                    // dictionary, including source-less palettes, and duplicates them on reapply.
                    ApplyCustomLayers(registration, root, systemTheme, includeTaskbarAccent: false);
                    break;
                case ThemedSurface.TaskbarSurface:
                    ApplyCustomLayers(registration, root, systemTheme, includeTaskbarAccent: true);
                    break;
            }
        }

        private void ApplyCustomLayers(
            Registration registration,
            FrameworkElement root,
            Theme systemTheme,
            bool includeTaskbarAccent
        )
        {
            foreach (var dict in registration.AddedDictionaries)
                root.Resources.MergedDictionaries.Remove(dict);
            registration.AddedDictionaries.Clear();

            var profile = _windowsPolicy.GetEffectiveWindowsVersion() >= WindowsVersion.Windows11 ? "Win11" : "Win10";

            AddWpfUiBase(registration, root, systemTheme);

            foreach (var path in GetCustomLayerPaths(profile, systemTheme, SystemParameters.HighContrast))
                AddResource(registration, root, path);

            if (SystemParameters.HighContrast)
                return;

            // Both surfaces merge the computed background dictionary: the expanded desktop window's
            // Menu / bookmark bar / status bar bind SearchWindowBackground (with translucent chrome
            // colors), and AcrylicWindowBackgroundFallback / SearchResultsViewHeader stay consistent.
            // The accent tint (taskbar color prevalence) and AccentColor only apply to the compact
            // popup, whose visuals must not change.
            AddSearchWindowBackground(registration, root, systemTheme, profile, includeTaskbarAccent);

            if (includeTaskbarAccent)
                AddAccentColor(registration, root, systemTheme);
        }

        /// <summary>
        /// The custom app-layer resource dictionaries that must be merged for a given surface.
        /// Shared by both surfaces so the expanded desktop window resolves the same custom brushes
        /// as the compact popup; the taskbar popup additionally gets the accent-driven background
        /// layers (see <c>includeTaskbarAccent</c>). Pure function of the profile + theme, so it is
        /// unit-testable without a WPF dispatcher.
        /// </summary>
        public static IReadOnlyList<string> GetCustomLayerPaths(
            string profile,
            Theme systemTheme,
            bool highContrast = false
        )
        {
            var variant = systemTheme == Theme.Light ? "Light" : "Dark";
            return highContrast
                ? new[]
                {
                    $"Themes/{profile}/{variant}.xaml",
                    $"Themes/{profile}/Controls.xaml",
                    "Themes/HighContrast.xaml",
                }
                : new[] { $"Themes/{profile}/{variant}.xaml", $"Themes/{profile}/Controls.xaml" };
        }

        private static void AddWpfUiBase(Registration registration, FrameworkElement root, Theme theme)
        {
            var applicationTheme = GetApplicationTheme(theme, SystemParameters.HighContrast);

            var controlsDictionary = registration.Resources.ControlsDictionary;
            if (controlsDictionary == null || !root.Resources.MergedDictionaries.Contains(controlsDictionary))
            {
                controlsDictionary =
                    root.Resources.MergedDictionaries.OfType<ControlsDictionary>().LastOrDefault()
                    ?? controlsDictionary;
                if (controlsDictionary == null)
                    controlsDictionary = new ControlsDictionary();

                if (!root.Resources.MergedDictionaries.Contains(controlsDictionary))
                    root.Resources.MergedDictionaries.Add(controlsDictionary);

                registration.Resources.ControlsDictionary = controlsDictionary;
            }

            var themesDictionary = new ThemesDictionary { Theme = applicationTheme };

            root.Resources.MergedDictionaries.Add(themesDictionary);

            registration.AddedDictionaries.Add(themesDictionary);
            if (SystemParameters.HighContrast)
            {
                var palette = CreateContrastPalette();
                root.Resources.MergedDictionaries.Add(palette);
                registration.AddedDictionaries.Add(palette);
            }
        }

        private static void AddResource(Registration registration, FrameworkElement root, string relativePath)
        {
            var resDict = new ResourceDictionary
            {
                Source = new Uri("pack://application:,,,/EverythingToolbar;component/" + relativePath),
            };
            root.Resources.MergedDictionaries.Add(resDict);
            registration.AddedDictionaries.Add(resDict);
        }

        private void AddAccentColor(Registration registration, FrameworkElement root, Theme systemTheme)
        {
            SolidColorBrush brush;
            if (_uiSettings != null)
            {
                var color = _uiSettings.GetColorValue(
                    systemTheme == Theme.Light ? UIColorType.AccentDark1 : UIColorType.AccentLight2
                );
                brush = GetBrush(color);
            }
            else
            {
                brush = Brushes.DimGray;
            }

            var resDict = new ResourceDictionary { ["AccentColor"] = brush };
            root.Resources.MergedDictionaries.Add(resDict);
            registration.AddedDictionaries.Add(resDict);
        }

        private static SolidColorBrush GetBrush(Color color) =>
            ColorHelper.ToFrozenBrush(System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B));

        private void AddSearchWindowBackground(
            Registration registration,
            FrameworkElement root,
            Theme systemTheme,
            string profile,
            bool allowAccent
        )
        {
            var brush = GetSearchWindowBackgroundBrush(systemTheme, profile, allowAccent);
            var resDict = new ResourceDictionary
            {
                ["SearchWindowBackground"] = brush,
                ["SearchResultsViewHeader"] = brush,
                ["AcrylicWindowBackgroundFallback"] = System.Windows.Media.Color.FromRgb(
                    brush.Color.R,
                    brush.Color.G,
                    brush.Color.B
                ),
            };
            root.Resources.MergedDictionaries.Add(resDict);
            registration.AddedDictionaries.Add(resDict);
        }

        private static readonly SolidColorBrush Win11LightBackgroundBrush = ColorHelper.ToFrozenBrush(
            System.Windows.Media.Color.FromArgb(0xE0, 0xF5, 0xF5, 0xF5)
        );
        private static readonly SolidColorBrush Win10LightBackgroundBrush = ColorHelper.ToFrozenBrush(
            System.Windows.Media.Color.FromArgb(0xDD, 0xEE, 0xEE, 0xEE)
        );
        private static readonly SolidColorBrush Win11DarkBackgroundBrush = ColorHelper.ToFrozenBrush(
            System.Windows.Media.Color.FromArgb(0xDA, 0x25, 0x25, 0x25)
        );
        private static readonly SolidColorBrush Win10DarkBackgroundBrush = ColorHelper.ToFrozenBrush(
            System.Windows.Media.Color.FromArgb(0xF0, 0x25, 0x25, 0x25)
        );

        private bool IsTaskbarAccentColorEnabled(Theme systemTheme)
        {
            if (systemTheme != Theme.Dark)
                return false;

            if ((int)(SystemThemeRegistryEntry.GetValue(0) ?? 0) == 1)
                return false;

            return (int)(ColorPrevalenceRegistryEntry.GetValue(0) ?? 0) != 0;
        }

        private System.Windows.Media.Color? GetTaskbarAccentColor()
        {
            if (_uiSettings != null)
            {
                try
                {
                    var color = _uiSettings.GetColorValue(UIColorType.AccentDark1);
                    return System.Windows.Media.Color.FromRgb(color.R, color.G, color.B);
                }
                catch (Exception e)
                {
                    Logger.Warn(e, "Failed to get taskbar accent color from UISettings.");
                }
            }

            try
            {
                var val = StartColorMenuRegistryEntry.GetValue(null);
                if (val is int intVal && intVal != 0)
                {
                    byte r = (byte)(intVal & 0xFF);
                    byte g = (byte)((intVal >> 8) & 0xFF);
                    byte b = (byte)((intVal >> 16) & 0xFF);
                    return System.Windows.Media.Color.FromRgb(r, g, b);
                }
            }
            catch (Exception e)
            {
                Logger.Warn(e, "Failed to get taskbar accent color from registry.");
            }

            return null;
        }

        private SolidColorBrush GetSearchWindowBackgroundBrush(Theme systemTheme, string profile, bool allowAccent)
        {
            if (string.Equals(_settings.SearchWindowBackground, "Custom", StringComparison.OrdinalIgnoreCase))
            {
                var color = ColorHelper.GetSearchWindowColor(
                    _settings.SearchWindowBackgroundAlpha,
                    _settings.SearchWindowBackgroundBrightness,
                    systemTheme == Theme.Light
                );
                return ColorHelper.ToFrozenBrush(color);
            }

            // Automatic
            if (systemTheme == Theme.Light)
            {
                return profile == "Win11" ? Win11LightBackgroundBrush : Win10LightBackgroundBrush;
            }

            if (allowAccent && IsTaskbarAccentColorEnabled(systemTheme))
            {
                var accentColor = GetTaskbarAccentColor();
                if (accentColor.HasValue)
                {
                    byte alpha = profile == "Win11" ? (byte)0xDA : (byte)0xF0;
                    return ColorHelper.ToFrozenBrush(
                        System.Windows.Media.Color.FromArgb(
                            alpha,
                            accentColor.Value.R,
                            accentColor.Value.G,
                            accentColor.Value.B
                        )
                    );
                }
            }

            return profile == "Win11" ? Win11DarkBackgroundBrush : Win10DarkBackgroundBrush;
        }

        public void Dispose()
        {
            _settings.PropertyChanged -= OnSettingsChanged;
            SystemParameters.StaticPropertyChanged -= OnSystemParametersChanged;
            if (_uiSettings != null)
                _uiSettings.ColorValuesChanged -= OnColorValuesChanged;
            _personalizeWatcher?.Dispose();
        }
    }
}
