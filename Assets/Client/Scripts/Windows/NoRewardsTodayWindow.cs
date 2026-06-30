using System;
using DG.Tweening;
using Severex.Analytics;
using Severex.Windows;
using UnityEngine;
using UnityEngine.UI;

public class NoRewardsTodayWindow : BaseWindowAnimatedPosAlpha
{
    [SerializeField] private Button _okBtn;
    private Action _onClose;


    private void Start()
    {
        _okBtn.onClick.AddListener(() => Close());
    }

    public void Initialize(Action onClose)
    {
        AnalyticsManager.BonusGiftShow();
        _onClose = onClose;
    }

    public override Sequence Close()
    {
        AnalyticsManager.BonusGiftAction("no_gift_close");
        return Close(_onClose);
    }
}