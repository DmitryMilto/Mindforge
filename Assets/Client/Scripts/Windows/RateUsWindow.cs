using System;
using DG.Tweening;
using Severex.Analytics;
using Severex.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Windows
{
    public class RateUsWindow : BaseWindowAnimatedPosAlpha
    {
        [SerializeField] private Button _rateButton;
    
        private Action _onClose;

        private void Start()
        {
            _rateButton.onClick.AddListener(OnRateClick);
        }

        public void Initialize(Action onClose)
        {
            _onClose = onClose;
            
            AnalyticsManager.RateUsShow();
        }

        private void OnRateClick()
        {
            AnalyticsManager.RateUsAction("rate");
            
            AppData.RateUsSubmitted = true;
            Application.OpenURL($"market://details?id={Application.identifier}");
            CloseNative();
        }

        public override Sequence Close()
        {
            AnalyticsManager.RateUsAction("next_time");
            
            return base.Close();
        }

        public override void OnHided()
        {
            base.OnHided();
            _onClose?.Invoke();
        }
    }
}