using System;
using ChaiWala.Gameplay.Rush;
using UnityEngine;

namespace ChaiWala.UI.Rush
{
    /// <summary>The stall in the world: stove, fryer (once snacks are on the menu), kettle, chai wala, queue slots and the points he walks between.</summary>
    [DisallowMultipleComponent]
    public sealed class RushView : MonoBehaviour
    {
        [SerializeField] private StoveView _stove;
        [SerializeField] private StoveView _fryer;
        [SerializeField] private KettleView _kettle;
        [SerializeField] private ChaiWalaView _chaiWala;
        [Tooltip("Shown once the helper is hired.")]
        [SerializeField] private GameObject _helper;
        [Tooltip("Front of the line first. Needs at least as many slots as the queue capacity.")]
        [SerializeField] private CustomerSlotView[] _customerSlots = Array.Empty<CustomerSlotView>();
        [SerializeField] private Transform _startPoint;
        [SerializeField] private Transform _counterPoint;
        [SerializeField] private Transform _stovePoint;
        [SerializeField] private Transform _kettlePoint;
        [SerializeField] private Transform _fryerPoint;

        private RushSession _session;

        /// <summary>World position of the stove, for the tutorial pointer.</summary>
        public Vector3 StovePosition => _stove.transform.position;

        /// <summary>World position of the front queue slot, for the tutorial pointer.</summary>
        public Vector3 FrontCustomerPosition => _customerSlots[0].transform.position;

        /// <summary>Where serve feedback for <paramref name="customer"/> appears: above their slot, else the front slot.</summary>
        public Vector3 FeedbackAnchor(Customer customer)
        {
            foreach (var slot in _customerSlots)
            {
                if (slot.IsShowing(customer))
                {
                    return slot.FeedbackAnchor;
                }
            }

            return _customerSlots[0].FeedbackAnchor;
        }

        public ServiceLayout CreateLayout()
        {
            return new ServiceLayout(Ground(_startPoint), Ground(_counterPoint), Ground(_stovePoint), Ground(_kettlePoint), Ground(_fryerPoint));
        }

        /// <summary>Rush logic runs on the ground plane: a world (x, z) is its (x, y).</summary>
        private static Vector2 Ground(Transform point) => new(point.position.x, point.position.z);

        public void Bind(RushSession session)
        {
            if (session == null)
            {
                throw new ArgumentNullException(nameof(session));
            }

            if (_customerSlots.Length < session.Queue.Capacity)
            {
                throw new InvalidOperationException(
                    $"{name} has {_customerSlots.Length} customer slots but the queue holds {session.Queue.Capacity}.");
            }

            _session = session;
            _stove.Bind(session);
            _fryer.gameObject.SetActive(session.HasFryer);
            _fryer.Bind(session);
            _kettle.Bind(session);
            _chaiWala.Bind(session);
            for (var index = 0; index < _customerSlots.Length; index++)
            {
                _customerSlots[index].Bind(session, index);
            }
        }

        private void LateUpdate()
        {
            if (_session != null)
            {
                _helper.SetActive(_session.HasHelper);
            }
        }
    }
}
