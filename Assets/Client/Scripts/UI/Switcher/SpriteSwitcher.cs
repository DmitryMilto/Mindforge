using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    public class SpriteSwitcher : ASwitcher
    {
        [SerializeField] private Image _image;
        [SerializeField] private Sprite _activatedSprite;
        [SerializeField] private Sprite _deactivatedSprite;
        [SerializeField] private bool _isNeedNativeSize = true;
        
        protected override void OnSwitched()
        {
            _image.sprite = _isActive ? _activatedSprite : _deactivatedSprite;
            if(_isNeedNativeSize)_image.SetNativeSize();
        }
    }
}