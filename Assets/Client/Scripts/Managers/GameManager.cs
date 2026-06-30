using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Client.Core;
using Client.Core.Boosters;
using Client.Leaderboard;
using Client.RemoteConfig;
using Client.Windows;
using Severex;
using Severex.Ads;
using Severex.RemoteConfig;
using Severex.Analytics;
using Severex.Localizations;
using Severex.Session;
using Severex.Store;
using Severex.Tabs;
using Severex.Tools;
using Severex.Windows;
using UnityEngine;
using DG.Tweening;
using Firebase.Crashlytics;
using Severex.DataManager.Provider;
#if UNITY_ANDROID
using Google.Play.Review;
#endif
using Severex.Tools.Extensions;
using SeverexLifeOpsModule;
using SeverexLifeOpsModule.Windows;
using VContainer;
using VContainer.Unity;


namespace Client.Managers
{
    public class GameManager : MonoBehaviour, IInitializable
    {
        [Inject] public  WindowsManager _windowsManager;
        [Inject] public  LeaderboardManager _leaderboardManager;
        [Inject] public  AppData _appData;
        [Inject] public  LivesController _livesController;
        [Inject] public  ShopContainer _shopContainer;
        [Inject] public  CategoriesManager _categoriesManager;
        [Inject] public  DayStreakManager _dayStreakManager;
        
        public event Action<bool> OnEndStep;

        public LivesController LivesController => _livesController;

        public CurrentLevelProgress LevelProgress { get; private set; }
        public CurrentLevelProgress LevelProgressEvent { get; private set; }
        

        private AGameplay _gameplay;

        public int LastLevelPoint { get; private set; }
        public Reward[] LastLevelRewards { get; private set; }

        public bool HasProgressInfoEvent() => LevelProgressEvent != null;


        public void Initialize()
        {

        }


        private void TranslateNickName()
        {
            var tmpOldNick = AppData.PlayerName;
            AppData.PlayerName = "default_player_name".Translate();
            DDebug.Log($"[{this}] : TranslateNickName : old={tmpOldNick}, new={AppData.PlayerName}");
            LeaderboardManager.Instance.RenamePlayer(AppData.PlayerName);
            LocalizationManager.OnChangeLanguageEvent -= TranslateNickName;
        }


        public IEnumerator StartInitializeCoroutine()
        {
            LocalizationManager.OnPreChangeLanguageEvent += () =>
            {
                var oldNickName = AppData.PlayerName;
                if (oldNickName == "default_player_name".Translate())
                {
                    LocalizationManager.OnChangeLanguageEvent += TranslateNickName;
                }
            };
            yield return InitializeCoroutine();
        }
        private IEnumerator InitializeCoroutine()
        {
            yield return null;
            
            _categoriesManager.SetGameManager(this);
            _livesController.SetGameManager(this);
            _livesController.Initialize();
            
            if (!AppData.TutorialCompleted)//remove last version cause ads need tutor and gdpr
            {
                var tutorialWindow = _windowsManager.GetWindow<TutorialWindow>();
                tutorialWindow.Initialize(GameConstants.TutorialPlacement.Main, OnCompleteTutorial, OnCompleteTutorial);
                tutorialWindow.PreInitializeAnimation(AnimationWindowType.pos, Side.Right, Side.Left);
                _windowsManager.ShowFastWindow(tutorialWindow);
               
                AppData.TutorialCompleted = true;

                _windowsManager.GetWindow<MainMenuWindow>();
            }
            else
            {
                LoadProgress(() =>
                {
                    var menuWnd = _windowsManager.GetWindow<MainMenuWindow>();
                    menuWnd.SilentChangeTab(Tabs.Home);
                    _windowsManager.ShowFastWindow(menuWnd);
                    CoroutineManager.StartCoroutineStatic(ShowGiftPopUps());
                });
                LoadProgressEvent(null);
            }
            
            _appData.LoadQuestionsCountForCategories();
            
            LifeOpsManager.OnClickPlayGameFromPfh += OnClickEventBtn;
            LifeOpsManager.OnClickCloseWindowFromPfh += (result) =>
            {
                var menuWindow = _windowsManager.GetWindow<MainMenuWindow>();
                menuWindow.PreInitializeAnimation(AnimationWindowType.alpha,Side.Right,Side.Right);
                menuWindow.Initialize();

                _windowsManager.ShowWindow(menuWindow);
                _windowsManager.Close(result);
                AnalyticsManager.GameMode = GameMode.None;
            };
        }

        private void LoadProgress(Action onComplete)
        {
            _appData.LoadCurrentProgress(progress =>
            {
                if (progress != null && progress.QuestionId < progress.Questions.Length)
                {
                    LevelProgress = progress;
                }

                onComplete?.Invoke();
            });
        }
        
        private void LoadProgressEvent(Action onComplete)
        {
            _appData.LoadCurrentProgressEvent(progress =>
            {
                if (progress != null && progress.QuestionId < progress.Questions.Length)
                {
                    LevelProgressEvent = progress;
                }
                onComplete?.Invoke();
            });
        }

        public void PrepareGame(CurrentLevelProgress levelProgress)
        {
            if (_gameplay != null)
            {
                Crashlytics.LogException(new Exception($"Again double gameplay... is - {_gameplay}"));
                DisposeGameplay();
            }

            LevelProgress = levelProgress;
            var gameWindow = _windowsManager.GetWindow<GameWindow>();

            _gameplay = new TriviaGameplay(this, gameWindow.Field, BoostersManager.Instance, _appData);

            _gameplay.OnStart += OnGameStart;
            _gameplay.OnEnd += OnGameEnd;
            _gameplay.OnEndStep += OnEndStepHandle;

            if (_gameplay is TriviaGameplay triviaGameplay)
            {
                triviaGameplay.OnBoosterStartUsed += OnBoosterUsed;
            }

            _gameplay.Prepare();
            gameWindow.Initialize(false);
        }

        
        public void StartGame()
        {
            _gameplay.Start();

            AppData.IsDevStartAvailable = false;
        }

        public void PrepareGameplay()
        {
            _gameplay.Prepare();
        }

        public void OnClickBackToMenu()
        {
            _gameplay.End(AGameplay.EndVariant.Quit);
            
           
        }
        
        private void OnClickEventBtn(EventPfhHomeWindow window)
        {
            if (!_shopContainer.CanUseCurrencyCount(CurrencyType.Life) && !_livesController.IsUnlimited)
            {
                _windowsManager.OpenWindow<NotEnoughLivesWindow>()
                    .Initialize("get_lives", () =>
                    {
                        window.ActiveInput(true);
                    }, () =>
                    {
                        window.ActiveInput(true);
                    });
                return;
            }

            AnalyticsManager.GameMode = GameMode.Event;
            StartLevelEvent(LifeOpsManager.CurrentLevel, window);
        }
        
        public void StartLevelEvent(int levelIndex, EventPfhHomeWindow window)
        {
            DDebug.Log("[TriviaGameplay] TryLoadLevel");

            var isExistLevel = _appData.IsExistLevelEvent(levelIndex);

            BaseWindow loadingWindow = null;
            
            if (!isExistLevel)
            {
                loadingWindow = _windowsManager.GetWindow<LevelLoaderWindow>();
                _windowsManager.ShowWindow(loadingWindow);
                TryLoadLevel();
            }
            else
            {
                loadingWindow = _windowsManager.GetWindow<LevelLoaderWindow>();
                _windowsManager.ShowWindow(loadingWindow);
                _appData.LoadMetaInfoLevelEvent(levelIndex,null,null, (res) =>
                {
                    if (res != null)
                    {
                        _appData.LoadLocalQuestionsEvent(levelIndex, (questions) =>
                        {
                            if (questions != null)
                            {
                                bool hasError = false;
                                var keys = new Dictionary<string, long>();
                                foreach (var q in questions)
                                {
                                    var result = keys.TryAdd(q.Key, q.LastUpdate);
                                    hasError = hasError || !result;
                                }

                                foreach (var qM in res)
                                {
                                    var result = keys.TryGetValue(qM.Key, out var lastUpd);
                                    if(result && lastUpd == qM.LastUpdate) continue;
                                    hasError = true;
                                }

                                if (hasError)
                                {
                                    _appData.RemoveCurrentProgressEvent();
                                    _appData.RemoveLevelEvent(levelIndex,questions);
                                    LevelProgressEvent = null;
                                    TryLoadLevel();
                                }
                                else
                                {
                                    var levelProgress = LevelProgressEvent?? new CurrentLevelProgress
                                    {
                                        Questions = questions,
                                        Answers = new bool[questions.Length],
                                        Category = "event",
                                        Reward = (levelIndex+1) % GameConstants.EventGiftLevels == 0  //+1 cause from 0 levels start
                                            ? Reward.GetRandomRewards(0) 
                                            : null,
                                        IsStarted = new bool[questions.Length],
                                        IsPremium = false
                                    };

                                    if (LevelProgressEvent == null)
                                    {
                                        AnalyticsManager.StartGameEvent(questions);
                                    }
                                    else
                                    {
                                        AnalyticsManager.ContinueGameEvent(LevelProgressEvent.Questions[LevelProgressEvent.QuestionId].Key, LevelProgressEvent.QuestionId + 1,
                                            LevelProgressEvent.Timer);
                                    }
                                    
                                    PrepareGameEvent(levelProgress);
                                    _appData.SaveCurrentProgressEvent(levelProgress);
                        
                                    if(loadingWindow != null)_windowsManager.Close(loadingWindow);
                        
                                    var placement = GameConstants.AdsPlacement.LevelStart;
                        
                                    WhiteScreen.Instance.Show(() =>
                                    {
                                        _windowsManager.CloseFast(window);
                                        var wnd = _windowsManager.GetWindow<GameWindow>();
                                        wnd.PreInitializeAnimation(AnimationWindowType.alpha, Side.Left, Side.Right);
                                        _windowsManager.ShowFastWindow(wnd);
                                        AdsManager.ShowInterstitial(placement, (res) =>
                                        {
                                            WhiteScreen.Instance.Hide(StartGame);
                                        });
                                    });
                                }
                            }
                            else
                            {
                                TryLoadLevel();
                            }
                        });
                    }
                    else
                    {
                        TryLoadLevel();
                    }
                    
                    
                });
           
            }
            
            void TryLoadLevel()
            {
                var requestControl = new ServerRequestControl();
                _appData.LoadQuestionsEvent(levelIndex, null, requestControl,
                    result =>
                    {
                        if (result == null)
                        {
                            _windowsManager.OpenWindow<OopsWindow>().Initialize(
                                TryLoadLevel,
                                () =>
                                {
                                    if (loadingWindow != null) _windowsManager.Close(loadingWindow);
                                    window.ActiveInput(true);
                                },
                                GameConstants.Analytics.Params.NoLevelsKey);
                            return;
                        }

                        if (LevelProgressEvent == null)
                        {
                            AnalyticsManager.StartGameEvent(result);
                        }
                        else
                        {
                            AnalyticsManager.ContinueGameEvent(LevelProgressEvent.Questions[LevelProgressEvent.QuestionId].Key, LevelProgressEvent.QuestionId + 1,
                                LevelProgressEvent.Timer);
                        }
                        
                        var levelProgress = LevelProgressEvent?? new CurrentLevelProgress
                        {
                            Questions = result,
                            Answers = new bool[result.Length],
                            Category = "event",
                            Reward = (levelIndex+1) % GameConstants.EventGiftLevels == 0  //+1 cause from 0 levels start
                                 ? Reward.GetRandomRewards(0) 
                                 : null,
                            IsStarted = new bool[result.Length],
                            IsPremium = false
                        };

                        PrepareGameEvent(levelProgress);
                        _appData.SaveCurrentProgressEvent(levelProgress);
                        
                        
                        
                        
                        if(loadingWindow != null)_windowsManager.Close(loadingWindow);
                        
                        var placement = GameConstants.AdsPlacement.LevelStart;
                        
                        WhiteScreen.Instance.Show(() =>
                        {
                            _windowsManager.CloseFast(window);
                            var wnd = _windowsManager.GetWindow<GameWindow>();
                            wnd.PreInitializeAnimation(AnimationWindowType.alpha, Side.Left, Side.Right);
                            _windowsManager.ShowFastWindow(wnd);
                            AdsManager.ShowInterstitial(placement, (res) =>
                            {
                                WhiteScreen.Instance.Hide(StartGame);
                            });
                        });
                    });
            }
        }
        
        public void PrepareGameEvent(CurrentLevelProgress levelProgress)
        {
            if (_gameplay != null)
            {
                Crashlytics.LogException(new Exception($"Again double gameplay... is - {_gameplay}"));
                DisposeGameplay();
            }

            LevelProgressEvent = levelProgress;
            var gameWindow = _windowsManager.GetWindow<GameWindow>();

            _gameplay = new TriviaGameplay(this, gameWindow.Field, BoostersManager.Instance, _appData)
                { IsLifeOpsEvent = true };
            
            _gameplay.OnStart += OnGameStart;
            _gameplay.OnEnd += OnGameEnd;
            _gameplay.OnEndStep += OnEndStepHandle;

            if (_gameplay is TriviaGameplay triviaGameplay)
            {
                triviaGameplay.OnBoosterStartUsed += OnBoosterUsed;
            }

            _gameplay.Prepare();
            gameWindow.Initialize(false);
        }

        private void OnGameStart()
        {
            if (_gameplay is TriviaGameplay gameplay)
            {
                if (gameplay.IsLifeOpsEvent) return;
                PreloadLevels();
            }
        }

        private void OnBoosterUsed(CurrencyType type)
        {
            var cost = AppData.GetBoosterCost(type);
            _shopContainer.UseCurrencyCount(CurrencyType.Crystals, cost);
            
            if (_gameplay is TriviaGameplay gameplay)
            {
                var progress = gameplay.IsLifeOpsEvent ? LevelProgressEvent : LevelProgress;
                
                AnalyticsManager.GameHintSpend(progress.Category,
                    progress.IsPremium,
                    progress.Questions[progress.QuestionId].Key,
                    progress.QuestionId + 1,
                    progress.Timer,GetProductId(type));
                AnalyticsManager.HintSpend(progress.Category,
                    progress.IsPremium,
                    progress.Questions[progress.QuestionId].Key,
                    progress.QuestionId + 1,
                    progress.Timer,
                    new BuyProductSink(GameConstants.Analytics.Params.GemsKey, GetProductId(type))
                    {
                        Amount = AppData.GetBoosterCost(type),
                        Currency = GameConstants.Analytics.Params.UnitKey
                    }, new BuyProductSource());
            }
            

            string GetProductId(CurrencyType type1)
            {
                switch (type1)
                {
                    case CurrencyType.PeopleVoice:
                        return GameConstants.Analytics.Params.VoteBoosterKey;
                    case CurrencyType.HalfAnswers:
                        return GameConstants.Analytics.Params.HalfBoosterKey;
                    default: return "null";
                }
            }
        }

        private void OnEndStepHandle(bool success)
        {
            OnEndStep?.Invoke(success);
            if (_gameplay is TriviaGameplay triviaGameplay)
            {
                var levelProgress = triviaGameplay.IsLifeOpsEvent ? LevelProgressEvent : LevelProgress;
                
                var completedQuestionId = levelProgress.QuestionId - 1;
                var fact = levelProgress.Questions[completedQuestionId].Fact;
                var point = success
                    ? RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.stars_for_correct_answer)
                    : RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.stars_for_incorrect_answer);

                if (success && triviaGameplay.IsFastAnswer)
                    point += RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.fast_aswer_bonus);

                if (success && !_appData.IsPlayedCategory(levelProgress.Category))
                    point += RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.new_category_bonus);

                levelProgress.Points += point;
                levelProgress.Answers[completedQuestionId] = success;

                var isComplete = levelProgress.QuestionId >= levelProgress.Questions.Length;
                var isTimeOver = levelProgress.Timer < 1;

                levelProgress.Timer = triviaGameplay.QuestionTime;

                //at first use life with update visible, then add rewards
                if (!success && _livesController.IsEnabled)
                {
                    triviaGameplay.UpdateLivesPanelState(false);
                    _livesController.TryUse();
                }

                var localProgress = levelProgress;

                if (isComplete)
                {
                    var categoryKey = levelProgress.Category;

                    if (triviaGameplay.IsLifeOpsEvent)
                    {
                        _appData.RemoveLevelEvent(_appData.GetCategoryState(categoryKey), levelProgress.Questions);
                    }
                    else
                    {
                        _appData.RemoveLevel(categoryKey, _appData.GetCategoryState(categoryKey),
                            levelProgress.Questions);
                        _appData.IncreaseCategoryState(levelProgress.Category);
                    }

                    _shopContainer.AddCurrencyCount(CurrencyType.Star, levelProgress.Points, false);
                    _leaderboardManager.AddPlayerPoints(levelProgress.Points);

                    // Rewards for open next level
                    var rewards = levelProgress.Reward;
                    if (rewards != null)
                    {
                        for (var i = 0; i < rewards.Length; i++)
                        {
                            var reward = rewards[i];
                            _shopContainer.AddCurrencyCount(reward.CurrencyType, reward.Count, false);
                            AnalyticsManager.HintGet(new BuyProductSink(),
                                new BuyProductSource(GetResourceType(reward.CurrencyType),
                                    GameConstants.Analytics.Params.LevelCompletedPlacementKey,
                                    GameConstants.Analytics.Params.UnitKey, reward.Count));
                        }

                        string GetResourceType(CurrencyType type)
                        {
                            switch (type)
                            {
                                case CurrencyType.Crystals:
                                    return GameConstants.Analytics.Params.GemsKey;
                                case CurrencyType.Life:
                                    return GameConstants.Analytics.Params.LivesKey;
                                default: return "null";
                            }
                        }
                    }

                    if (triviaGameplay.IsLifeOpsEvent)
                    {
                        _appData.RemoveCurrentProgressEvent();
                    }
                    else
                    {
                        _appData.RemoveCurrentProgress();
                    }
                    
                    
                    triviaGameplay.End(success ? AGameplay.EndVariant.Successful : AGameplay.EndVariant.Failed);
                }
                else
                {
                    if (triviaGameplay.IsLifeOpsEvent)
                    {
                        _appData.SaveCurrentProgressEvent(new CurrentLevelProgress
                        {
                            Questions = levelProgress.Questions,
                            Answers = levelProgress.Answers,
                            QuestionId = levelProgress.QuestionId,
                            Points = levelProgress.Points,
                            Category = levelProgress.Category,
                            IsPremium = levelProgress.IsPremium,
                            Timer = levelProgress.Timer,
                            Reward = levelProgress.Reward,
                            IsStarted = levelProgress.IsStarted,
                            HideWords = levelProgress.HideWords,
                            RightAnswerChance = levelProgress.RightAnswerChance
                        });
                    }
                    else
                    {
                        _appData.SaveCurrentProgress(new CurrentLevelProgress
                        {
                            Questions = levelProgress.Questions,
                            Answers = levelProgress.Answers,
                            QuestionId = levelProgress.QuestionId,
                            Points = levelProgress.Points,
                            Category = levelProgress.Category,
                            IsPremium = levelProgress.IsPremium,
                            Timer = levelProgress.Timer,
                            Reward = levelProgress.Reward,
                            IsStarted = levelProgress.IsStarted,
                            HideWords = levelProgress.HideWords,
                            RightAnswerChance = levelProgress.RightAnswerChance
                        });
                    }
                   
                }

                var isFastAnswer = triviaGameplay.IsFastAnswer;

                if (!success && _livesController.IsEnabled)
                {
                    if (isTimeOver)
                    {
                        triviaGameplay.UpdateLivesPanelView();
                        _windowsManager.OpenWindow<TimeOverWindow>().Initialize(() =>
                        {
                            triviaGameplay.EndGameWithAnimation(() => ShowEndQuestionWindow(isFastAnswer,isComplete), false);
                        });
                        return;
                    }
                }

                triviaGameplay.EndGameWithAnimation(() => ShowEndQuestionWindow(isFastAnswer,isComplete));

                void ShowEndQuestionWindow(bool fastAnswer,bool isLastQuestion)
                {
                    if (isLastQuestion && !RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.last_fact_screen_inter)
                        || !RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.no_lives_inter) && _livesController.Count == 0)
                    {
                        var gameWnd = _windowsManager.GetWindow<GameWindow>();
                        gameWnd.PreInitializeAnimation(AnimationWindowType.pos, Side.Right, Side.Left);

                        if (AppData.IsSpecialEndQuestionWindow(fact))
                        {
                            var isEvent = triviaGameplay.IsLifeOpsEvent;
                            var wnd = _windowsManager.GetWindow<EndQuestionWithoutFactWindow>();
                            wnd.PreInitializeAnimation(AnimationWindowType.pos, Side.Right, Side.Left);
                            wnd.Initialize(localProgress, fastAnswer, () =>
                            {
                                if (isComplete) DisposeGameplay();
                            },isEvent:isEvent);
                            gameWnd.Close();
                            _windowsManager.ShowWindow(wnd);
                        }
                        else
                        {
                            var isEvent = triviaGameplay.IsLifeOpsEvent;
                            var wnd = _windowsManager.GetWindow<EndQuestionWindow>();
                            wnd.PreInitializeAnimation(AnimationWindowType.pos, Side.Right, Side.Left);
                            wnd.Initialize(localProgress, fastAnswer, () =>
                            {
                                if (isComplete) DisposeGameplay();
                            },isEvent:isEvent);
                            gameWnd.Close();
                            _windowsManager.ShowWindow(wnd);
                        }
                    }
                    else
                    {
                        var placement = GameConstants.AdsPlacement.QuestionEnd;
                         WhiteScreen.Instance.Show(() =>
                                {
                                    var gameWnd = _windowsManager.GetWindow<GameWindow>();
                                    gameWnd.PreInitializeAnimation(AnimationWindowType.pos, Side.Right, Side.Left);


                                    if (AppData.IsSpecialEndQuestionWindow(fact))
                                    {
                                        var isEvent = triviaGameplay.IsLifeOpsEvent;
                                        var wnd = _windowsManager.GetWindow<EndQuestionWithoutFactWindow>();
                                        wnd.PreInitializeAnimation(AnimationWindowType.pos, Side.Right, Side.Left);
                                        wnd.Initialize(localProgress, fastAnswer, () =>
                                        {
                                            if (isComplete) DisposeGameplay();
                                        },isNeedOnShowedAnimation:false,isEvent:isEvent);
                                        _windowsManager.CloseFast(gameWnd);
                                        _windowsManager.ShowFastWindow(wnd); 
                                    }
                                    else
                                    {
                                        var isEvent = triviaGameplay.IsLifeOpsEvent;
                                        var wnd = _windowsManager.GetWindow<EndQuestionWindow>();
                                        wnd.PreInitializeAnimation(AnimationWindowType.pos, Side.Right, Side.Left);
                                        wnd.Initialize(localProgress, fastAnswer, () =>
                                        {
                                            if (isComplete) DisposeGameplay();
                                        },isNeedOnShowedAnimation:false,isEvent:isEvent);
                                        _windowsManager.CloseFast(gameWnd);
                                        _windowsManager.ShowFastWindow(wnd); 
                                    }

                                    
                                    AdsManager.ShowInterstitial(placement, (res) =>
                                    {
                                        WhiteScreen.Instance.Hide(() =>
                                        {
                                            if (AppData.IsSpecialEndQuestionWindow(fact))
                                            {
                                                var wnd1 = _windowsManager.GetWindow<EndQuestionWithoutFactWindow>();
                                                wnd1.AnimateAfterShowedWindow(); 
                                            }
                                            else
                                            {
                                                var wnd1 = _windowsManager.GetWindow<EndQuestionWindow>();
                                                wnd1.AnimateAfterShowedWindow();  
                                            }
                                        });
                                    });
                                });
                    }
                }
            }
            
        }

        private void OnGameEnd(AGameplay.EndVariant endVariant)
        {
            if (_gameplay is TriviaGameplay triviaGameplay)
            {
                var progress = triviaGameplay.IsLifeOpsEvent ? LevelProgressEvent : LevelProgress;
                LastLevelPoint = progress.Points;
                LastLevelRewards = progress.Reward;

                switch (endVariant)
                {
                    case AGameplay.EndVariant.Failed:
                    case AGameplay.EndVariant.Successful:
                        if (triviaGameplay.IsLifeOpsEvent)
                        {
                            LifeOpsManager.CompletedLevelPfh();
                            AnalyticsManager.EndGameEvent(progress.Questions,
                                progress.Answers.Count(answer => answer), 
                                progress.Reward?.Length > 0,progress.Points);
                            LevelProgressEvent = null;
                        }
                        else
                        {
                            EndTriviaLevel(triviaGameplay, progress);
                        }
                        break;
                    case AGameplay.EndVariant.Quit:
                        var placement = GameConstants.AdsPlacement.BackToMain;
                        WhiteScreen.Instance.Show(() =>
                        {
                            if (triviaGameplay.IsLifeOpsEvent)
                            {
                                AnalyticsManager.GameMode = GameMode.Event;
                            }
                            else
                            {
                                AnalyticsManager.GameMode = GameMode.None;
                            }
                            
                            
                            AnalyticsManager.MainScreenShow(progress.Category, progress.IsPremium,
                                progress.Questions[progress.QuestionId].Key, progress.QuestionId + 1, progress.Timer);
                            DisposeGameplay();

                            if (triviaGameplay.IsLifeOpsEvent)
                            {
                                
                                var gameWnd = _windowsManager.GetWindow<GameWindow>();
                                gameWnd.PreInitializeAnimation(AnimationWindowType.alpha, Side.Right, Side.Left);

                                var liveOpsWindow = LifeOpsManager.ReturnForWindowEvent;
                                liveOpsWindow.PreInitializeAnimation(AnimationWindowType.none, Side.Left, Side.Right);
                                liveOpsWindow.Initialize();
                                
                                _windowsManager.CloseFast(gameWnd);
                                _windowsManager.ShowWindow(liveOpsWindow);
                                    
                                AdsManager.ShowInterstitial(placement, (res) =>
                                {
                                    WhiteScreen.Instance.Hide();
                                });
                            }
                            else
                            {
                                var gameWnd = _windowsManager.GetWindow<GameWindow>();
                                gameWnd.PreInitializeAnimation(AnimationWindowType.alpha, Side.Right, Side.Left);

                                var menuWnd = _windowsManager.GetWindow<MainMenuWindow>();
                                menuWnd.PreInitializeAnimation(AnimationWindowType.alpha, Side.Left, Side.Right);
                                menuWnd.SilentChangeTab(Tabs.Home);
                                _windowsManager.CloseFast(gameWnd);
                                _windowsManager.ShowFastWindow(menuWnd);
                                    
                                AdsManager.ShowInterstitial(placement, (res) =>
                                {
                                    WhiteScreen.Instance.Hide();
                                });
                            }
                        });
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(endVariant), endVariant, null);
                }
            }
        }

        private void EndTriviaLevel(TriviaGameplay triviaGameplay, CurrentLevelProgress progress)
        {
            AppData.PlayerLevel++;
            _appData.IncreaseCategoryExpectedState(progress.Category,
                progress.Questions.Count((q) => !q.IsLooped));

            var playerLevel = AppData.PlayerLevel;
            var nextCategory = _categoriesManager.AllCategories.Values
                .FirstOrDefault(category => category.OpenedFrom == playerLevel)?.Key;

            if (progress.QuestionId >= progress.Questions.Length)
            {
                if (triviaGameplay.IsLifeOpsEvent)
                    LevelProgressEvent = null;
                else
                {
                    LevelProgress = null;
                }
            }

            AnalyticsManager.EndGame(progress.Category,
                progress.IsPremium, progress.Questions,
                progress.Answers.Count(answer => answer), progress.Reward?.Length > 0,
                nextCategory, progress.Points);
        }

        
        public void ShowRateUsAfterEndLevel(Action onComplete)
        {
            ShowRateUs(onComplete);
        }
        
      
        

        public string GetLevelTitle()
        {
            if (_gameplay is TriviaGameplay triviaGameplay)
            {
                if (triviaGameplay.IsLifeOpsEvent)
                    return $"{LifeOpsManager.DecorationLevel.ToUpper()} ({ LevelProgressEvent.QuestionId + 1}/{LevelProgressEvent.Questions.Length})";
                return string.Format(LockitKey.game_wnd_level_title.Translate(), AppData.PlayerLevel + 1,
                    LevelProgress.QuestionId + 1, LevelProgress.Questions.Length);
            }
            
            return string.Empty;
        }

        public void SetPauseGameplay(bool active)
        {
            if (_gameplay is IPausebleGameplay gameplay)
            {
                gameplay.SetPause(active);
            }
        }

        public void DisposeGameplay()
        {
            _gameplay?.Dispose();
            _gameplay = null;
        }
        
        

        private void PreloadLevels()
        {
            DDebug.Log("PreloadLevels");
            if (LevelProgress == null)
            {
                DDebug.Log("Level progress is null");
                return;
            }
            
            if (_appData.GetCategoryExpectedUpdated(LevelProgress.Category))
            {
                var expectedForPreload =
                    _appData.GetCategoryExpectedState(LevelProgress.Category) + LevelProgress.Questions.Count((q) => !q.IsLooped);
                _appData.PreloadLevel(LevelProgress.Category, _appData.GetCategoryState(LevelProgress.Category) + 1,
                    expectedForPreload,null);
            }
            else
            {
                _appData.LoadLastCategoryIndex(LevelProgress.Category, (st) =>
                {
                    if (!string.IsNullOrEmpty(st) && LevelProgress != null)
                    {
                        var res = int.TryParse(st, out var count);
                        count += 1;
                        if (res)
                        {
                            _appData.SetCategoryExpectedState(LevelProgress.Category,
                                Math.Min(count,_appData.GetCategoryState(LevelProgress.Category) * GameConstants.QuestionsInLevelCount));
                            _appData.SetCategoryExpectedUpdated(LevelProgress.Category);
                            
                            
                            _appData.UpdateClassicLevelsAfterDownloadExpectedIndex(LevelProgress.Category,
                                _appData.GetCategoryState(LevelProgress.Category),_appData.GetCategoryState(LevelProgress.Category),
                                UpdateProgress, () =>
                                {
                                    var expectedForPreload =
                                        _appData.GetCategoryExpectedState(LevelProgress.Category)
                                        + LevelProgress.Questions.Count((q) => !q.IsLooped);
                                    _appData.PreloadLevel(LevelProgress.Category, _appData.GetCategoryState(LevelProgress.Category) + 1,
                                        expectedForPreload,null);
                                });
                        }
                    }
                });
            }
            
            
        }

        #region Rate Us

        private void ShowRateUs(Action onComplete)
        {
#if !UNITY_EDITOR && UNITY_ANDROID
            IEnumerator RequireRate()
            {

                ReviewManager reviewManager;
                reviewManager = new ReviewManager();
                var requestFlowOperation = reviewManager.RequestReviewFlow();
                yield return requestFlowOperation;
                if (requestFlowOperation.Error != ReviewErrorCode.NoError)
                {
                    DDebug.LogError("RateUs Error: " + requestFlowOperation.Error);
                    yield break;
                }
                DDebug.Log("RateUs: " + requestFlowOperation.Error);
                PlayReviewInfo playReviewInfo = requestFlowOperation.GetResult();
                var launchFlowOperation = reviewManager.LaunchReviewFlow(playReviewInfo);
                yield return launchFlowOperation;
                playReviewInfo = null; // Reset the object
                if (launchFlowOperation.Error != ReviewErrorCode.NoError)
                {
                    DDebug.LogError("Error: " + requestFlowOperation.Error);
                    yield break;
                }
                DDebug.Log("RateUs: " + requestFlowOperation.Error);
                onComplete?.Invoke();
            }

            StartCoroutine(RequireRate());
#elif UNITY_EDITOR
            _windowsManager.OpenWindow<RateUsWindow>().Initialize(onComplete);
#elif UNITY_IOS
            if (UnityEngine.iOS.Device.RequestStoreReview())
            {
                AppData.RateUsSubmitted = true;
                DOTween.Sequence().AppendInterval(1).AppendCallback(() => onComplete?.Invoke());
            }
            else
            {
                onComplete?.Invoke();
            }
#endif
        }

        #endregion

        #region Tutorial

        private void OnCompleteTutorial()
        {
            if (SpecialOfferWindow.IsTimeToShow(GameConstants.SpecialOfferPlacement.TutorialEnd))
            {
                LoadProgress(() =>
                {
                    var sequence = DOTween.Sequence();
                    var menuWindow = _windowsManager.GetWindow<MainMenuWindow>();
                    menuWindow.SilentChangeTab(Tabs.Home); //todo true inn intialize menu tab
                    menuWindow.PreInitializeAnimation(AnimationWindowType.pos, Side.Right, Side.Left);

                    sequence.Append(_windowsManager.ShowWindow(menuWindow));
                    sequence.AppendCallback(() =>
                        _windowsManager.OpenWindow<SpecialOfferWindow>().Initialize("tutor_completed", () =>
                            _windowsManager.OpenWindow<ChooseCategoryWindow>().Initialize()));
                });
            }
            else
            {
                OnSkipTutorial();
            }
        }

        private void OnSkipTutorial()
        {
            LoadProgress(() =>
            {
                var sequence = DOTween.Sequence();
                var menuWindow = _windowsManager.GetWindow<MainMenuWindow>();
                menuWindow.SilentChangeTab(Tabs.Home); //todo true inn intialize menu tab
                menuWindow.PreInitializeAnimation(AnimationWindowType.pos, Side.Right, Side.Left);

                sequence.Append(_windowsManager.ShowWindow(menuWindow));
                sequence.AppendCallback(() => _windowsManager.OpenWindow<ChooseCategoryWindow>().Initialize());
            });
        }

        #endregion

        #region Special Gift and Free Gems

        private IEnumerator ShowGiftPopUps()
        {
            yield return new WaitUntil(() => AppData.IsHidedSplashScreen && LeaderboardManager.IsReady);
            OpenStreakWindow(()=>TryShowUnlimLivesWindow(()=>TryShowLeaderboardResultWindow(TryShowGiftPopUp)));
        }


        private void TryShowUnlimLivesWindow(Action endCallback)
        {
            var date = RemoteConfigManager<RemoteKey>.GetString(RemoteKey.date_unlim_started);
            var success = DateTime.TryParse(date, out var dateTime);
            if (!success || dateTime.Date != DateTime.Today)
            {
                endCallback?.Invoke();
                return;
            }
            
            if (!PlayerPrefs.HasKey(date))
            {
                _windowsManager.OpenWindow<UnlimittedLivesWindow>().Initialize(endCallback);
                PlayerPrefs.SetInt(date,1);
            }
            else
            {
                endCallback?.Invoke();
            }
        }
        
        private void TryShowLeaderboardResultWindow(Action endCallback)
        {
            if (_leaderboardManager.IsNeedShowLeaderboardResultWindow)
            {
                _leaderboardManager.IsNeedShowLeaderboardResultWindow = false;

                var previousInfo = _leaderboardManager.PreviousInfo;
                var nowInfo = _leaderboardManager.LeaderboardInfo;
                var leaguesScoreString = RemoteConfigManager<RemoteKey>.GetString(RemoteKey.leaderboard_leagues_points_new);
                var leaguesScoreSplitedString = leaguesScoreString.Split(',');
                var leaguesScore = new List<int>();
                foreach (var number in leaguesScoreSplitedString)
                {
                    leaguesScore.Add(int.Parse(number));
                }
                if (previousInfo == null || nowInfo == null || leaguesScore == null || leaguesScore.Count < 1)
                {
                    Crashlytics.LogException(new Exception($"Previous Info is null ? - {previousInfo == null}," +
                                                           $"Now Info is null ? - {nowInfo == null}," +
                                                           $"leagues is null ? - {leaguesScore == null}," +
                                                           $"leagues count ? - {leaguesScore?.Count},"));
                    endCallback?.Invoke();
                    return;
                }

                var isWin = previousInfo.LeagueId < nowInfo.LeagueId;

                var playersCount = previousInfo.UserInfos[0].Score;


                if (previousInfo.LeagueId >= leaguesScore.Count - 1)
                {
                    endCallback?.Invoke();
                }
                else
                {
                    _windowsManager.OpenWindow<LeaderboardResultWindow>()
                        .Initialize(isWin, playersCount, leaguesScore[previousInfo.LeagueId], previousInfo.LeagueId,
                            nowInfo.LeagueId, endCallback);
                }
            }
            else
            {
                endCallback?.Invoke();
            }
        }

        private void TryShowGiftPopUp()
        {
            if (SessionManager.IsThisFirstSession)
            {
                DDebug.Log($"[Gift] It's first session");
                return;
            }

            if (!SessionManager.IsThisFirstSessionToday)
            {
                DDebug.Log($"[Gift] It isn't first session today");
                return;
            }

            var canShowSpecialGift = RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.special_gift_enable);
            var canShowFreeGems = RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.free_gems_enable);
            var useLastGift = canShowSpecialGift && canShowFreeGems;
            var lastShowedGiftPopUp = AppData.LastGiftPopUp;
            var hasReward = AdsManager.IsRewardedReady();

            DDebug.Log(
                $"[Gift] Special Gift = {canShowSpecialGift}," +
                $" Free Gems = {canShowFreeGems}," +
                $" Has Reward = {hasReward}," +
                $" Last showed pop-up = {lastShowedGiftPopUp}");

            if (canShowSpecialGift && !useLastGift || useLastGift && lastShowedGiftPopUp != GiftPopUpType.SpecialGift)
            {
                DDebug.Log($"[Gift] Show Special gift window");
                _windowsManager.OpenWindow<SpecialGiftWindow>().Initialize();
            }
            

            if (canShowFreeGems && !useLastGift || useLastGift && lastShowedGiftPopUp != GiftPopUpType.FreeGems)
            {
                DDebug.Log($"[Gift] Show Free Gems Window");
                _windowsManager.OpenWindow<FreeGemsWindow>().Initialize(null);
            }
        }
        
        
        
        private void OpenStreakWindow(Action endCallback)
        {
            if (RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.strike_on))
            {
                if(_dayStreakManager.IsNewStreakSession || (SessionManager.SessionNumber != 1 && !AppData.FirstShowDayStreak))
                {
                    if(_dayStreakManager.CurrentDayStreakState == DayStreakState.lose_one_streak)
                    {
                        _windowsManager.OpenWindow<LoseDayStreakWindow>().Initialize(() =>
                            {
                                _windowsManager.OpenWindow<IncreaseDayStreakWindow>().Initialize(endCallback);
                            }, 
                            endCallback);
                    }
                    else
                    {
                        _windowsManager.OpenWindow<IncreaseDayStreakWindow>().Initialize(endCallback);
                        AppData.FirstShowDayStreak = true;
                    }
                }
                else
                {
                    endCallback?.Invoke();
                }
            }
            else
            {
                endCallback?.Invoke();   
            }
           

           
        }

        #endregion


        public void OnChangeLanguage()
        {
            // Update current progress
            if (LevelProgress != null)
            {
                DDebug.Log("[Categories] Update Level Progress");
                _appData.UpdateCurrentProgress(_categoriesManager, progress => LevelProgress = progress);
            }

            LevelProgressEvent = null;

        }

        
        
        public void UpdateProgress(CurrentLevelProgress progress)
        {
            LevelProgress = progress;
        }

        #region Dev

        public void CompleteQuestion(bool success)
        {
            switch (_gameplay)
            {
                case TriviaGameplay triviaGameplay:
                    triviaGameplay.CompleteQuestion(success);
                    break;
                default:
                    break;
            }
        }

        #endregion
    }
}