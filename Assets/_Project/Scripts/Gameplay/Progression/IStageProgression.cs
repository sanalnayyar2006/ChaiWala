using System;

namespace ChaiWala.Gameplay.Progression
{
    /// <summary>The stall's current stage and moving up to the next one.</summary>
    public interface IStageProgression
    {
        StageDefinition Current { get; }

        /// <summary>Raised with the new stage after a successful <see cref="TryAdvance"/>.</summary>
        event Action<StageDefinition> Advanced;

        /// <summary>Compares the next stage's reputation and coin requirements with the player's.</summary>
        StageAdvanceCheck Check();

        /// <summary>Spends the next stage's coins and moves up to it.</summary>
        /// <returns>False, changing nothing, if <see cref="Check"/> does not allow advancing.</returns>
        bool TryAdvance();
    }
}
