namespace EverythingToolbar.Core.Search
{
    /// <summary>
    /// Inserts a token at a caret position in the search text (SEARCH-047). The caret clamps
    /// into range and the returned caret sits after the inserted token, so the user keeps
    /// typing the value directly.
    /// </summary>
    public static class SearchTextInsertion
    {
        public static (string Text, int CaretIndex) InsertAtCaret(string text, int caretIndex, string token)
        {
            var caret =
                caretIndex < 0 ? 0
                : caretIndex > text.Length ? text.Length
                : caretIndex;
            return (text.Insert(caret, token), caret + token.Length);
        }
    }
}
