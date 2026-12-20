using System;
using System.Collections.Generic;
using System.Linq;

namespace ChaiWala.Gameplay.Tutorial
{
    public sealed class TutorialProgress : ITutorialProgress
    {
        private readonly HashSet<TutorialTopic> _seen = new();

        public bool GuidedDone { get; private set; }

        public bool HasSeen(TutorialTopic topic) => _seen.Contains(topic);

        public void FinishGuided() => GuidedDone = true;

        public void MarkSeen(TutorialTopic topic) => _seen.Add(topic);

        /// <summary>Applies saved progress; unknown topic numbers are ignored.</summary>
        public void Restore(TutorialSaveData saved)
        {
            if (saved == null)
            {
                return;
            }

            GuidedDone = saved.GuidedDone;
            _seen.Clear();
            foreach (var value in saved.SeenTopics ?? new List<int>())
            {
                if (Enum.IsDefined(typeof(TutorialTopic), value))
                {
                    _seen.Add((TutorialTopic)value);
                }
            }
        }

        public TutorialSaveData Capture()
        {
            return new TutorialSaveData { GuidedDone = GuidedDone, SeenTopics = _seen.Select(topic => (int)topic).OrderBy(value => value).ToList() };
        }
    }
}
