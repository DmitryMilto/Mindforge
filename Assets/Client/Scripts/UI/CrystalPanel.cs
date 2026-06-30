using System;
using Tools.Extensions;
using UI;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Client.UI
{
    public class CrystalPanel : CurrencyItemPanel
    {
        [SerializeField] private HorizontalLayoutGroup _horizontalLayoutGroup;   
        [Inject] public  ShopContainer _shopContainer;

        public override CurrencyType CurrencyType => CurrencyType.Crystals;

        public event Action OnClickEvent;

        protected override void Start()
        {
            _shopContainer.AddObserver(this);
            base.Start();
            UpdateView(CurrencyType);
        }

        public override void UpdateView(CurrencyType type)
        {
            _text.text = _shopContainer.GetCurrencyCount(CurrencyType, true).ToKString();
            _plusGameObject.SetActive(_isEnabledPlusObject);
            _horizontalLayoutGroup.padding.right = _isEnabledPlusObject ? 12 : 36;
        }

        protected override void OnClick()
        {
            OnClickEvent?.Invoke();
           base.OnClick();
        }
    }
}