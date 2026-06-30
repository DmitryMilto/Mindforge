using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Client.Core;
using Client.Data;
using Client.Managers;
using Client.RemoteConfig;
using Client.Scripts.UI;
using Client.UI;
using DG.Tweening;
using Firebase.Crashlytics;
using Severex;
using Severex.Ads;
using Severex.Analytics;
using Severex.DataManager.Provider;
using Severex.Localizations;
using Severex.RemoteConfig;
using Severex.Store;
using Severex.Tabs;
using Severex.Tools;
using Severex.Tools.Extensions;
using Severex.Windows;
using TMPro;
using Tools.Extensions;
using UI;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using Random = UnityEngine.Random;

namespace Client.Windows
{
    public class ChooseCategoryWindow : BaseWindowAnimatedPosAlpha, IAutoInjectable
    {
        [Inject] public  AppData _appData;
        [Inject] public  CategoriesManager _categoriesManager;
        [Inject] public  GameManager _gameManager;
        [Inject] public  ShopContainer _shopContainer;
   

        [Header("Top Panel:")] [SerializeField]
        private CanvasGroup _topPanelCanvasGroup;

        [SerializeField] private LivesPanel _livesPanel;
        [SerializeField] private CrystalPanel _crystalPanel;

        [Header("Categories Panel:")] [SerializeField]
        private AnimatedMaskButton[] _categoryButtons;

        [SerializeField] private TextMeshProUGUI _premiumCategoryPriceText;

        [Header("Bottom Panel:")] [SerializeField]
        private Button _reRollButton;

        [SerializeField] private TextMeshProUGUI _reRollPriceText;

        private List<CategoryInfo> _regularOpenedCategories;
        private CategoryInfo _regularNewCategory;
        private Dictionary<CategoryInfo, float> _regularCategoriesWeight;

        private List<CategoryInfo> _premiumOpenedCategories;
        private CategoryInfo _premiumNewCategory;
        private Dictionary<CategoryInfo, float> _premiumCategoriesWeight;

        private int _premiumCategoryPrice;
        private int _reRollPrice;

        private List<CategoryInfo> _selectedCacheCategories;
        private CategoryInfo _premiumCacheCategory;


        private Sequence _animation;
        
        private Action _onStartHide;
        private bool _onStartHideNeedOnlyIfStartGame;
        private bool _flagHideAction;
        private const string _mathCategoryId = "1722523049536";

        private void Start()
        {
            LocalizationManager.OnChangeLanguageEvent += OnChangeLanguage;
        }

        public void Initialize(Action onStartHide = null, 
            bool onStartHideNeedOnlyIfStartGame = false) //TODO too much arguments ???
        {
            if (AppData.IsNeedUpdateCategoriesWeight)
            {
                OnChangeLanguage();
                AppData.IsNeedUpdateCategoriesWeight = false;
            }
            
            AnalyticsManager.GameMode = GameMode.Classic;
            foreach (var btn in _categoryButtons)
            {
                btn.SetDefaultState();
            }
            
            _onStartHide = onStartHide;
            _onStartHideNeedOnlyIfStartGame = onStartHideNeedOnlyIfStartGame;
            _flagHideAction = false;

            var playerLevel = AppData.PlayerLevel;

            _regularOpenedCategories = PrepareCategoriesList(_regularOpenedCategories,
                _categoriesManager.RegularCategories, playerLevel, out _regularNewCategory);

            _premiumOpenedCategories = PrepareCategoriesList(_premiumOpenedCategories,
                _categoriesManager.PremiumCategories, playerLevel, out _premiumNewCategory);

            InitializeCategoriesWeight(ref _regularCategoriesWeight, ref _regularOpenedCategories);
            InitializeCategoriesWeight(ref _premiumCategoriesWeight, ref _premiumOpenedCategories);

            PrintCategoriesWeight();


            _reRollPrice = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.re_roll_price);
            _premiumCategoryPrice = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.premium_category_price);

            _premiumCategoryPriceText.text = _premiumCategoryPrice.ToCurrencyString();
            _reRollPriceText.text = _reRollPrice.ToCurrencyString();

            _reRollButton.onClick.AddListener(OnClickReRoll);
            //    _reRollButton.onClick.AddListener(() => { StartCoroutine(SimulateRerolls()); }); // DEV FEATURE

            AnalyticsManager.CategoryPopupShow();
        }

        public override void OnShowed()
        {
            base.OnShowed();
            
            List<string> cachePremium = new List<string>();
            List<string> cacheRegular = new List<string>();
            if (_premiumCacheCategory != null)
            {
                cachePremium.Add(_premiumCacheCategory.Key);
            }

            if (_selectedCacheCategories != null)
            {
                foreach (var k in _selectedCacheCategories)
                {
                    cacheRegular.Add(k.Key);
                }
            }
            
            
            FillCategories(cacheRegular,cachePremium,true);
        }
        

        public override void OnStartShow()
        {
            base.OnStartShow();

            _livesPanel.OnActivate();
            _crystalPanel.OnActivate();
            _topPanelCanvasGroup.alpha = 0;

            Sequence sequence = DOTween.Sequence();
            sequence.Append(_topPanelCanvasGroup.DOFade(1, 0.3f));
        }

        private List<CategoryInfo> PrepareCategoriesList(List<CategoryInfo> openedCategories,
            List<CategoryInfo> categories, int playerLevel, out CategoryInfo newCategoryInfo)
        {
            var result = categories
                .Where(category => category.OpenedFrom <= playerLevel)
                .ToList();

            newCategoryInfo = null;
            if (openedCategories == null || openedCategories.Count < result.Count)
            {
                var hasNewCategory = openedCategories != null;

                if (hasNewCategory)
                {
                    newCategoryInfo = result[^1];
                }
            }

            return result;
        }

        private void InitializeCategoriesWeight(ref Dictionary<CategoryInfo, float> categoriesWeight,
            ref List<CategoryInfo> openedCategories)
        {
            categoriesWeight ??= new Dictionary<CategoryInfo, float>();

            
            
            if (categoriesWeight.Count == openedCategories.Count) return;
            var isFirstInitialize = categoriesWeight.Count < 1;

            for (var i = 0; i < openedCategories.Count; i++)
            {
                if (categoriesWeight.ContainsKey(openedCategories[i])) continue;

                categoriesWeight.Add(openedCategories[i],
                    isFirstInitialize ? 100f : categoriesWeight.Values.Max() * 2);
                
            }
        }

        private void DecreaseCategoryWeight(Dictionary<CategoryInfo, float> categoriesWeight,
            List<CategoryInfo> categoryInfo, float value)
        {
            for (var i = 0; i < categoriesWeight.Count; i++)
            {
                var pair = categoriesWeight.ElementAt(i);
                if (categoryInfo.Contains(pair.Key))
                {
                    categoriesWeight[pair.Key] /= value;
                }
                else
                {
                    categoriesWeight[pair.Key] *= value;
                     //DEV FEATURE

                }
            }
            
            NormalizeCategoriesWeights(categoriesWeight);
        }

        private void DecreaseCategoryWeight(Dictionary<CategoryInfo, float> categoriesWeight, CategoryInfo categoryInfo,
            float value)
        {
            for (var i = 0; i < categoriesWeight.Count; i++)
            {
                var pair = categoriesWeight.ElementAt(i);
                if (categoryInfo == pair.Key)
                {
                    categoriesWeight[pair.Key] /= value;
                }
                else
                {
                    categoriesWeight[pair.Key] *= value;
                    // categoriesWeight[pair.Key] = Math.Min(categoriesWeight[pair.Key], 10000); //DEV FEATURE
                }
            }

            NormalizeCategoriesWeights(categoriesWeight);
        }

        private const float MaxCategoriesWeight = 100000f;
        private const float MinCategoriesWeight = 5f;
        private const float CategoriesWeightNormalizeValue = 100f;
        private void NormalizeCategoriesWeights(Dictionary<CategoryInfo, float> categoriesWeight)
        {
            var hasMoreThenMax = false;
            var hasMinThenMin = false;
            foreach (var weightValue in categoriesWeight.Values)
            {
                if (weightValue > MaxCategoriesWeight)
                {
                    hasMoreThenMax = true;
                }

                if (weightValue < MinCategoriesWeight)
                {
                    hasMinThenMin = true;
                }

            }

            if (!hasMoreThenMax && !hasMinThenMin) return;

            if (hasMoreThenMax)
            {
                for (var i = 0; i < categoriesWeight.Count; i++)
                {
                    var pair = categoriesWeight.ElementAt(i);
                    categoriesWeight[pair.Key] /= CategoriesWeightNormalizeValue;
                }
            }
            
            for (var i = 0; i < categoriesWeight.Count; i++)
            {
                var pair = categoriesWeight.ElementAt(i);
                categoriesWeight[pair.Key] = Math.Max(categoriesWeight[pair.Key], MinCategoriesWeight);
            }
            
        }

        private void FillCategories(List<string> cacheRegular,List<string> cachePremium,bool needMathCategoryForceAdd = false)
        {
            DDebug.Log($"[{this}] : FillCategories : ");
            var regularCategoriesCount = _categoryButtons.Length - 1;

            for (var i = 0; i < _categoryButtons.Length; i++)
            {
                _categoryButtons[i].Dispose();
            }

            for (var i = 0; i < regularCategoriesCount; i++)
            {
                DDebug.Log($"[{this}] : FillCategories : "); //embeddedfileshelper
            }

            // Regular
            if (_selectedCacheCategories == null || _selectedCacheCategories.Count < 1)
            {
                _selectedCacheCategories ??= new List<CategoryInfo>();
                _selectedCacheCategories.AddRange(GetRandomCategories(_regularCategoriesWeight,
                    _regularNewCategory, regularCategoriesCount,cacheRegular,needMathCategoryForceAdd));


                for (var i = 0; i < regularCategoriesCount; i++)
                {
                    _categoryButtons[i].Initialize(_selectedCacheCategories[i], OnClickRegularCategory);
                    _categoryButtons[i].PrepareAnimation(_selectedCacheCategories[i].Color,
                        _selectedCacheCategories[i].Name, _selectedCacheCategories[i].Key);
                }

                DecreaseCategoryWeight(_regularCategoriesWeight, _selectedCacheCategories, 1.25f);
            }
            else
            {
                for (var i = 0; i < regularCategoriesCount; i++)
                {
                    _categoryButtons[i].Initialize(_selectedCacheCategories[i], OnClickRegularCategory);
                    _categoryButtons[i].PrepareAnimation(_selectedCacheCategories[i].Color,
                        _selectedCacheCategories[i].Name, _selectedCacheCategories[i].Key);
                }
            }

            // Premium
            if (_premiumCacheCategory == null)
            {
                var premiumCategory = GetRandomCategories(_premiumCategoriesWeight, _premiumNewCategory, 1,
                    cachePremium)[0];
                _premiumCacheCategory = premiumCategory;

                _categoryButtons[^1].Initialize(premiumCategory, OnClickPremiumCategory, true);
                _categoryButtons[^1].PrepareAnimation(premiumCategory.Color, premiumCategory.Name, premiumCategory.Key);

                DecreaseCategoryWeight(_premiumCategoriesWeight, premiumCategory, 1.25f);
            }
            else
            {
                _categoryButtons[^1].Initialize(_premiumCacheCategory, OnClickPremiumCategory, true);
                _categoryButtons[^1].PrepareAnimation(_premiumCacheCategory.Color, _premiumCacheCategory.Name,
                    _premiumCacheCategory.Key);
            }

            StartMaskAnimation();
        }

        private void StartMaskAnimation()
        {
            SetStatesCategoriesButtons(false);
            _animation?.Kill();
            _animation = DOTween.Sequence();

            foreach (var btn in _categoryButtons)
            {
                _animation.Append(btn.MaskAnimation());
                _animation.AppendCallback(() => btn.SetInteractable(true));
            }
        }

        private void SetStatesCategoriesButtons(bool state)
        {
            foreach (var btn in _categoryButtons)
            {
                btn.SetInteractable(state);
            }
        }

        private List<CategoryInfo> GetRandomCategories(Dictionary<CategoryInfo, float> categoriesWeight,
            CategoryInfo newCategory, int count,List<string> previousCategories,bool needForceMathCategory = false)
        { 
                var result = new List<CategoryInfo>(count);
                var values = new Dictionary<CategoryInfo, float>(categoriesWeight.Count);
                var sum = 0;

                // Add new category to result

                if (newCategory != null)
                {
                    if (!AppData.IsForceShowNewCategory(newCategory.Key))
                    {
                        result.Add(newCategory);
                        AppData.SetForceShowNewCategory(newCategory.Key);

                        if (result.Count == count) return result;
                    }
                }

                //create list of non-ended categories 
                var infoQuestionsCategoriesCount =
                    _appData.GetCategoryMaxQuestionClassicMode(AppData.ClassicServerGroup);
                List<string> correctCategories = new List<string>();

                if (infoQuestionsCategoriesCount != null)
                {
                    foreach (var pair in categoriesWeight)
                    {
                        if (infoQuestionsCategoriesCount.TryGetValue(pair.Key.Key, out var maxCount))
                        {
                            var currentCount = _appData.GetCategoryState(pair.Key.Key);
                            if (currentCount * 5 < maxCount) correctCategories.Add(pair.Key.Key);
                        }
                        else
                        {
                            correctCategories.Add(pair.Key.Key);
                        }
                    }
                }


                var isCanAddedMath = RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.math_category_use);

                var mathCategory = categoriesWeight.FirstOrDefault((k) => k.Key.Key == _mathCategoryId).Key;
                if (isCanAddedMath)
                {
                    if (needForceMathCategory)
                    {
                        if (correctCategories.Contains(_mathCategoryId))
                        {
                            if (mathCategory != null)
                            {
                                result.Add(mathCategory);
                                correctCategories.Remove(_mathCategoryId);
                                categoriesWeight.Remove(mathCategory);
                            }
                        }
                    }
                }
                else
                {
                    correctCategories.Remove(_mathCategoryId);
                    if (mathCategory != null) categoriesWeight.Remove(mathCategory);
                    values = new Dictionary<CategoryInfo, float>(categoriesWeight.Count);
                }



                string categoryNotUsedKey = string.Empty;
                if (previousCategories != null && previousCategories.Count > 0)
                {
                    var rndN = Random.Range(0, previousCategories.Count);
                    categoryNotUsedKey = previousCategories[rndN];
                }

                if (correctCategories.Count >= count)
                {
                    foreach (var pair in categoriesWeight)
                    {
                        if (correctCategories.Contains(pair.Key.Key) && pair.Key.Key != categoryNotUsedKey)
                        {
                            sum += (int)pair.Value;
                            values.TryAdd(pair.Key, sum);
                        }
                    }


                    if (values.Count < count)
                    {
                        foreach (var pair in categoriesWeight)
                        {
                            if (correctCategories.Contains(pair.Key.Key) && pair.Key.Key != categoryNotUsedKey)
                            {
                                result.Add(pair.Key);
                            }
                        }

                        foreach (var pair in categoriesWeight)
                        {
                            if (pair.Key.Key != categoryNotUsedKey)
                            {
                                sum += (int)pair.Value;
                                values.TryAdd(pair.Key, sum);
                            }
                        }
                    }
                }
                else
                {
                    foreach (var pair in categoriesWeight)
                    {
                        if (correctCategories.Contains(pair.Key.Key) && pair.Key.Key != categoryNotUsedKey)
                        {
                            result.Add(pair.Key);
                        }
                    }

                    foreach (var pair in categoriesWeight)
                    {
                        if (pair.Key.Key != categoryNotUsedKey)
                        {
                            sum += (int)pair.Value;
                            values.TryAdd(pair.Key, sum);
                        }
                    }
                }



                var random = new System.Random();
                var firstPair = values.First();

                if (values.Count < 2)
                {
                    result.Add(firstPair.Key);
                    return result;
                }

                var preLastValue = values.ElementAt(values.Count - 2).Value;

                while (result.Count < count)
                {

                    try
                    {
                        var randomValue = random.Next(0, sum);
                        
                        if (randomValue <= firstPair.Value)
                        {
                            if (result.Contains(firstPair.Key)) continue;
                            result.Add(firstPair.Key);
                        }
                        else if (randomValue > preLastValue)
                        {
                            var lastPair = values.Last();
                            if (result.Contains(lastPair.Key)) continue;
                            result.Add(lastPair.Key);
                        }
                        else
                        {
                            foreach (var value in values)
                            {
                                if (value.Value < randomValue) continue;

                                if (result.Contains(value.Key)) continue;
                                result.Add(value.Key);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        StringBuilder st = new StringBuilder();
                        foreach (var VARIABLE in categoriesWeight)
                        {
                            st.Append($"{VARIABLE.Key} = {VARIABLE.Value}/");
                        }
                        
                        
                        
                        Crashlytics.Log($"[ChooseCategoryWindow] " +
                                        $"Exception is {ex}," +
                                        $"sum is {sum}," +
                                        $"correctCategories.Count is {correctCategories.Count}" +
                                        $"weights is {st}");
                        return null;
                    }
                }

                values.Clear();
                
                return result;
            

            
        }

        private void OnClickCategory(CategoryInfo categoryInfo, Dictionary<CategoryInfo, float> categoriesWeight,
            Action onError = null)
        {
            if (!_shopContainer.CanUseCurrencyCount(CurrencyType.Life))
            {
                _windowsManager.OpenWindow<NotEnoughLivesWindow>()
                    .Initialize(GameConstants.AdsPlacement.CategoryScreenNoLives, null, null);
                return;
            }

            var categoryKey = categoryInfo.Key;
            var categoryState = _appData.GetCategoryState(categoryKey);
            var expectedCategoryState = _appData.GetCategoryExpectedState(categoryKey);
            var expectedCategoryStateUpdated = _appData.GetCategoryExpectedUpdated(categoryKey);

            if (categoryState > 0 && !NetworkConnectionChecker.IsConnected)
            {
                _windowsManager.OpenWindow<OopsWindow>().Initialize(
                    () => OnClickCategory(categoryInfo, categoriesWeight, onError),
                    () => onError?.Invoke(),
                    GameConstants.Analytics.Params.NoInternerKey);
                return;
            }

            var isExistLevel = _appData.IsExistLevel(categoryKey, categoryState);

            BaseWindow loadingWindow = null;

            _flagHideAction = true;
            if (!isExistLevel)
            {
                loadingWindow = _windowsManager.GetWindow<LevelLoaderWindow>();
                _windowsManager.ShowWindow(loadingWindow);
                TryLoadLastIndex();
            }
            else
            {
                TryLoadLevel();
            }

            void TryLoadLastIndex()
            {
                if (expectedCategoryStateUpdated)
                {
                    _appData.PreloadLevel(categoryKey, categoryState, expectedCategoryState,null, result =>
                    {
                        if (result) TryLoadLevel();
                        else
                        {
                            _windowsManager.OpenWindow<OopsWindow>().Initialize(
                                TryLoadLastIndex,
                                () =>
                                {
                                    if (loadingWindow != null) _windowsManager.Close(loadingWindow);
                                    onError?.Invoke();
                                },
                                GameConstants.Analytics.Params.NoLevelsKey);
                        }
                    });
                }
                else
                {
                    _appData.LoadLastCategoryIndex(categoryKey, (st) =>
                    {
                        if (!string.IsNullOrEmpty(st))
                        {
                            var res = int.TryParse(st, out var count);
                            count += 1;
                            if (res)
                            {
                                _appData.SetCategoryExpectedState(categoryKey,
                                    Math.Min(count,_appData.GetCategoryState(categoryKey) * GameConstants.QuestionsInLevelCount));
                                _appData.SetCategoryExpectedUpdated(categoryKey);
                                
                                _appData.UpdateClassicLevelsAfterDownloadExpectedIndex(categoryKey,
                                    _appData.GetCategoryState(categoryKey), _appData.GetCategoryExpectedState(categoryKey),
                                    (p) =>
                                    {
                                        _gameManager.UpdateProgress(p);
                                    }, () =>
                                    {
                                        _appData.PreloadLevel(categoryKey, _appData.GetCategoryState(categoryKey),
                                            _appData.GetCategoryExpectedState(categoryKey),null,result =>
                                            {
                                                if (result) TryLoadLevel();
                                                else
                                                {
                                                    _windowsManager.OpenWindow<OopsWindow>().Initialize(
                                                        TryLoadLastIndex,
                                                        () =>
                                                        {
                                                            if (loadingWindow != null) _windowsManager.Close(loadingWindow);
                                                            onError?.Invoke();
                                                        },
                                                        GameConstants.Analytics.Params.NoLevelsKey);
                                                }
                                            });
                                        _windowsManager.ShowWindow(loadingWindow);
                                    });
                            }
                            else
                            {
                                _windowsManager.OpenWindow<OopsWindow>().Initialize(
                                    TryLoadLastIndex,
                                    () =>
                                    {
                                        if (loadingWindow != null) _windowsManager.Close(loadingWindow);
                                    },
                                    GameConstants.Analytics.Params.NoLevelsKey);
                            }
                        }
                        else
                        {
                            _windowsManager.OpenWindow<OopsWindow>().Initialize(
                                TryLoadLastIndex,
                                () =>
                                {
                                    if (loadingWindow != null) _windowsManager.Close(loadingWindow);
                                },
                                GameConstants.Analytics.Params.NoLevelsKey);
                        }
                    });
                }



            }

            void TryLoadLevel()
            {
                DDebug.Log("[TriviaGameplay] TryLoadLevel");
                var requestControl = new ServerRequestControl();
                _appData.LoadQuestions(categoryKey, categoryState, expectedCategoryState,null, requestControl,
                    result =>
                    {
                        if (result == null)
                        {
                            _windowsManager.OpenWindow<OopsWindow>().Initialize(
                                TryLoadLevel,
                                () =>
                                {
                                    if (loadingWindow != null) _windowsManager.Close(loadingWindow);
                                    onError?.Invoke();
                                },
                                GameConstants.Analytics.Params.NoLevelsKey);
                            return;
                        }

                        AnalyticsManager.StartGame(categoryInfo.Key, categoryInfo.IsPremium, result);

                        var playerLevel = AppData.PlayerLevel;
                        DecreaseCategoryWeight(categoriesWeight, categoryInfo, 1.1f);
                        var nextCategory =
                            _categoriesManager.AllCategories.Values.FirstOrDefault(category =>
                                category.OpenedFrom >= playerLevel);

                        var levelReward = nextCategory?.OpenedFrom == playerLevel + 1
                            ? Reward.GetRandomRewards(
                                _categoriesManager.AllCategories.Values.Count(category =>
                                    category.OpenedFrom > 0 && category.OpenedFrom < playerLevel))
                            : null;

                        var levelProgress = new CurrentLevelProgress
                        {
                            Questions = result,
                            Answers = new bool[result.Length],
                            Category = categoryInfo.Key,
                            Reward = levelReward,
                            IsStarted = new bool[result.Length],
                            IsPremium = categoryInfo.IsPremium
                        };

                        _gameManager.PrepareGame(levelProgress);
                        _appData.SaveCurrentProgress(levelProgress);

                        ClearCache();

                        if(loadingWindow != null)_windowsManager.Close(loadingWindow);
                        
                        var placement = GameConstants.AdsPlacement.LevelStart;
                        
                        WhiteScreen.Instance.Show(() =>
                        {
                            _windowsManager.CloseFast(this);
                            var wnd = _windowsManager.GetWindow<GameWindow>();
                            wnd.PreInitializeAnimation(AnimationWindowType.alpha, Side.Left, Side.Right);
                            _windowsManager.ShowFastWindow(wnd);
                            AdsManager.ShowInterstitial(placement, (res) =>
                            {
                                WhiteScreen.Instance.Hide(() =>
                                {
                                    _gameManager.StartGame();
                                });
                            });
                        });
                    });
            }
        }

        private void OnClickRegularCategory(CategoryInfo categoryInfo)
        {
            AnalyticsManager.CategoryPopupAction(GameConstants.Analytics.Params.ChooseKey, categoryInfo.Key,
                categoryInfo.IsPremium);

            OnClickCategory(categoryInfo, _regularCategoriesWeight);
        }

        private void OnClickPremiumCategory(CategoryInfo categoryInfo)
        {
            if (_shopContainer.UseCurrencyCount(CurrencyType.Crystals, _premiumCategoryPrice))
            {
                AnalyticsManager.CategoryPopupAction(GameConstants.Analytics.Params.ChooseKey, categoryInfo.Key,
                    categoryInfo.IsPremium);
                AnalyticsManager.HintSpend(string.Empty, true,
                    string.Empty, -1,
                    -1,
                    new BuyProductSink(GameConstants.Analytics.Params.GemsKey,
                        GameConstants.Analytics.Params.PremiumCategoryKey)
                    {
                        Amount = _premiumCategoryPrice,
                        Currency = GameConstants.Analytics.Params.UnitKey
                    }, new BuyProductSource());

                void OnLoadingError()
                {
                    // Refund
                    _shopContainer.AddCurrencyCount(CurrencyType.Crystals, _premiumCategoryPrice);
                    AnalyticsManager.HintGet(new BuyProductSink(),
                        new BuyProductSource(GameConstants.Analytics.Params.GemsKey,
                            GameConstants.Analytics.Params.PremiumErrorLoadingKey,
                            GameConstants.Analytics.Params.UnitKey, _premiumCategoryPrice));
                }

                OnClickCategory(categoryInfo, _premiumCategoriesWeight, OnLoadingError);
            }
            else
            {
                _windowsManager.OpenWindow<NotEnoughCrystalsWindow>()
                    .Initialize(GameConstants.AdsPlacement.CategoryScreenPremium, null);
            }
        }

        private void OnClickReRoll()
        {
            if (_shopContainer.UseCurrencyCount(CurrencyType.Crystals, _reRollPrice))
            {
                AnalyticsManager.CategoryPopupAction(GameConstants.Analytics.Params.RerollKey, null, false);
                AnalyticsManager.HintSpend(string.Empty, false,
                    string.Empty, -1,
                    -1,
                    new BuyProductSink(GameConstants.Analytics.Params.GemsKey, GameConstants.Analytics.Params.RerollKey)
                    {
                        Amount = _reRollPrice,
                        Currency = GameConstants.Analytics.Params.UnitKey
                    }, new BuyProductSource());

                _animation.Kill(true);
                
                List<string> cachePremium = new List<string>();
                List<string> cacheRegular = new List<string>();
                if (_premiumCacheCategory != null)
                {
                    cachePremium.Add(_premiumCacheCategory.Key);
                }

                if (_selectedCacheCategories != null)
                {
                    foreach (var k in _selectedCacheCategories)
                    {
                        cacheRegular.Add(k.Key);
                    }
                }
            
                
                ClearCache();
                PrintCategoriesWeight();
                DOTween.Sequence().AppendInterval(0.1f).AppendCallback(()=>
                {
                    FillCategories(cacheRegular,cachePremium);
                });
            }
            else
            {
                _windowsManager.OpenWindow<NotEnoughCrystalsWindow>()
                    .Initialize(GameConstants.AdsPlacement.CategoryScreenReRoll, null);
            }
        }

        public override Sequence Close()
        {
            AnalyticsManager.CategoryPopupAction(GameConstants.Analytics.Params.CloseKey, "null", false);
            AnalyticsManager.GameMode = GameMode.None;
            return base.Close();
        }

        public override void OnStartHide()
        {
            base.OnStartHide();
            if (_onStartHideNeedOnlyIfStartGame)
            {
                if (_flagHideAction) _onStartHide?.Invoke();
            }
            else
            {
                _onStartHide?.Invoke();
            }

            Sequence sequence = DOTween.Sequence();
            sequence.Append(_topPanelCanvasGroup.DOFade(0, 0.3f));
        }

        public override void OnHided()
        {
            base.OnHided();
            Dispose();
        }

        private void ClearCache()
        {
            _selectedCacheCategories.Clear();
            _premiumCacheCategory = null;
        }
        
        private void OnChangeLanguage()
        {
            _regularOpenedCategories?.Clear();
            _regularOpenedCategories = null;
            _regularCategoriesWeight?.Clear();
            _regularCategoriesWeight = null;
            
            _premiumOpenedCategories?.Clear();
            _premiumOpenedCategories = null;
            _premiumCategoriesWeight?.Clear();
            _premiumCategoriesWeight = null;
            
            _selectedCacheCategories?.Clear();
            _selectedCacheCategories = null;
            _premiumCacheCategory = null;
            
            _premiumNewCategory = null;
            _regularNewCategory = null;
        }

        private void Dispose()
        {
            _reRollButton.onClick.RemoveListener(OnClickReRoll);

            for (var i = 0; i < _categoryButtons.Length; i++)
            {
                _categoryButtons[i].Dispose();
            }

            _livesPanel.OnDeactivate();
            _crystalPanel.OnDeactivate();

            _regularNewCategory = null;
            _premiumNewCategory = null;
            _animation.Kill(true);
        }


        #region Dev

        private void PrintCategoriesWeight()
        {
            var s = "";

            foreach (var category in _regularCategoriesWeight.OrderByDescending(info => info.Value))
            {
                s += $"key = '{category.Key.Key}', name = '{category.Key.Name}', value = '{category.Value}'\n";
            }

            DDebug.Log($"[Categories] Regular Categories Weight: \n{s}");

            s = "";

            foreach (var category in _premiumCategoriesWeight.OrderByDescending(info => info.Value))
            {
                s += $"key = '{category.Key.Key}', name = '{category.Key.Name}', value = '{category.Value}'\n";
            }

            DDebug.Log($"[Categories] Premium Categories Weight: \n{s}");
        }

        private IEnumerator SimulateRerolls()
        {
            var attempts = 0;

            do
            {
                ClearCache();
                TestFillCategories();
                var cheker = new HashSet<string>();
                foreach (var VARIABLE in _selectedCacheCategories)
                {
                    if (!cheker.Add(VARIABLE.Name)) DDebug.Log("ALARM");
                }

                attempts++;
                yield return null;
            } while (attempts < 10000);

            DDebug.Log("END");
        }


        private void TestFillCategories()
        {
            /*var regularCategoriesCount = _categoryButtons.Length - 1;

            for (var i = 0; i < _categoryButtons.Length; i++)
            {
                _categoryButtons[i].Dispose();
            }

            // Regular
            if (_selectedCacheCategories == null || _selectedCacheCategories.Count < 1)
            {
                _selectedCacheCategories ??= new List<CategoryInfo>();
                _selectedCacheCategories.AddRange(GetRandomCategories(_regularCategoriesWeight,
                    _regularNewCategory, regularCategoriesCount));

                DecreaseCategoryWeight(_regularCategoriesWeight, _selectedCacheCategories, 1.25f);
            }
            else
            {
                DDebug.Log("Don't clear cache");
            }

            // Premium
            if (_premiumCacheCategory == null)
            {
                var premiumCategory = GetRandomCategories(_premiumCategoriesWeight, _premiumNewCategory, 1)[0];
                _premiumCacheCategory = premiumCategory;


                DecreaseCategoryWeight(_premiumCategoriesWeight, premiumCategory, 1.25f);
            }
            else
            {
                DDebug.Log("Don't clear cache premium");
            }*/
        }

        #endregion
    }
}