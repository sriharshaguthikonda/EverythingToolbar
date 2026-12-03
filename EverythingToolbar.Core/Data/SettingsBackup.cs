using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace EverythingToolbar.Core.Data
{
    /// <summary>What a restore wrote back and which backup files the archive lacked.</summary>
    public sealed record BackupRestoreResult(IReadOnlyList<string> Restored, IReadOnlyList<string> Missing);

    /// <summary>
    /// Settings and data backup (SETTINGS-028): one zip holding the toolbar's settings.ini and the
    /// store files kept next to it in the config directory. A restore writes back only the known
    /// file names, and only when the archive's settings.ini passes the import check, so a corrupt
    /// or foreign archive cannot scatter files. Files missing on either side are skipped, never
    /// invented.
    /// </summary>
    public static class SettingsBackup
    {
        public const string SettingsFileName = "settings.ini";

        /// <summary>Largest file accepted from an archive; the store files are a few kilobytes.</summary>
        public const long MaximumEntryBytes = 16L * 1024 * 1024;

        /// <summary>The store files kept next to settings.ini, in archive order.</summary>
        public static readonly string[] StoreFileNames =
        {
            "bookmarks.json",
            "tabs.json",
            "sessions.json",
            "aliases.json",
        };

        /// <summary>Every file the backup covers: settings.ini first, then the store files.</summary>
        public static IEnumerable<string> AllFileNames()
        {
            yield return SettingsFileName;
            foreach (var storeFile in StoreFileNames)
                yield return storeFile;
        }

        /// <summary>
        /// Writes the archive with every backup file present in <paramref name="configDirectory"/>
        /// and returns their names. The archive is built as a temporary file and moved into place,
        /// so an interrupted backup never leaves a half-written zip at the destination.
        /// </summary>
        public static IReadOnlyList<string> Create(string configDirectory, string destinationZipPath)
        {
            ArgumentException.ThrowIfNullOrEmpty(configDirectory);
            ArgumentException.ThrowIfNullOrEmpty(destinationZipPath);

            var included = new List<string>();
            var temporaryPath = TemporaryPathFor(destinationZipPath);
            try
            {
                using (var zip = ZipFile.Open(temporaryPath, ZipArchiveMode.Create))
                {
                    foreach (var fileName in AllFileNames())
                    {
                        var sourcePath = Path.Combine(configDirectory, fileName);
                        if (!File.Exists(sourcePath))
                            continue;

                        zip.CreateEntryFromFile(sourcePath, fileName, CompressionLevel.Optimal);
                        included.Add(fileName);
                    }
                }

                File.Move(temporaryPath, destinationZipPath, overwrite: true);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }

            return included;
        }

        /// <summary>The backup files present in the archive, in the documented order.</summary>
        public static IReadOnlyList<string> ListEntries(string zipPath)
        {
            ArgumentException.ThrowIfNullOrEmpty(zipPath);

            using var zip = OpenRead(zipPath);
            var present = new List<string>();
            foreach (var fileName in AllFileNames())
            {
                if (zip.GetEntry(fileName) != null)
                    present.Add(fileName);
            }

            return present;
        }

        /// <summary>True when the archive is readable and holds a settings.ini that passes the import check.</summary>
        public static bool HasValidSettings(string zipPath)
        {
            ArgumentException.ThrowIfNullOrEmpty(zipPath);

            try
            {
                using var zip = OpenRead(zipPath);
                return zip.GetEntry(SettingsFileName) is { } entry
                    && SettingsIniValidator.IsValidImportContent(ReadEntryText(entry));
            }
            catch (InvalidDataException)
            {
                return false;
            }
        }

        /// <summary>
        /// Writes the archive's backup files over the ones in <paramref name="configDirectory"/>.
        /// Refuses an archive without a valid settings.ini. Each file is written as a temporary
        /// file and moved into place, so a failure cannot leave a half-written store file.
        /// </summary>
        public static BackupRestoreResult Restore(string zipPath, string configDirectory)
        {
            ArgumentException.ThrowIfNullOrEmpty(zipPath);
            ArgumentException.ThrowIfNullOrEmpty(configDirectory);

            using var zip = OpenRead(zipPath);
            if (zip.GetEntry(SettingsFileName) is not { } settingsEntry)
                throw new InvalidDataException("The archive has no settings.ini.");

            if (!SettingsIniValidator.IsValidImportContent(ReadEntryText(settingsEntry)))
                throw new InvalidDataException("The archive's settings.ini is not a valid settings file.");

            Directory.CreateDirectory(configDirectory);

            var restored = new List<string>();
            var missing = new List<string>();
            foreach (var fileName in AllFileNames())
            {
                if (zip.GetEntry(fileName) is not { } entry)
                {
                    missing.Add(fileName);
                    continue;
                }

                var bytes = ReadEntryBytes(entry);
                var targetPath = Path.Combine(configDirectory, fileName);
                var temporaryPath = TemporaryPathFor(targetPath);
                try
                {
                    File.WriteAllBytes(temporaryPath, bytes);
                    File.Move(temporaryPath, targetPath, overwrite: true);
                }
                finally
                {
                    if (File.Exists(temporaryPath))
                        File.Delete(temporaryPath);
                }

                restored.Add(fileName);
            }

            return new BackupRestoreResult(restored, missing);
        }

        private static ZipArchive OpenRead(string zipPath)
        {
            if (!File.Exists(zipPath))
                throw new FileNotFoundException("The backup archive was not found.", zipPath);

            return ZipFile.Open(zipPath, ZipArchiveMode.Read);
        }

        private static string TemporaryPathFor(string path) => path + "." + Guid.NewGuid().ToString("N") + ".tmp";

        private static byte[] ReadEntryBytes(ZipArchiveEntry entry)
        {
            using var output = new MemoryStream();
            using var input = entry.Open();
            var buffer = new byte[81920];
            int read;
            while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                if (output.Length + read > MaximumEntryBytes)
                    throw new InvalidDataException(
                        $"The archive entry {entry.FullName} is larger than {MaximumEntryBytes} bytes."
                    );

                output.Write(buffer, 0, read);
            }

            return output.ToArray();
        }

        private static string ReadEntryText(ZipArchiveEntry entry) =>
            System.Text.Encoding.UTF8.GetString(ReadEntryBytes(entry));
    }
}
