using DG.Tweening;
using Severex.Tabs;
using UnityEngine;

namespace Severex.Windows
{
    public class BaseWindowAnimatedPosAlpha : BaseWindow
    {
        [Header("Animations")]
        [SerializeField] private CanvasGroup _canvasGroup;

        [SerializeField] private RectTransform _windowTransform;

        [SerializeField] private Side _showSide = Side.Top;
        [SerializeField] private Side _hideSide = Side.Bottom;
        [SerializeField] private float _multiplierPos = 1f;

        private Rect _parentSize;
        private bool _inited;

        private Rect GetParentSize
        {
            get
            {
                if (!_inited)
                {
                    _parentSize = ((RectTransform) transform.parent).rect;
                }

                return _parentSize;
            }
        }

        private Vector2 GetPos(Side side)
        {
            switch (side)
            {
                case Side.Left:
                    return new Vector2(-GetParentSize.width * _multiplierPos, 0);
                case Side.Right:
                    return new Vector2(GetParentSize.width * _multiplierPos, 0);
                case Side.Top:
                    return new Vector2(0, GetParentSize.height * _multiplierPos);
                case Side.Bottom:
                    return new Vector2(0, -GetParentSize.height * _multiplierPos);
                default:
                    return Vector2.zero;
            }
        }

        public override void HideFast()
        {
            base.HideFast();
            _canvasGroup.alpha = 0;
        }

        public override void ShowFast()
        {
            _canvasGroup.alpha = 1;
            _windowTransform.anchoredPosition = Vector2.zero;
            base.ShowFast();
        }

        public override Sequence Hide()
        {
            var sequence = DOTween.Sequence();

            var tween = _windowTransform.DOAnchorPos(GetPos(_hideSide), 0.3f);
            tween.SetEase(Ease.InQuad);
            tween.OnStart(() => _windowTransform.anchoredPosition = Vector2.zero);

            sequence.Append(tween);
            sequence.Join(_canvasGroup.DOFade(0, 0.3f).SetEase(Ease.InQuart));
            sequence.Append(base.Hide());
            return sequence;
        }

        public override Sequence Show()
        {
            _windowTransform.anchoredPosition = GetPos(_showSide);
            var sequence = DOTween.Sequence();
            sequence.Append(base.Show());

            var tween = _windowTransform.DOAnchorPos(Vector2.zero, 0.3f);
            tween.SetEase(Ease.OutQuad);
            sequence.Append(tween);
            sequence.Join(_canvasGroup.DOFade(1, 0.3f).SetEase(Ease.OutQuart));

            return sequence;
        }

#if UNITY_EDITOR
        private void Reset()
        {
            if (_canvasGroup == null) _canvasGroup = GetComponentInChildren<CanvasGroup>();
            if (_windowTransform == null) _windowTransform = transform as RectTransform;
        }
#endif
    }
}