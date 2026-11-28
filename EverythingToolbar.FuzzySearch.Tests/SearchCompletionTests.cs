using System;
using System.IO;
using System.Linq;
using EverythingToolbar.App.Search;
using Xunit;
using Candidate = EverythingToolbar.App.Search.SearchCompletion.Candidate;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Complete Word for the search box (UI-056): TokenAt locates the word being typed at the caret,
    /// FromCatalogues offers documented functions then modifiers by prefix, and FromDirectory completes
    /// the children of the folder a typed path points into.
    /// </summary>
    public sealed class SearchCompletionTests : IDisposable
    {
        private readonly string _root;

        public SearchCompletionTests()
        {
            _root = Path.Combine(Path.GetTempPath(), "etb-completion-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_root);
            File.WriteAllText(Path.Combine(_root, "alpha.txt"), "");
            File.WriteAllText(Path.Combine(_root, "beta.txt"), "");
            Directory.CreateDirectory(Path.Combine(_root, "gamma"));
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(_root, true);
            }
            catch (IOException)
            {
                // Temp cleanup is best-effort.
            }
        }

        [Theory]
        [InlineData("", 0, 0, 0, "")]
        [InlineData("dat", 3, 0, 3, "dat")]
        [InlineData("size:>1mb dat", 13, 10, 3, "dat")]
        [InlineData("abc", 1, 0, 1, "a")]
        [InlineData("a\tb", 3, 2, 1, "b")]
        [InlineData("abc", 99, 0, 3, "abc")]
        [InlineData("abc ", 4, 4, 0, "")]
        public void TokenAtFindsTheWordBeforeTheCaret(string text, int caret, int start, int length, string word)
        {
            var token = SearchCompletion.TokenAt(text, caret);
            Assert.Equal(start, token.Start);
            Assert.Equal(length, token.Length);
            Assert.Equal(word, token.Text);
        }

        [Fact]
        public void TokenAtTreatsNullAsEmpty()
        {
            var token = SearchCompletion.TokenAt(null, 5);
            Assert.Equal(0, token.Start);
            Assert.Equal(0, token.Length);
            Assert.Equal("", token.Text);
        }

        [Fact]
        public void CataloguesCompleteFunctionsThenModifiers()
        {
            var result = SearchCompletion.FromCatalogues("dat");

            Assert.NotEmpty(result);
            Assert.All(
                result,
                candidate =>
                {
                    Assert.StartsWith("dat", candidate.Insert, StringComparison.OrdinalIgnoreCase);
                    Assert.EndsWith(":", candidate.Insert);
                }
            );

            // Every entry before the first Modifier is of kind Function.
            int firstModifier = -1;
            for (int i = 0; i < result.Count; i++)
            {
                if (result[i].Kind == "Modifier")
                {
                    firstModifier = i;
                    break;
                }
            }

            for (int i = 0; i < firstModifier; i++)
                Assert.Equal("Function", result[i].Kind);

            Assert.True(result.Any(candidate => candidate.Insert == "date-modified:"));
        }

        [Fact]
        public void CataloguesCompleteModifiersByPrefix()
        {
            var cas = SearchCompletion.FromCatalogues("cas");
            Assert.Contains(cas, candidate => candidate.Insert == "case:" && candidate.Kind == "Modifier");

            var wholeWords = SearchCompletion.FromCatalogues("whole-w");
            Assert.Contains(wholeWords, candidate => candidate.Insert == "whole-words:");
        }

        [Fact]
        public void ValuesAndEmptyWordsCompleteToNothing()
        {
            Assert.Empty(SearchCompletion.FromCatalogues("size:"));
            Assert.Empty(SearchCompletion.FromCatalogues(""));
            Assert.Empty(SearchCompletion.FromCatalogues(null));
            Assert.Empty(SearchCompletion.FromCatalogues("zzno such wordzz"));
        }

        [Fact]
        public void CataloguesHonorTheResultCap()
        {
            var capped = SearchCompletion.FromCatalogues("date", 3);
            Assert.Equal(3, capped.Count);
            Assert.All(
                capped,
                candidate => Assert.StartsWith("date", candidate.Insert, StringComparison.OrdinalIgnoreCase)
            );
        }

        [Fact]
        public void DirectoryCompletesChildrenOfTheTypedFolder()
        {
            var alpha = SearchCompletion.FromDirectory(_root + "\\a");
            Assert.Single(alpha);
            Assert.Equal(_root + "\\alpha.txt", alpha[0].Insert);
            Assert.Equal("Path", alpha[0].Kind);
            Assert.Equal("File", alpha[0].Description);

            var gamma = SearchCompletion.FromDirectory(_root + "\\g");
            Assert.Single(gamma);
            Assert.Equal(_root + "\\gamma\\", gamma[0].Insert);
            Assert.Equal("Folder", gamma[0].Description);

            var allChildren = SearchCompletion.FromDirectory(_root + "\\");
            Assert.Equal(3, allChildren.Count);
        }

        [Fact]
        public void DirectoryCompletesNothingWithoutAReadableFolder()
        {
            Assert.Empty(SearchCompletion.FromDirectory("relativeword"));
            Assert.Empty(SearchCompletion.FromDirectory(""));
            Assert.Empty(SearchCompletion.FromDirectory(null));
            Assert.Empty(SearchCompletion.FromDirectory(Path.Combine(_root, "missing") + "\\x"));
            Assert.Empty(SearchCompletion.FromDirectory(Path.Combine(_root, "alpha.txt") + "\\x"));
        }
    }
}
