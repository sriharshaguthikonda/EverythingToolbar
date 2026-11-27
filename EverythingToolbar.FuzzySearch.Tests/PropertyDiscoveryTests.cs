using System.Collections.Generic;
using EverythingToolbar.Core.Search;
using EverythingToolbar.FuzzySearch.Tests.Support;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Pins the property discovery contract: discovery is opt-in per backend (the SDK2 IPC client
    /// and every client without support keep returning false), a found canonical name resolves to
    /// its property info, and property info lookups round-trip a previously found property id.
    /// </summary>
    public class PropertyDiscoveryTests
    {
        private static readonly EverythingPropertyInfo DateModified = new(
            PropertyId: 3,
            CanonicalName: "date-modified",
            DisplayName: "Date Modified",
            PropertyType: 3,
            IsIndexed: true,
            DefaultWidth: 120
        );

        private static FakeEverythingClient ClientWithCatalog()
        {
            var client = new FakeEverythingClient { SupportsPropertyDiscovery = true };
            client.PropertyCatalog["date-modified"] = DateModified;
            return client;
        }

        [Fact]
        public void DiscoveryIsUnsupportedByDefault()
        {
            var client = new FakeEverythingClient();

            Assert.False(client.SupportsPropertyDiscovery);
            Assert.False(client.TryFindProperty("date-modified", out var property));
            Assert.Equal(default, property);
            Assert.False(client.TryGetPropertyInfo(DateModified.PropertyId, out property));
            Assert.Equal(default, property);
        }

        [Fact]
        public void TryFindPropertyResolvesCatalogEntriesCaseInsensitively()
        {
            var client = ClientWithCatalog();

            Assert.True(client.TryFindProperty("DATE-MODIFIED", out var property));
            Assert.Equal(DateModified, property);
            Assert.Equal(1, client.FindPropertyCalls);
        }

        [Fact]
        public void TryFindPropertyReturnsFalseForUnknownNames()
        {
            var client = ClientWithCatalog();

            Assert.False(client.TryFindProperty("no-such-property", out var property));
            Assert.Equal(default, property);
        }

        [Fact]
        public void TryGetPropertyInfoRoundTripsFoundPropertyIds()
        {
            var client = ClientWithCatalog();
            Assert.True(client.TryFindProperty("date-modified", out var found));

            Assert.True(client.TryGetPropertyInfo(found.PropertyId, out var info));
            Assert.Equal(found, info);
            Assert.Equal(1, client.PropertyInfoCalls);
        }

        [Fact]
        public void TryGetPropertyInfoReturnsFalseForUnknownIds()
        {
            var client = ClientWithCatalog();

            Assert.False(client.TryGetPropertyInfo(9999, out var property));
            Assert.Equal(default, property);
        }
    }
}
