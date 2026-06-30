using DG.Tweening;
using Severex.Tools;
using Severex.Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    public class LoadingAnimator : MonoBehaviour
    {
        [SerializeField] private RectTransform _mainImageRectTransform;
        [SerializeField] private Image _shadowRectTransform;

        [SerializeField] private float _startPos = -54;
        [SerializeField] private float _endPos = 37;
        [SerializeField] private float _endScaleX = 0.88f;
        [SerializeField] private float _endAlpha = 0.8f;
        [SerializeField] private float _duration = 2f;

        private Tween _animation;

        public void Play()
        {
            DDebug.Log("[Loading animation] Start animation");
            _animation = Animation().SetLoops(int.MaxValue);
        }

        public void Stop()
        {
            DDebug.Log("[Loading animation] Stop animation");
            _animation?.Kill(true);
            _animation = null;
        }

        public void Prepare()
        {
            Stop();
            _mainImageRectTransform.SetLocalPositionY(_startPos);
            _shadowRectTransform.SetAlpha(1);
            _shadowRectTransform.rectTransform.localScale = Vector3.one;
        }
        
        private Tween Animation()
        {
            var sequence = DOTween.Sequence();

            sequence.Append(_mainImageRectTransform.DOLocalMoveY(_endPos, _duration).SetEase(Ease.InOutSine));
            sequence.Join(_shadowRectTransform.DOFade(_endAlpha, _duration));
            sequence.Join(_shadowRectTransform.rectTransform.DOScaleX(_endScaleX, _duration));

            sequence.AppendInterval(0.1f);
            
            sequence.Append(_mainImageRectTransform.DOLocalMoveY(_startPos, _duration).SetEase(Ease.InOutSine));
            sequence.Join(_shadowRectTransform.DOFade(1, _duration));
            sequence.Join(_shadowRectTransform.rectTransform.DOScaleX(1, _duration));

            return sequence;
        }
    }
}