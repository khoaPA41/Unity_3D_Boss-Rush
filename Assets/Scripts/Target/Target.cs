using System;
using UnityEngine;

namespace Target
{
    public class Target : MonoBehaviour
    {
        public event Action<Target> CancelTargetEvent;

        private void OnDisable()
        {
            OnCancelTarget();
        }
        private void OnCancelTarget() // if enemy die, cancel target
        {
            CancelTargetEvent?.Invoke(this);
        }
    }
}
