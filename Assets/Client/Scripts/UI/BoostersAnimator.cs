using System.Collections.Generic;
using Client.Core.Boosters;
using DG.Tweening;
using UnityEngine;

namespace Client.UI
{
    public class BoostersAnimator : MonoBehaviour
    { 
        [SerializeField] private BoosterView[] _boosterViews;

        private Dictionary<CurrencyType, Tween> _boosterAnimations = new Dictionary<CurrencyType, Tween>();
        private bool _isStarted;
        
        
        public void Play()
        {
            if (_isStarted) return;

            _isStarted = true;
            
            foreach (var bView in _boosterViews)
            {
                Tween anim = Animation0(bView).SetLoops(int.MaxValue);
                _boosterAnimations.Add(bView.CurrencyType,anim);
            }
        }
        
        public void StopAll()
        {
            foreach (var tween in _boosterAnimations.Values)
            {
                tween?.Kill(true);
            }

            _boosterAnimations.Clear();
            _isStarted = false;
        }

        public void StopBoosterAnimation(CurrencyType boosterType)
        {
            if (_boosterAnimations.TryGetValue(boosterType, out var res))
            {
                res?.Kill(true);
                _boosterAnimations.Remove(boosterType);
            }
            
        }
        
        private Tween Animation0(BoosterView boosterView)
        {
            const float scaleIdle = 1f;
            const float scaleTo = 1.05f;
            const float duration = 0.5f;
            
            var sequence = DOTween.Sequence();

            sequence.Append(boosterView.WrapperRectTransform.DOScale(scaleTo, duration));
            sequence.Append(boosterView.WrapperRectTransform.DOScale(scaleIdle, duration));
           
            
            return sequence;
        }
        
        private Tween Animation1()
        {
            const float startPos = 0f;
            const float moveTo = 15f;
            const float duration = 0.5f;
            
            var sequence = DOTween.Sequence();

            sequence.Append(_boosterViews[0].MainRectTransform.DOLocalMoveY(moveTo, duration));
            sequence.Join(_boosterViews[1].MainRectTransform.DOLocalMoveY(moveTo, duration));
            
            sequence.Append(_boosterViews[0].MainRectTransform.DOLocalMoveY(startPos, duration));
            sequence.Join(_boosterViews[1].MainRectTransform.DOLocalMoveY(startPos, duration));
            
            return sequence;
        }
        
        private Tween Animation2()
        {
            const float startPos = 0f;
            const float moveTo = 15f;
            const float duration = 0.5f;
            const float delay = duration / 3;
            
            var sequence = DOTween.Sequence();

            sequence.Append(_boosterViews[0].MainRectTransform.DOLocalMoveY(moveTo, duration));
            sequence.Join(_boosterViews[1].MainRectTransform.DOLocalMoveY(moveTo, duration).SetDelay(delay));
            
            sequence.Append(_boosterViews[0].MainRectTransform.DOLocalMoveY(startPos, duration));
            sequence.Join(_boosterViews[1].MainRectTransform.DOLocalMoveY(startPos, duration).SetDelay(delay));
            
            return sequence;
        }
    }
}