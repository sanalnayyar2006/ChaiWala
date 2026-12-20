using System.Collections.Generic;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Progression;
using UnityEngine;

namespace ChaiWala.Gameplay.Recipes
{
    /// <summary>A drink or snack on the menu: what it sells for, how long it takes, and how it tastes.</summary>
    [CreateAssetMenu(fileName = "Recipe", menuName = "ChaiWala/Content/Recipe")]
    public sealed class RecipeDefinition : ContentDefinition
    {
        [SerializeField] private string _displayName;
        [SerializeField, Tooltip("Drinks brew on the stove; snacks cook in the fryer.")] private RecipeKind _kind;
        [SerializeField, Tooltip("Stage at which this becomes available.")] private StageDefinition _requiredStage;
        [SerializeField, Min(1), Tooltip("Coins earned per cup or snack.")] private long _price = 1;
        [SerializeField, Min(0.01f), Tooltip("Seconds to brew one cup or cook one snack.")] private float _brewSeconds = 1f;
        [SerializeField] private FlavourProfile _flavour;
        [SerializeField, Tooltip("Shown in order bubbles, brew rings and the kettle.")] private Sprite _icon;

        public string DisplayName => _displayName;

        public RecipeKind Kind => _kind;

        public StageDefinition RequiredStage => _requiredStage;

        public long Price => _price;

        public float BrewSeconds => _brewSeconds;

        public FlavourProfile Flavour => _flavour;

        public Sprite Icon => _icon;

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

            if (_price <= 0)
            {
                errors.Add($"price must be above 0 (is {_price}).");
            }

            if (!(_brewSeconds > 0f))
            {
                errors.Add($"brew time must be above 0 (is {_brewSeconds}).");
            }

            if (!_flavour.IsInRange)
            {
                errors.Add("flavour values must be between 0 and 1.");
            }
        }
    }
}
