using System;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using System.Xaml;
using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace EverythingToolbar.Markup
{
    public sealed class ServiceExtension : MarkupExtension
    {
        public Type Type { get; set; } = null!;

        public ServiceExtension() { }

        public ServiceExtension(Type type) => Type = type;

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var root = (serviceProvider.GetService(typeof(IRootObjectProvider)) as IRootObjectProvider)?.RootObject;
            var target = (serviceProvider.GetService(typeof(IProvideValueTarget)) as IProvideValueTarget)?.TargetObject;
            var ownerServices =
                WindowServiceContext.FindProvider(root as DependencyObject)
                ?? WindowServiceContext.FindProvider(target as DependencyObject);

            if (ownerServices is not null)
                return ownerServices.GetRequiredService(Type);

            if (WindowServiceContext.IsWindowScoped(Type))
            {
                throw new InvalidOperationException(
                    $"The scoped service '{Type.FullName}' can only be resolved from its owning window context."
                );
            }

            return WindowServiceContext.GetSharedServiceProvider()?.GetRequiredService(Type)
                ?? Ioc.Default.GetRequiredService(Type);
        }
    }

    /// <summary>
    /// Inheritable owner provider for controls created by a window's XAML tree or by deferred
    /// templates. The window assigns it before InitializeComponent so eager markup extensions
    /// have the correct provider; late controls inherit it when they join the visual tree.
    /// </summary>
    public static class WindowServiceContext
    {
        private static IServiceProvider? _rootProvider;

        public static readonly DependencyProperty ProviderProperty = DependencyProperty.RegisterAttached(
            "Provider",
            typeof(IServiceProvider),
            typeof(WindowServiceContext),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits)
        );

        public static void SetProvider(DependencyObject target, IServiceProvider provider) =>
            target.SetValue(ProviderProperty, provider);

        internal static void SetRootProvider(IServiceProvider provider) =>
            Interlocked.Exchange(ref _rootProvider, provider);

        internal static void ClearRootProvider(IServiceProvider provider) =>
            Interlocked.CompareExchange(ref _rootProvider, null, provider);

        internal static IServiceProvider? GetSharedServiceProvider() => Volatile.Read(ref _rootProvider);

        public static IServiceProvider GetRequiredProvider(DependencyObject target)
        {
            return FindProvider(target)
                ?? throw new InvalidOperationException(
                    $"No owning search-window service provider is available for '{target.GetType().FullName}'."
                );
        }

        internal static IServiceProvider? FindProvider(DependencyObject? target)
        {
            if (target is null)
                return null;

            if (target.GetValue(ProviderProperty) is IServiceProvider provider)
                return provider;

            if (target is FrameworkElement element && Window.GetWindow(element) is { } window)
                return window.GetValue(ProviderProperty) as IServiceProvider;

            return null;
        }

        internal static bool IsWindowScoped(Type type) =>
            type == typeof(App.Search.SearchState)
            || type == typeof(App.Search.SearchSession)
            || type == typeof(App.Search.SearchTabManager)
            || type == typeof(Search.SearchCommands);
    }
}
