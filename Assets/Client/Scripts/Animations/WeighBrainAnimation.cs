using DG.Tweening;
using UnityEngine;

public class WeighBrainAnimation : ABrainAnimation
{
    [SerializeField] private RectTransform _weigh;
    [SerializeField] private RectTransform _bottomLeg;
    [SerializeField] private RectTransform _eye;
    
    public override void StartAnimation()
    {
        _animation = DOTween.Sequence();
        
        _animation.Append(LegAnimation());
        _animation.Join(ArmAnimation());
        
        _animation.SetLoops(-1);

    }

    private Tween ArmAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_weigh.DOLocalRotate(new Vector3(0, 0, 5), 1f).SetEase(Ease.Linear));
        seq.Append(_weigh.DOLocalRotate(new Vector3(0, 0, -7), 2f).SetEase(Ease.Linear));
        seq.Append(_weigh.DOLocalRotate(new Vector3(0, 0, -1), 1f).SetEase(Ease.Linear));
        seq.Insert(2.5f, EyeAnimation());
        

        return seq;
    }

    private Tween LegAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_bottomLeg.DOLocalRotate(new Vector3(0, 0, 22), 0.17f).SetEase(Ease.Linear));
        seq.Append(_bottomLeg.DOLocalRotate(new Vector3(0, 0, 0), 0.17f).SetEase(Ease.Linear));
        seq.SetLoops(3);


        return seq;
    }

    private Tween EyeAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_eye.DOScaleY(0.4f, 0.15f));
        seq.AppendCallback(() =>
        {
            _eye.gameObject.SetActive(false);
        });
        seq.AppendInterval(0.3f);
        seq.AppendCallback(() =>
        {
            _eye.gameObject.SetActive(true);
        });
        seq.Append(_eye.DOScaleY(1f, 0.15f));


        return seq;
    }
    
    public override void PrepareAnimation()
    {
        _weigh.localRotation = Quaternion.Euler(new Vector3(0,0,-1));
        _bottomLeg.localRotation = Quaternion.Euler(new Vector3(0,0,0));
        _eye.localScale = Vector3.one;
    }
    
    
}
