using UnityEngine;

namespace Client.UI
{
    public abstract class ASwitcher : MonoBehaviour
    {
        protected bool _isActive;

        public void SetState(bool activate)
        {
            _isActive = activate;
            OnSwitched();
        }

        public void Switch()
        {
            SetState(!_isActive);
        }
        
        protected abstract void OnSwitched();
    }
}