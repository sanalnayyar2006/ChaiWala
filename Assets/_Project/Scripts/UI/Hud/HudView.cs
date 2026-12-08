using TMPro;
using UnityEngine;

namespace ChaiWala.UI.Hud
{
    /// <summary>Top bar during play: coins, in-game time and day number.</summary>
    [DisallowMultipleComponent]
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _coinsText;
        [SerializeField] private TMP_Text _clockText;
        [SerializeField] private TMP_Text _dayText;
        [SerializeField] private string _coinsFormat = "{0:N0}";
        [Tooltip("{0} = hours, {1} = minutes.")]
        [SerializeField] private string _clockFormat = "{0:00}:{1:00}";
        [SerializeField] private string _dayFormat = "Day {0}";

        public void SetCoins(long coins) => _coinsText.text = string.Format(_coinsFormat, coins);

        public void SetTime(int hours, int minutes) => _clockText.text = string.Format(_clockFormat, hours, minutes);

        public void SetDay(int day) => _dayText.text = string.Format(_dayFormat, day);
    }
}
