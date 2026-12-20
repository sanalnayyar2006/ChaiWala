namespace ChaiWala.Gameplay.Tutorial
{
    /// <summary>A one-time info card. Saved as numbers: append new topics, never reorder.</summary>
    public enum TutorialTopic
    {
        /// <summary>Brewing ahead and storing cups in the kettle.</summary>
        Kettle = 0,

        Upgrades = 1,

        Reputation = 2,

        /// <summary>The next stage can be reached.</summary>
        StageAdvance = 3,

        /// <summary>Customers can order snacks, cooked in the fryer.</summary>
        Snacks = 4,

        /// <summary>A helper can be hired.</summary>
        Helper = 5,
    }
}
