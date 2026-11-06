using System;
using System.IO;
using CommunityToolkit.Mvvm.DependencyInjection;
using Config.Net;
using EverythingToolbar.Core.Platform;
using EverythingToolbar.FuzzySearch;
using EverythingToolbar.Markup;
using EverythingToolbar.Search;
using EverythingToolbar.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace EverythingToolbar
{
    public static class AppServices
    {
        private static SearchApplicationServices? _applicationServices;
        private static bool _isInitialized;

        internal static IServiceProvider PrimaryServices =>
            _applicationServices?.PrimaryServices
            ?? throw new InvalidOperationException("App services have not been initialized.");

        public static void Initialize()
        {
            if (_isInitialized)
                return;
            _isInitialized = true;

            _applicationServices = CreateApplicationServices(ConfigPaths.GetConfigDirectory());
            Ioc.Default.ConfigureServices(_applicationServices.PrimaryServices);
            _applicationServices.StartRuntimeServices();
            AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
        }

        public static void Dispose()
        {
            AppDomain.CurrentDomain.ProcessExit -= OnProcessExit;
            _applicationServices?.Dispose();
            _applicationServices = null;
            _isInitialized = false;
        }

        private static void OnProcessExit(object? sender, EventArgs e) => Dispose();

        internal static SearchApplicationServices CreateApplicationServices(
            string configDirectory,
            IEverythingClient? everythingClientOverride = null,
            string? searchHistoryPathOverride = null
        )
        {
            Directory.CreateDirectory(configDirectory);

            var services = new ServiceCollection();
            services
                .AddSingleton<PrimaryWindowServices>()
                .AddSettings(configDirectory)
                .AddPlatformAdapters(configDirectory)
                .AddSearchEngine(configDirectory, searchHistoryPathOverride)
                .AddShellServices()
                .AddViewModels();

            if (everythingClientOverride is not null)
                services.AddSingleton<IEverythingClient>(everythingClientOverride);

            var provider = services.BuildServiceProvider(
                new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true }
            );
            var primaryScope = provider.CreateScope();
            provider.GetRequiredService<PrimaryWindowServices>().Set(primaryScope.ServiceProvider);
            return new SearchApplicationServices(provider, primaryScope);
        }
    }

    public sealed class PrimaryWindowServices
    {
        private IServiceProvider? _provider;

        public IServiceProvider Provider =>
            _provider ?? throw new InvalidOperationException("The primary search scope has not been initialized.");

        internal void Set(IServiceProvider provider) => _provider = provider;
    }

    internal sealed class SearchApplicationServices : IDisposable
    {
        private readonly ServiceProvider _rootProvider;
        private readonly IServiceScope _primaryScope;
        private bool _disposed;

        internal SearchApplicationServices(ServiceProvider rootProvider, IServiceScope primaryScope)
        {
            _rootProvider = rootProvider;
            _primaryScope = primaryScope;
            WindowServiceContext.SetRootProvider(rootProvider);
        }

        public IServiceProvider PrimaryServices => _primaryScope.ServiceProvider;

        public IServiceScope CreateWindowScope() => _rootProvider.CreateScope();

        internal void StartRuntimeServices()
        {
            var settings = PrimaryServices.GetRequiredService<ISettings>();
            var router = PrimaryServices.GetRequiredService<EverythingClientRouter>();
            router.SetInstanceName(settings.InstanceName);
            router.SetForceLegacySdk(settings.IsForceLegacySdk);
            PrimaryServices.GetRequiredService<VocabularyRefresher>().Start();
            PrimaryServices.GetRequiredService<ResumeRecoveryService>().Start();
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            try
            {
                PrimaryServices.GetRequiredService<SearchWindowController>().DisposeOwnedWindowScopes();
            }
            finally
            {
                try
                {
                    _primaryScope.Dispose();
                }
                finally
                {
                    WindowServiceContext.ClearRootProvider(_rootProvider);
                    _rootProvider.Dispose();
                }
            }
        }
    }

    internal static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddSettings(this IServiceCollection services, string configDirectory)
        {
            return services.AddSingleton<ISettings>(_ =>
            {
                var store = new ConfigurationBuilder<IToolbarSettings>()
                    .UseIniFile(Path.Combine(configDirectory, "settings.ini"))
                    .Build();
                return SettingsProxy.Create(store);
            });
        }

        public static IServiceCollection AddPlatformAdapters(this IServiceCollection services, string configDirectory)
        {
            return services
                .AddSingleton<EverythingIpcClient>()
                .AddSingleton<EverythingPipeClient>()
                .AddSingleton<EverythingClientRouter>()
                .AddSingleton<TokenVocabulary>()
                .AddSingleton<AliasStore>(_ => AliasStore.Load(Path.Combine(configDirectory, "aliases.json")))
                .AddSingleton<SymSpellCandidateProvider>()
                .AddSingleton<FallbackQueryPlanner>(sp => new FallbackQueryPlanner(
                    sp.GetRequiredService<AliasStore>(),
                    sp.GetRequiredService<SymSpellCandidateProvider>()
                ))
                .AddSingleton<TypoFallbackClient>(sp => new TypoFallbackClient(
                    sp.GetRequiredService<EverythingClientRouter>(),
                    sp.GetRequiredService<FallbackQueryPlanner>(),
                    sp.GetRequiredService<ISettings>()
                ))
                .AddSingleton(sp => new VocabularyRefresher(
                    sp.GetRequiredService<IEverythingClient>(),
                    sp.GetRequiredService<TokenVocabulary>(),
                    sp.GetRequiredService<SymSpellCandidateProvider>(),
                    sp.GetRequiredService<ISettings>(),
                    configDirectory
                ))
                .AddSingleton<IEverythingClient>(sp => sp.GetRequiredService<TypoFallbackClient>())
                .AddSingleton<IClipboard, ClipboardAdapter>()
                .AddSingleton<IShellDialogs, ShellDialogsAdapter>()
                .AddSingleton<INotifier, NotifierAdapter>()
                .AddSingleton<IFileLauncher, FileLauncherAdapter>()
                .AddSingleton<IFilePreviewer, FilePreviewerAdapter>()
                .AddSingleton<IAutostart, AutostartAdapter>();
        }

        // Search domain: query state, sessions, filters, commands, and result actions.
        public static IServiceCollection AddSearchEngine(
            this IServiceCollection services,
            string configDirectory,
            string? searchHistoryPathOverride = null
        )
        {
            return services
                .AddSingleton(sp =>
                    searchHistoryPathOverride is null
                        ? new SearchHistory(sp.GetRequiredService<ISettings>())
                        : new SearchHistory(sp.GetRequiredService<ISettings>(), searchHistoryPathOverride)
                )
                .AddSingleton<IFilterNames, FilterNames>()
                .AddSingleton<DefaultFilterProvider>()
                .AddSingleton<EverythingFilterProvider>()
                .AddSingleton<FilterProvider>()
                .AddScoped<SearchState>()
                .AddScoped<SearchTabManager>(sp => new SearchTabManager(
                    sp.GetRequiredService<SearchState>(),
                    sp.GetRequiredService<FilterProvider>(),
                    Path.Combine(configDirectory, "tabs.json")
                ))
                .AddSingleton<SearchBookmarkStore>(_ => new SearchBookmarkStore(
                    Path.Combine(configDirectory, "bookmarks.json")
                ))
                .AddSingleton<SearchSessionStore>(sp => new SearchSessionStore(
                    Path.Combine(configDirectory, "sessions.json"),
                    sp.GetRequiredService<FilterProvider>()
                ))
                .AddScoped<SearchSession>()
                .AddScoped<SearchCommands>()
                .AddSingleton<CustomActionService>(sp => new CustomActionService(
                    sp.GetRequiredService<ISettings>(),
                    sp.GetRequiredService<INotifier>(),
                    sp.GetRequiredService<IFileLauncher>(),
                    Path.Combine(configDirectory, "rules.xml")
                ))
                .AddScoped<SearchResultActions>()
                .AddSingleton<EverythingSearchLauncher>()
                .AddSingleton<EverythingToolbar.App.Search.ResultsExportService>();
        }

        // Windowing, theming, OS policy, and the global input hooks that drive the search window.
        public static IServiceCollection AddShellServices(this IServiceCollection services)
        {
            return services
                .AddSingleton<WindowsPolicy>()
                .AddSingleton<ThemeService>()
                .AddSingleton<EverythingToolbar.Platform.Shell.ShellContextMenuService>()
                .AddSingleton<EverythingToolbar.Platform.Shell.FileOperationsService>()
                .AddSingleton<Search.EditOperationsController>()
                .AddSingleton<StartMenuSearchInterceptor>()
                .AddSingleton<GlobalShortcutListener>()
                .AddScoped<SearchWindow>()
                .AddSingleton<SearchWindowController>()
                .AddSingleton<ISearchWindowController>(sp => sp.GetRequiredService<SearchWindowController>())
                .AddScoped<SearchHost>()
                .AddScoped<ResumeRecoveryService>();
        }

        public static IServiceCollection AddViewModels(this IServiceCollection services)
        {
            return services
                .AddTransient<SearchResultsViewModel>()
                .AddTransient<SearchResultPreviewPaneViewModel>()
                .AddTransient<SearchBoxViewModel>()
                .AddTransient<FilterSelectorViewModel>()
                .AddTransient<SettingsControlViewModel>()
                .AddTransient<SearchWindowViewModel>()
                .AddTransient<SearchButtonViewModel>()
                .AddTransient<ToolbarControlViewModel>();
        }
    }
}
