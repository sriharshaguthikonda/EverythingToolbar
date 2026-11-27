using System;
using System.Globalization;
using System.Windows.Data;
using EverythingToolbar.Core.Data;

namespace EverythingToolbar.Markup
{
    /// <summary>
    /// Cell text for a dynamic property column: reads the requested property id out of the row's
    /// DynamicProperties dictionary (PROPERTY-012). Rows that did not carry the property — or a
    /// non-result row — render blank, matching Everything's behaviour for unavailable values.
    /// </summary>
    [ValueConversion(typeof(SearchResult), typeof(string))]
    public sealed class DynamicPropertyTextConverter : IMultiValueConverter
    {
        public static readonly DynamicPropertyTextConverter Instance = new();

        public object? Convert(object?[]? values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values is not { Length: > 0 } || values[0] is not SearchResult row)
                return string.Empty;

            var propertyId = System.Convert.ToUInt32(parameter, CultureInfo.InvariantCulture);
            return row.DynamicProperties != null && row.DynamicProperties.TryGetValue(propertyId, out var text)
                ? text
                : string.Empty;
        }

        public object[] ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }
}
