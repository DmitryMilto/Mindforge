using System;
using System.Collections;
using System.Collections.Generic;
using Client;
using Client.UI;
using DG.Tweening;
using Severex.Analytics;
using Severex.Tools.Extensions;
using Severex.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public enum IncreseStreakWindowState
{
    none,
    increase,
    finish_start,
    finish_end,
}

public class IncreaseDayStreakWindow : BaseWindowAnimatedPos, IDisposable
{
    [Inject] public  DayStreakManager _dayStreakManager;
    [Inject] public  AppData _appData;
    [Inject] public  ShopContainer _shopContainer;
    
    private AdditionalViewController _additionalViewController => AdditionalViewController.Instance;

    [SerializeField] private CrystalPanel _crystalPanel;
    [SerializeField] private CanvasGroup _crystalCanvasGroup;
    
    [SerializeField] private TextMeshProUGUI _streakTitle;

    [SerializeField] private Image _brainImage;
    
    [SerializeField] private ProgressToggle[] _toggles;
    [SerializeField] private TextMeshProUGUI[] _togglesTitles;
    [SerializeField] private CanvasGroup _togglesCanvasGroup;

    [SerializeField] private TextMeshProUGUI _subDescription;

    [SerializeField] private TextMeshProUGUI _tapToContinueTitle;

    [SerializeField] private TextMeshProUGUI _rewardCounter;
    [SerializeField] private CanvasGroup _rewardCanvasGroup;
    [SerializeField] private RectTransform _crystalTransform;
    [SerializeField] private Image _crystalImage;

    [SerializeField] private ChangeResourcesViewElements<IncreseStreakWindowState, Sprite> _brainImages;

    private IncreseStreakWindowState _windowState;
    private Action _onCloseCallback;
    
    private Sequence _changeWinState;
    private bool _changedWinState;
    
    public void Dispose()
    {
        for (int i = 0; i < 7; i++)
        {
            _toggles[i].Dispose();
        }
    }

    protected override void OnCloseButtonClicked()
    {
        var hasStreak = _dayStreakManager.GetStreakNumber();

        if(hasStreak == 7 && !_changedWinState)
        {
            _changeWinState?.Kill();
            _changeWinState = UpdateWinState();
            _changedWinState = true;
        }
        else
        {
            base.OnCloseButtonClicked();
        }
    }

    public void Initialize(Action onCloseCallback)
    {
        _onCloseCallback = onCloseCallback;
        _windowState = IncreseStreakWindowState.increase;
        
        _crystalPanel.OnActivate();
        
        UpdateChildView();

        var streakCounter = _appData.DayStreakCounter;
        AnalyticsManager.IncreaseStreakDayShow(streakCounter);
    }

    public override Sequence Show()
    {
        var sequence = DOTween.Sequence();

        _tapToContinueTitle.SetAlpha(0f);
        
        var hasStreak = _dayStreakManager.GetStreakNumber();
        
        sequence.Append(base.Show());
        sequence.AppendInterval(0.3f);
        sequence.Append(_toggles[hasStreak - 1].transform.DOScale(1.3f, 0.2f));
        sequence.Append(_toggles[hasStreak - 1].transform.DOScale(0.9f, 0.2f));
        sequence.AppendCallback(() => _toggles[hasStreak - 1].SetActive(true, true));
        sequence.Append(_toggles[hasStreak - 1].transform.DOScale(1f, 0.15f));

        sequence.Append(_tapToContinueTitle.DOFade(1f, 0.3f));

        return sequence;
    }

    private Sequence UpdateWinState()
    {
        var sequence = DOTween.Sequence();

        SetInteractable(false);
        
        sequence.Append(_tapToContinueTitle.DOFade(0f, 0.3f));
        
        sequence.Append(_crystalCanvasGroup.DOFade(1f, 0.3f));
        sequence.Join(_togglesCanvasGroup.DOFade(0f, 0.3f));
        sequence.Join(_subDescription.DOFade(0f, 0.3f));

        sequence.Join(_rewardCanvasGroup.DOFade(1, 0.3f));
        
        sequence.Append(_tapToContinueTitle.DOFade(1f, 0.3f));

        sequence.AppendCallback(() => SetInteractable(true));
        
        return sequence;
    }
    
    public override Sequence Close()
    {
        var sequence = DOTween.Sequence();

        var hasStreak =_dayStreakManager.GetStreakNumber();
        if(hasStreak == 7)
        {
            sequence.Append(FlySubRewardToPanel());
            sequence.AppendInterval(0.3f);
        }
        
        sequence.Append(_tapToContinueTitle.DOFade(0f, 0.3f));
        sequence.Append(base.Close());
        sequence.AppendCallback(() =>
        {
            _crystalPanel.OnDeactivate();
            _onCloseCallback?.Invoke();
        });

        return sequence;
    }

    private void UpdateChildView()
    {
        var hasStreak = _dayStreakManager.GetStreakNumber();
        var startDate = _appData.StartDayStreakDate;

        _windowState = _dayStreakManager.CurrentDayStreakState == DayStreakState.finish_streak 
                       || _dayStreakManager.CurrentDayStreakState == DayStreakState.finish_streak_one 
                       || _dayStreakManager.CurrentDayStreakState == DayStreakState.finish_streak_more
            ? IncreseStreakWindowState.finish_start
            : IncreseStreakWindowState.increase;

        _streakTitle.text = _appData.DayStreakCounter.ToString();

        for (int i = 0; i < 7; i++)
        {
            _toggles[i].SetActive(i < hasStreak - 1, true);
            _togglesTitles[i].text = ("increase_streak_wnd_week_" + (int)startDate.AddDays(i).DayOfWeek).Translate();
        }

        _brainImage.sprite = _brainImages.ReturnResource(_windowState, IncreseStreakWindowState.none);

        _crystalCanvasGroup.alpha = 0f;

        _rewardCounter.text = _dayStreakManager.StreakWeekReward.ToString();

        _rewardCanvasGroup.alpha = 0;
    }
    
    private Sequence FlySubRewardToPanel()
    {
        var sequence = DOTween.Sequence();

        var movableItems = _additionalViewController.MovableAdditionalItemController
            .InitializeMovableItems(new List<(RectTransform, Image)>()
            {
                new (){ Item1 = _crystalTransform, Item2 = _crystalImage }
            });
        var endPos = _crystalPanel.MoveTo;

        if(movableItems != null)
        {
            sequence.Append(movableItems[0].CanvasFadeItem(1f, 0f));
            sequence.AppendCallback(() =>
            {
                _crystalImage.SetAlpha(0);
            });
            sequence.Append(movableItems[0].MoveItem(endPos.position, 0.5f));
            sequence.Join(movableItems[0].ScaleMovementItem(0.6f, 0.5f));
            sequence.Join(_rewardCounter.DOFade(0f, 0.3f));
            
            sequence.Insert(sequence.Duration() - 0.1f, movableItems[0].CanvasFadeItem(0f, 0.1f));
            
            sequence.AppendCallback(() =>
            {
                _shopContainer.UpdateVisible(CurrencyType.Crystals);
                _additionalViewController.MovableAdditionalItemController.DespawnMovableItem(movableItems[0]);
            });
        }

        return sequence;
    }

    private void SetInteractable(bool setStatus)
    {
        _closeButton.interactable = setStatus;
    }
}
