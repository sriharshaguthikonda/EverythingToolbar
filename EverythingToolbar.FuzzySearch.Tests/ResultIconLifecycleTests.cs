using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Config.Net;
using EverythingToolbar.App;
using EverythingToolbar.Behaviors;
using EverythingToolbar.Core.Data;
using EverythingToolbar.FuzzySearch.Tests.Support;
using EverythingToolbar.Markup;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests;

[Collection("WPF window scopes")]
public sealed class ResultIconLifecycleTests
{
    [Fact]
    public void Detached_loaded_image_can_be_loaded_again_with_its_owner()
    {
        WpfTestHost.Run(() =>
        {
            var image = new Image();
            ResultIcon.SetResult(image, new SearchResult("", "missing.txt", @"C:\missing.txt", true, 0, default));

            // A queued Loaded notification can arrive after a recycled template loses its owner.
            image.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
            Assert.Null(BindingOperations.GetBindingExpression(image, Image.SourceProperty));

            var ini = Path.Combine(Path.GetTempPath(), "etb-icon-" + Guid.NewGuid().ToString("N") + ".ini");
            var settings = SettingsProxy.Create(new ConfigurationBuilder<IToolbarSettings>().UseIniFile(ini).Build());
            using var services = new ServiceCollection().AddSingleton<ISettings>(settings).BuildServiceProvider();
            var owner = new StackPanel();
            WindowServiceContext.SetProvider(owner, services);
            owner.Children.Add(image);
            image.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
            Assert.NotNull(BindingOperations.GetBindingExpression(image, Image.SourceProperty));
        });
    }
}
