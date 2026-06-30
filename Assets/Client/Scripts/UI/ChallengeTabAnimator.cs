using Client.Windows;
using DG.Tweening;
using Severex.Tabs;
using UnityEngine;

public class ChallengeTabAnimator : AMonoPageAnimator
{
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private LeaderboardMainWindow _leaderboardMainWindow;
    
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
        _leaderboardMainWindow.OnStartHide();
        return DOTween.Sequence()
            .Append(_canvasGroup.DOFade(0, 0.2f))
            .AppendCallback(() =>
            {
                _leaderboardMainWindow.OnHided();
            });
        
    }

    public override Tween Show()
    {
        _leaderboardMainWindow.OnStartShow();
        _leaderboardMainWindow.TurnOnContentCanvasGroup();
        return DOTween.Sequence()
            .Append(_canvasGroup.DOFade(1, 0.2f))
            .AppendCallback(() => _canvasGroup.blocksRaycasts = true);
    }

    public override void Prepare()
    {
        gameObject.SetActive(true);
    }
}
