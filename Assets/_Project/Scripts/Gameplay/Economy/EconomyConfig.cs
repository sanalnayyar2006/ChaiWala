using System.Collections.Generic;
using UnityEngine;

namespace ChaiWala.Gameplay.Economy
{
    /// <summary>Global economy numbers. Values come from the GDD unless noted.</summary>
    [CreateAssetMenu(fileName = "EconomyConfig", menuName = "ChaiWala/Gameplay/Economy Config")]
    public sealed class EconomyConfig : ScriptableObject
    {
        [SerializeField, Min(0), Tooltip("Coins a new player starts with (GDD: Rs.200).")]
        private long _startingCoins = 200;
        [SerializeField, Min(0), Tooltip("Idle base rate before reputation and staff multipliers.")]
        private long _idleBaseCoinsPerHour;
        [SerializeField, Min(0.01f), Tooltip("Idle earnings stop accumulating after this many hours (GDD: 8).")]
        private float _idleCapHours = 8f;

        public long StartingCoins => _startingCoins;

        public long IdleBaseCoinsPerHour => _idleBaseCoinsPerHour;

        public float IdleCapHours => _idleCapHours;

        public void CollectErrors(ICollection<string> errors)
        {
            if (_startingCoins < 0)
            {
                errors.Add($"starting coins cannot be negative (is {_startingCoins}).");
            }

            if (_idleBaseCoinsPerHour < 0)
            {
                errors.Add($"idle base rate cannot be negative (is {_idleBaseCoinsPerHour}).");
            }

            if (!(_idleCapHours > 0f))
            {
                errors.Add($"idle cap must be above 0 hours (is {_idleCapHours}).");
            }
        }
    }
}
