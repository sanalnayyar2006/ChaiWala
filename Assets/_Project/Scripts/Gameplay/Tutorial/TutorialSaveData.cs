using System.Collections.Generic;
using UnityEngine.Scripting;

namespace ChaiWala.Gameplay.Tutorial
{
    /// <summary>Saved tutorial progress. Members are set by reflection on load, so they are preserved from IL2CPP stripping.</summary>
    [Preserve]
    public sealed class TutorialSaveData
    {
        [Preserve] public bool GuidedDone { get; set; }

        /// <summary><see cref="TutorialTopic"/> values already shown.</summary>
        [Preserve] public List<int> SeenTopics { get; set; } = new();
    }
}
