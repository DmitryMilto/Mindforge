using Client.Leaderboard;
using Client.RemoteConfig;
using DG.Tweening;
using Severex;
using Severex.Ads;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Tabs;
using Severex.Tools;
using Severex.Windows;
using SeverexLifeOpsModule;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Client.Windows
{
    public class LeaderboardWinWindow : BaseWindowAnimatedMultiple, IAutoInjectable
    {
        [Inject] public LeaderboardManager _leaderboardManager;
        [Inject] public  LivesController _livesController;

        [Header("Top Panel:")]
        [SerializeField] private Button _homeButton;
        [SerializeField] private Button _settingsButton;

        [Header("Content:")]
        [SerializeField] private LeaderboardView _leaderboardView;
        
        [Header("Bottom Panel:")] 
        [SerializeField] private Button _nextGameButton;

        public void Initialize()
        {
            _leaderboardView.Initialize(_leaderboardManager.LeaderboardInfo,OpenLeaderboardMapWindow);
            
            Subscribe();
            
            AnalyticsManager.LeaderboardShow("game_screen");
        }

        private void Subscribe()
        {
            _homeButton.onClick.AddListener(OnClickHomeButton);
            _settingsButton.onClick.AddListener(OnClickSettingsButton);
            _nextGameButton.onClick.AddListener(OnClickNextGameButton);
        }
        
        private void Unsubscribe()
        {
            _homeButton.onClick.RemoveListener(OnClickHomeButton);
            _settingsButton.onClick.RemoveListener(OnClickSettingsButton);
            _nextGameButton.onClick.RemoveListener(OnClickNextGameButton);
        }

        private void OnClickHomeButton()
        {
            _contentCanvasGroup.blocksRaycasts = false;
            AnalyticsManager.LeaderboardAction(GameConstants.Analytics.Params.MainScreenKey);
            AnalyticsManager.GameMode = GameMode.None;

            if (!RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.no_lives_inter) && _livesController.Count == 0)
            {

                if (LifeOpsManager.IsNeedShowStartPopup)
                {
                   
                    var menuWindow = _windowsManager.GetWindow<MainMenuWindow>();
                    menuWindow.PreInitializeAnimation(AnimationWindowType.alpha,Side.Left,Side.Right);
                    menuWindow.SilentChangeTab(Tabs.Home);
                    _windowsManager.ShowFastWindow(menuWindow);
                    _windowsManager.CloseFast(this);
                    LifeOpsManager.ShowActiveEvent();
                }
                else
                {
                    Continue();
                }

              
            }
            else
            {
                var placement = GameConstants.AdsPlacement.BackToMain;
                WhiteScreen.Instance.Show(() =>
                {
                    var menuWindow = _windowsManager.GetWindow<MainMenuWindow>();
                    menuWindow.PreInitializeAnimation(AnimationWindowType.alpha,Side.Left,Side.Right);
                    menuWindow.SilentChangeTab(Tabs.Home);
                    _windowsManager.ShowFastWindow(menuWindow);
                    _windowsManager.CloseFast(this);
                    AdsManager.ShowInterstitial(placement, (res) =>
                    {
                        WhiteScreen.Instance.Hide(()=>LifeOpsManager.ShowActiveEvent());
                    });
                });
            }
            
            
            
            void Continue()
            {
                var menuWindow = _windowsManager.GetWindow<MainMenuWindow>();
                menuWindow.PreInitializeAnimation(AnimationWindowType.alpha,Side.Left,Side.Right);
                menuWindow.SilentChangeTab(Tabs.Home);
                _windowsManager.Close(this);
                _windowsManager.OpenWindow<MainMenuWindow>();
            }
            
        }
        
        private void OpenLeaderboardMapWindow()
        {
            PreInitializeAnimation(AnimationWindowType.pos,Side.Left,Side.Left);
            Close();
            var wnd = _windowsManager.GetWindow<LeaderboardMapWindow>();
            wnd.PreInitializeAnimation(AnimationWindowType.pos,Side.Right,Side.Right);
            wnd.Initialize(() =>
            {
                var wnd1 = _windowsManager.GetWindow<LeaderboardMapWindow>();
                wnd1.PreInitializeAnimation(AnimationWindowType.pos,Side.Right,Side.Right);
                
                
                var leaderboardMainWindow = _windowsManager.GetWindow<LeaderboardWinWindow>();
                leaderboardMainWindow.PreInitializeAnimation(AnimationWindowType.pos,Side.Left,Side.Left);
                leaderboardMainWindow.Initialize();
                
                wnd1.Close();
                _windowsManager.ShowWindow(leaderboardMainWindow);
            });
            _windowsManager.ShowWindow(wnd);
        }
        
        private void OnClickSettingsButton()
        {
            _windowsManager.OpenWindow<SettingsWindow>().Initialize();
        }
        
        private void OnClickNextGameButton()
        {
            AnalyticsManager.LeaderboardAction(GameConstants.Analytics.Params.NextLevelKey);
            
            if (LifeOpsManager.IsNeedShowStartPopup)
            {
                var menuWnd = _windowsManager.GetWindow<MainMenuWindow>();
                menuWnd.SilentChangeTab(Tabs.Home);
                _windowsManager.ShowFastWindow(menuWnd);
                _windowsManager.CloseFast(this);
                LifeOpsManager.ShowActiveEvent();
            }
            else
            {
                _windowsManager.OpenWindow<ChooseCategoryWindow>().Initialize(() =>
                {
                    Close();
                },onStartHideNeedOnlyIfStartGame:true);
            }
        }

        public override void OnStartHide()
        {
            base.OnStartHide();

            Unsubscribe();
        }

        public override void OnHided()
        {
            base.OnHided();

            _leaderboardView.Dispose();
        }
        
        public override void OnShowed()
        {
            var seq = DOTween.Sequence();
            seq.Append(_leaderboardView.GetAutoScrollAnimation());
            seq.AppendCallback(() => { base.OnShowed(); });
        }
    }
}