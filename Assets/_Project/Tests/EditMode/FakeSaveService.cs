using System.Collections.Generic;
using ChaiWala.Core.Save;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>In-memory save service that still goes through JSON, so saved types must really serialize.</summary>
    public sealed class FakeSaveService : ISaveService
    {
        private readonly JsonSaveSerializer _serializer = new();

        public Dictionary<string, string> Files { get; } = new();

        public void Save<T>(SaveKey key, T data) where T : class => Files[key.Value] = _serializer.Serialize(data);

        public bool TryLoad<T>(SaveKey key, out T data) where T : class
        {
            data = null;
            if (!Files.TryGetValue(key.Value, out var text))
            {
                return false;
            }

            data = _serializer.Deserialize<T>(text);
            return data != null;
        }

        public bool Exists(SaveKey key) => Files.ContainsKey(key.Value);

        public void Delete(SaveKey key) => Files.Remove(key.Value);
    }
}
