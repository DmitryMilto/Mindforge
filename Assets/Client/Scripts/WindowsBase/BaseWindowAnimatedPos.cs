using DG.Tweening;
using Severex.Tabs;
using UnityEngine;

namespace Severex.Windows
{
    public class BaseWindowAnimatedPos : BaseWindow
    {
        [Header("Animations")]
        [SerializeField] protected RectTransform _windowTransform;

        [SerializeField] protected Side _showSide = Side.Top;
        [SerializeField] protected Side _hideSide = Side.Bottom;
        [SerializeField] protected float _multiplierPos = 1f;

        protected Rect _parentSize;
        protected bool _inited;

        public override void InitializeWindow(WindowsManager manager) {
            base.InitializeWindow(manager);
            _windowTransform ??= GetComponent<RectTransform>();
        }
        
        public void PreInitializeAnimation(Side showSide,Side hideSide)
        {
            _showSide = showSide;
            _hideSide = hideSide;
        }
        
        protected Rect GetParentSize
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

        protected Vector2 GetPos(Side side)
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

        public override void ShowFast()
        {
            _windowTransform.anchoredPosition = Vector2.zero;
            base.ShowFast();
        }

        public override Sequence Hide()
        {
            var sequence = DOTween.Sequence();

            _windowTransform.anchoredPosition = Vector2.zero;
            var tween = _windowTransform.DOAnchorPos(GetPos(_hideSide), 0.3f);
            tween.SetEase(Ease.OutQuad);

            sequence.Append(tween);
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
            return sequence;
        }

#if UNITY_EDITOR
        private void Reset()
        {
            if (_windowTransform == null) _windowTransform = transform as RectTransform;
        }
#endif
    }
}