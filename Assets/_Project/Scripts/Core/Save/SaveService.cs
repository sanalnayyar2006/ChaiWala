using System;
using UnityEngine;

namespace ChaiWala.Core.Save
{
    /// <summary>
    /// Wraps payloads in a versioned <see cref="SaveEnvelope{T}"/>. Loading falls back to the backup
    /// copy when the primary is missing or unreadable.
    /// </summary>
    public sealed class SaveService : ISaveService
    {
        public const int CurrentFormatVersion = 1;

        private readonly ISaveStorage _storage;
        private readonly ISaveSerializer _serializer;

        public SaveService(ISaveStorage storage, ISaveSerializer serializer)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
            _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        }

        public void Save<T>(SaveKey key, T data) where T : class
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            var envelope = new SaveEnvelope<T>
            {
                FormatVersion = CurrentFormatVersion,
                SavedAtUtc = DateTime.UtcNow,
                Payload = data,
            };
            _storage.Write(key, _serializer.Serialize(envelope));
        }

        public bool TryLoad<T>(SaveKey key, out T data) where T : class
        {
            if (_storage.TryReadPrimary(key, out var primary) && TryDecode(key, primary, out data))
            {
                return true;
            }

            if (_storage.TryReadBackup(key, out var backup) && TryDecode(key, backup, out data))
            {
                Debug.LogWarning($"Save '{key}': primary copy missing or unreadable, loaded backup.");
                return true;
            }

            data = null;
            return false;
        }

        public bool Exists(SaveKey key)
        {
            return _storage.Exists(key);
        }

        public void Delete(SaveKey key)
        {
            _storage.Delete(key);
        }

        private bool TryDecode<T>(SaveKey key, string text, out T data) where T : class
        {
            try
            {
                var envelope = _serializer.Deserialize<SaveEnvelope<T>>(text);
                data = envelope?.Payload;
            }
            catch (SaveFormatException exception)
            {
                Debug.LogWarning($"Save '{key}': {exception.Message} {exception.InnerException?.Message}");
                data = null;
            }

            return data != null;
        }
    }
}
