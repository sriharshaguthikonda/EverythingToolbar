using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Config.Net;
using EverythingToolbar;
using EverythingToolbar.App;
using EverythingToolbar.App.Search;
using EverythingToolbar.App.Services;
using EverythingToolbar.Controls;
using EverythingToolbar.Core.Data;
using EverythingToolbar.FuzzySearch.Tests.Support;
using EverythingToolbar.Markup;
using EverythingToolbar.Platform.Shell;
using EverythingToolbar.Search;
using EverythingToolbar.Services;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    [Collection("WPF window scopes")]
    public sealed class ColumnLayoutViewLifecycleTests
    {
        [Fact]
        public void DetailsLayout_RestoresDebouncesFlushesAndResetsAcrossReload()
        {
            WpfTestHost.Run(() =>
            {
                var iniPath = Path.Combine(
                    Path.GetTempPath(),
                    "etb-layout-view-" + Guid.NewGuid().ToString("N") + ".ini"
                );
                Window? window = null;
                TestServices? testServices = null;
                try
                {
                    var settings = SettingsProxy.Create(
                        new ConfigurationBuilder<IToolbarSettings>().UseIniFile(iniPath).Build()
                    );
                    settings.ResultColumnOrder = "Size|Name|Path";
                    settings.ResultColumnWidths = "Name=310|Path=290|Size=95";
                    settings.IsPathColumnVisible = false;
                    settings.IsHideEmptySearchResults = true;
                    testServices = CreateProvider(settings);
                    var provider = testServices.Provider;

                    var view = new SearchResultsDataView();
                    WindowServiceContext.SetProvider(view, provider);
                    var grid = (GridView)GetField(view, "_detailsView")!;
                    window = new Window
                    {
                        Content = view,
                        Width = 640,
                        Height = 480,
                        Left = -10000,
                        Top = -10000,
                        ShowActivated = false,
                        ShowInTaskbar = false,
                        WindowStyle = WindowStyle.None,
                    };
                    var originalOrder = settings.ResultColumnOrder;
                    var originalWidths = settings.ResultColumnWidths;
                    window.Show();
                    Layout(window);

                    Assert.Equal(
                        new[]
                        {
                            "Size",
                            "Name",
                            "Path",
                            "DateModified",
                            "DateCreated",
                            "Extension",
                            "TypeName",
                            "Attributes",
                            "DateAccessed",
                            "DateRecentlyChanged",
                            "DateRun",
                            "RunCount",
                        },
                        CurrentKeys(view, grid)
                    );
                    Assert.Equal(310, Column(view, "ColumnName").Width);
                    Assert.Equal(95, Column(view, "ColumnSize").Width);
                    Assert.Equal(0, Column(view, "ColumnPath").Width);
                    Assert.Equal(originalOrder, settings.ResultColumnOrder);
                    Assert.Equal(originalWidths, settings.ResultColumnWidths);

                    var nameColumn = Column(view, "ColumnName");
                    nameColumn.Width = 320;
                    grid.Columns.Move(grid.Columns.IndexOf(nameColumn), 0);
                    Assert.Equal(originalOrder, settings.ResultColumnOrder);
                    Assert.Equal(originalWidths, settings.ResultColumnWidths);

                    PumpDispatcher(TimeSpan.FromMilliseconds(100));
                    Assert.Equal(originalOrder, settings.ResultColumnOrder);
                    PumpDispatcher(TimeSpan.FromMilliseconds(400));
                    Assert.StartsWith("Name|Size|Path|", settings.ResultColumnOrder);
                    Assert.Equal(
                        320,
                        ColumnLayoutPersistence.ParseWidths(settings.ResultColumnWidths, CurrentKeys(view, grid))[
                            "Name"
                        ]
                    );

                    nameColumn.Width = 325;
                    Unload(window);
                    Assert.StartsWith("Name|Size|Path|", settings.ResultColumnOrder);
                    Assert.Equal(
                        325,
                        ColumnLayoutPersistence.ParseWidths(settings.ResultColumnWidths, CurrentKeys(view, grid))[
                            "Name"
                        ]
                    );
                    Assert.Equal(
                        290,
                        ColumnLayoutPersistence.ParseWidths(settings.ResultColumnWidths, CurrentKeys(view, grid))[
                            "Path"
                        ]
                    );

                    window.Content = view;
                    Layout(window);
                    Assert.StartsWith("Name|Size|Path|", string.Join("|", CurrentKeys(view, grid)));
                    Assert.Equal(325, Column(view, "ColumnName").Width);
                    Assert.Equal(95, Column(view, "ColumnSize").Width);
                    Assert.Equal(0, Column(view, "ColumnPath").Width);

                    Invoke(view, "OnResetColumnsClick", view, new RoutedEventArgs());
                    Assert.Equal(new[] { "Name", "Path", "Size" }, CurrentKeys(view, grid).Take(3));
                    Assert.Equal(280, Column(view, "ColumnName").Width);
                    Assert.Equal(260, Column(view, "ColumnPath").Width);
                    Assert.Equal(80, Column(view, "ColumnSize").Width);
                    Assert.True(settings.IsPathColumnVisible);
                    Unload(window);
                    Assert.Equal(
                        "Name|Path|Size|DateModified|DateCreated|Extension|TypeName|Attributes|DateAccessed|DateRecentlyChanged|DateRun|RunCount",
                        settings.ResultColumnOrder
                    );

                    var persistedOrder = settings.ResultColumnOrder;
                    Column(view, "ColumnName").Width = 333;
                    grid.Columns.Move(0, 1);
                    Assert.Equal(persistedOrder, settings.ResultColumnOrder);
                    Assert.False(((DispatcherTimer)GetField(view, "_columnLayoutSaveTimer")!).IsEnabled);
                }
                finally
                {
                    if (window != null)
                    {
                        window.Content = null;
                        window.Close();
                    }

                    if (testServices != null)
                    {
                        testServices.Session.Dispose();
                        testServices.SearchState.Dispose();
                        testServices.Provider.Dispose();
                    }

                    try
                    {
                        File.Delete(iniPath);
                    }
                    catch (IOException)
                    {
                        // Temporary test file cleanup is best-effort.
                    }
                }
            });
        }

        private static TestServices CreateProvider(ISettings settings)
        {
            var defaultFilters = new DefaultFilterProvider(new FilterNames(), settings);
            var everythingFilters = new EverythingFilterProvider(null!, null!, null!, settings);
            var filterProvider = new FilterProvider(defaultFilters, everythingFilters, settings);
            var searchState = new SearchState(Uninitialized<SearchHistory>(), filterProvider, settings, null!);
            var searchSession = new SearchSession(
                searchState,
                null!,
                settings,
                Uninitialized<VocabularyRefresher>(),
                Uninitialized<TypoFallbackClient>()
            );
            var primary = new PrimaryWindowServices();
            var services = new ServiceCollection();
            services.AddSingleton(settings);
            services.AddSingleton(searchSession);
            services.AddSingleton(searchState);
            services.AddSingleton(primary);
            services.AddSingleton<SearchWindowController>(sp => new SearchWindowController(
                primary,
                sp.GetRequiredService<IServiceScopeFactory>()
            ));
            services.AddSingleton(Uninitialized<SearchCommands>());
            services.AddSingleton(Uninitialized<ShellContextMenuService>());
            services.AddSingleton(Uninitialized<EditOperationsController>());
            var provider = services.BuildServiceProvider();
            primary.Set(provider);
            return new TestServices(provider, searchSession, searchState);
        }

        private sealed record TestServices(ServiceProvider Provider, SearchSession Session, SearchState SearchState);

        private static T Uninitialized<T>()
            where T : class => (T)RuntimeHelpers.GetUninitializedObject(typeof(T));

        private static string[] CurrentKeys(SearchResultsDataView view, GridView grid)
        {
            var columnKeys = (System.Collections.Generic.IDictionary<GridViewColumn, string>)
                GetField(view, "_columnKeys")!;
            return grid.Columns.Select(column => columnKeys[column]).ToArray();
        }

        private static GridViewColumn Column(SearchResultsDataView view, string fieldName) =>
            (GridViewColumn)GetField(view, fieldName)!;

        private static object? GetField(object instance, string name) =>
            instance
                .GetType()
                .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                ?.GetValue(instance);

        private static void Invoke(object instance, string methodName, params object?[] args)
        {
            var method = instance
                .GetType()
                .GetMethods(BindingFlags.Instance | BindingFlags.NonPublic)
                .SingleOrDefault(candidate =>
                    candidate.Name == methodName
                    && candidate.GetParameters().Length == args.Length
                    && candidate
                        .GetParameters()
                        .Select((parameter, index) => (parameter, argument: args[index]))
                        .All(pair =>
                            pair.argument == null || pair.parameter.ParameterType.IsInstanceOfType(pair.argument)
                        )
                );
            Assert.NotNull(method);
            method!.Invoke(instance, args);
        }

        private static void Layout(Window window)
        {
            window.UpdateLayout();
            PumpDispatcher(TimeSpan.FromMilliseconds(10));
            window.UpdateLayout();
        }

        private static void Unload(Window window)
        {
            window.Content = null;
            Layout(window);
        }

        private static void PumpDispatcher(TimeSpan duration)
        {
            var frame = new DispatcherFrame();
            var timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = duration };
            timer.Tick += (_, _) =>
            {
                timer.Stop();
                frame.Continue = false;
            };
            timer.Start();
            Dispatcher.PushFrame(frame);
        }
    }
}
