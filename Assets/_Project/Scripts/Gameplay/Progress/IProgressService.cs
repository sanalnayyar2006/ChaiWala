using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Rush.Snapshots;

namespace ChaiWala.Gameplay.Progress
{
    /// <summary>Saves and restores the player's coins, day, stage, equipment, reputation and any rush in progress.</summary>
    public interface IProgressService
    {
        StageDefinition Stage { get; }

        /// <summary>The saved rush to resume, handed out once; null if there is none.</summary>
        RushSnapshot TakePendingRush();

        /// <summary>Writes coins, equipment, reputation, the clock's day and time, the stage and <paramref name="rush"/> (null between days).</summary>
        void Save(RushSnapshot rush);
    }
}
