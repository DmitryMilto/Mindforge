using DG.Tweening;
using Severex.Tabs;
using Severex.Windows;
using UnityEngine;

public class BaseWindowAnimatedMultiple : BaseWindow
{
    [Header("Animations")] 
    [SerializeField] protected CanvasGroup _canvasGroup;
    [SerializeField] protected RectTransform _windowTransform;

    [SerializeField] protected Side _showSide = Side.Top;
    [SerializeField] protected Side _hideSide = Side.Bottom;
    [SerializeField] protected float _multiplierPos = 1f;

    protected Rect _parentSize;
    protected bool _inited;

    protected  AnimationWindowType _animationType;

    public override void InitializeWindow(WindowsManager manager) {
        base.InitializeWindow(manager);
        _windowTransform ??= GetComponent<RectTransform>();
    }

    public void PreInitializeAnimation(AnimationWindowType type,Side showSide,Side hideSide)
    {
        _animationType = type;
        _showSide = showSide;
        _hideSide = hideSide;
    }

    
    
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

    public override void HideFast()
    {
        var type = _animationType;
        switch (type)
        {
            case AnimationWindowType.alpha:
                HideFastByAlpha();
                break;
            case AnimationWindowType.pos: 
                HideFastByPos();
                break;
            default:
                base.HideFast();
                break;
        }
    }

    public override void ShowFast()
    {
        var type = _animationType;
        switch (type)
        {
            case AnimationWindowType.alpha:
                ShowFastByAlpha();
                break;
            case AnimationWindowType.pos:
                ShowFastByPos();
                break;
            default:
                base.ShowFast();
                break;
        }
    }

    public override Sequence Hide()
    {
        var sequence = DOTween.Sequence();

        var type = _animationType;
        switch (type)
        {
            case AnimationWindowType.alpha:
                sequence.Append(HideByAlpha());
                break;
            case AnimationWindowType.pos:
                sequence.Append(HideByPos());
                break;
            default:
                sequence.Append(base.Hide());
                break;
        }
        return sequence;
    }

    public override Sequence Show()
    {
        var sequence = DOTween.Sequence();

        var type = _animationType;
        switch (type)
        {
            case AnimationWindowType.alpha:
                sequence.Append(ShowByAlpha());
                break;
            case AnimationWindowType.pos:
                sequence.Append(ShowByPos());
                break;
            default:
                ShowFastByAlpha();
                ShowFastByPos();
                sequence.Append(base.Show());
                break;
        }
        
        
        return sequence;
    }

#region Alpha
    private Sequence ShowByAlpha()
    {
        _windowTransform.anchoredPosition = Vector2.zero;
        var sequence = DOTween.Sequence();
        sequence.Append(base.Show());
        sequence.Append(_canvasGroup.DOFade(1, 0.3f).SetEase(Ease.OutQuad));
        return sequence;
    }

    private Sequence HideByAlpha()
    {
        var sequence = DOTween.Sequence();
        sequence.Append(_canvasGroup.DOFade(0, 0.3f).SetEase(Ease.InQuad));
        sequence.Append(base.Hide());
        return sequence;
    }

    private void ShowFastByAlpha()
    {
        base.ShowFast();
        _windowTransform.anchoredPosition = Vector2.zero;
        _canvasGroup.alpha = 1;
    }

    private void HideFastByAlpha()
    {
        base.HideFast();
        _canvasGroup.alpha = 0;
    }
    


    #endregion
#region Pos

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

        private void HideFastByPos()
        {
            base.HideFast();
            
            _windowTransform.anchoredPosition = GetPos(_hideSide);
        }

        private  void ShowFastByPos()
        {
            _canvasGroup.alpha = 1;
            _windowTransform.anchoredPosition = Vector2.zero;
            base.ShowFast();
        }

        private Sequence HideByPos()
        {
            _windowTransform.anchoredPosition = Vector2.zero;
            var sequence = DOTween.Sequence();

            var tween = _windowTransform.DOAnchorPos(GetPos(_hideSide), 0.3f);
            tween.SetEase(Ease.OutQuad);

            sequence.Append(tween);
            sequence.Append(base.Hide());
            return sequence;
        }

        private Sequence ShowByPos()
        {
            _canvasGroup.alpha = 1;
            _windowTransform.anchoredPosition = GetPos(_showSide);
            var sequence = DOTween.Sequence();
            sequence.Append(base.Show());

            var tween = _windowTransform.DOAnchorPos(Vector2.zero, 0.3f);
            tween.SetEase(Ease.OutQuad);
            

            sequence.Append(tween);
            return sequence;
        }
    

#endregion
    

#if UNITY_EDITOR
    private void Reset()
    {
        if (_canvasGroup == null) _canvasGroup = GetComponentInChildren<CanvasGroup>();
    }
#endif
    
    
    
}

public enum AnimationWindowType
{
    alpha = 0,
    pos = 1,
    none = 255,
}
