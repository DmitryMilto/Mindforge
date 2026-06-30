using System;
using Client;
using Client.RemoteConfig;
using Severex.Ads;
using Severex.RemoteConfig;
using Severex.Tabs;
using Severex.Tools;
using Severex.Windows;

public class TabSystem : TabSystem<Tabs>
{
    private WindowsManager _windowsManager;
    protected override Tabs FirstTab => Tabs.Home;


    public void Initialize(WindowsManager windowsManager)
    {
        _windowsManager = windowsManager;
    }
    public void UpdateCurrentTab()
    {
        if (_nowTab == null) return;
        
        _nowTab.Activate();
    }
    
    public void UpdateLockTabs()
    {
        for (var i = 0; i < _tabs.Count; i++)
        {
            if (_tabs[i] is IDissabledTab tab)
            {
                tab.SetLockTabButton(!tab.IsActive);
            }
        }
    }
    
    protected override void InitializeTabs()
    {
        base.InitializeTabs();

        UpdateLockTabs();
    }
    
    
    public override void OnClickTab(ATab<Tabs> tab, bool withRepeat = true)
    {
        DDebug.Log($"[deep_check] _animationActive = {_animationActive}, tab = {tab}");
        if (_animationActive || tab == null) return;
        
        if (tab is IDissabledTab dissabledTab && !dissabledTab.IsActive)
        {
            dissabledTab.OnDisabledClicked();
            return;
        }
        
        if (_nowTab.Tab == Tabs.Shop)
        {
            if (AdsManager.IsRewardedReady())
            {
                if (RewardsAfterShopLogic.IsCanShowReward() && RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.bonus_gift_enabled))
                {
                    _windowsManager.OpenWindow<BonusGiftWindow>().Initialize(Continue);
                }
                else
                {
                    if (RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.bonus_gift_enabled) &&
                        AppData.LastWatchNoRewardsWnd.Date != DateTime.Now.Date && RewardsAfterShopLogic.CountRewardsForToday == 0)
                    {
                        _windowsManager.OpenWindow<NoRewardsTodayWindow>().Initialize(Continue);
                        AppData.LastWatchNoRewardsWnd = DateTime.Now.Date;
                    }
                    else
                    {
                        Continue();
                    }
                } 
            }
            else
            {
                Continue();
            }
          
        }
        else
        {
            Continue();
        }

        void Continue()
        {
            if (_tabs.Contains(tab))
            {
                ChangeTab(tab, withRepeat);
            }
        }
        
    }
}



public enum Tabs:byte
{
    Home = 0,
    Shop = 1,
    Challenge = 3,
    Daily = 4
}
