using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Icons;
using EverythingToolbar.Markup;
using Microsoft.Extensions.DependencyInjection;

namespace EverythingToolbar.Behaviors
{
    public static class ResultIcon
    {
        public static readonly DependencyProperty ResultProperty = DependencyProperty.RegisterAttached(
            "Result",
            typeof(SearchResult),
            typeof(ResultIcon),
            new PropertyMetadata(null, OnResultChanged)
        );

        public static void SetResult(DependencyObject element, SearchResult? value) =>
            element.SetValue(ResultProperty, value);

        public static SearchResult? GetResult(DependencyObject element) =>
            (SearchResult?)element.GetValue(ResultProperty);

        public static readonly DependencyProperty PreviewResultProperty = DependencyProperty.RegisterAttached(
            "PreviewResult",
            typeof(SearchResult),
            typeof(ResultIcon),
            new PropertyMetadata(null, OnPreviewResultChanged)
        );

        public static void SetPreviewResult(DependencyObject element, SearchResult? value) =>
            element.SetValue(PreviewResultProperty, value);

        public static SearchResult? GetPreviewResult(DependencyObject element) =>
            (SearchResult?)element.GetValue(PreviewResultProperty);

        private static void OnResultChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Image image)
                return;

            if (e.NewValue is not SearchResult result)
            {
                image.Loaded -= OnResultImageLoaded;
                BindingOperations.ClearBinding(image, Image.SourceProperty);
                return;
            }

            if (image.IsLoaded && TryApplyResultIcon(image, result))
                image.Loaded -= OnResultImageLoaded;
            else
            {
                image.Loaded -= OnResultImageLoaded;
                image.Loaded += OnResultImageLoaded;
            }
        }

        private static void OnResultImageLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is not Image image || GetResult(image) is not { } result)
                return;

            if (TryApplyResultIcon(image, result))
                image.Loaded -= OnResultImageLoaded;
        }

        private static bool TryApplyResultIcon(Image image, SearchResult result)
        {
            var provider = WindowServiceContext.FindProvider(image);
            if (provider is null)
                return false;

            var settings = provider.GetRequiredService<ISettings>();
            var images = ResultImageCache.Get(result);
            images.EnsureIconLoading(settings.IsThumbnailsEnabled);
            BindingOperations.SetBinding(
                image,
                Image.SourceProperty,
                new Binding(nameof(ResultImages.Icon)) { Source = images }
            );
            return true;
        }

        private static void OnPreviewResultChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Image image)
                return;

            if (e.NewValue is not SearchResult result)
            {
                BindingOperations.ClearBinding(image, Image.SourceProperty);
                return;
            }

            var images = ResultImageCache.Get(result);
            images.EnsurePreviewLoading();
            BindingOperations.SetBinding(
                image,
                Image.SourceProperty,
                new Binding(nameof(ResultImages.PreviewImage)) { Source = images }
            );
        }
    }
}
