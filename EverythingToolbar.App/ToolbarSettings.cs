using System;
using Config.Net;
using EverythingToolbar.Core.Data;

namespace EverythingToolbar.App
{
    public interface IToolbarSettings
    {
        [Option(DefaultValue = false)]
        bool IsMatchCase { get; set; }

        [Option(DefaultValue = false)]
        bool IsRegExEnabled { get; set; }

        [Option(DefaultValue = FocusBehavior.Repeat)]
        FocusBehavior ListFocusBehavior { get; set; }

        [Option(DefaultValue = false)]
        bool IsMatchPath { get; set; }

        [Option(DefaultValue = 1)]
        int SortBy { get; set; }

        [Option(DefaultValue = false)]
        bool IsSortDescending { get; set; }

        [Option(DefaultValue = false)]
        bool IsMatchWholeWord { get; set; }

        [Option(DefaultValue = false)]
        bool IsMatchDiacritics { get; set; }

        [Option(DefaultValue = false)]
        bool IsMatchPrefix { get; set; }

        [Option(DefaultValue = false)]
        bool IsMatchSuffix { get; set; }

        [Option(DefaultValue = false)]
        bool IsIgnorePunctuation { get; set; }

        [Option(DefaultValue = false)]
        bool IsIgnoreWhitespace { get; set; }

        [Option(DefaultValue = 700)]
        int PopupHeight { get; set; }

        [Option(DefaultValue = 700)]
        int PopupWidth { get; set; }

        [Option(DefaultValue = "C:\\Program Files\\Everything\\Everything.exe")]
        string EverythingPath { get; set; }

        [Option(DefaultValue = "Normal")]
        string ItemTemplate { get; set; }

        [Option(DefaultValue = false)]
        bool IsAutoApplyCustomActions { get; set; }

        [Option(DefaultValue = 3)]
        int MaxTabItems { get; set; }

        [Option(DefaultValue = "")]
        string FilterOrder { get; set; }

        [Option(DefaultValue = "")]
        string FiltersPath { get; set; }

        [Option(DefaultValue = false)]
        bool IsImportFilters { get; set; }

        [Option(DefaultValue = 9)]
        int ShortcutModifiers { get; set; }

        [Option(DefaultValue = 62)]
        int ShortcutKey { get; set; }

        [Option(DefaultValue = false)]
        bool IsAnimationsDisabled { get; set; }

        [Option(DefaultValue = false)]
        bool IsHideEmptySearchResults { get; set; }

        [Option(DefaultValue = false)]
        bool IsShowResultsCount { get; set; }

        [Option(DefaultValue = false)]
        bool IsShowQuickToggles { get; set; }

        [Option(DefaultValue = false)]
        bool IsAlternateRowColorEnabled { get; set; }

        /// <summary>
        /// Row mouseover highlight (RESULTS-012): highlight the hovered row in the expanded results
        /// view. Defaults to true (existing behavior).
        /// </summary>
        [Option(DefaultValue = true)]
        bool IsHighlightRowOnMouseover { get; set; }

        [Option(DefaultValue = false)]
        bool IsAlwaysOnTopEnabled { get; set; }

        [Option(DefaultValue = true)]
        bool IsSelectFileNameOnlyWhenRenaming { get; set; }

        [Option(DefaultValue = false)]
        bool IsEnableHistory { get; set; }

        [Option(DefaultValue = false)]
        bool IsReplaceStartMenuSearch { get; set; }

        [Option(DefaultValue = false)]
        bool IsRememberFilter { get; set; }

        [Option(DefaultValue = "")]
        string LastFilter { get; set; }

        [Option(DefaultValue = false)]
        bool IsThumbnailsEnabled { get; set; }

        [Option(DefaultValue = false)]
        bool IsThumbnailsView { get; set; }

        [Option(DefaultValue = "")]
        string ResultViewMode { get; set; }

        [Option(DefaultValue = false)]
        bool IsSystemContextMenuDefault { get; set; }

        [Option(DefaultValue = false)]
        bool IsPreviewPaneEnabled { get; set; }

        [Option(DefaultValue = "")]
        string InstanceName { get; set; }

        [Option(DefaultValue = "")]
        string IconName { get; set; }

        [Option(DefaultValue = "0")]
        string SkippedUpdate { get; set; }

        [Option(DefaultValue = true)]
        bool IsUpdateNotificationsEnabled { get; set; }

        [Option(DefaultValue = false)]
        bool IsSetupAssistantDisabled { get; set; }

        [Option(DefaultValue = true)]
        bool IsTrayIconEnabled { get; set; }

        [Option(DefaultValue = true)]
        bool IsAutoSelectFirstResult { get; set; }

        [Option(DefaultValue = true)]
        bool IsHomeEndNavigateResults { get; set; }

        [Option(DefaultValue = true)]
        bool IsSearchAsYouType { get; set; }

        [Option(DefaultValue = false)]
        bool IsForceCenterAlignment { get; set; }

        [Option(DefaultValue = false)]
        bool IsDoubleClickToOpen { get; set; }

        /// <summary>
        /// Close window on execute (RESULTS-022): hide the search window after opening an item.
        /// Defaults to true (existing toolbar behavior); turn off to keep the window open.
        /// </summary>
        [Option(DefaultValue = true)]
        bool IsCloseWindowOnExecute { get; set; }

        [Option(DefaultValue = false)]
        bool IsHideResultOmissions { get; set; }

        [Option(Alias = "ForceWin10Theme", DefaultValue = false)]
        bool ForceWin10Behavior { get; set; }

        [Option(DefaultValue = "")]
        string ThemeOverride { get; set; }

        [Option(DefaultValue = "")]
        string VersionBeforeUpdate { get; set; }

        [Option(DefaultValue = "")]
        string UILanguage { get; set; }

        [Option(DefaultValue = false)]
        bool TaskbarWindowEnabled { get; set; }

        [Option(DefaultValue = "Left")]
        string TaskbarWindowAlignment { get; set; }

        [Option(DefaultValue = false)]
        bool IsForceLegacySdk { get; set; }

        [Option(DefaultValue = "Automatic")]
        string SearchWindowBackground { get; set; }

        [Option(DefaultValue = 218)]
        int SearchWindowBackgroundAlpha { get; set; }

        [Option(DefaultValue = 37)]
        int SearchWindowBackgroundBrightness { get; set; }

        [Option(DefaultValue = true)]
        bool IsTypoTolerantSearchEnabled { get; set; }

        [Option(DefaultValue = 3)]
        int TypoMaxDictionaryEditDistance { get; set; }

        [Option(DefaultValue = 3)]
        int TypoLongWordMaxEditDistance { get; set; }

        [Option(DefaultValue = 9)]
        int TypoLongWordMinLength { get; set; }

        [Option(DefaultValue = false)]
        bool IsFolderSidebarEnabled { get; set; }

        [Option(DefaultValue = false)]
        bool IsBookmarkBarEnabled { get; set; }

        [Option(DefaultValue = false)]
        bool DefaultToWindowMode { get; set; }

        [Option(DefaultValue = "")]
        string ResultColumnOrder { get; set; }

        [Option(DefaultValue = "")]
        string ResultColumnWidths { get; set; }

        [Option(DefaultValue = true)]
        bool IsPathColumnVisible { get; set; }

        [Option(DefaultValue = true)]
        bool IsSizeColumnVisible { get; set; }

        [Option(DefaultValue = true)]
        bool IsDateModifiedColumnVisible { get; set; }

        [Option(DefaultValue = true)]
        bool IsDateCreatedColumnVisible { get; set; }

        [Option(DefaultValue = true)]
        bool IsExtensionColumnVisible { get; set; }

        [Option(DefaultValue = true)]
        bool IsTypeNameColumnVisible { get; set; }

        [Option(DefaultValue = false)]
        bool IsAttributesColumnVisible { get; set; }

        [Option(DefaultValue = false)]
        bool IsDateAccessedColumnVisible { get; set; }

        [Option(DefaultValue = false)]
        bool IsDateRecentlyChangedColumnVisible { get; set; }

        [Option(DefaultValue = false)]
        bool IsDateRunColumnVisible { get; set; }

        [Option(DefaultValue = false)]
        bool IsRunCountColumnVisible { get; set; }

        [Option(DefaultValue = "")]
        string ExpandedWindowPlacement { get; set; }

        [Option(DefaultValue = false)]
        bool IsExpandedWindowMaximized { get; set; }

        [Option(DefaultValue = "")]
        string LastAdvancedSearchFormState { get; set; }

        [Option(DefaultValue = "")]
        string DynamicPropertyColumns { get; set; }

        [Option(DefaultValue = false)]
        bool IsSortMixFilesAndFolders { get; set; }

        // Folders First mode: 0 = when sort ascending, 1 = always, 2 = never,
        // 3 = when sort descending (Everything's own default is 0).
        [Option(DefaultValue = 0)]
        int SortFoldersFirst { get; set; }

        // Window title format (UI-005) in Everything's $variable syntax; see WindowTitleFormat.
        [Option(DefaultValue = "$t$s?{ - $s}")]
        string WindowTitleFormat { get; set; }

        // Tab title format (UI-004) in the same syntax; empty joins search, filter and directory.
        [Option(DefaultValue = "")]
        string TabTitleFormat { get; set; }

        // Size standard (RESULTS-029): 0 = binary 1024 with KB/MB/GB, 1 = IEC KiB/MiB/GiB, 2 = metric 1000 with KB/MB/GB.
        [Option(DefaultValue = 0)]
        int SizeStandard { get; set; }

        // Size format (RESULTS-029): 0 = auto, 1 = bytes, 2 = KB, 3 = MB, 4 = GB, 5 = TB.
        [Option(DefaultValue = 0)]
        int SizeFormat { get; set; }

        // Date and time format (RESULTS-034): a .NET format string; empty uses the system short date and time.
        [Option(DefaultValue = "")]
        string DateFormat { get; set; }

        // Status bar formats (UI-032): nothing selected, one item selected, several items selected.
        [Option(DefaultValue = "$o objects$query-milliseconds:?{ ($query-milliseconds: ms)}")]
        string StatusBarFormat { get; set; }

        [Option(DefaultValue = "")]
        string StatusBarSelectedItemFormat { get; set; }

        [Option(
            DefaultValue = "$selection-count-plain: items selected$total-selection-size:?{, $total-selection-size:}"
        )]
        string StatusBarSelectionFormat { get; set; }

        // Zoom level of the standalone window in percent (UI-007); see ZoomLevel for the steps.
        [Option(DefaultValue = 100)]
        int ZoomPercent { get; set; }

        // UI scale in percent (UI-008): multiplies the zoom, 50 to 500.
        [Option(DefaultValue = 100)]
        int UiScalePercent { get; set; }

        // External file manager command for Open Path (ACTION-016); %1 is the selected item.
        [Option(DefaultValue = "")]
        string ExternalFileManagerCommand { get; set; }
    }

    public enum SearchResultsViewMode
    {
        Details,
        List,
        SmallIcons,
        LargeIcons,
        Thumbnails,
    }

    /// <summary>Reads and writes the named result view while keeping old thumbnail settings usable.</summary>
    public static class ResultViewModeSettings
    {
        public static SearchResultsViewMode GetMode(IToolbarSettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            if (
                Enum.TryParse(settings.ResultViewMode, ignoreCase: true, out SearchResultsViewMode mode)
                && Enum.IsDefined(mode)
            )
                return mode;

            return settings.IsThumbnailsView ? SearchResultsViewMode.Thumbnails : SearchResultsViewMode.Details;
        }

        public static void SetMode(ISettings settings, SearchResultsViewMode mode)
        {
            ArgumentNullException.ThrowIfNull(settings);
            if (!Enum.IsDefined(mode))
                throw new ArgumentOutOfRangeException(nameof(mode));

            settings.ResultViewMode = mode.ToString();
            settings.IsThumbnailsView = mode == SearchResultsViewMode.Thumbnails;
        }
    }
}
