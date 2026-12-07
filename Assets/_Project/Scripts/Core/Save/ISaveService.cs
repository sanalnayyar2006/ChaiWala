namespace ChaiWala.Core.Save
{
    /// <summary>
    /// Persists data per <see cref="SaveKey"/>. Synchronous so it can run inside OnApplicationPause.
    /// </summary>
    public interface ISaveService
    {
        void Save<T>(SaveKey key, T data) where T : class;

        /// <returns>False if nothing readable is stored for the key.</returns>
        bool TryLoad<T>(SaveKey key, out T data) where T : class;

        bool Exists(SaveKey key);

        void Delete(SaveKey key);
    }
}
