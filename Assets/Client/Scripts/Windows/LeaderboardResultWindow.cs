using System;
using Client;
using DG.Tweening;
using Severex.Tools.Extensions;
using Severex.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class LeaderboardResultWindow : BaseWindowAnimatedPosAlpha
{
    [SerializeField] private StarsPanel _starsPanel;
    [SerializeField] private TextMeshProUGUI _description;
    [SerializeField] private TextMeshProUGUI _levelTitle;
    [SerializeField] private TextMeshProUGUI _levelSecondTitle;

    [Header("Animation")] [SerializeField] private RectTransform _arrowRect;
    [SerializeField] private RectTransform _fireworkRectTransform;
    [SerializeField] private Image _fillIcon;
    [SerializeField] private Image _lineIcon;

    private Sequence _animation;
    private bool _isWin;
    private int _countStars;
    private int _countStarsNeed;

    private Action _onClose;

    public void Initialize(bool isWin, int countStars, int countNeed, int previousLeagueId, int nowLeagueId, Action onClose)
    {
        _starsPanel.OnActivate();
        _onClose = onClose;
        _isWin = isWin;
        _countStars = countStars;
        _countStarsNeed = countNeed;
        if (_isWin)
        {
            _description.text = "leaderboard_result_description_1".Translate();
            _levelTitle.text = string.Format(GameConstants.LeagueNameKeyTemplate, previousLeagueId).Translate();
            _levelSecondTitle.text = string.Format(GameConstants.LeagueNameKeyTemplate, nowLeagueId).Translate();
        }
        else
        {
            var str = "<sprite=0>" + "<color=#2D3369>" + $"{countNeed - countStars}" + "</color>";
            _description.text = string.Format("leaderboard_result_description_2".Translate(), str);
            _levelTitle.text = string.Format(GameConstants.LeagueNameKeyTemplate, nowLeagueId).Translate();
        }

        PrepareAnimation();
    }


    private void PrepareAnimation()
    {
        _fillIcon.fillAmount = 0;
        _lineIcon.SetAlpha(0);
        _arrowRect.localRotation = Quaternion.Euler(new Vector3(0, 0, 90));
        _levelTitle.SetAlpha(1);
        _levelSecondTitle.SetAlpha(0);
        _fireworkRectTransform.localScale = Vector3.zero;
    }

    private void StartAnimation(bool isWin, int countStars, int countNeed)
    {
        _animation = DOTween.Sequence();

        var endValue = isWin ? 1 : (float)countStars / countNeed;
        var endValueArrow = isWin ? 180 :180 * endValue;

        _animation.Append(_fillIcon.DOFillAmount(endValue, 1).SetEase(Ease.InOutCubic));
        _animation.Join(_lineIcon.DOFade(1, 0.05f));
        _animation.Join(_arrowRect.DOLocalRotate(new Vector3(0, 0, 90 - endValueArrow), 1)
            .SetEase(Ease.InOutCubic));

        if (isWin)
        {
            _animation.Append(_levelTitle.DOFade(0, 0.4f));
            _animation.Join(_levelSecondTitle.DOFade(1, 0.4f));
            _animation.Join(_fireworkRectTransform.DOScale(1, 0.2f)
                .OnComplete(() =>
                    _fireworkRectTransform.DOScale(2, 30)
                        .OnComplete(() => _fireworkRectTransform.localScale = Vector3.zero)));
        }
    }

    public override void OnShowed()
    {
        base.OnShowed();
        StartAnimation(_isWin, _countStars, _countStarsNeed);
    }

    public override Sequence Close()
    {
        Dispose();
        return base.Close(_onClose);
    }

    private void Dispose()
    {
        _animation.Kill(true);
        _fireworkRectTransform.DOKill();
        _starsPanel.OnDeactivate();
    }
}