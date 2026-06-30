using System;
using Client.RemoteConfig;
using Severex;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Windows;
using UI;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class UnlimittedLivesWindow : BaseWindowAnimatedPosAlpha
{
    [Inject] private LivesController _livesController;

    [SerializeField] private LivesPanel _livesPanel;
    [SerializeField] private Button _startButton;

    private Action _closeCallback;

    private void Start()
    {
        _startButton.onClick.AddListener(() =>
        {
            Close();
        });
    }

    public void Initialize(Action closeCallback)
    {
        var delta = DateTime.Now - DateTime.Today;
        var hoursFromRemote = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.unlim_time_add);
        var addedTime = (int)(hoursFromRemote * 60 - delta.TotalMinutes);

        _livesController.ActivateUnlimited(addedTime,false);
        _livesPanel.OnActivate();
        _closeCallback = closeCallback;
        AnalyticsManager.UnlimWindowShow();
        AnalyticsManager.UnlimStarted(addedTime);
    }
    
    public override void OnHided()
    {
        base.OnHided();
        _livesPanel.OnDeactivate();
        _closeCallback?.Invoke();
    }
    
}
