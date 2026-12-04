using System;
using EverythingToolbar.App.Helpers;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Platform;
using EverythingToolbar.Core.Search;
using NLog;

namespace EverythingToolbar.App.Search
{
    public sealed class SearchResultActions(
        IEverythingClient everything,
        IClipboard clipboard,
        IShellDialogs shellDialogs,
        INotifier notifier,
        IFileLauncher fileLauncher,
        IFilePreviewer previewer,
        SearchState searchState,
        ISettings settings,
        EverythingSearchLauncher launcher
    )
    {
        private static readonly ILogger Logger = ToolbarLogger.GetLogger<SearchResultActions>();

        public void Open(SearchResult r)
        {
            try
            {
                fileLauncher.Open(r.FullPathAndFileName, r.Path);
                everything.IncrementRunCount(r.FullPathAndFileName);
            }
            catch (Exception e)
            {
                Logger.Error(e, "Failed to open search result.");
                notifier.ShowError("MessageBoxFailedToOpen", e.Message);
            }
        }

        public void RunAsAdmin(SearchResult r)
        {
            try
            {
                fileLauncher.OpenAsAdmin(r.FullPathAndFileName);
                everything.IncrementRunCount(r.FullPathAndFileName);
            }
            catch (OperationCanceledException)
            {
                // The user dismissed the UAC elevation prompt; nothing to run and nothing to report.
            }
            catch (Exception e)
            {
                Logger.Error(e, "Failed to open search result.");
                notifier.ShowError("MessageBoxFailedToOpen", e.Message);
            }
        }

        /// <summary>
        /// Runs a shell verb on the item (ACTION-027): "play" or "print". The run count is not
        /// touched — only opening an item counts as a run.
        /// </summary>
        public void RunVerb(SearchResult r, string verb)
        {
            try
            {
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo(r.FullPathAndFileName)
                    {
                        Verb = verb,
                        UseShellExecute = true,
                    }
                );
            }
            catch (Exception e)
            {
                Logger.Error(e, "Failed to run the shell verb {0}.", verb);
                notifier.ShowError("MessageBoxFailedToOpen", e.Message);
            }
        }

        /// <summary>
        /// Opens the containing folder with the item selected in the configured external file
        /// manager, or in Explorer when no command is set (ACTION-016).
        /// </summary>
        public void OpenPath(SearchResult r)
        {
            try
            {
                if (
                    ExternalFileManagerCommand.Build(settings.ExternalFileManagerCommand, r.FullPathAndFileName) is
                    { } command
                )
                {
                    var startInfo = new System.Diagnostics.ProcessStartInfo(command.FileName, command.Arguments)
                    {
                        UseShellExecute = true,
                    };
                    _ = System.Diagnostics.Process.Start(startInfo);
                }
                else
                {
                    shellDialogs.OpenParentFolderAndSelect(r.FullPathAndFileName);
                }

                everything.IncrementRunCount(r.FullPathAndFileName);
            }
            catch (Exception e)
            {
                Logger.Error(e, "Failed to open path.");
                notifier.ShowError("MessageBoxFailedToOpenPath", e.Message);
            }
        }

        public void OpenWith(SearchResult r)
        {
            try
            {
                shellDialogs.OpenWith(r.FullPathAndFileName);
            }
            catch (Exception e)
            {
                Logger.Error(e, "Failed to open dialog.");
                notifier.ShowError("MessageBoxFailedToOpenDialog", e.Message);
            }
        }

        public void CopyToClipboard(SearchResult r)
        {
            try
            {
                clipboard.SetFileDropList(new[] { r.FullPathAndFileName });
            }
            catch (Exception e)
            {
                Logger.Error(e, "Failed to copy file.");
                notifier.ShowError("MessageBoxFailedToCopyFile", e.Message);
            }
        }

        public void CopyPathToClipboard(SearchResult r)
        {
            try
            {
                clipboard.SetText(r.FullPathAndFileName);
            }
            catch (Exception e)
            {
                Logger.Error(e, "Failed to copy path.");
                notifier.ShowError("MessageBoxFailedToCopyPath", e.Message);
            }
        }

        public void CopyFileNameToClipboard(SearchResult r)
        {
            try
            {
                clipboard.SetText(r.FileName);
            }
            catch (Exception e)
            {
                Logger.Error(e, "Failed to copy file name.");
                notifier.ShowError("MessageBoxFailedToCopyFileName", e.Message);
            }
        }

        public void ShowProperties(SearchResult r)
        {
            shellDialogs.ShowFileProperties(r.FullPathAndFileName);
        }

        public void ShowWindowsContextMenu(SearchResult r)
        {
            shellDialogs.ShowWindowsContextMenu(r.FullPathAndFileName);
        }

        public void ShowInEverything(SearchResult r)
        {
            launcher.OpenSearchInEverything(searchState, filenameToHighlight: r.FullPathAndFileName);
        }

        public void Preview(SearchResult r)
        {
            previewer.PreviewInQuickLook(r.FullPathAndFileName);
            previewer.PreviewInSeer(r.FullPathAndFileName);
        }
    }
}
