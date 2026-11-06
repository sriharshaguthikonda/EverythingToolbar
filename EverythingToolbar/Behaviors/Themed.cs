using System.Windows;
using CommunityToolkit.Mvvm.DependencyInjection;
using EverythingToolbar.Markup;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xaml.Behaviors;

namespace EverythingToolbar.Behaviors
{
    public class Themed : Behavior<FrameworkElement>
    {
        private ThemeService? _themeService;

        public ThemedSurface Surface { get; set; } = ThemedSurface.AppWindow;

        protected override void OnAttached()
        {
            base.OnAttached();

            if (AssociatedObject.IsLoaded)
                Register();
            else
                AssociatedObject.Loaded += OnLoaded;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.Loaded -= OnLoaded;
            if (_themeService != null)
                _themeService.Unregister(AssociatedObject);
            _themeService = null;
            base.OnDetaching();
        }

        private void OnLoaded(object sender, RoutedEventArgs e) => Register();

        private void Register()
        {
            _themeService ??= WindowServiceContext.FindProvider(AssociatedObject) is { } ownerServices
                ? ownerServices.GetRequiredService<ThemeService>()
                : (WindowServiceContext.GetSharedServiceProvider() ?? Ioc.Default).GetRequiredService<ThemeService>();
            _themeService.Register(AssociatedObject, Surface);
        }
    }
}
