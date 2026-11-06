using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using EverythingToolbar.App.Data;
using EverythingToolbar.App.Helpers;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Platform;
using NLog;

namespace EverythingToolbar.App.Services
{
    public sealed class CustomActionService
    {
        private static readonly ILogger Logger = ToolbarLogger.GetLogger<CustomActionService>();
        private readonly ISettings _settings;
        private readonly INotifier _notifier;
        private readonly IFileLauncher _fileLauncher;
        private readonly string _customActionsPath;

        public CustomActionService(
            ISettings settings,
            INotifier notifier,
            IFileLauncher fileLauncher,
            string customActionsPath
        )
        {
            _settings = settings;
            _notifier = notifier;
            _fileLauncher = fileLauncher;
            _customActionsPath = customActionsPath;
        }

        public List<Rule> Load()
        {
            if (!File.Exists(_customActionsPath))
                return [];

            try
            {
                var serializer = new XmlSerializer(typeof(List<Rule>));
                using var reader = XmlReader.Create(_customActionsPath);
                return serializer.Deserialize(reader) as List<Rule> ?? [];
            }
            catch
            {
                return [];
            }
        }

        public void Save(List<Rule> rules)
        {
            if (Path.GetDirectoryName(_customActionsPath) is { } parent)
                Directory.CreateDirectory(parent);

            var serializer = new XmlSerializer(typeof(List<Rule>));
            using var writer = XmlWriter.Create(_customActionsPath);
            serializer.Serialize(writer, rules);
        }

        public bool TryRun(SearchResult? searchResult, string command = "")
        {
            if (searchResult == null)
                return false;

            if (_settings.IsAutoApplyCustomActions && string.IsNullOrEmpty(command))
            {
                foreach (var r in Load())
                {
                    var regexCond = r.IsExpressionMatch(searchResult.FullPathAndFileName);
                    var typeCond =
                        searchResult.IsFile && r.Type != FileType.Folder
                        || !searchResult.IsFile && r.Type != FileType.File;
                    if (regexCond && typeCond)
                    {
                        command = r.Command;
                        break; // First matching rule wins
                    }
                }
            }

            if (!string.IsNullOrEmpty(command))
            {
                command = command.Replace("%file%", "\"" + searchResult.FullPathAndFileName + "\"");
                command = command.Replace("%filename%", "\"" + searchResult.FileName + "\"");
                command = command.Replace("%path%", "\"" + searchResult.Path + "\"");
                try
                {
                    _fileLauncher.RunCommand(command, searchResult.Path);
                    return true;
                }
                catch (Win32Exception e)
                {
                    Logger.Error(e, "Failed to run custom action command.");
                    _notifier.ShowError("MessageBoxFailedToRunCommand", command);
                }
            }

            return false;
        }
    }
}
