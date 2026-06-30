using DG.Tweening;
using Severex.Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;

public class GoGoGoBrainAnimation : ABrainAnimation
{
    [SerializeField] private RectTransform _leftLeg;
    [SerializeField] private RectTransform _rightLeg;
    [SerializeField] private RectTransform _leftArm;
    [SerializeField] private RectTransform _rightArm;
    [SerializeField] private RectTransform _gogoObject;
    [SerializeField] private RectTransform _mouth;
    [SerializeField] private RectTransform _brain;
    [SerializeField] private Image _blik;

    [SerializeField] private GameObject[] _eyes;

    private const float _timeOnPart = 0.35f;

    public override void StartAnimation()
    {
        _animation = DOTween.Sequence();

        _animation.Append(AllPartsAnimation(_rightLeg));
        _animation.Append(AllPartsAnimation(_leftLeg));
        _animation.Append(AllPartsAnimation(_rightLeg));

        _animation.AppendCallback(() =>
        {
            foreach (var eye in _eyes)
            {
                eye.SetActive(true);
            }
        });
        _animation.AppendInterval(0.7f);
        _animation.AppendCallback(() =>
        {
            foreach (var eye in _eyes)
            {
                eye.SetActive(false);
            }
        });
        
        _animation.Append(AllPartsAnimation(_leftLeg));
        _animation.Append(AllPartsAnimation(_rightLeg));
        _animation.Append(AllPartsAnimation(_leftLeg));
        
        _animation.AppendCallback(() =>
        {
            foreach (var eye in _eyes)
            {
                eye.SetActive(true);
            }
        });
        _animation.AppendInterval(0.7f);
        _animation.AppendCallback(() =>
        {
            foreach (var eye in _eyes)
            {
                eye.SetActive(false);
            }
        });
        
       
        _animation.SetLoops(-1);
    }

    private Tween AllPartsAnimation(RectTransform leg)
    {
        var seq = DOTween.Sequence();

        seq.Append(GoGoAnimation());
        seq.Join(ArmsAnimation());
        seq.Join(BrainAnimation());
        seq.Join(LegAnimation(leg));
        seq.Join(MouthAnimation());
        seq.Join(BlikAnimation());

        return seq;
    }

    private Tween BlikAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_blik.transform.DOScale(1, _timeOnPart));
        seq.Append(_blik.DOFade(0, _timeOnPart));
        seq.AppendCallback(() =>
        {
            _blik.transform.localScale = Vector3.zero;
            _blik.SetAlpha(1);
        });

        return seq;
    }

    private Tween BrainAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_brain.DOAnchorPosY(-3, _timeOnPart));
        seq.Append(_brain.DOAnchorPosY(0, _timeOnPart));

        return seq;
    }

    private Tween MouthAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_mouth.DOScale(new Vector3(0.8f,1), _timeOnPart));
        seq.Append(_mouth.DOScale(new Vector3(1f,0.5f), _timeOnPart));


        return seq;
    }

    private Tween GoGoAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_gogoObject.DOAnchorPosY(70, _timeOnPart));
        seq.Append(_gogoObject.DOAnchorPosY(60, _timeOnPart));

        return seq;
    }

    private Tween ArmsAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_leftArm.DOLocalRotate(new Vector3(0, 0, -10f), _timeOnPart, RotateMode.LocalAxisAdd));
        seq.Join(_rightArm.DOLocalRotate(new Vector3(0, 0, -8.2f), _timeOnPart, RotateMode.LocalAxisAdd));
        seq.Append(_leftArm.DOLocalRotate(new Vector3(0, 0, 10f), _timeOnPart, RotateMode.LocalAxisAdd));
        seq.Join(_rightArm.DOLocalRotate(new Vector3(0, 0, 8.2f), _timeOnPart, RotateMode.LocalAxisAdd));

        return seq;
    }

    private Tween LegAnimation(RectTransform leg)
    {
        var seq = DOTween.Sequence();

        seq.Append(leg.DOLocalRotate(new Vector3(0, 0, -30f), _timeOnPart, RotateMode.LocalAxisAdd));
        seq.Append(leg.DOLocalRotate(new Vector3(0, 0, 30f), _timeOnPart, RotateMode.LocalAxisAdd));

        return seq;
    }

    public override void PrepareAnimation()
    {
        _brain.anchoredPosition = new Vector2(0, 0);
        _gogoObject.anchoredPosition = new Vector2(0, 60);
        _leftArm.localRotation = Quaternion.Euler(180, 180, 83.4f);
        _rightArm.localRotation = Quaternion.Euler(180, 0, 70.6f);
        _rightLeg.localRotation = Quaternion.Euler(0, 180, 0);
        _leftLeg.localRotation = Quaternion.Euler(0, 0, 0);
        _mouth.localScale = new Vector3(1, 0.5f, 1);
        _animation.AppendCallback(() =>
        {
            foreach (var eye in _eyes)
            {
                eye.SetActive(false);
            }
        });
        _blik.transform.localScale = Vector3.zero;
        _blik.SetAlpha(1);
    }
}