using System;
using Client;
using Severex;
using Severex.Tools;
using Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;
using VContainer;


namespace UI
{
    public class LivesPanel : CurrencyItemPanel
    {
        [SerializeField] private Image _bg;
        [SerializeField] private GameObject _infinityObject;
        [SerializeField] private HorizontalLayoutGroup _horizontalLayoutGroup;
        [SerializeField] private Color _defaultColor;
        [SerializeField] private Color _infinityColor;
        
        [Inject] public  LivesController _livesController;

        public override CurrencyType CurrencyType => CurrencyType.Life;

        public event Action OnClickEvent;

        private bool _isUpdatingEnabled = true;
        

        protected override void Start() 
        {
            _livesController.AddObserver(this);
            base.Start();
            UpdateView(CurrencyType);
        }

        public override void OnActivate()
        {
            _isUpdatingEnabled = true;//TRIV-993
            base.OnActivate();
            _livesController.OnUpdateUnlimitedTimer += UpdateUnlimitedTimer;
            _livesController.OnUpdateRestoreTimer += UpdateRestoreTimer;
            _livesController.OnRestore += RestoreAnimation;
        }

        public override void OnDeactivate()
        {
            base.OnDeactivate();
            _livesController.OnUpdateUnlimitedTimer -= UpdateUnlimitedTimer;
            _livesController.OnUpdateRestoreTimer -= UpdateRestoreTimer;
            _livesController.OnRestore -= RestoreAnimation;
        }
        
        public void SetUpdatingEnabledState(bool state)
        {
            DDebug.Log($"[{this}] : SetUpdatingEnabledState : {state}"); 
            _isUpdatingEnabled = state;
        }

        public override void UpdateView(CurrencyType type)
        {
            DDebug.Log($"[{this}] : UpdateView : {type} : _isUpdatingEnabled={_isUpdatingEnabled}");
            if (!_isUpdatingEnabled)
            {
                //Alex, плиз, кроме просто ретурнов ставь дебаг лог, что оно игнорится
                DDebug.Log($"[{this}] : _isUpdatingEnabled == false. IGNORE UPDATING VIEW!"); 
                return;
            }
         
            base.UpdateView(type);

            if (!_livesController.IsEnabled)
            {
                DDebug.Log($"[{this}] : UpdateView : {type} : _livesController enabled={_livesController.IsEnabled}");
                gameObject.SetActive(false);
                return;
            }
            
            gameObject.SetActive(true);
            if (_livesController.IsUnlimited)
            {
                UpdateUnlimitedTimer(_livesController.UnlimitedTimer);
                _button.enabled = false;
                _plusGameObject.SetActive(false);
                _restoreTimerWrapper.SetActive(true);
                _bg.color = _infinityColor;
                _infinityObject.SetActive(true);
                _text.text = string.Empty;
                _horizontalLayoutGroup.padding.right = 36;
            }
            else
            {
                _button.enabled = true;
                _plusGameObject.SetActive(_isEnabledPlusObject);
                _text.text = _livesController.Count.ToKString();
                _bg.color = _defaultColor;
                _infinityObject.SetActive(false);
                _horizontalLayoutGroup.padding.right = _isEnabledPlusObject ? 12 : 36;
                if (_livesController.Count < _livesController.DefaultCount &&
                    _livesController.RestoreTimer.TotalSeconds > 0)
                {
                    UpdateRestoreTimer(_livesController.RestoreTimer);
                    _restoreTimerWrapper.SetActive(true);
                }
                else
                {
                    _restoreTimerWrapper.SetActive(false);
                }
            }
        }
        
        protected override void OnClick()
        { 
            OnClickEvent?.Invoke(); 
            base.OnClick();
        }
        
        protected override void RestoreAnimation()
        {
            if (_livesController.IsUnlimited) return;
            base.RestoreAnimation();
        }
    }
}