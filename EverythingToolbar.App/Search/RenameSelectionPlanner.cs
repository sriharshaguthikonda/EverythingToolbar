namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Rename selection (ACTION-017): when "select the file name only" is on, the rename box
    /// preselects the stem without the extension. Pure logic, unit-testable.
    /// </summary>
    public static class RenameSelectionPlanner
    {
        /// <summary>
        /// Length of the preselected text in the rename box. Name-only mode stops before the
        /// last dot; a leading dot (hidden files like ".gitignore") counts as no extension.
        /// </summary>
        public static int SelectLength(string? fileName, bool nameOnly)
        {
            if (string.IsNullOrEmpty(fileName))
                return 0;

            if (!nameOnly)
                return fileName.Length;

            var lastDot = fileName.LastIndexOf('.');
            return lastDot <= 0 ? fileName.Length : lastDot;
        }
    }
}
