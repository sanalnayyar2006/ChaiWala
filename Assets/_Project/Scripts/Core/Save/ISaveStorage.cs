namespace ChaiWala.Core.Save
{
    /// <summary>
    /// Raw text persistence with a primary copy and one backup (the previous successful write).
    /// </summary>
    public interface ISaveStorage
    {
        /// <summary>Replaces the primary copy; the old primary becomes the backup.</summary>
        void Write(SaveKey key, string contents);

        bool TryReadPrimary(SaveKey key, out string contents);

        bool TryReadBackup(SaveKey key, out string contents);

        /// <returns>True if a primary or backup copy exists.</returns>
        bool Exists(SaveKey key);

        void Delete(SaveKey key);
    }
}
