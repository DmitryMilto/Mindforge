using System;
using Client;
using Client.RemoteConfig;
using Severex.Analytics;
using Severex.Localizations;
using Severex.RemoteConfig;
using Severex.Tools;
using Severex.Wrappers.StatusBar;
using UnityEngine;

public class MainMenuWindow : BaseWindowAnimatedMultiple
{
    [SerializeField] private TabSystem _tabSystem;
    private void Start()
    {
        _tabSystem.Initialize(_windowsManager);
        
        UpdateView();
        RemoteConfigManager<RemoteKey>.OnFetchComplete += (res) =>
        {
            if (res)
            {
                UpdateView();
            }
        };

        LocalizationManager.OnChangeLanguageEvent += UpdateView;
    }

    private void UpdateView()
    {
        _tabSystem.UpdateLockTabs();
    }

    public void Initialize()
    {
        _tabSystem.UpdateCurrentTab();
       
        AnalyticsManager.GameMode = GameMode.None;
    }

    public void SilentChangeTab(Tabs tab,bool needIgnoreEvent = false ,bool force = true)
    {
        UpdateView();
        AnalyticsManager.GameMode = GameMode.None;
        _tabSystem.SilentChangeTab(tab, force);
        if(tab == Tabs.Home && needIgnoreEvent)AnalyticsManager.ABTestIgnor("menu_first_show");
    }
    
}
