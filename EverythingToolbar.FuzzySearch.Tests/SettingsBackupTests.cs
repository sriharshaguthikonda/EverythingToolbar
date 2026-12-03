using System;
using System.IO;
using System.IO.Compression;
using EverythingToolbar.Core.Data;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Settings and data backup (SETTINGS-028): one archive with settings.ini and the store files,
    /// a restore that writes back only those known files, and refusal of an archive without a
    /// valid settings.ini.
    /// </summary>
    public sealed class SettingsBackupTests : IDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), "etb-backup-" + Guid.NewGuid().ToString("N"));

        public SettingsBackupTests()
        {
            Directory.CreateDirectory(_root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(_root, recursive: true);
            }
            catch (IOException)
            {
                // Temp cleanup is best-effort.
            }
        }

        private string ConfigDir() => Path.Combine(_root, "config");

        private string ZipPath() => Path.Combine(_root, "backup.zip");

        private void WriteConfig(string fileName, string content)
        {
            Directory.CreateDirectory(ConfigDir());
            File.WriteAllText(Path.Combine(ConfigDir(), fileName), content);
        }

        [Fact]
        public void CreateArchivesSettingsAndStoresAndNothingElse()
        {
            WriteConfig("settings.ini", "IsMatchCase=False\n");
            WriteConfig("bookmarks.json", "[]");
            WriteConfig("notes.txt", "not ours");

            var included = SettingsBackup.Create(ConfigDir(), ZipPath());

            Assert.Equal(new[] { "settings.ini", "bookmarks.json" }, included);
            using var zip = ZipFile.OpenRead(ZipPath());
            Assert.Equal(2, zip.Entries.Count);
        }

        [Fact]
        public void CreateReplacesAnOlderArchive()
        {
            WriteConfig("settings.ini", "IsMatchCase=False\n");
            SettingsBackup.Create(ConfigDir(), ZipPath());
            WriteConfig("tabs.json", "{}");

            var included = SettingsBackup.Create(ConfigDir(), ZipPath());

            Assert.Equal(new[] { "settings.ini", "tabs.json" }, included);
            Assert.Equal(2, SettingsBackup.ListEntries(ZipPath()).Count);
        }

        [Fact]
        public void RestoreWritesBackTheKnownFilesOnly()
        {
            WriteConfig("settings.ini", "IsMatchCase=False\n");
            WriteConfig("bookmarks.json", "[1,2]");
            SettingsBackup.Create(ConfigDir(), ZipPath());

            using (var zip = ZipFile.Open(ZipPath(), ZipArchiveMode.Update))
            {
                zip.CreateEntry("evil.dll");
                zip.CreateEntry("../escape.json");
            }

            var target = Path.Combine(_root, "target");
            var result = SettingsBackup.Restore(ZipPath(), target);

            Assert.Equal(new[] { "settings.ini", "bookmarks.json" }, result.Restored);
            Assert.Equal(new[] { "tabs.json", "sessions.json", "aliases.json" }, result.Missing);
            Assert.Equal("[1,2]", File.ReadAllText(Path.Combine(target, "bookmarks.json")));
            Assert.Equal(2, Directory.GetFiles(target).Length);
        }

        [Fact]
        public void RestoreRefusesAnArchiveWithoutSettings()
        {
            WriteConfig("bookmarks.json", "[]");
            SettingsBackup.Create(ConfigDir(), ZipPath());

            Assert.False(SettingsBackup.HasValidSettings(ZipPath()));
            Assert.Throws<InvalidDataException>(() => SettingsBackup.Restore(ZipPath(), Path.Combine(_root, "target")));
            Assert.False(Directory.Exists(Path.Combine(_root, "target")));
        }

        [Fact]
        public void RestoreRefusesAJunkSettingsIni()
        {
            using (var zip = ZipFile.Open(ZipPath(), ZipArchiveMode.Create))
            using (var writer = new StreamWriter(zip.CreateEntry("settings.ini").Open()))
                writer.Write("# comments only\n");

            Assert.False(SettingsBackup.HasValidSettings(ZipPath()));
            Assert.Throws<InvalidDataException>(() => SettingsBackup.Restore(ZipPath(), Path.Combine(_root, "target")));
        }

        [Fact]
        public void HasValidSettingsAcceptsARealBackup()
        {
            WriteConfig("settings.ini", "IsMatchCase=False\n");
            SettingsBackup.Create(ConfigDir(), ZipPath());

            Assert.True(SettingsBackup.HasValidSettings(ZipPath()));
            Assert.Equal(new[] { "settings.ini" }, SettingsBackup.ListEntries(ZipPath()));
        }

        [Fact]
        public void CorruptArchiveIsNotValid()
        {
            File.WriteAllText(ZipPath(), "this is not a zip");

            Assert.False(SettingsBackup.HasValidSettings(ZipPath()));
        }
    }
}
