using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    public class ColorSwitcherMulti : ASwitcher
    {
        [SerializeField] private Graphic[] _graphics;
        [SerializeField] private Color32 _activatedState;
        [SerializeField] private Color32 _deactivatedState;
        
        protected override void OnSwitched()
        {
            for (var i = 0; i < _graphics.Length; i++)
            {
                _graphics[i].color = _isActive ? _activatedState : _deactivatedState;
            }
        }
    }
}