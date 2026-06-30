using System;
using DG.Tweening;
using Severex.Tabs;
using UnityEngine;

namespace Severex.Windows
{
    public class BaseWindowAnimatedPosWithDrag : BaseWindow
    {
        [Header("Animations")] 
        [SerializeField] protected RectTransform _windowTransform;

        [SerializeField] protected Side _showSide = Side.Top;
        [SerializeField] protected Side _hideSide = Side.Bottom;
        [SerializeField] protected float _multiplierPos = 1f;

        [SerializeField] private bool _drag;
        [SerializeField] private Vector2 _dragPos;
        private Rect _parentSize;
        private bool _inited;

        public override void InitializeWindow(WindowsManager manager) {
            base.InitializeWindow(manager);
            _windowTransform ??= GetComponent<RectTransform>();
        }
        
        private Rect GetParentSize {
            get {
                if (!_inited) {
                    _parentSize = ((RectTransform)transform.parent).rect;
                }

                return _parentSize;
            }
        }

        private Vector2 GetPos(Side side) {
            switch (side) {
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
        
        // public override void ShowFast() {
        //     _windowTransform.anchoredPosition = Vector2.zero;
        //     base.ShowFast();
        // }
        
        public override void HideFast() {
            _windowTransform.anchoredPosition = GetPos(_showSide);
            base.HideFast();
        }

        public override Sequence Show() {
            _windowTransform.anchoredPosition = GetPos(_showSide);
            _canvas.enabled = true;
            
            var sequence = DOTween.Sequence();
            
            var pos = _drag ? Vector2.zero + _dragPos : Vector2.zero;
            var tween = _windowTransform.DOAnchorPos(pos, 0.5f);
            tween.SetEase(Ease.OutQuad);
            sequence.Append(tween);
            if (_drag) {
                sequence.Append(_windowTransform.DOAnchorPos(Vector2.zero, 0.1f));
            }

            return sequence;
        }

        public override Sequence Hide()
        {
            _windowTransform.anchoredPosition = Vector2.zero;
            var sequence = DOTween.Sequence();

            var tween = _windowTransform.DOAnchorPos(GetPos(_hideSide), 0.3f);
            tween.SetEase(Ease.InQuad);

            sequence.Append(tween);
            sequence.AppendCallback(() => _canvas.enabled = false);

            return sequence;
        }

#if UNITY_EDITOR
        private void Reset() {
            if (_windowTransform == null) _windowTransform = transform as RectTransform;
        }
#endif
    }
}
