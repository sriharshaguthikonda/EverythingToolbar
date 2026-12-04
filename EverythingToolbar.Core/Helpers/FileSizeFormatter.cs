using System;
using EverythingToolbar.Core.Data;

namespace EverythingToolbar.Core.Helpers
{
    /// <summary>How sizes are scaled (RESULTS-029): the toolbar's classic 1024 with KB/MB/GB, IEC KiB names, or metric 1000.</summary>
    public enum SizeStandard
    {
        Binary = 0,
        Iec = 1,
        Metric = 2,
    }

    /// <summary>Which size unit is shown (RESULTS-029): the best fit or one fixed unit.</summary>
    public enum SizeFormat
    {
        Auto = 0,
        Bytes = 1,
        Kilobytes = 2,
        Megabytes = 3,
        Gigabytes = 4,
        Terabytes = 5,
    }

    public static class FileSizeFormatter
    {
        private static readonly string[] BinaryUnits = ["B", "KB", "MB", "GB", "TB", "PB", "EB"];
        private static readonly string[] IecUnits = ["B", "KiB", "MiB", "GiB", "TiB", "PiB", "EiB"];

        private static SizeStandard _standard = SizeStandard.Binary;
        private static SizeFormat _format = SizeFormat.Auto;

        /// <summary>The scaling and unit names used by <see cref="GetHumanReadableFileSize"/>; set from the settings.</summary>
        public static SizeStandard Standard
        {
            get => _standard;
            set
            {
                if (_standard == value)
                    return;

                _standard = value;
                DisplayFormats.RaiseChanged();
            }
        }

        /// <summary>The unit used by <see cref="GetHumanReadableFileSize"/>; set from the settings.</summary>
        public static SizeFormat Format
        {
            get => _format;
            set
            {
                if (_format == value)
                    return;

                _format = value;
                DisplayFormats.RaiseChanged();
            }
        }

        /// <summary>Formats with the configured standard and format. Byte counts show no decimals.</summary>
        public static string GetHumanReadableFileSize(long length) => FormatSize(length, _standard, _format);

        /// <summary>Formats <paramref name="length"/> with the given standard and unit. Numbers use the current culture.</summary>
        public static string FormatSize(long length, SizeStandard standard, SizeFormat format)
        {
            var factor = standard == SizeStandard.Metric ? 1000.0 : 1024.0;
            var units = standard == SizeStandard.Iec ? IecUnits : BinaryUnits;
            double size = Math.Max(length, 0);
            var unit = 0;

            if (format == SizeFormat.Auto)
            {
                while (size >= factor && unit < units.Length - 1)
                {
                    size /= factor;
                    unit++;
                }
            }
            else
            {
                unit = (int)format - 1;
                for (var step = 0; step < unit; step++)
                    size /= factor;
            }

            if (unit == 0)
                return size.ToString("0 B");

            var digits = size switch
            {
                >= 100 => "0",
                >= 10 => "0.#",
                _ => "0.##",
            };
            return size.ToString(digits + " \"" + units[unit] + "\"");
        }
    }
}
