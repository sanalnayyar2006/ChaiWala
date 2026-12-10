using System;
using System.Collections.Generic;

namespace ChaiWala.Gameplay.Reputation
{
    /// <summary>The stall's star reputation: a rolling average of recent day ratings.</summary>
    public interface IReputationService
    {
        float Stars { get; }

        /// <summary>Rated days in the window, oldest first.</summary>
        IReadOnlyList<float> Days { get; }

        /// <summary>Raised with the new stars after a day is recorded.</summary>
        event Action<float> Changed;

        /// <summary>Adds a finished day's rating; a day with no rated customers (<paramref name="ratedCustomers"/> 0) is skipped.</summary>
        void RecordDay(float rating, int ratedCustomers);
    }
}
