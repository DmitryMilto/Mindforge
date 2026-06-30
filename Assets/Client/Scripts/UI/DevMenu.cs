using System;
using System.Collections.Generic;
using System.Linq;
using Client;
using Client.Core;
using Client.Leaderboard;
using Client.Managers;
using Client.RemoteConfig;
using Client.Windows;
using LunarConsolePlugin;
using RoadMap;
using Severex;
using Severex.Ads.DevTools;
using Severex.Analytics;
using Severex.DataManager.Provider;
using Severex.Localizations;
using Severex.Notifications;
using Severex.RemoteConfig;
using Severex.Tabs;
using Severex.Tools;
using Severex.Tools.Extensions;
using Severex.Windows;
using Severex.Wrappers.StatusBar;
using TMPro;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using VContainer;
using Random = UnityEngine.Random;

public class DevMenu : MonoBehaviour
{
    [Inject] public  ShopContainer _shopContainer;
    [Inject] public  LivesController _livesController;
    [Inject] public  LeaderboardManager _leaderboardManager;
    [Inject] public  WindowsManager _windowsManager;
    [Inject] public  CategoriesManager _categoriesManager;
    [Inject] public  AppData _appData;
    [Inject] public  GameManager _gameManager;

    [SerializeField] private GameObject _openedPanel;
    [SerializeField] private GameObject _background;

    [SerializeField] private Button _showBtn;
    [SerializeField] private Button _hideBtn;
    [SerializeField] private Button _addCrystals;
    [SerializeField] private Button _spendCrystals;
    [SerializeField] private Button _addLife;
    [SerializeField] private Button _spendLife;
    [SerializeField] private Button _addScore;
    [SerializeField] private Button _spendScore;
    [SerializeField] private Button _spendCoins;
    [SerializeField] private Button _addCoins;
    [SerializeField] private Button _increaseLevel;
    [SerializeField] private Button _openSpecialGift;
    [SerializeField] private Button _openFreeGems;
    [SerializeField] private RangeSlider _rangeSlider;
    [SerializeField] private Toggle _toggleReward;
    [SerializeField] private Toggle _toggleInter;
    [SerializeField] private Toggle _toggleAds;
    [SerializeField] private Button _adsToolsButton;
    [SerializeField] private Button _openCloseButtonLifeOps;
    [SerializeField] private Button _simulationBattlesButton;
    [SerializeField] private TMP_Dropdown _categoriesDropDown;
    [SerializeField] private TMP_InputField _inputQuestionNumber;
    [SerializeField] private Button _startGame;
    [SerializeField] private Button _addOffer;
    [SerializeField] private Button _removeOffer;
    [SerializeField] private Button _buyOffer;
    [SerializeField] private Button _skipOffer;
    [SerializeField] private Slider _swipeSlider;
    [SerializeField] private TextMeshProUGUI _value;
    [SerializeField] private Button _rateUs;
    [SerializeField] private Button _setMaxValueBtn;
    [Header("Restore timer:")] 
    [SerializeField] private Button _buttonSetRestoreLiveTimerSmall;
    [SerializeField] private Button _buttonSetRestoreLiveTimerDefault;
    
    [Header("StatusBar:")] 
    [SerializeField] private Button _buttonStatusBarShow;
    [SerializeField] private Button _buttonStatusBarHide;
    [SerializeField] private Button _buttonStatusBarSetBlack;
    [SerializeField] private Button _buttonStatusBarSetLight;
   
    [Header("Native Locale:")] 
    [SerializeField] private TMP_Text _textNativeLocaleVal;

    
    private bool _isStartingGame;

    public static int AnswerPercentMin { get; private set; } = 40;
    public static int AnswerPercentMax { get; private set; } = 95;

    

#if RT_DEV
    private void Start()
    {
        _showBtn.onClick.AddListener(Show);
        _hideBtn.onClick.AddListener(Hide);
        _addCrystals.onClick.AddListener(AddCoins);
        _spendCrystals.onClick.AddListener(SpendCoins);
        _addLife.onClick.AddListener(AddLife);
        _spendLife.onClick.AddListener(SpendLife);
        _addScore.onClick.AddListener(AddScore);
        _spendScore.onClick.AddListener(SpendScore);
        _increaseLevel.onClick.AddListener(IncreaseLevel);
        _setMaxValueBtn.onClick.AddListener(() =>
        {
            var selectName = _categoriesDropDown.captionText.text;
            var category = _categoriesManager.AllCategories
                .FirstOrDefault((c) => c.Value.Name == selectName).Value;

            var categoryKey = category.Key;

            var maxCount = _appData.GetCategoryMaxQuestionClassicMode(AppData.ClassicServerGroup)[categoryKey];
            
            _appData.SetCategoryState(categoryKey, maxCount/5);
        });
        _rateUs.onClick.AddListener(() =>
        {
            _gameManager.ShowRateUsAfterEndLevel( () =>
            {
                DDebug.Log("RateUs");
            });
        });
        _toggleReward.onValueChanged.AddListener((state) => { AppData.SkipReward = state; });
        _toggleInter.onValueChanged.AddListener((state) => { AppData.SkipInter = state; });
        _toggleAds.onValueChanged.AddListener((state) => { AppData.TurnOffInterstitial = state; });

        _openSpecialGift.onClick.AddListener(() => { _windowsManager.OpenWindow<SpecialGiftWindow>().Initialize(); });
        _openFreeGems.onClick.AddListener(() => { _windowsManager.OpenWindow<FreeGemsWindow>().Initialize(null); });
        _startGame.onClick.AddListener(OnClickStartGame);

        _adsToolsButton.onClick.AddListener(AdsDevPanel.Open);
        _openCloseButtonLifeOps.onClick.AddListener(DevLifeOpsPanel.Open);
        
        _swipeSlider.onValueChanged.AddListener(OnSliderSwipeUpdate);
        
        //StatusBar
        _buttonStatusBarHide.onClick.AddListener(OnClickStatusBarHide);
        _buttonStatusBarShow.onClick.AddListener(OnClickStatusBarShow);
        _buttonStatusBarSetBlack.onClick.AddListener(OnClickStatusBarSetBlack);
        _buttonStatusBarSetLight.onClick.AddListener(OnClickStatusBarSetLight);
        //Restore live timer
        _buttonSetRestoreLiveTimerSmall.onClick.AddListener(OnClickSetRestoreLiveTimerSmall);
        _buttonSetRestoreLiveTimerDefault.onClick.AddListener(OnClickSetRestoreLiveTimerDefault);
        
        Hide();
    }

    #region NativeLocale

    private void RefreshLanguage()
    {
        
    }
    

    #endregion
    

    private void OnClickStartGame()
    {
       /* DDebug.Log("[Dev Menu] OnClickStartGame");

        if (!_isStartingGame)
        {
            _gameManager.DisposeGameplay();
            
            _isStartingGame = true;
            var levelNumber = int.Parse(_inputQuestionNumber.text) / 5;
            var questionNumber = int.Parse(_inputQuestionNumber.text) % 5;
            var selectName = _categoriesDropDown.captionText.text;
            var category = _categoriesManager.AllCategories
                .FirstOrDefault((c) => c.Value.Name == selectName).Value;

            var categoryKey = category.Key;


            var isExistLevel = _appData.IsExistLevel(categoryKey, levelNumber);

            BaseWindow loadingWindow = null;

            Hide();
            
            if (!isExistLevel)
            {
                loadingWindow = _windowsManager.GetWindow<LevelLoaderWindow>();

                var requestControl = new ServerRequestControl();
                ((LevelLoaderWindow)loadingWindow).SetServerRequestControl(requestControl);
                _appData.PreloadLevel(categoryKey, levelNumber, requestControl, result =>
                {
                    if (result) TryLoadLevel();
                    else
                    {
                        if (loadingWindow != null) loadingWindow.Close();
                    }
                });

                _windowsManager.ShowWindow(loadingWindow);
            }
            else
            {
                TryLoadLevel();
            }


            void TryLoadLevel()
            {
                var requestControl = new ServerRequestControl();
                _appData.LoadQuestions(categoryKey, levelNumber, null, requestControl,
                    result =>
                    {
                        if (result == null)
                        {
                            if (!isExistLevel && loadingWindow != null) _windowsManager.Close(loadingWindow);
                            return;
                        }


                        var levelProgress = new CurrentLevelProgress
                        {
                            Questions = result,
                            Answers = new bool[result.Length],
                            Category = category.Key,
                            Reward = null,
                            IsStarted = new bool[result.Length],
                            IsPremium = category.IsPremium
                        };

                        levelProgress.QuestionId = questionNumber;

                        _gameManager.PrepareGame(levelProgress);
                        _appData.SaveCurrentProgress(levelProgress);

                        if (!isExistLevel && loadingWindow != null) _windowsManager.Close(loadingWindow);

                        var wnd = _windowsManager.GetWindow<GameWindow>();
                        wnd.PreInitializeAnimation(AnimationWindowType.alpha, Side.Left, Side.Right);
                        _windowsManager.ShowWindow(wnd);
                    });
            }
        }*/
       
    }

    private void Show()
    {
        DDebug.Log($"[FrameRate] {Application.targetFrameRate}");
        RefreshLanguage();
        _isStartingGame = false;
        
        _background.SetActive(true);
        _openedPanel.SetActive(true);
        _showBtn.gameObject.SetActive(false);

        _rangeSlider.LowValue = AnswerPercentMin;
        _rangeSlider.HighValue = AnswerPercentMax;

        _rangeSlider.OnValueChanged.AddListener(OnChangedRange);
        
        var list = _categoriesManager.AllCategories.Values.ToList();

        list = list.OrderBy((k) => k.Name).ToList();

        var resList = new List<string>();

        foreach (var VARIABLE in list)
        {
            resList.Add(VARIABLE.Name);
        }

        _categoriesDropDown.ClearOptions();
        _categoriesDropDown.AddOptions(resList);
        _categoriesDropDown.RefreshShownValue();
        
        _startGame.gameObject.SetActive(AppData.IsDevStartAvailable);
    }

    private void OnSliderSwipeUpdate(float value)
    {
        _value.text = value.ToString("#.00");
        AppData.KoefSwipe = value;
    }
    

    private void Hide()
    {
        _rangeSlider.OnValueChanged.RemoveListener(OnChangedRange);

        _background.SetActive(false);
        _openedPanel.SetActive(false);
        _showBtn.gameObject.SetActive(true);
    }

    #region StatusBar

    private void OnClickStatusBarSetLight()
    {
        DDebug.Log($"[{this}] : OnClickStatusBarSetLight");
        StatusBarWrapper.SetActive(true, StatusBarTheme.Light);
    }
    
    private void OnClickStatusBarSetBlack()
    {
        DDebug.Log($"[{this}] : OnClickStatusBarSetBlack");
        StatusBarWrapper.SetActive(true, StatusBarTheme.Black);
    }
    
    private void OnClickStatusBarShow()
    {
        DDebug.Log($"[{this}] : OnClickStatusBarShow");
        StatusBarWrapper.SetActive(true);
    }
    
    private void OnClickStatusBarHide()
    {
        DDebug.Log($"[{this}] : OnClickStatusBarHide");
        StatusBarWrapper.SetActive(false);
    }

    #endregion

    #region Timer restore live
    
    private void OnClickSetRestoreLiveTimerSmall()
    {
        DDebug.Log($"[{this}] : OnClickSetRestoreLiveTimerSmall");
        _livesController.SetRestoreTimeForTests(5);
    }
    
    private void OnClickSetRestoreLiveTimerDefault()
    {
        DDebug.Log($"[{this}] : OnClickSetRestoreLiveTimerDefault");
        _livesController.SetRestoreTimeForTests(-1);
    }
    
    #endregion
    
    
    
    private void AddCoins()
    {
        _shopContainer.AddCurrencyCount(CurrencyType.Crystals, 100);
    }

    private void SpendCoins()
    {
        if (!_shopContainer.CanUseCurrencyCount(CurrencyType.Crystals, 100)) return;

        _shopContainer.UseCurrencyCount(CurrencyType.Crystals, 100);
    }

    private void AddLife()
    {
        if (!_livesController.IsEnabled) return;

        _livesController.Add(1);
    }
    

    private void SpendLife()
    {
        if (!_livesController.IsEnabled) return;

        _livesController.TryUse();
    }

    private void AddScore()
    {
        _shopContainer.AddCurrencyCount(CurrencyType.Star, 100);

        _leaderboardManager.AddPlayerPoints(100);
    }

    private void SpendScore()
    {
        if (!_shopContainer.CanUseCurrencyCount(CurrencyType.Star, 100)) return;

        _shopContainer.UseCurrencyCount(CurrencyType.Star, 100);
        _leaderboardManager.AddPlayerPoints(-100);
    }

    private void IncreaseLevel()
    {
        AppData.PlayerLevel++;
        if (_windowsManager.IsOpened<MainMenuWindow>())
        {
            _windowsManager.GetWindow<MainMenuWindow>().Initialize();
        }
    }
    
  

    private void OnChangedRange(float min, float max)
    {
        DDebug.Log($"[Answers %] {min} - {max}");
        AnswerPercentMin = (int)min;
        AnswerPercentMax = (int)max;
    }
    
    
#endif
}