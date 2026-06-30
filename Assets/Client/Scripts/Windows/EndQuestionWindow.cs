using System;
using Client;
using Client.Core;
using Client.Managers;
using Client.RemoteConfig;
using Client.UI;
using Client.Windows;
using DG.Tweening;
using RoadMap;
using Severex;
using Severex.Ads;
using Severex.Analytics;
using Severex.Localizations;
using Severex.RemoteConfig;
using Severex.Tabs;
using Severex.Tools;
using SeverexLifeOpsModule;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using Random = UnityEngine.Random;

public class EndQuestionWindow : BaseWindowAnimatedMultiple
{
    [Inject] public  AppData _appData;
    [Inject] public  ShopContainer _shopContainer;
    [Inject] public  GameManager _gameManager;
    [Inject] public  LivesController _livesController;

    [Header("Top Panel:")] 
    [SerializeField] private LivesPanel _livesPanel;
    [SerializeField] private CrystalPanel _crystalPanel;
    [SerializeField] private Button _settingsButton;

    [Header("Content:")] 
    [SerializeField] private ScrollRectExtension _scrollRectExtension;
    [SerializeField] private ColorSwitcher _factBgColorSwitcher;
    [SerializeField] private ColorSwitcher _factGradientColorSwitcher;
    [SerializeField] private ColorSwitcher _factScrollbarColorSwitcher;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private LevelProgressPanel _levelProgressPanel;
    [SerializeField] private TextMeshProUGUI _factText;

    [Header("Bottom Panel:")] 
    [SerializeField] private LikeDislikeButton _likeButton;
    [SerializeField] private LikeDislikeButton _dislikeButton;
    [SerializeField] private Button _continueButton;
    [SerializeField] private Button _menuButton;
    
    [Header("Animation:")] 
    [SerializeField] private ABrainAnimation _fastEndAnimation;
    [SerializeField] private ABrainAnimation[] _positiveAnimations;
    [SerializeField] private ABrainAnimation _negativeAnimation;
    [SerializeField] private RectTransform _parent;
    
    [SerializeField] private ChristmasLightsAnimation _christmasLightsAnimation;
    
    private Action _onShowed;

    private bool _isCompletedLevel;
    private int _completedQuestionId;
    private bool _questionAnswerState;
    private Emotion _currentEmotion;
    private CurrentLevelProgress _currentProgress;
    private ABrainAnimation _currentBrainAnimation;
    private bool _isDiffAnswerOpened;
    private int _rewardLevel;
    private bool _isEvent;
    

    private static readonly LockitKey[] _positiveTitleKeys =
    {
        LockitKey.end_game_title_positive_1,
        LockitKey.end_game_title_positive_2,
        LockitKey.end_game_title_positive_3,
        LockitKey.end_game_title_positive_4,
        LockitKey.end_game_title_positive_5,
        LockitKey.end_game_title_positive_6,
        LockitKey.end_game_title_positive_7,
        LockitKey.end_game_title_positive_8,
        LockitKey.end_game_title_positive_9,
        LockitKey.end_game_title_positive_10,
    };

    private static readonly LockitKey[] _negativeTitleKeys =
    {
        LockitKey.end_game_title_negative_1,
        LockitKey.end_game_title_negative_2,
        LockitKey.end_game_title_negative_3,
        LockitKey.end_game_title_negative_4,
        LockitKey.end_game_title_negative_5,
    };

    private enum Emotion
    {
        neutral,
        interesting,
        boring
    }


    private bool _isNeedOnShowedAnimation;

    private string GetRandomTitle(bool success)
    {
        return (success
            ? _positiveTitleKeys[Random.Range(0, _positiveTitleKeys.Length)]
            : _negativeTitleKeys[Random.Range(0, _negativeTitleKeys.Length)]).Translate();
    }

    public void Initialize(CurrentLevelProgress progress, bool isFastAnswer,
        Action onShowed,int rewardLevel = -1,bool isNeedOnShowedAnimation = true,bool isEvent = false)
    {
        _isEvent = isEvent;
        _isNeedOnShowedAnimation = isNeedOnShowedAnimation;
        _rewardLevel = rewardLevel;
        _currentProgress = progress;
        _currentEmotion = Emotion.neutral;
        _onShowed = onShowed;
        _isDiffAnswerOpened = false;
        _isCompletedLevel = progress.QuestionId >= progress.Questions.Length;

        _completedQuestionId = progress.QuestionId - 1;
        _questionAnswerState = progress.Answers[_completedQuestionId];

        _titleText.text = GetRandomTitle(_questionAnswerState);
        for (var i = 0; i < _levelProgressPanel.Count; i++)
        {
            var active = i < _completedQuestionId;
            _levelProgressPanel.SetActive(i, active, progress.Answers[i]);
        }

        _factBgColorSwitcher.SetState(_questionAnswerState);
        _factGradientColorSwitcher.SetState(_questionAnswerState);
        _factScrollbarColorSwitcher.SetState(_questionAnswerState);
        _factText.text = progress.Questions[_completedQuestionId].Fact;

        _likeButton.AddListener(OnClickLike);
        _dislikeButton.AddListener(OnClickDislike);
        _continueButton.onClick.AddListener(OnClickContinue);
        _settingsButton.onClick.AddListener(OnClickSettings);
        _menuButton.onClick.AddListener(OnClickMenu);

        _scrollRectExtension.Initialize();

        PrepareBrainAnimation(isFastAnswer, _questionAnswerState);

        if (RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.christmas_on))
        {
            _christmasLightsAnimation.gameObject.SetActive(true);
            _christmasLightsAnimation.StartAnimation();
        }
        else
        {
            _christmasLightsAnimation.gameObject.SetActive(false);
        }
        

        AnalyticsManager.EndQuestionScreenShow(progress.Category, progress.IsPremium,
            progress.Questions[_completedQuestionId].Key, _completedQuestionId + 1, _questionAnswerState,_isCompletedLevel);
    }


    private void PrepareBrainAnimation(bool isFastAnswer, bool positive)
    {
        ABrainAnimation prefab;
        if (isFastAnswer && positive)
        {
            prefab = _fastEndAnimation;
        }
        else
        {
            if (positive)
            {
                var rnd = Random.Range(0, _positiveAnimations.Length);
                prefab = _positiveAnimations[rnd];
            }
            else
            {
                prefab = _negativeAnimation;
            }
        }

        _currentBrainAnimation = Instantiate(prefab, _parent);
        var rect = _currentBrainAnimation.transform as RectTransform;
        rect.anchoredPosition = Vector2.zero;
        _currentBrainAnimation.PrepareAnimation();
    }

    private void OnClickLike()
    {
        ChangeLikeDislikeState(_likeButton, _dislikeButton);

        _currentEmotion = Emotion.interesting;
    }

    private void OnClickDislike()
    {
        ChangeLikeDislikeState(_dislikeButton, _likeButton);

        _currentEmotion = Emotion.boring;
    }

    private void OnClickSettings()
    {
        _windowsManager.OpenWindow<SettingsWindow>().Initialize(isLangButtonOn:false);
    }

    private void ChangeLikeDislikeState(LikeDislikeButton pressedButton, LikeDislikeButton otherButton)
    {
        switch (pressedButton.CurrentState)
        {
            case LikeDislikeButton.State.Normal:
                pressedButton.SetState(LikeDislikeButton.State.Pressed);
                otherButton.SetState(LikeDislikeButton.State.Disabled);
                otherButton.Interactable = false;
                break;
            case LikeDislikeButton.State.Pressed:
                pressedButton.SetState(LikeDislikeButton.State.Normal);
                otherButton.SetState(LikeDislikeButton.State.Normal);
                otherButton.Interactable = true;
                break;
        }
    }

    private void OnClickContinue()
    {
        var progress = _currentProgress;
        AnalyticsManager.EndQuestionScreenAction(progress.Category, progress.IsPremium,
            progress.Questions[_completedQuestionId].Key, _completedQuestionId + 1, _questionAnswerState,
            _currentEmotion.ToString(), GameConstants.Analytics.Params.ContinueKey,_isCompletedLevel);
        if (_isCompletedLevel)
        {
            _contentCanvasGroup.blocksRaycasts = false;
            var isNeedLogTriggerEventNoAds = !RemoteInfo.IsTimeForRateDialog() &&
                                             AdsManager.IsInterstitialReady(GameConstants.AdsPlacement.LevelEnd);
            
            var isTimeForRateDialog = RemoteInfo.IsTimeForRateDialog();

            
            if (isTimeForRateDialog)
            {
                _gameManager.ShowRateUsAfterEndLevel(Continue);
            }
            else
            {
               if (RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.winscreen_inter))
               {
                    if (!RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.no_lives_inter) &&
                        _livesController.Count == 0)
                    {
                        Continue();
                    }
                    else
                    {
                        var placement = GameConstants.AdsPlacement.LevelEnd;
                        
                        WhiteScreen.Instance.Show(() =>
                        {
                            PreInitializeAnimation(AnimationWindowType.alpha, Side.Left, Side.Right);
                            _windowsManager.CloseFast(this);
                            var endLevelWindow = _windowsManager.GetWindow<EndLevelWindow>();
                            endLevelWindow.Initialize(progress, _gameManager.LastLevelPoint,
                                _gameManager.LastLevelRewards,isNeedLogTriggerEventNoAds,false,_isEvent);
                            _windowsManager.ShowFastWindow(endLevelWindow);
                            AdsManager.ShowInterstitial(placement, (res) =>
                            {
                                WhiteScreen.Instance.Hide(() =>
                                {
                                    var endLevelWindow1 = _windowsManager.GetWindow<EndLevelWindow>();
                                    endLevelWindow1.AnimateAfterShow();
                                });
                            });
                        });
                    }
               }
               else
               {
                   Continue();
               }
            }
            
            void Continue()
            {
                PreInitializeAnimation(AnimationWindowType.alpha, Side.Left, Side.Right);
                Close();
                var endLevelWindow = _windowsManager.GetWindow<EndLevelWindow>();
                endLevelWindow.Initialize(progress, _gameManager.LastLevelPoint, _gameManager.LastLevelRewards,
                    isNeedLogTriggerEventNoAds,true,_isEvent);
                _windowsManager.ShowWindow(endLevelWindow);
            }
        }
        else
        {
            var currentLevel = AppData.PlayerLevel + 1;
            var firstLevelShow = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.diff_answer_level_enabled);
            var period = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.diff_answer_every_level_count);

            var needShow = !_isDiffAnswerOpened && currentLevel >= firstLevelShow &&
                           (currentLevel - firstLevelShow) % period == 0 && progress.QuestionId == 4 &&
                           firstLevelShow != 0;

            if (needShow)
            {
                _windowsManager.OpenWindow<DifficultQuestionWindow>().Initialize(OpenNextLevel);
                _isDiffAnswerOpened = true;
            }
            else
            {
                OpenNextLevel();
            }

            void OpenNextLevel()
            {
                if (_shopContainer.CanUseCurrencyCount(CurrencyType.Life))
                {
                    _gameManager.PrepareGameplay();
                    _windowsManager.OpenWindow<GameWindow>().Initialize();
                    _windowsManager.Close(this);
                }
                else
                {
                    _windowsManager.OpenWindow<NotEnoughLivesWindow>()
                        .Initialize(GameConstants.AdsPlacement.EndQuestionScreenNoLives, null, OnClickContinue);
                }
            }
        }
        
       
    }

    private void OnClickMenu()
    {
        var progress = _currentProgress;
        AnalyticsManager.EndQuestionScreenAction(progress.Category, progress.IsPremium,
            progress.Questions[_completedQuestionId].Key, _completedQuestionId + 1, _questionAnswerState,
            _currentEmotion.ToString(), GameConstants.Analytics.Params.MainScreenKey,_isCompletedLevel);

        AnalyticsManager.GameMode = GameMode.None;

        _gameManager.DisposeGameplay();

        if (!_isEvent)
        {
            var menuWnd = _windowsManager.GetWindow<MainMenuWindow>();
            menuWnd.SilentChangeTab(Tabs.Home);
            menuWnd.PreInitializeAnimation(AnimationWindowType.alpha, Side.Left, Side.Right);
            PreInitializeAnimation(AnimationWindowType.alpha, Side.Left, Side.Right);
            Close();
            _windowsManager.ShowWindow(menuWnd);
        }
        else
        {
            PreInitializeAnimation(AnimationWindowType.alpha, Side.Left, Side.Right);
            Close();
            LifeOpsManager.ShowHome();
        }
        

        UpdateVisibleCurrency();
    }

    private void UpdateVisibleCurrency()
    {
        _appData.Stars.UpdateVisible();
        _appData.Cristals.UpdateVisible();
        _appData.Lives.UpdateVisible();
    }

    public override void OnStartShow()
    {
        base.OnStartShow();
        _livesPanel.OnActivate();
        _crystalPanel.OnActivate();
    }

    public override void OnShowed()
    {
        base.OnShowed();
        if (_isNeedOnShowedAnimation)
        {
            AnimateAfterShowedWindow();
        }
        _onShowed?.Invoke();
    }

    public void AnimateAfterShowedWindow()
    {
        AudioManager<AudioKeys.SoundClip>.Play(_questionAnswerState
            ? AudioKeys.SoundClip.QuestionWin
            : AudioKeys.SoundClip.QuestionLoose).SetDelay(0.2f);
        _levelProgressPanel.SetActiveAnimation(_completedQuestionId, true, _questionAnswerState).SetDelay(0.2f);
        _currentBrainAnimation.StartAnimation();
    }

    public override void OnHided()
    {
        base.OnHided();
        Dispose();
    }

    private void Dispose()
    {
        _scrollRectExtension.Dispose();

        _livesPanel.OnDeactivate();
        _crystalPanel.OnDeactivate();
        _levelProgressPanel.Dispose();

        _likeButton.Dispose();
        _dislikeButton.Dispose();
        _continueButton.onClick.RemoveListener(OnClickContinue);
        _settingsButton.onClick.RemoveListener(OnClickSettings);
        _menuButton.onClick.RemoveListener(OnClickMenu);

        _isCompletedLevel = false;
        _questionAnswerState = false;
        _completedQuestionId = 0;
        _currentProgress = null;
        _onShowed = null;
        
        _christmasLightsAnimation.Dispose();
        
        if (_currentBrainAnimation != null)
        {
            _currentBrainAnimation.StopAnimation();
            Destroy(_currentBrainAnimation.gameObject);
        }
    }
}