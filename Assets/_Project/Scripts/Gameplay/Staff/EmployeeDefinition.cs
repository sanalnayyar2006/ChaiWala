using System;
using System.Collections.Generic;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Upgrades;
using UnityEngine;

namespace ChaiWala.Gameplay.Staff
{
    /// <summary>A hireable staff member (e.g. Chotu). Hired once, then levelled up (trained) with coins.</summary>
    [CreateAssetMenu(fileName = "Employee", menuName = "ChaiWala/Content/Employee")]
    public sealed class EmployeeDefinition : ContentDefinition
    {
        [SerializeField] private string _displayName;
        [SerializeField] private StaffRole _role;
        [SerializeField, Tooltip("Stage at which this employee can be hired.")] private StageDefinition _requiredStage;
        [SerializeField, Min(0), Tooltip("Coins to hire.")] private long _hireCost;
        [SerializeField] private LevelProgression _progression = new();

        public string DisplayName => _displayName;

        public StaffRole Role => _role;

        public StageDefinition RequiredStage => _requiredStage;

        public long HireCost => _hireCost;

        public LevelProgression Progression => _progression;

        public override void CollectErrors(ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(_displayName))
            {
                errors.Add("display name is empty.");
            }

            if (!Enum.IsDefined(typeof(StaffRole), _role))
            {
                errors.Add($"unknown role {(int)_role}.");
            }

            if (_requiredStage == null)
            {
                errors.Add("required stage is not set.");
            }

            if (_hireCost < 0)
            {
                errors.Add($"hire cost cannot be negative (is {_hireCost}).");
            }

            if (_progression == null)
            {
                errors.Add("level progression is missing.");
                return;
            }

            _progression.CollectErrors("levels", _requiredStage != null ? _requiredStage.Number : 0, errors);
        }
    }
}
