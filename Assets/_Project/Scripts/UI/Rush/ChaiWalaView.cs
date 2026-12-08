using System;
using ChaiWala.Gameplay.Rush;
using UnityEngine;

namespace ChaiWala.UI.Rush
{
    /// <summary>Moves the chai wala's visual to his position in the rush.</summary>
    [DisallowMultipleComponent]
    public sealed class ChaiWalaView : MonoBehaviour
    {
        private RushSession _session;

        public void Bind(RushSession session)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            Refresh();
        }

        private void LateUpdate() => Refresh();

        private void Refresh()
        {
            if (_session == null)
            {
                return;
            }

            var position = _session.Character.Position;
            transform.position = new Vector3(position.x, position.y, transform.position.z);
        }
    }
}
