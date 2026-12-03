using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace EverythingToolbar.Converters
{
    /// <summary>
    /// Tab caption (UI-004): renders a SearchTab with the SearchTabManager's TitleFormat and
    /// CaptionContext. Bound as a MultiBinding over the tab and the manager so the caption follows
    /// both the tab's search and the format setting.
    /// </summary>
    public sealed class TabCaptionConverter : MarkupExtension, IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values.Length < 2 || values[0] is not SearchTab tab || values[1] is not SearchTabManager manager)
                return string.Empty;

            return TabTitleFormat.RenderCaption(
                manager.TitleFormat,
                manager.CaptionContext with
                {
                    Search = tab.SearchTerm ?? "",
                    Filter = tab.Filter?.Name ?? "",
                }
            );
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException("This converter cannot be used in two-way binding.");
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }
    }
}
