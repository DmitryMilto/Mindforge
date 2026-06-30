using System.Collections.Generic;
using DG.Tweening;
using Severex.Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;

public class StarBrainAnimation : ABrainAnimation
{
    [SerializeField] private List<Image> _stars;
    [SerializeField] private RectTransform _arm;
    [SerializeField] private RectTransform _mouth;
    [SerializeField] private GameObject[] _eyes;


    public override void StartAnimation()
    {
        _animation = DOTween.Sequence();
        _animation.Append(StarsAnimation());
        _animation.Append(ArmAnimation());
        
        
        
        _animation.AppendInterval(2); 
        _animation.SetLoops(-1);

    }

    private Tween ArmAnimation()
    {
        var seq = DOTween.Sequence();
        seq.Append(_arm.DOLocalRotate(new Vector3(0, 0, -8), 0.3f).SetEase(Ease.Linear));
        seq.Join(_mouth.DOScaleY(1, 0.3f).SetEase(Ease.Linear));
        seq.AppendCallback(() =>
        {
            foreach (var eye in _eyes)
            {
                eye.SetActive(false);
            }
        });
        seq.Append(_arm.DOLocalRotate(new Vector3(0, 0, -4), 0.2f).SetEase(Ease.Linear));
        seq.Append(_arm.DOLocalRotate(new Vector3(0, 0, -8), 0.2f).SetEase(Ease.Linear));
        seq.AppendCallback(() =>
        {
            foreach (var eye in _eyes)
            {
                eye.SetActive(true);
            }
        });
        seq.Append(_arm.DOLocalRotate(new Vector3(0, 0, 5), 0.3f).SetEase(Ease.Linear));
        seq.Join(_mouth.DOScaleY(0.7f, 0.3f).SetEase(Ease.Linear));

        return seq;
    }
    
    private Tween StarsAnimation()
    {
        var seq = DOTween.Sequence();
        var insertTime = 0f;
        var interval = 0.3f;
        var timeKoef = 1.3f;

        foreach (var star in _stars)
        {
            seq.Insert(insertTime, StarShow(star));
            insertTime += interval;
        }


        Tween StarShow(Image star)
        {
            var sequence = DOTween.Sequence();
            sequence.Append(star.transform.DOScale(2f, 0.4f*timeKoef));
            sequence.Insert(0.25f*timeKoef, star.DOFade(0, 0.15f*timeKoef));
            
            return sequence;
        }

        return seq;
    }

    public override void PrepareAnimation()
    {
        foreach (var star in _stars)
        {
            star.SetAlpha(1);
            star.transform.localScale = Vector3.zero;
        }

        _arm.localRotation = Quaternion.Euler(new Vector3(0, 0, 5));
        _mouth.localScale = new Vector3(1, 0.7f, 1);
        foreach (var eye in _eyes)
        {
            eye.gameObject.SetActive(true);
        }
    }
}
