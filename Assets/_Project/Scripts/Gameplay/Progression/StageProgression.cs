using System;
using System.Collections.Generic;
using System.Linq;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Reputation;

namespace ChaiWala.Gameplay.Progression
{
    /// <summary>
    /// Moves the stall up the stages in number order. A stage needs the reputation it requires and
    /// its coins, which are spent on moving up. Starts at the first stage until progress is restored.
    /// </summary>
    public sealed class StageProgression : IStageProgression
    {
        /// <summary>Reputation is compared at the one decimal the player sees, so "3.5 stars" always meets a 3.5 requirement.</summary>
        private const int ReputationDecimals = 1;

        private readonly IReadOnlyList<StageDefinition> _stages;
        private readonly ICoinWallet _wallet;
        private readonly IReputationService _reputation;

        public StageProgression(IContentDatabase content, ICoinWallet wallet, IReputationService reputation)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _reputation = reputation ?? throw new ArgumentNullException(nameof(reputation));
            _stages = content.GetAll<StageDefinition>().OrderBy(stage => stage.Number).ToList();
            if (_stages.Count == 0)
            {
                throw new InvalidOperationException("Content has no stages.");
            }

            Current = _stages[0];
        }

        public StageDefinition Current { get; private set; }

        public event Action<StageDefinition> Advanced;

        public StageAdvanceCheck Check()
        {
            var next = _stages.FirstOrDefault(stage => stage.Number > Current.Number);
            if (next == null)
            {
                return new StageAdvanceCheck(null, false, false);
            }

            var stars = MathF.Round(_reputation.Stars, ReputationDecimals, MidpointRounding.AwayFromZero);
            return new StageAdvanceCheck(next, stars >= next.RequiredReputation, _wallet.Balance >= next.RequiredCoins);
        }

        public bool TryAdvance()
        {
            var check = Check();
            if (!check.CanAdvance || !_wallet.TrySpend(check.Next.RequiredCoins))
            {
                return false;
            }

            Current = check.Next;
            Advanced?.Invoke(Current);
            return true;
        }

        /// <summary>Sets the saved stage without spending or raising <see cref="Advanced"/>.</summary>
        internal void Restore(StageDefinition stage)
        {
            Current = stage != null ? stage : throw new ArgumentNullException(nameof(stage));
        }
    }
}
