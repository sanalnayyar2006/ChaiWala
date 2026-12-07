using System;
using System.IO;
using System.Text;

namespace ChaiWala.Core.Save
{
    /// <summary>
    /// Stores each key as &lt;root&gt;/&lt;key&gt;.json. A write goes to a temp file first, then
    /// primary → backup and temp → primary, so a crash at any point leaves a readable primary or backup.
    /// </summary>
    public sealed class FileSaveStorage : ISaveStorage
    {
        private const string PrimaryExtension = ".json";
        private const string BackupExtension = ".json.bak";
        private const string TempExtension = ".json.tmp";

        private static readonly Encoding FileEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        private readonly string _rootDirectory;

        public FileSaveStorage(string rootDirectory)
        {
            if (string.IsNullOrWhiteSpace(rootDirectory))
            {
                throw new ArgumentException("Save root directory is required.", nameof(rootDirectory));
            }

            _rootDirectory = rootDirectory;
        }

        public void Write(SaveKey key, string contents)
        {
            if (contents == null)
            {
                throw new ArgumentNullException(nameof(contents));
            }

            Directory.CreateDirectory(_rootDirectory);
            var primary = PathFor(key, PrimaryExtension);
            var backup = PathFor(key, BackupExtension);
            var temp = PathFor(key, TempExtension);

            WriteDurably(temp, contents);

            if (File.Exists(primary))
            {
                File.Delete(backup);
                File.Move(primary, backup);
            }

            File.Move(temp, primary);
        }

        public bool TryReadPrimary(SaveKey key, out string contents)
        {
            return TryRead(PathFor(key, PrimaryExtension), out contents);
        }

        public bool TryReadBackup(SaveKey key, out string contents)
        {
            return TryRead(PathFor(key, BackupExtension), out contents);
        }

        public bool Exists(SaveKey key)
        {
            return File.Exists(PathFor(key, PrimaryExtension)) || File.Exists(PathFor(key, BackupExtension));
        }

        public void Delete(SaveKey key)
        {
            File.Delete(PathFor(key, PrimaryExtension));
            File.Delete(PathFor(key, BackupExtension));
            File.Delete(PathFor(key, TempExtension));
        }

        private string PathFor(SaveKey key, string extension)
        {
            if (!key.IsValid)
            {
                throw new ArgumentException("Save key is uninitialized.", nameof(key));
            }

            return Path.Combine(_rootDirectory, key.Value + extension);
        }

        private static void WriteDurably(string path, string contents)
        {
            var bytes = FileEncoding.GetBytes(contents);
            using var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
            stream.Write(bytes, 0, bytes.Length);
            stream.Flush(flushToDisk: true);
        }

        private static bool TryRead(string path, out string contents)
        {
            if (!File.Exists(path))
            {
                contents = null;
                return false;
            }

            contents = File.ReadAllText(path, FileEncoding);
            return true;
        }
    }
}
