using System.Collections.Generic;
using ChaiWala.Gameplay.Content;
using UnityEngine;

namespace ChaiWala.Gameplay.Equipment
{
    /// <summary>
    /// An equipment line (e.g. Stove: Gas stove → Induction → Double burner). Tiers are bought in
    /// order; each tier has its own coin-bought levels. Saves store this id plus tier index and level.
    /// </summary>
    [CreateAssetMenu(fileName = "Equipment", menuName = "ChaiWala/Content/Equipment Line")]
    public sealed class EquipmentDefinition : ContentDefinition
    {
        [SerializeField] private string _displayName;
        [SerializeField, Tooltip("Tiers in purchase order.")] private List<EquipmentTier> _tiers = new();

        public string DisplayName => _displayName;

        public IReadOnlyList<EquipmentTier> Tiers => _tiers;

        public override void CollectErrors(ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(_displayName))
            {
                errors.Add("display name is empty.");
            }

            if (_tiers.Count == 0)
            {
                errors.Add("has no tiers.");
                return;
            }

            var previousStage = 0;
            for (var index = 0; index < _tiers.Count; index++)
            {
                var tier = _tiers[index];
                var label = $"tier {index}";
                if (tier == null)
                {
                    errors.Add($"{label} is empty.");
                    continue;
                }

                tier.CollectErrors(label, errors);
                if (tier.RequiredStage != null)
                {
                    if (tier.RequiredStage.Number < previousStage)
                    {
                        errors.Add($"{label}: required stage is earlier than the previous tier's.");
                    }

                    previousStage = tier.RequiredStage.Number;
                }
            }
        }
    }
}
