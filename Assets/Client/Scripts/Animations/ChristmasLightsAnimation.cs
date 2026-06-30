using System;
using DG.Tweening;
using Severex.Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;

public class ChristmasLightsAnimation : MonoBehaviour
{
    [SerializeField] private Image[] _lights;

    private Sequence _animation;

    
    public void StartAnimation()
    {
        _animation?.Kill(true);

        ResetImageState();
        
        _animation = DOTween.Sequence();

        foreach (var image in _lights)
        {
            _animation.Join(AnimateLights(image));
        }

        _animation.SetLoops(-1);
    }
    
    private Tween AnimateLights(Image icon)
    {
        var seq = DOTween.Sequence();

        seq.Append(icon.DOFade(0, 0.4f).SetEase(Ease.Linear));
        seq.Append(icon.DOFade(1, 0.4f).SetEase(Ease.Linear));

        return seq;

    }

    public void Dispose()
    {
        _animation?.Kill(true);
    }

    private void ResetImageState()
    {
        foreach (var l in _lights)
        {
            l.SetAlpha(1);
        }
    }
    

    private void OnDestroy()
    {
        _animation?.Kill(true);
    }
}