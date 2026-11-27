using System.Linq;
using EverythingToolbar.Core.Data;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Pins the generated built-in property catalogue against the SDK3 header it was generated
    /// from: the full id range with no duplicates, the well-known core properties at their
    /// documented ids, and the case-insensitive canonical-name lookup.
    /// </summary>
    public class EverythingBuiltInPropertiesTests
    {
        [Fact]
        public void CatalogCoversEveryBuiltInIdExactlyOnce()
        {
            Assert.Equal(417, EverythingBuiltInProperties.All.Count);

            var ids = EverythingBuiltInProperties.All.Select(p => (int)p.Id).ToList();
            Assert.Equal(Enumerable.Range(0, 418).Except([197]).OrderBy(i => i), ids.OrderBy(i => i));
            Assert.Equal(ids.Count, ids.Distinct().Count());
        }

        [Fact]
        public void CorePropertiesSitAtTheirDocumentedIds()
        {
            var expected = new (uint Id, string Canonical)[]
            {
                (0, "name"),
                (1, "path"),
                (2, "size"),
                (5, "date-modified"),
                (8, "attributes"),
                (10, "run-count"),
                (13, "width"),
                (18, "length"),
                (25, "title"),
                (417, "separator"),
            };

            foreach (var (id, canonical) in expected)
            {
                var property = EverythingBuiltInProperties.ById(id);
                Assert.NotNull(property);
                Assert.Equal(canonical, property!.CanonicalName);
            }
        }

        [Fact]
        public void ReservedUnusedSlotIsAbsent()
        {
            Assert.Null(EverythingBuiltInProperties.ById(197));
        }

        [Fact]
        public void ByCanonicalNameIsCaseInsensitive()
        {
            var byLower = EverythingBuiltInProperties.ByCanonicalName("date-modified");
            var byUpper = EverythingBuiltInProperties.ByCanonicalName("DATE-MODIFIED");

            Assert.Equal(byLower, byUpper);
            Assert.Equal((uint)5, byLower!.Id);
            Assert.Equal("Date Modified", byLower.DisplayName);
            Assert.Null(EverythingBuiltInProperties.ByCanonicalName("no-such-property"));
        }

        [Fact]
        public void HashPropertiesKeepTheirAcronymDisplayNames()
        {
            Assert.Equal("MD5", EverythingBuiltInProperties.ByCanonicalName("md5")!.DisplayName);
            Assert.Equal("SHA256", EverythingBuiltInProperties.ByCanonicalName("sha256")!.DisplayName);
            Assert.Equal(
                "35mm Focal Length",
                EverythingBuiltInProperties.ByCanonicalName("35mm-focal-length")!.DisplayName
            );
        }
    }
}
