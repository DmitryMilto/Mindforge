using System.Collections;
using Client;
using DG.Tweening;
using Severex.Tabs;
using Severex.Tools;
using UnityEngine;
using VContainer;


public class HomePageAnimator : AMonoPageAnimator,IAutoInjectable
{
    [Inject] public AppData _appData;
    
    [SerializeField] private CanvasGroup _canvasGroup;
    
    [SerializeField] private RectTransform _brainIconRectTransform;
    [SerializeField] private RectTransform _messageRectTransform;

    public override void HideFast()
    {
        _canvasGroup.blocksRaycasts = false;
        _canvasGroup.alpha = 0;
    }

    public override void ShowFast()
    {
        _canvasGroup.blocksRaycasts = true;
        _canvasGroup.alpha = 1;
    }

    public override Tween Hide()
    {
        _canvasGroup.blocksRaycasts = false;
        return DOTween.Sequence()
            .Append(_canvasGroup.DOFade(0, 0.2f));
        
    }

    public override Tween Show()
    {
        return DOTween.Sequence()
            .Append(_canvasGroup.DOFade(1, 0.2f))
            .Append(ShowAnimation())
            .AppendCallback(() => _canvasGroup.blocksRaycasts = true);
    }

    public override void Prepare()
    {
        gameObject.SetActive(true);
        PrepareAnimationIfNeed();
    }
    
    private void PrepareAnimationIfNeed()
    {
        if (_appData.IsShowedLogoMainScreen) return;
        _brainIconRectTransform.localScale = Vector3.zero;
        _messageRectTransform.localScale = Vector3.zero;
    }
    
    private Sequence ShowAnimation()
    {
        var sequence = DOTween.Sequence();

        if (!_appData.IsShowedLogoMainScreen) sequence.Append(_brainIconRectTransform.DOScale(1, 0.3f));
        if (!_appData.IsShowedLogoMainScreen) sequence.Append(_messageRectTransform.DOScale(1, 0.3f));
        sequence.OnComplete(() =>
        {
            _appData.IsShowedLogoMainScreen = true;
        });
        return sequence;
    }
}
