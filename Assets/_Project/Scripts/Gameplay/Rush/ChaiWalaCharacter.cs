using System;
using UnityEngine;

namespace ChaiWala.Gameplay.Rush
{
    /// <summary>The player character's position, walking at a constant speed toward a target.</summary>
    public sealed class ChaiWalaCharacter
    {
        private readonly float _speed;

        public ChaiWalaCharacter(Vector2 start, float speed)
        {
            if (!(speed > 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(speed), speed, "Speed must be above 0.");
            }

            Position = start;
            Target = start;
            _speed = speed;
        }

        public Vector2 Position { get; private set; }

        public Vector2 Target { get; private set; }

        public bool IsWalking { get; private set; }

        internal void Restore(Vector2 position, Vector2 target, bool isWalking)
        {
            Position = position;
            Target = isWalking ? target : position;
            IsWalking = isWalking;
        }

        internal void WalkTo(Vector2 target)
        {
            Target = target;
            IsWalking = true;
        }

        /// <returns>True on the tick the chai wala arrives.</returns>
        internal bool Tick(float deltaSeconds)
        {
            if (!IsWalking || deltaSeconds <= 0f)
            {
                return false;
            }

            Position = Vector2.MoveTowards(Position, Target, _speed * deltaSeconds);
            if (Position != Target)
            {
                return false;
            }

            IsWalking = false;
            return true;
        }
    }
}
