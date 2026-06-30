using System;
using DG.Tweening;
using Severex.Analytics;
using Severex.Localizations;
using Severex.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Windows
{
    public class OopsWindow : BaseWindowAnimatedPosAlpha
    {
        [SerializeField] private Button _tryAgainButton;
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private TextMeshProUGUI _description;
        [SerializeField] private TextMeshProUGUI _btnTitle;
        
        private event Action _onContinue;
        private event Action _onClose;

        public void Initialize(Action onContinue = null, Action onClose = null, string reason = null, LockitKey title = LockitKey.oops_title,
            LockitKey description = LockitKey.oops_description,LockitKey btn = LockitKey.oops_btn)//todo reason and placement like 1 parameter
        {
            if (reason is GameConstants.Analytics.Params.NoConnectionGameKey or GameConstants.Analytics.Params.NoConnectionResultsKey)
            {
               AnalyticsManager.InterruptBattleShow(reason,title.ToString());
            }
            else
            {
                AnalyticsManager.NoConnectionShow(reason);
            }
            

            _title.text = LocalizationManager.TranslateKey(title.ToString());
            _description.text = LocalizationManager.TranslateKey(description.ToString());
            _btnTitle.text = LocalizationManager.TranslateKey(btn.ToString());
            
            _onClose = onClose;
            _onContinue = onContinue;
            _tryAgainButton.onClick.AddListener(OnClickContinue);
        }

        public override void OnStartHide()
        {
            base.OnStartHide();
            _tryAgainButton.onClick.RemoveAllListeners();
        }

        private void OnClickContinue()
        {
            base.Close(() =>
            {
                _onContinue?.Invoke();
            });
        }

        public override Sequence Close()
        {
            return base.Close(() =>
            {
                _onClose?.Invoke();
                Dispose();
            });
        }

        private void Dispose()
        {
            _onContinue = null;
            _onClose = null;
        }
    }

    
}