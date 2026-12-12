using System;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Staff;
using ChaiWala.Gameplay.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Upgrades
{
    /// <summary>One equipment line on the upgrade screen: what is owned and what the next purchase is.</summary>
    [DisallowMultipleComponent]
    public sealed class UpgradeRowView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private Button _buyButton;
        [SerializeField] private TMP_Text _buyText;
        [Tooltip("{0} = level, {1} = max level.")]
        [SerializeField] private string _levelFormat = "Level {0}/{1}";
        [SerializeField] private string _notOwnedText = "Not owned";
        [Tooltip("{0} = cost.")]
        [SerializeField] private string _levelUpFormat = "Upgrade\n{0:N0}";
        [Tooltip("{0} = tier name, {1} = cost.")]
        [SerializeField] private string _unlockFormat = "Buy {0}\n{1:N0}";
        [SerializeField] private string _notHiredText = "Not hired";
        [Tooltip("{0} = cost.")]
        [SerializeField] private string _hireFormat = "Hire\n{0:N0}";
        [SerializeField] private string _maxedText = "Max";
        [Tooltip("{0} = stage number.")]
        [SerializeField] private string _needsStageFormat = "Stage {0}";

        public event Action BuyClicked;

        public void Show(OwnedEquipment line, UpgradeOffer offer, bool affordable)
        {
            if (line == null)
            {
                throw new ArgumentNullException(nameof(line));
            }

            _nameText.text = line.IsOwned ? line.Tier.DisplayName : line.Definition.DisplayName;
            _levelText.text = line.IsOwned
                ? string.Format(_levelFormat, line.Level, line.Tier.Progression.Levels.MaxLevel)
                : _notOwnedText;
            _buyText.text = offer.Kind switch
            {
                UpgradeOfferKind.LevelUp => string.Format(_levelUpFormat, offer.Cost),
                UpgradeOfferKind.UnlockTier => string.Format(_unlockFormat, line.Definition.Tiers[offer.TierIndex].DisplayName, offer.Cost),
                UpgradeOfferKind.NeedsStage => string.Format(_needsStageFormat, offer.RequiredStage.Number),
                _ => _maxedText,
            };
            _buyButton.interactable = offer.CanBuy && affordable;
        }

        public void ShowStaff(OwnedStaff staff, UpgradeOffer offer, bool affordable)
        {
            if (staff == null)
            {
                throw new ArgumentNullException(nameof(staff));
            }

            _nameText.text = staff.Definition.DisplayName;
            _levelText.text = staff.IsHired
                ? string.Format(_levelFormat, staff.Level, staff.Definition.Progression.Levels.MaxLevel)
                : _notHiredText;
            _buyText.text = offer.Kind switch
            {
                UpgradeOfferKind.LevelUp => string.Format(_levelUpFormat, offer.Cost),
                UpgradeOfferKind.UnlockTier => string.Format(_hireFormat, offer.Cost),
                UpgradeOfferKind.NeedsStage => string.Format(_needsStageFormat, offer.RequiredStage.Number),
                _ => _maxedText,
            };
            _buyButton.interactable = offer.CanBuy && affordable;
        }

        private void OnEnable() => _buyButton.onClick.AddListener(HandleBuyClicked);

        private void OnDisable() => _buyButton.onClick.RemoveListener(HandleBuyClicked);

        private void HandleBuyClicked() => BuyClicked?.Invoke();
    }
}
