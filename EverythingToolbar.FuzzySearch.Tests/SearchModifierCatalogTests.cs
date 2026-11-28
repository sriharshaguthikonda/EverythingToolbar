using System.Linq;
using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Pins the generated Search Modifier catalogue (SEARCH-037, step 1): it is complete and
    /// clean, contains the core modifiers, and keeps sibling/negated forms, aliases and defaults
    /// inside each description.
    /// </summary>
    public class SearchModifierCatalogTests
    {
        [Fact]
        public void CatalogueIsCompleteAndClean()
        {
            Assert.True(SearchModifierCatalog.All.Count >= 45);

            var names = SearchModifierCatalog.All.Select(m => m.Name).ToList();
            Assert.Equal(names.Count, names.Distinct().Count());
            Assert.All(names, name => Assert.Matches("^[a-z0-9\\-!]+$", name));
            Assert.All(
                SearchModifierCatalog.All,
                modifier => Assert.False(string.IsNullOrWhiteSpace(modifier.Description))
            );
        }

        [Fact]
        public void CatalogueContainsCoreModifiers()
        {
            Assert.Contains(SearchModifierCatalog.All, m => m.Name == "case");
            Assert.Contains(SearchModifierCatalog.All, m => m.Name == "regex");
            Assert.Contains(SearchModifierCatalog.All, m => m.Name == "whole-words");
            Assert.Contains(SearchModifierCatalog.All, m => m.Name == "path");
            Assert.Contains(SearchModifierCatalog.All, m => m.Name == "wildcards");
            Assert.Contains(SearchModifierCatalog.All, m => m.Name == "no-!");
            Assert.Contains(SearchModifierCatalog.All, m => m.Name == "diacritics");
            Assert.Contains(SearchModifierCatalog.All, m => m.Name == "len");
        }

        [Fact]
        public void DescriptionKeepsSiblingFormsAliasesAndDefaults()
        {
            var caseEntry = SearchModifierCatalog.All.Single(m => m.Name == "case");
            Assert.Contains("no-case:", caseEntry.Description);
            Assert.Equal("case:WINDOWS", caseEntry.Example);

            var diacriticsEntry = SearchModifierCatalog.All.Single(m => m.Name == "diacritics");
            Assert.Contains("Aliases:", diacriticsEntry.Description);
            Assert.Contains("Default:", diacriticsEntry.Description);
        }
    }
}
