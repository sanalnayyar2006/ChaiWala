using System;
using ChaiWala.Gameplay.Progression;
using UnityEngine;

namespace ChaiWala.Gameplay.Equipment
{
    /// <summary>Levels from <see cref="Level"/> upwards need the player to have reached <see cref="RequiredStage"/>.</summary>
    [Serializable]
    public struct LevelGate
    {
        [SerializeField, Min(2)] private int _level;
        [SerializeField] private StageDefinition _requiredStage;

        public int Level => _level;

        public StageDefinition RequiredStage => _requiredStage;
    }
}
