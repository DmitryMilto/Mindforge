using DG.Tweening;
using UnityEngine;

public class FlyBrainAnimation : ABrainAnimation
{
    [SerializeField] private RectTransform _brain;
    [SerializeField] private RectTransform _clouds;
    
    
    public override void StartAnimation()
    {
        _animation = DOTween.Sequence();
        _animation.Append(_clouds.DOAnchorPosX(-710, 8).SetEase(Ease.Linear));
        _animation.Join(BrainAnimation());
        
        
        
        _animation.AppendInterval(2); 
        _animation.SetLoops(-1);
    }
    
    public override void PrepareAnimation()
    {
        _clouds.anchoredPosition = new Vector2(0, _clouds.anchoredPosition.y);
        _brain.anchoredPosition = new Vector2(_brain.anchoredPosition.x,38);
    }

    private Tween BrainAnimation()
    {
        var seq = DOTween.Sequence();
        seq.Append(_brain.DOAnchorPosY(45, 2f).SetEase(Ease.Linear));
        seq.Append(_brain.DOAnchorPosY(38, 2f).SetEase(Ease.Linear));
        seq.Append(_brain.DOAnchorPosY(45, 2f).SetEase(Ease.Linear));
        seq.Append(_brain.DOAnchorPosY(38, 2f).SetEase(Ease.Linear));

        return seq;
    }
    
}
