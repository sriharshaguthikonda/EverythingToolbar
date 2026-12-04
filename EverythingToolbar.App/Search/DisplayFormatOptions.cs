using System;
using System.Globalization;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Helpers;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Display formats (RESULTS-029, RESULTS-034): pushes the size and date settings into the
    /// Core formatters, which are static and shared by every surface. Values that are out of range
    /// or not a valid format string fall back to the defaults.
    /// </summary>
    public static class DisplayFormatOptions
    {
        /// <summary>The date format to use: the setting when it is valid, else <see cref="DisplayFormats.DefaultDateFormat"/>.</summary>
        public static string ResolveDateFormat(string? setting)
        {
            var candidate = string.IsNullOrWhiteSpace(setting) ? DisplayFormats.DefaultDateFormat : setting.Trim();
            try
            {
                _ = DateTime.Now.ToString(candidate, CultureInfo.CurrentCulture);
                return candidate;
            }
            catch (FormatException)
            {
                return DisplayFormats.DefaultDateFormat;
            }
        }

        public static void Apply(int sizeStandard, int sizeFormat, string? dateFormat)
        {
            FileSizeFormatter.Standard = Enum.IsDefined(typeof(SizeStandard), sizeStandard)
                ? (SizeStandard)sizeStandard
                : SizeStandard.Binary;
            FileSizeFormatter.Format = Enum.IsDefined(typeof(SizeFormat), sizeFormat)
                ? (SizeFormat)sizeFormat
                : SizeFormat.Auto;
            DisplayFormats.DateFormat = ResolveDateFormat(dateFormat);
        }

        /// <summary>Applies the current settings and keeps following their changes.</summary>
        public static void Bind(ISettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            Apply(settings.SizeStandard, settings.SizeFormat, settings.DateFormat);
            settings.PropertyChanged += (_, e) =>
            {
                if (
                    e.PropertyName
                    is nameof(ISettings.SizeStandard)
                        or nameof(ISettings.SizeFormat)
                        or nameof(ISettings.DateFormat)
                )
                    Apply(settings.SizeStandard, settings.SizeFormat, settings.DateFormat);
            };
        }
    }
}
