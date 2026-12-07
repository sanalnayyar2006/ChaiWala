using System.Collections.Generic;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Recipes;
using UnityEngine;

namespace ChaiWala.Gameplay.Customers
{
    /// <summary>A customer type (office wallah, auntie ji, ...): what they order and how they behave.</summary>
    [CreateAssetMenu(fileName = "Customer", menuName = "ChaiWala/Content/Customer")]
    public sealed class CustomerDefinition : ContentDefinition
    {
        [SerializeField] private string _displayName;
        [SerializeField, Tooltip("Stage at which this becomes available.")] private StageDefinition _requiredStage;
        [SerializeField, Min(0.01f), Tooltip("Seconds they wait for their order before leaving.")]
        private float _patienceSeconds = 1f;
        [SerializeField, Tooltip("The taste this customer type likes best.")]
        private FlavourProfile _preferredFlavour;
        [SerializeField, Tooltip("Drinks this customer type orders.")]
        private List<RecipeDefinition> _orders = new();
        [SerializeField, Min(0), Tooltip("Extra coins paid on top of the price.")]
        private long _tip;

        public string DisplayName => _displayName;

        public StageDefinition RequiredStage => _requiredStage;

        public float PatienceSeconds => _patienceSeconds;

        public FlavourProfile PreferredFlavour => _preferredFlavour;

        public IReadOnlyList<RecipeDefinition> Orders => _orders;

        public long Tip => _tip;

        public override void CollectErrors(ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(_displayName))
            {
                errors.Add("display name is empty.");
            }

            if (_requiredStage == null)
            {
                errors.Add("required stage is not set.");
            }

            if (!(_patienceSeconds > 0f))
            {
                errors.Add($"patience must be above 0 (is {_patienceSeconds}).");
            }

            if (!_preferredFlavour.IsInRange)
            {
                errors.Add("preferred flavour values must be between 0 and 1.");
            }

            if (_orders.Count == 0)
            {
                errors.Add("orders list is empty.");
            }

            for (var index = 0; index < _orders.Count; index++)
            {
                if (_orders[index] == null)
                {
                    errors.Add($"order {index} is empty.");
                }
            }

            if (_tip < 0)
            {
                errors.Add($"tip cannot be negative (is {_tip}).");
            }
        }
    }
}
