using System;
using ChaiWala.Core.Interaction;
using ChaiWala.Gameplay.Rush;
using ChaiWala.UI.Common;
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
        [SerializeField] private Collider _collider;
        [SerializeField] private Renderer _body;
        [SerializeField] private Color _waitingColor = Color.white;
        [SerializeField] private Color _orderTakenColor = Color.white;
        [SerializeField, Tooltip("Patience, with the order inside once it is taken.")] private TimeRingView _ring;
        [SerializeField] private PatienceRingStyle _ringStyle = new();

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

        /// <summary>True while this slot still shows <paramref name="customer"/> (until its next refresh).</summary>
        public bool IsShowing(Customer customer) => customer != null && _shown == customer;

        /// <summary>World position above the customer, where the ring sits.</summary>
        public Vector3 FeedbackAnchor => _ring.transform.position;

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

            // Patience only drains while waiting, so after the order is taken the ring holds still.
            var fraction = customer.PatienceFraction;
            _ring.SetFill(fraction, _ringStyle.ColorFor(fraction));
            _ring.SetAlert(customer.State == CustomerState.Waiting && _ringStyle.IsLow(fraction));
        }

        private void ShowCustomer(Customer customer)
        {
            _shown = customer;
            _shownState = customer.State;
            var waiting = customer.State == CustomerState.Waiting;
            if (waiting)
            {
                _ring.SetIcons(null, null);
            }
            else if (customer.Order == null)
            {
                _ring.SetIcons(customer.Snack.Icon, null);
            }
            else
            {
                _ring.SetIcons(customer.Order.Icon, customer.Snack != null ? customer.Snack.Icon : null);
            }
            RendererTint.Set(_body, waiting ? _waitingColor : _orderTakenColor);
        }
    }
}
