using System;
using System.Globalization;
using EverythingToolbar.App.Search;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Helpers;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Size standard and size format (RESULTS-029) and the date format setting (RESULTS-034):
    /// the formatter scales and names units per standard, fixed units keep their unit, and the
    /// binder falls back to the defaults for out-of-range or invalid values. The tests change
    /// process-wide static state, so they run in a collection that never runs in parallel with
    /// the other test classes.
    /// </summary>
    [CollectionDefinition("Display formats", DisableParallelization = true)]
    public sealed class DisplayFormatsCollection { }

    [Collection("Display formats")]
    public sealed class DisplayFormatOptionsTests
    {
        private static string Num(double value, string format) => value.ToString(format, CultureInfo.CurrentCulture);

        [Fact]
        public void BinaryAutoKeepsTheClassicUnits()
        {
            Assert.Equal("0 B", FileSizeFormatter.FormatSize(0, SizeStandard.Binary, SizeFormat.Auto));
            Assert.Equal(
                Num(1.5, "0.##") + " KB",
                FileSizeFormatter.FormatSize(1536, SizeStandard.Binary, SizeFormat.Auto)
            );
            Assert.Equal(
                Num(3, "0.##") + " MB",
                FileSizeFormatter.FormatSize(3L * 1024 * 1024, SizeStandard.Binary, SizeFormat.Auto)
            );
            Assert.Equal(
                Num(120, "0") + " GB",
                FileSizeFormatter.FormatSize(120L * 1024 * 1024 * 1024, SizeStandard.Binary, SizeFormat.Auto)
            );
        }

        [Fact]
        public void IecUsesBinaryNames()
        {
            Assert.Equal(
                Num(1.5, "0.##") + " KiB",
                FileSizeFormatter.FormatSize(1536, SizeStandard.Iec, SizeFormat.Auto)
            );
            Assert.Equal(
                Num(1, "0.##") + " MiB",
                FileSizeFormatter.FormatSize(1024L * 1024, SizeStandard.Iec, SizeFormat.Auto)
            );
        }

        [Fact]
        public void MetricScalesByOneThousand()
        {
            Assert.Equal(
                Num(1, "0.##") + " KB",
                FileSizeFormatter.FormatSize(1000, SizeStandard.Metric, SizeFormat.Auto)
            );
            Assert.Equal(
                Num(1.024, "0.##") + " KB",
                FileSizeFormatter.FormatSize(1024, SizeStandard.Metric, SizeFormat.Auto)
            );
        }

        [Fact]
        public void FixedUnitKeepsThatUnit()
        {
            Assert.Equal("1536 B", FileSizeFormatter.FormatSize(1536, SizeStandard.Binary, SizeFormat.Bytes));
            Assert.Equal(
                Num(1.5, "0.##") + " KB",
                FileSizeFormatter.FormatSize(1536, SizeStandard.Binary, SizeFormat.Kilobytes)
            );
            Assert.Equal(
                Num(2048, "0.##") + " KB",
                FileSizeFormatter.FormatSize(2L * 1024 * 1024, SizeStandard.Binary, SizeFormat.Kilobytes)
            );
            Assert.Equal(
                Num(1.073741824, "0.##") + " GB",
                FileSizeFormatter.FormatSize(1024L * 1024 * 1024, SizeStandard.Metric, SizeFormat.Gigabytes)
            );
        }

        [Fact]
        public void DefaultUsesTheConfiguredOptions()
        {
            var standard = FileSizeFormatter.Standard;
            var format = FileSizeFormatter.Format;
            try
            {
                FileSizeFormatter.Standard = SizeStandard.Binary;
                FileSizeFormatter.Format = SizeFormat.Auto;
                Assert.Equal(Num(1.5, "0.##") + " KB", FileSizeFormatter.GetHumanReadableFileSize(1536));

                FileSizeFormatter.Format = SizeFormat.Bytes;
                Assert.Equal("1536 B", FileSizeFormatter.GetHumanReadableFileSize(1536));
            }
            finally
            {
                FileSizeFormatter.Standard = standard;
                FileSizeFormatter.Format = format;
            }
        }

        [Theory]
        [InlineData(null, DisplayFormats.DefaultDateFormat)]
        [InlineData("", DisplayFormats.DefaultDateFormat)]
        [InlineData("   ", DisplayFormats.DefaultDateFormat)]
        [InlineData("Q", DisplayFormats.DefaultDateFormat)]
        [InlineData("yyyy-MM-dd", "yyyy-MM-dd")]
        [InlineData("  HH:mm  ", "HH:mm")]
        public void InvalidOrEmptyDateFormatFallsBack(string? setting, string expected)
        {
            Assert.Equal(expected, DisplayFormatOptions.ResolveDateFormat(setting));
        }

        [Fact]
        public void ApplyFallsBackForOutOfRangeValues()
        {
            var standard = FileSizeFormatter.Standard;
            var format = FileSizeFormatter.Format;
            var date = DisplayFormats.DateFormat;
            try
            {
                DisplayFormatOptions.Apply(1, 3, "yyyy-MM-dd");
                Assert.Equal(SizeStandard.Iec, FileSizeFormatter.Standard);
                Assert.Equal(SizeFormat.Megabytes, FileSizeFormatter.Format);
                Assert.Equal("yyyy-MM-dd", DisplayFormats.DateFormat);

                DisplayFormatOptions.Apply(99, 99, "Q");
                Assert.Equal(SizeStandard.Binary, FileSizeFormatter.Standard);
                Assert.Equal(SizeFormat.Auto, FileSizeFormatter.Format);
                Assert.Equal(DisplayFormats.DefaultDateFormat, DisplayFormats.DateFormat);
            }
            finally
            {
                FileSizeFormatter.Standard = standard;
                FileSizeFormatter.Format = format;
                DisplayFormats.DateFormat = date;
            }
        }

        [Fact]
        public void ChangedIsRaisedWhenADateFormatIsSet()
        {
            var raised = 0;
            EventHandler handler = (_, _) => raised++;
            DisplayFormats.Changed += handler;
            try
            {
                var before = DisplayFormats.DateFormat;
                DisplayFormats.DateFormat = before == "yyyy" ? "MM-dd" : "yyyy";
                Assert.Equal(1, raised);
                DisplayFormats.DateFormat = DisplayFormats.DateFormat;
                Assert.Equal(1, raised);
                DisplayFormats.DateFormat = before;
            }
            finally
            {
                DisplayFormats.Changed -= handler;
            }
        }
    }
}
