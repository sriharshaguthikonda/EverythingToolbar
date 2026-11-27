using EverythingToolbar.Core.Helpers;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Status bar selection summary (RESULTS-019): "N items selected" plus the total size of the
    /// selected items when any size is known. Empty for fewer than two items — the single row is
    /// already described by the result count text.
    /// </summary>
    public static class SelectionStatusText
    {
        public static string Build(int selectedCount, long totalSizeBytes)
        {
            if (selectedCount < 2)
                return string.Empty;

            return totalSizeBytes > 0
                ? $"{selectedCount} items selected, {FileSizeFormatter.GetHumanReadableFileSize(totalSizeBytes)}"
                : $"{selectedCount} items selected";
        }
    }
}
