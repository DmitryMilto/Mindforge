using System;
using System.Collections;
using System.Collections.Generic;
using Client;
using Client.UI;
using Client.Windows;
using DG.Tweening;
using Severex.Ads;
using Severex.Analytics;
using Severex.Store;
using Severex.Tools.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public enum ToggleIcon
{
    none,
    fire,
    flag
}

public class LoseDayStreakWindow : BaseWindowAnimatedMultiple, IDisposable
{
    [Inject] public  DayStreakManager _dayStreakManager;
    [Inject] public  AppData _appData;

    [SerializeField] private TextMeshProUGUI _streakTitle;

    [SerializeField] private ProgressToggle[] _toggles;
    [SerializeField] private TextMeshProUGUI[] _togglesTitles;

    [SerializeField] private Button _restoreButton;

    [SerializeField] private ColorType _disableColor;
    [SerializeField] private ColorType _enableColor;

    private Action _onCloseCallback;
    private Action _onRestoreStreakCallback;

    private Sequence _lightingElementSequence;

    private void Start()
    {
        _restoreButton.onClick.AddListener(RestoreStreak);
    }

    public void Dispose()
    {
        for (int i = 0; i < 7; i++)
        {
            _toggles[i].Dispose();
        }
        
        _restoreButton.onClick.RemoveListener(RestoreStreak);
        
        _lightingElementSequence?.Kill();
    }

    public void Initialize(Action onRestoreStreakCallback, Action onCloseCallback)
    {
        _onCloseCallback = onCloseCallback;
        _onRestoreStreakCallback = onRestoreStreakCallback;
        
        UpdateChildView();

        AnalyticsManager.LoseStreakDayShow();
    }

    protected override void OnCloseButtonClicked()
    {
        _dayStreakManager.UpdateStreakCounterTo(false);

        var hasStreak = _appData.DayStreakCounter;
      
        AnalyticsManager.LoseStreakDayAction("close", hasStreak);
        base.OnCloseButtonClicked();
    }
    
    public override Sequence Close()
    { 
        var hasStreak = _dayStreakManager.GetStreakNumber();
        _lightingElementSequence?.Kill();
        _toggles[hasStreak].SetActive(false, false);
        _toggles[hasStreak].Icon.color = _disableColor.Color;
        
        return base.Close(() => _onCloseCallback?.Invoke());
    }
    
    public override Sequence Show()
    {
        var sequence = DOTween.Sequence();

        sequence.Append(base.Show());
        sequence.AppendCallback(() =>
        {
            _lightingElementSequence?.Kill();
            _lightingElementSequence = EnableLightingLostDay();
        });

        return sequence;
    }

    private void UpdateChildView()
    {
        var hasStreak = _dayStreakManager.GetStreakNumber();
        var startDate = _appData.StartDayStreakDate;

        _streakTitle.text = _appData.DayStreakCounter.ToString();

        for (int i = 0; i < 7; i++)
        {
            _toggles[i].SetActive(i < hasStreak, true);
            _togglesTitles[i].text = ("increase_streak_wnd_week_" + (int)startDate.AddDays(i).DayOfWeek).Translate();
        }
    }
    
    public void SetActiveInput(bool status)
    {
        _restoreButton.interactable = status;
        _closeButton.interactable = status;
    }

    private void RestoreStreak()
    {
        SetActiveInput(false);
        
        var hasStreak = _appData.DayStreakCounter;
        AnalyticsManager.LoseStreakDayAction("ads", hasStreak);

        AdsManager.ShowRewardedOrInter(GameConstants.AdsPlacement.GetRestoreDayStreak, 
            (rewardResult) => 
            {
                if (rewardResult == RewardResult.Finished)
                {
                    OnRewardCompleted();
                }
                else if (rewardResult == RewardResult.Canceled)
                {
                    SetActiveInput(true);
                }
                else
                {
                    _windowsManager.OpenWindow<OopsWindow>().Initialize(
                        RestoreStreak,
                        () => { SetActiveInput(true); },
                        GameConstants.Analytics.Params.NoInternerKey);
                }
            });
    }
    
    private void OnRewardCompleted()
    {
        SetActiveInput(false);
        
        var hasStreak = _dayStreakManager.GetStreakNumber();
        _lightingElementSequence?.Kill();
        _toggles[hasStreak].SetActive(false, false);
        _toggles[hasStreak].Icon.color = _disableColor.Color;
        
        _dayStreakManager.UpdateStreakCounterTo(true);
        

        Close(() => {_onRestoreStreakCallback?.Invoke();});
    }

    private Sequence EnableLightingLostDay()
    {
        var sequence = DOTween.Sequence();
        var hasStreak = _dayStreakManager.GetStreakNumber();
        _toggles[hasStreak].SetActive(true, true);

        sequence.SetLoops(-1);
        
        sequence.Append(_toggles[hasStreak].Icon.DOColor(_enableColor.Color, 0.15f));
        sequence.Append(_toggles[hasStreak].Icon.DOColor(_disableColor.Color, 0.15f));

        sequence.AppendInterval(0.1f);
        
        sequence.Append(_toggles[hasStreak].Icon.DOColor(_enableColor.Color, 0.15f));
        sequence.Append(_toggles[hasStreak].Icon.DOColor(_disableColor.Color, 0.15f));
        
        sequence.AppendInterval(0.5f);
            
        return sequence;
    }
}
