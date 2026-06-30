using Client;
using Client.Windows;
using Severex.Analytics;
using Severex.Tabs;
using Severex.Tools;
using UI;
using UnityEngine;


public class ShopTab : AClickableTab<Tabs>,IAutoInjectable
{
    [SerializeField] private AMonoPageAnimator _pageAnimator;
    [SerializeField] private TabButton _tabButton;
    
    [SerializeField] private ShopWindow _shopWindow; //yep, do u know other fast way?
    public override IPageAnimator PageAnimator => _pageAnimator;

    public override void SetActiveBadge(bool active)
    {
       
    }

    protected override void SetActiveView(bool active)
    {
        
    }

    protected override void SetActiveTab(bool active)
    {
        _tabButton.ActiveTab = active;
        
        if (active)
        {
            AnalyticsManager.GameMode = GameMode.None;
            _shopWindow.Initialize("main_icon");
        }
    }
}
