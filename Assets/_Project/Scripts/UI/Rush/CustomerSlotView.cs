using System;
using ChaiWala.Core.Interaction;
using ChaiWala.Gameplay.Rush;
using ChaiWala.UI.Common;
using TMPro;
using UnityEngine;

namespace ChaiWala.UI.Rush
{
    /// <summary>
    /// One place in the line. Shows whoever stands at <see cref="Bind"/>'s index in the queue
    /// (0 = front) and forwards taps on them to the rush.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CustomerSlotView : MonoBehaviour, ITappable
    {
        [SerializeField] private GameObject _visuals;
        [SerializeField] private Collider2D _collider;
        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private Color _waitingColor = Color.white;
        [SerializeField] private Color _orderTakenColor = Color.white;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _orderText;
        [Tooltip("Shown in place of the order until the chai wala has taken it.")]
        [SerializeField] private string _hiddenOrderText = "?";
        [Tooltip("{0} = drink, {1} = snack.")]
        [SerializeField] private string _bothOrderFormat = "{0} + {1}";
        [SerializeField] private ProgressBarView _patienceBar;

        private RushSession _session;
        private int _index;
        private Customer _shown;
        private CustomerState _shownState;

        public void Bind(RushSession session, int index)
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "Index must be 0 or more.");
            }

            _session = session ?? throw new ArgumentNullException(nameof(session));
            _index = index;
            _shown = null;
            Refresh();
        }

        public void OnTapped(in TapContext context)
        {
            var customer = CurrentCustomer();
            if (customer != null)
            {
                _session.TapCustomer(customer);
            }
        }

        private void LateUpdate() => Refresh();

        private Customer CurrentCustomer()
        {
            if (_session == null)
            {
                return null;
            }

            var customers = _session.Queue.Customers;
            return _index < customers.Count ? customers[_index] : null;
        }

        private void Refresh()
        {
            var customer = CurrentCustomer();
            var visible = customer != null;
            if (_visuals.activeSelf != visible)
            {
                _visuals.SetActive(visible);
            }

            _collider.enabled = visible;
            if (!visible)
            {
                _shown = null;
                return;
            }

            if (customer != _shown || customer.State != _shownState)
            {
                ShowCustomer(customer);
            }

            var waiting = customer.State == CustomerState.Waiting;
            _patienceBar.SetVisible(waiting);
            if (waiting)
            {
                _patienceBar.SetFraction(customer.PatienceFraction);
            }
        }

        private string OrderText(Customer customer)
        {
            if (customer.Order == null)
            {
                return customer.Snack.DisplayName;
            }

            return customer.Snack == null ? customer.Order.DisplayName : string.Format(_bothOrderFormat, customer.Order.DisplayName, customer.Snack.DisplayName);
        }

        private void ShowCustomer(Customer customer)
        {
            _shown = customer;
            _shownState = customer.State;
            var waiting = customer.State == CustomerState.Waiting;
            _nameText.text = customer.Definition.DisplayName;
            _orderText.text = waiting ? _hiddenOrderText : OrderText(customer);
            _body.color = waiting ? _waitingColor : _orderTakenColor;
        }
    }
}
