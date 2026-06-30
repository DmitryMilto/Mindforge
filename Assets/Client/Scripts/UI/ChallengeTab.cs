using System.Collections;
using Client;
using Client.Windows;
using Severex.Analytics;
using Severex.Tabs;
using Severex.Tools;
using UI;
using UnityEngine;
using VContainer;

public class ChallengeTab : AClickableTab<Tabs>,IAutoInjectable
{
   // [Inject] private readonly DiContainer _diContainer;
    
    [SerializeField] private AMonoPageAnimator _pageAnimator;
    [SerializeField] private TabButton _tabButton;
    
    [SerializeField] private LeaderboardMainWindow _leaderboardMainWindow;


    private bool _isInjected;
    public override IPageAnimator PageAnimator => _pageAnimator;

    public override void SetActiveBadge(bool active)
    {
       
    }

    protected override void SetActiveView(bool active)
    {
        
    }

    protected override void SetActiveTab(bool active)
    {
        if (!_isInjected)
        {
            InstantiateManager.Inject(_leaderboardMainWindow);
            _isInjected = true;
        }
        _tabButton.ActiveTab = active;
        _leaderboardMainWindow.Initialize();
        if (active)
        {
            AnalyticsManager.GameMode = GameMode.None;
            AnalyticsManager.LeaderboardShow("tap_bar");
        }
    }
}
