using DG.Tweening;
using UnityEngine;

public class LoseBrainAnimation : ABrainAnimation
{
    [SerializeField] private RectTransform _rotationPart;
    [SerializeField] private RectTransform _shadow;
    [SerializeField] private RectTransform _mouth;
    [SerializeField] private RectTransform _leg;
    [SerializeField] private RectTransform _bottomLeg;
    [SerializeField] private GameObject[] _eyes;


    public override void StartAnimation()
    {
        _animation = DOTween.Sequence();

        _animation.Append(MouthAnimation());
        _animation.Join(RotateBrainAnimation());

        _animation.AppendInterval(0.7f);
        _animation.SetLoops(-1);
    }

    private Tween RotateBrainAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_rotationPart.DOLocalRotate(new Vector3(0, 0, 38), 1.2f).SetEase(Ease.InCubic));

        seq.Join(_shadow.DOScaleX(1.7f, 1.2f).SetEase(Ease.InCubic));
        seq.Join(_leg.DOAnchorPos(new Vector2(26.6f, -74.3f), 1.2f).SetEase(Ease.Linear));
        seq.Join(_bottomLeg.DOLocalRotate(new Vector3(0, 0, -16), 1.2f).SetEase(Ease.Linear));
        seq.AppendInterval(0.35f);
        seq.AppendCallback(() =>
        {
            foreach (var eye in _eyes)
            {
                eye.SetActive(false);
            }
        });
        seq.Append(_rotationPart.DOLocalRotate(new Vector3(0, 0, 0), 0.8f).SetEase(Ease.InCubic));
        seq.Join(_shadow.DOScaleX(1f, 0.8f).SetEase(Ease.InCubic));
        seq.Join(_leg.DOAnchorPos(new Vector2(25.5f, -80f), 0.8f).SetEase(Ease.Linear));
        seq.Join(_bottomLeg.DOLocalRotate(new Vector3(0, 0, -3), 0.8f).SetEase(Ease.Linear));
        seq.AppendCallback(() =>
        {
            foreach (var eye in _eyes)
            {
                eye.SetActive(true);
            }
        });

        return seq;
    }

    private Tween MouthAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_mouth.DOScale(new Vector2(0.7f, 1.5f), 1.5f).SetEase(Ease.Linear));
        seq.Append(_mouth.DOScale(new Vector2(0.7f, 0.75f), 0.3f).SetEase(Ease.Linear));
        seq.Append(_mouth.DOScale(new Vector2(1.5f, 0.55f), 0.4f).SetEase(Ease.Linear));

        return seq;
    }


    public override void PrepareAnimation()
    {
        _rotationPart.localRotation = Quaternion.Euler(0, 0, 0);
        _shadow.localScale = Vector3.one;
        _leg.anchoredPosition = new Vector2(25.5f, -80f);
        _bottomLeg.localRotation = Quaternion.Euler(new Vector3(0, 0, -3));
        _mouth.localScale = new Vector2(1.5f, 0.55f);

        foreach (var eye in _eyes)
        {
            eye.SetActive(true);
        }
    }
}