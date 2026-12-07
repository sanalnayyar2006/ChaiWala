using System;
using Newtonsoft.Json;

namespace ChaiWala.Core.Save
{
    public sealed class JsonSaveSerializer : ISaveSerializer
    {
        private static readonly JsonSerializerSettings Settings = new()
        {
            // Never instantiate types named inside the file.
            TypeNameHandling = TypeNameHandling.None,
            // Older builds can read saves that contain fields added later.
            MissingMemberHandling = MissingMemberHandling.Ignore,
            DateTimeZoneHandling = DateTimeZoneHandling.Utc,
            Formatting = Formatting.None,
        };

        public string Serialize<T>(T value)
        {
            return JsonConvert.SerializeObject(value, Settings);
        }

        public T Deserialize<T>(string text)
        {
            try
            {
                return JsonConvert.DeserializeObject<T>(text, Settings);
            }
            catch (Exception exception) when (exception is JsonException or ArgumentException)
            {
                throw new SaveFormatException($"Could not read {typeof(T).Name} from save data.", exception);
            }
        }
    }
}
