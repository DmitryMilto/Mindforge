using System;
using System.Linq;
using Client.Managers;
using Client.RemoteConfig;
using Client.Scripts.UI;
using Client.UI;
using DG.Tweening;
using Severex.Ads;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Store;
using Severex.Tabs;
using Severex.Tools;
using Severex.Tools.Extensions;
using Severex.Windows;
using SeverexLifeOpsModule;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using VContainer;


namespace Client.Windows
{
    public class MenuTab : AClickableTab<Tabs>,IAutoInjectable
    {
        [Inject] public  GameManager _gameManager;
        [Inject] public  CategoriesManager _categoriesManager;
        [Inject] public  ShopContainer _shopContainer;
        [Inject] public  AppData _appData;
        [Inject] public  WindowsManager _windowsManager;
        
        [SerializeField] private AMonoPageAnimator _pageAnimator;
        [SerializeField] private TabButton _tabButton;
        
        [SerializeField] private LivesPanel _livesPanel;
        [SerializeField] private LivesPanel _livesPanelTablet;
        [SerializeField] private StarsPanel _starsPanel;
        [SerializeField] private StarsPanel _starsPanelTablet;
        [SerializeField] private CrystalPanel _crystalPanel;
        [SerializeField] private CrystalPanel _crystalPanelTalet;
        [SerializeField] private Button _settingsButton;

        [SerializeField] private GameObject _topPanelPhone;
        [SerializeField] private GameObject _topPanelTablet;


        [SerializeField] private Button _leaderboardButton;
        [SerializeField] private GiftProgressView _giftProgress;

        [SerializeField] private TextMeshProUGUI _playButtonTitle;
        [SerializeField] private TextMeshProUGUI _playButtonSubTitle;

       
        [SerializeField] private Button _playButton;
        [SerializeField] private GiftMenuButton _giftButton;
        [SerializeField] private Button _shopButton;
        [SerializeField] private Button _noAdsButton;

        [SerializeField] private RectTransform _messageRectTransform;
        [SerializeField] private RectTransform _messageDailyRectTransform;
        [SerializeField] private TextMeshProUGUI _messageDailyCounter;

        [SerializeField] private Vector2 _middleCoordinate;
        [SerializeField] private Vector2 _leftCoordinate;

        
        [SerializeField] private Image _messageIcon;
        [SerializeField] private Image _messageTailIcon;
        [SerializeField] private Color _messageDefaultColor;
        [SerializeField] private Color _meessageLoveColor;

        [SerializeField] private GameObject _defaultIcon;
        [SerializeField] private GameObject _christmasIcon;
        
        [SerializeField] private CustomLifeOpsContainer _badgeEvent;
        [SerializeField] private ChristmasLightsAnimation _christmasLightsAnimation;
        


        private Sequence _continueShowing;
        private Sequence _logEventSeq;
        
        private void Start()
        {
            _settingsButton.onClick.AddListener(OnClickSettings);
            _leaderboardButton.onClick.AddListener(OnClickLeaderboard);
            _noAdsButton.onClick.AddListener(OnClickRemoveAds);

            _playButton.onClick.AddListener(OnClickPlayButton);
            _shopButton.onClick.AddListener(() =>
            {
                _windowsManager.OpenWindow<ShopWindow>().Initialize("present");
            });
            
           
            
            StoreManager.OnNoAdsChanged += OnNoAdsChanged;
            _categoriesManager.OnUpdated += UpdateView;
            ShopWindow.OnClosedWindow += UpdateView;
            
            if (Severex.Screen.Screen.IsTablet())
            {
                _livesPanelTablet.OnActivate();
                _starsPanelTablet.OnActivate();
                _crystalPanelTalet.OnActivate();
            }
            else
            {
                _livesPanel.OnActivate();
                _starsPanel.OnActivate();
                _crystalPanel.OnActivate();
            }
            
            _topPanelPhone.SetActive(!Severex.Screen.Screen.IsTablet());
            _topPanelTablet.SetActive(Severex.Screen.Screen.IsTablet());
            
            _christmasLightsAnimation.StartAnimation();
        }
        
        private void OpenMoreGamesWebView()
        {
            if (NetworkConnectionChecker.IsConnected)
            {
                AnalyticsManager.MoreAppsAction("main_screen");
                _windowsManager.OpenWindow<MoreGamesWebViewWindow>().Initialize();
            }
            else
            {
                _windowsManager.OpenWindow<OopsWindow>().Initialize(OpenMoreGamesWebView,
                    null,
                    GameConstants.Analytics.Params.NoInternerKey);
            }
        }


        
        private void OnNoAdsChanged(bool isNoAds)
        {
            UpdateView();
        }
        

        private void OnClickSettings()
        {
            _windowsManager.OpenWindow<SettingsWindow>().Initialize();
        }

        

        private void OnClickRemoveAds()
        {
            if (!NetworkConnectionChecker.IsConnected || !StoreManager.IsInitialized)
            {
                _windowsManager.OpenWindow<OopsWindow>().Initialize(OnClickRemoveAds,null,
                    GameConstants.Analytics.Params.NoInternerKey);
                return;
            }

            _windowsManager.OpenWindow<LoadingWindow>();

            StoreManager.BuyProduct(GameConstants.Products.RemoveAdsKey, GameConstants.PurchasePlacement.MainMenu,
                new BuyProductSink(GameConstants.Analytics.Params.NoAdsKey, GameConstants.Products.RemoveAdsKey),
                new[]
                {
                    new BuyProductSource(GameConstants.Analytics.Params.NoAdsKey, GameConstants.Products.RemoveAdsKey,
                        GameConstants.Analytics.Params.UnitKey, 1)
                },
                OnBoughtRemoveAds);
        }

        private void OnBoughtRemoveAds(bool success)
        {
            _windowsManager.Close<LoadingWindow>();

            if (success) UpdateView();
        }

        private void OnClickLeaderboard()
        {
            var menuWind = _windowsManager.GetWindow<MainMenuWindow>();
            menuWind.PreInitializeAnimation(AnimationWindowType.pos, Side.Left, Side.Left);
            var wnd = _windowsManager.GetWindow<LeaderboardMainWindow>();
            wnd.PreInitializeAnimation(AnimationWindowType.pos, Side.Right, Side.Right);
            wnd.Initialize();
            menuWind.Close();
            _windowsManager.ShowWindow(wnd);
        }

        private void OnClickPlayButton()
        {
            if (_gameManager.LevelProgress == null)
            {
                StartNewGame();
            }
            else
            {
                if (!_shopContainer.CanUseCurrencyCount(CurrencyType.Life))
                {
                    _windowsManager.OpenWindow<NotEnoughLivesWindow>()
                        .Initialize(GameConstants.AdsPlacement.MenuScreenNoLives, null, null);
                    return;
                }

                ContinueGame();
            }
        }


        private void StartNewGame()
        {
            transform.DOMoveY(transform.position.y + 650, 0.3f);

            _windowsManager.OpenWindow<ChooseCategoryWindow>().Initialize(() => transform.DOLocalMoveY(0, 0.3f));
        }
        
        private void ContinueGame()
        {
            AnalyticsManager.GameMode = GameMode.Classic;
            var currentProgress = _gameManager.LevelProgress;

            _gameManager.PrepareGame(currentProgress);
            
            AnalyticsManager.ContinueGame(currentProgress.Category, currentProgress.IsPremium,
                currentProgress.Questions[currentProgress.QuestionId].Key, currentProgress.QuestionId + 1,
                currentProgress.Timer);
            
            var placement = GameConstants.AdsPlacement.LevelStart;
            
            WhiteScreen.Instance.Show(() =>
            {
                var gameWindow = _windowsManager.GetWindow<GameWindow>();
                gameWindow.PreInitializeAnimation(AnimationWindowType.alpha, Side.Left, Side.Right);
                _windowsManager.ShowFastWindow(gameWindow);
                AdsManager.ShowInterstitial(placement, (res) =>
                {
                    WhiteScreen.Instance.Hide(() =>
                    {
                        _gameManager.StartGame();
                    });
                });
            });
        }

        private void UpdateView()
        {
            
            
            _noAdsButton.gameObject.SetActive(!StoreManager.IsNoAds);
            var playerLevel = AppData.PlayerLevel;
            var allCategoriesList = _categoriesManager.AllCategories.Values.ToList();
            var nextCategory = allCategoriesList.FirstOrDefault(category => category.OpenedFrom > playerLevel);

            _giftProgress.Initialize(playerLevel, nextCategory, allCategoriesList);

            UpdatePlayButtonTitles();
            _giftButton.UpdateView();
            

            var giftBtnEnabled = RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.bonus_gift_enabled);
            

            
            _messageRectTransform.gameObject.SetActive(!RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.strike_on));
            _messageDailyRectTransform.gameObject.SetActive(RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.strike_on));
            _messageDailyCounter.text = _appData.DayStreakCounter.ToString();
            

            if (giftBtnEnabled)
            {
                _messageRectTransform.anchoredPosition = new Vector2(_leftCoordinate.x,_messageRectTransform.anchoredPosition.y);
            }
            else
            {
                _messageRectTransform.anchoredPosition = new Vector2(_middleCoordinate.x,_messageRectTransform.anchoredPosition.y);
            }

            _messageTailIcon.color = _messageDefaultColor;
            _messageIcon.color = _messageDefaultColor;
            
            _defaultIcon.SetActive(!RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.christmas_on));
            _christmasIcon.SetActive(RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.christmas_on));
            
            _christmasLightsAnimation.gameObject.SetActive(RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.christmas_on));
            
            _badgeEvent?.UpdatedView();
        }

        private void UpdatePlayButtonTitles()
        {
            var hasProgress = _gameManager.LevelProgress != null;
            if (hasProgress)
            {
                var questionsCount = _gameManager.LevelProgress.Questions.Length;
                var level = _gameManager.LevelProgress.IsStarted[_gameManager.LevelProgress.QuestionId]
                    ? _gameManager.LevelProgress.QuestionId + 1
                    : _gameManager.LevelProgress.QuestionId;
                
                _playButtonTitle.text = "main_menu_continue_game_btn".Translate();
                _playButtonSubTitle.text = string.Format("main_menu_player_level_2".Translate(),
                    AppData.PlayerLevel+1,level,questionsCount);
            }
            else
            {
                _playButtonTitle.text = "main_menu_new_game_btn".Translate();
                _playButtonSubTitle.text = string.Format("main_menu_player_level_2".Translate(),AppData.PlayerLevel+1,0,5);
            }
        }
        

        
        
       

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
                UpdateView();
                

                AppData.IsDevStartAvailable = true; 
            }
        }
    }
}