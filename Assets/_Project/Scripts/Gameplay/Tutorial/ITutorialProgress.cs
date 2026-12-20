namespace ChaiWala.Gameplay.Tutorial
{
    /// <summary>What the tutorial has already taught this player.</summary>
    public interface ITutorialProgress
    {
        /// <summary>The guided first-day steps are finished or skipped.</summary>
        bool GuidedDone { get; }

        bool HasSeen(TutorialTopic topic);

        void FinishGuided();

        void MarkSeen(TutorialTopic topic);
    }
}
