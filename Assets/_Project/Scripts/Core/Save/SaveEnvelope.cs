using System;
using UnityEngine.Scripting;

namespace ChaiWala.Core.Save
{
    /// <summary>On-disk wrapper around every saved payload.</summary>
    /// <remarks>Members are set by reflection during deserialization, so they are preserved from IL2CPP stripping.</remarks>
    [Preserve]
    internal sealed class SaveEnvelope<T>
    {
        /// <summary>Envelope layout version, used to migrate saves when this layout changes.</summary>
        [Preserve] public int FormatVersion { get; set; }

        [Preserve] public DateTime SavedAtUtc { get; set; }

        [Preserve] public T Payload { get; set; }
    }
}
