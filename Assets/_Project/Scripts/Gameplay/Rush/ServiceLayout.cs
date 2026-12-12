using UnityEngine;

namespace ChaiWala.Gameplay.Rush
{
    /// <summary>World points the chai wala walks between, supplied by the scene.</summary>
    public readonly struct ServiceLayout
    {
        public ServiceLayout(Vector2 start, Vector2 counter, Vector2 stove, Vector2 kettle, Vector2 fryer)
        {
            Start = start;
            Counter = counter;
            Stove = stove;
            Kettle = kettle;
            Fryer = fryer;
        }

        public Vector2 Start { get; }

        /// <summary>Where orders are taken and drinks handed over (in front of the queue).</summary>
        public Vector2 Counter { get; }

        public Vector2 Stove { get; }

        public Vector2 Kettle { get; }

        public Vector2 Fryer { get; }
    }
}
