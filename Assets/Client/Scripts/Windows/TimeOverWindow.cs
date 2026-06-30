using System;
using DG.Tweening;
using Severex.Analytics;
using Severex.Localizations;
using Severex.Windows;
using TMPro;
using UnityEngine;

namespace Client.Windows
{
    public class TimeOverWindow : BaseWindowAnimatedPosAlpha
    {
        [SerializeField] private QuestionAnimation _animation;
        
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private TextMeshProUGUI _description;
        [SerializeField] private TextMeshProUGUI _btnTitle;

        private Action _onContinue;
        private Tween _animationTween;

        private bool _withAnimation;

        private void Start()
        {
            _closeButton.onClick.AddListener(OnContinue);
        }

        public void Initialize(Action onContinue = null, bool withAnimation = true, LockitKey title = LockitKey.time_over_title,
            LockitKey description = LockitKey.time_over_description,LockitKey btn = LockitKey.time_over_btn,string placement = null)
        {
            _onContinue = onContinue;
            _withAnimation = withAnimation;
            
            _title.text = LocalizationManager.TranslateKey(title.ToString());
            _description.text = LocalizationManager.TranslateKey(description.ToString());
            _btnTitle.text = LocalizationManager.TranslateKey(btn.ToString());

            if (placement != null)
            {
                AnalyticsManager.InterruptBattleShow(placement,title.ToString());
            }
        }

        public override void OnShowed()
        {
            base.OnShowed();
            if(_withAnimation)_animationTween = _animation.GetAnimation(QuestionAnimation.QuestionAnimationType.brokeHeart);
        }

        private void OnContinue()
        {
            _animationTween?.Complete();
            _onContinue?.Invoke();
            _onContinue = null;
        }
    }
}