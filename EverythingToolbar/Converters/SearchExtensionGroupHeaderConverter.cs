using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;
using EverythingToolbar.Properties;

namespace EverythingToolbar.Converters
{
    /// <summary>Formats the raw SDK extension value for a visible, non-collapsible group label.</summary>
    public sealed class SearchExtensionGroupHeaderConverter : MarkupExtension, IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            value is string extension && extension.Length > 0
                ? extension[0] == '.'
                    ? extension
                    : "." + extension
                : Resources.SearchResultsGroupNoExtension;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            throw new NotSupportedException("This converter is one-way.");

        public override object ProvideValue(IServiceProvider serviceProvider) => this;
    }
}
