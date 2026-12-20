using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Common
{
    /// <summary>
    /// Cups in stock as a row of pips, one per cup of capacity. When the capacity is more than the
    /// pips available, a "cups/capacity" count is shown instead.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CupPipsView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private Image[] _pips = new Image[0];
        [SerializeField] private TMP_Text _countText;
        [Tooltip("{0} = cups inside, {1} = capacity.")]
        [SerializeField] private string _countFormat = "{0}/{1}";
        [SerializeField] private Color _fullColor = Color.white;
        [SerializeField] private Color _emptyColor = Color.white;

        /// <param name="icon">What the cups hold; null hides the icon.</param>
        public void Show(int cups, int capacity, Sprite icon)
        {
            _icon.sprite = icon;
            _icon.gameObject.SetActive(icon != null);

            var usePips = capacity <= _pips.Length;
            for (var i = 0; i < _pips.Length; i++)
            {
                var active = usePips && i < capacity;
                _pips[i].gameObject.SetActive(active);
                if (active)
                {
                    _pips[i].color = i < cups ? _fullColor : _emptyColor;
                }
            }

            _countText.gameObject.SetActive(!usePips);
            if (!usePips)
            {
                _countText.text = string.Format(_countFormat, cups, capacity);
            }
        }
    }
}
