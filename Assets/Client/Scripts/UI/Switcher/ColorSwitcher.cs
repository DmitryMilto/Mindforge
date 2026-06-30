using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    public class ColorSwitcher : ASwitcher
    {
        [SerializeField] private Graphic _graphic;
        [SerializeField] private Color32 _activatedState;
        [SerializeField] private Color32 _deactivatedState;
        
        protected override void OnSwitched()
        {
            _graphic.color = _isActive ? _activatedState : _deactivatedState;
        }
    }
}