using System.Collections.Generic;
using UnityEngine;

namespace ChaiWala.Gameplay.Rush
{
    /// <summary>Tuning for a rush: arrivals, queue size, kettle size and the chai wala's walking speed.</summary>
    [CreateAssetMenu(fileName = "RushConfig", menuName = "ChaiWala/Gameplay/Rush Config")]
    public sealed class RushConfig : ScriptableObject
    {
        [SerializeField, Min(1), Tooltip("Customers who arrive during one rush.")] private int _customersPerRush = 12;
        [SerializeField, Min(0f), Tooltip("Shortest gap between arrivals, in seconds.")] private float _minArrivalGapSeconds = 6f;
        [SerializeField, Min(0f), Tooltip("Longest gap between arrivals, in seconds.")] private float _maxArrivalGapSeconds = 14f;
        [SerializeField, Min(1), Tooltip("Customers who can wait in line; arrivals beyond this walk away.")] private int _queueCapacity = 3;
        [SerializeField, Min(0.01f), Tooltip("Chai wala walking speed, in world units per second.")] private float _walkSpeed = 6f;
        [SerializeField, Min(1), Tooltip("Cups the kettle holds before kettle upgrades.")] private int _kettleCapacity = 1;

        [SerializeField, Min(0.01f), Tooltip("Seconds a helper needs to take an order at order speed 1.")] private float _helperOrderSeconds = 1.5f;

        [SerializeField, Range(0f, 1f), Tooltip("A customer tips only if this much patience (0-1) was left when the order was taken.")] private float _tipMinPatience = 0.5f;

        public float TipMinPatience => _tipMinPatience;

        public float HelperOrderSeconds => _helperOrderSeconds;

        public int CustomersPerRush => _customersPerRush;

        public float MinArrivalGapSeconds => _minArrivalGapSeconds;

        public float MaxArrivalGapSeconds => _maxArrivalGapSeconds;

        public int QueueCapacity => _queueCapacity;

        public float WalkSpeed => _walkSpeed;

        public int KettleCapacity => _kettleCapacity;

        public void CollectErrors(ICollection<string> errors)
        {
            if (_customersPerRush < 1)
            {
                errors.Add($"customers per rush must be 1 or more (is {_customersPerRush}).");
            }

            if (!(_minArrivalGapSeconds >= 0f) || !(_maxArrivalGapSeconds >= _minArrivalGapSeconds))
            {
                errors.Add($"arrival gaps must satisfy 0 <= min <= max (are {_minArrivalGapSeconds} and {_maxArrivalGapSeconds}).");
            }

            if (_queueCapacity < 1)
            {
                errors.Add($"queue capacity must be 1 or more (is {_queueCapacity}).");
            }

            if (_kettleCapacity < 1)
            {
                errors.Add($"kettle capacity must be 1 or more (is {_kettleCapacity}).");
            }

            if (!(_helperOrderSeconds > 0f) || float.IsInfinity(_helperOrderSeconds))
            {
                errors.Add($"helper order time must be above 0 (is {_helperOrderSeconds}).");
            }

            if (!(_walkSpeed > 0f) || float.IsInfinity(_walkSpeed))
            {
                errors.Add($"walk speed must be above 0 (is {_walkSpeed}).");
            }
        }
    }
}
