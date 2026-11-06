using System.Collections.Generic;
using System.Globalization;
using EverythingToolbar.Core.Data;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    public sealed class ColumnLayoutPersistenceTests
    {
        [Fact]
        public void RestoreOrder_UsesKnownSavedKeysAndAppendsNewColumns()
        {
            var restored = ColumnLayoutPersistence.RestoreOrder(
                new[] { "Name", "Path", "Size", "DateModified", "Extension" },
                "Path|Name|Unknown|Path|DateModified"
            );

            Assert.Equal(new[] { "Path", "Name", "DateModified", "Size", "Extension" }, restored);
        }

        [Fact]
        public void SerializeOrder_RemovesEmptyAndDuplicateKeys()
        {
            var serialized = ColumnLayoutPersistence.SerializeOrder(new[] { "Path", "Name", "Path", "", "Size" });

            Assert.Equal("Path|Name|Size", serialized);
        }

        [Fact]
        public void Widths_RoundTripUsingInvariantCulture()
        {
            var currentCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
                var serialized = ColumnLayoutPersistence.SerializeWidths(
                    new Dictionary<string, double> { ["Path"] = 260.25, ["Size"] = 80 }
                );
                var parsed = ColumnLayoutPersistence.ParseWidths(serialized, new[] { "Path", "Size" });

                Assert.Equal("Path=260.25|Size=80", serialized);
                Assert.Equal(260.25, parsed["Path"]);
                Assert.Equal(80, parsed["Size"]);
            }
            finally
            {
                CultureInfo.CurrentCulture = currentCulture;
            }
        }

        [Theory]
        [InlineData("NaN")]
        [InlineData("Infinity")]
        [InlineData("-20")]
        [InlineData("0")]
        [InlineData("4097")]
        [InlineData("1e309")]
        [InlineData("not-a-width")]
        public void ParseWidths_IgnoresInvalidOrExtremeWidths(string value)
        {
            var parsed = ColumnLayoutPersistence.ParseWidths(
                $"Path={value}|Size=80|Unknown=120",
                new[] { "Path", "Size" }
            );

            Assert.False(parsed.ContainsKey("Path"));
            Assert.Equal(80, parsed["Size"]);
            Assert.False(parsed.ContainsKey("Unknown"));
        }

        [Fact]
        public void SerializeWidths_RejectsInvalidAndExtremeWidths()
        {
            var serialized = ColumnLayoutPersistence.SerializeWidths(
                new Dictionary<string, double>
                {
                    ["Name"] = 280,
                    ["Path"] = double.NaN,
                    ["Size"] = double.PositiveInfinity,
                    ["DateModified"] = -1,
                    ["DateCreated"] = 4097,
                }
            );

            Assert.Equal("Name=280", serialized);
        }
    }
}
