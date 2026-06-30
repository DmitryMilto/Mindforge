using System.Collections.Generic;
using System.Linq;
using Client;
using Client.Core;
using Client.Data;
using Client.RemoteConfig;
using Client.Scripts.UI;
using Client.UI;
using Client.Windows;
using DG.Tweening;
using Severex.Ads;
using Severex.Analytics;
using Severex.Localizations;
using Severex.RemoteConfig;
using Severex.Spine;
using Severex.Store;
using Severex.Tabs;
using Severex.Tools.Extensions;
using Severex.Windows;
using SeverexLifeOpsModule;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using Random = UnityEngine.Random;

public class EndLevelWindow : BaseWindowAnimatedAlpha
{
    [Inject] public  CategoriesManager _categoriesManager;
    [Inject] public  AppData _appData;
    [Inject] public  ShopContainer _shopContainer;
 

    [Header("Top Panel:")] [SerializeField]
    private LivesPanel _livesPanel;

    [SerializeField] private StarsPanel _starsPanel;
    [SerializeField] private CrystalPanel _crystalPanel;

    [Header("Message Panel:")] [SerializeField]
    private TextMeshProUGUI _messageTitle;

    [SerializeField] private TextMeshProUGUI _messageSubtitle;

    [Header("Score Panel:")] [SerializeField]
    private GiftProgressView _giftProgress;

    [Header("Reward Panel:")] [SerializeField]
    private RawImage _categoryImage;
    
    [SerializeField] private GameObject _rewardCrystal;
    [SerializeField] private TextMeshProUGUI _rewardCrystalText;
    [SerializeField] private GameObject _space;
    [SerializeField] private GameObject _rewardLife;
    [SerializeField] private TextMeshProUGUI _rewardLifeText;

    [Header("Bottom Panel:")] [SerializeField]
    private TextMeshProUGUI _descriptionText;

    [Header("Animation:")] [SerializeField]
    private RectTransform _fireworkRectTransform;

    [SerializeField] private CanvasGroup _buttonsCanvasGroup;
    [SerializeField] private CanvasGroup _currencyPanelsCanvasGroup;
    [SerializeField] private RectTransform _brainIconRectTransform;
    [SerializeField] private RectTransform _brainIconRectTransformChristmas;
    [SerializeField] private RectTransform _messageRectTransform;
    [SerializeField] private CanvasGroup _scorePanelCanvasGroup;
    [SerializeField] private CanvasGroup _starPanelCanvasGroup;
    [SerializeField] private RectTransform _starRectTransform;
    [SerializeField] private RectTransform _starPanelOverlayRectTransform;
    [SerializeField] private CanvasGroup _progressPanelCanvasGroup;
    [SerializeField] private CanvasGroup _descriptionCanvasGroup;
    [SerializeField] private CanvasGroup _rewardsPanelCanvasGroup;
    [SerializeField] private GiftOpeningAnimator _giftOpeningAnimator;
    [SerializeField] private CanvasGroup _giftBoxCanvasGroup;
    [SerializeField] private RectTransform _cristalIconWrapperRectTransform;
    [SerializeField] private RectTransform _cristalIconRectTransform;
    [SerializeField] private CanvasGroup _cristalIconCanvasGroup;
    [SerializeField] private RectTransform _cristalOverlayRectTransform;
    [SerializeField] private CanvasGroup _cristalTextCanvasGroup;
    [SerializeField] private RectTransform _lifeIconWrapperRectTransform;
    [SerializeField] private RectTransform _lifeIconRectTransform;
    [SerializeField] private CanvasGroup _lifeIconCanvasGroup;
    [SerializeField] private RectTransform _lifeOverlayRectTransform;
    [SerializeField] private CanvasGroup _lifeTextCanvasGroup;
    [SerializeField] private CanvasGroup _tapToContinueCanvasGroup;

    [SerializeField] private RectTransform _leftArm;
    [SerializeField] private RectTransform _rightArm;
    [SerializeField] private RectTransform[] _eyes;
    [SerializeField] private RectTransform _mouth;


    [SerializeField] private RectTransform _giftScorePanelRectTransform;
    [SerializeField] private RectTransform _giftRewardPanelRectTransform;
    [SerializeField] private RectTransform _cristalsTopPanelRectTransform;
    [SerializeField] private RectTransform _livesTopPanelRectTransform;

    [SerializeField] private TextMeshProUGUI _starsCounterText;
    [SerializeField] private TextMeshProUGUI _starsAdditionalText;
    [SerializeField] private RectTransform _starsAdditionalRectTransform;
    [SerializeField] private CanvasGroup _starsAdditionalCanvasGroup;
    [SerializeField] private Button _tapZone;

    [SerializeField] private TextMeshProUGUI _categoryText;
    [SerializeField] private GameObject _categoryTitleGameObject;


    [SerializeField] private CanvasGroup _bottomBtnsCanvasGroup;
    [SerializeField] private CanvasGroup _noRewardBtncanvasGroup;
    [SerializeField] private CanvasGroup _defaultBottomPanelCanvasGroup;
    [SerializeField] private Button _rewardBtn;
    [SerializeField] private RectTransform _rewardBtnRectTransform;
    
    [SerializeField] private Image _bgDecoration;

    [SerializeField] private GameObject _christmasGameobject;
    [SerializeField] private GameObject _defaultGameobject;
    
    
    
    

    private const string DescriptionTemplateKey = "end_level_description";
    private const string Title1Key = "end_level_title_1";
    private const string RewardTitle1Key = "end_level_category_title";
    private const string Subtitle1Key = "end_level_subtitle_1";
    private const string Subtitle2Key = "end_level_subtitle_2";
    private const string PlusTemplate = "+{0}";

    private const int StarsAdditionalPanelStartPosY = 151;

    private int _levelPoints;
    private int _startPoints;
    private int _playerLevel;
    private bool _loading;
    private bool _hasReward;
    private Sequence _continueShowing;
    private Sequence _eyesCycleAnimation;
    private RewardType _rewardType;
    private CategoryInfo _nextCategory;
    private List<CategoryInfo> _allCategoriesList;
    private CurrentLevelProgress _levelProgress;
    private bool _isNeedLogAdsTriggerEvent;

    private Sequence _continueRewardAnimation;
    private Sequence _rewardBtnBounceAnimation;
    private Reward[] _rewards;
    private bool _isNeedAndShowedRewardAnimation;

    private bool _isRewardVideoLoaded;
    private bool _isAnimateShowedWindow;


    private bool _isEvent;

    private enum RewardType
    {
        Both,
        Crystals,
        Lives
    }

    public void Initialize(CurrentLevelProgress levelProgress, int levelPoint,
        Reward[] rewards, bool needAdsEvent,bool isAnimateShowedWindow = true,bool isEvent = false)
    {
        _isEvent = isEvent;
        _isAnimateShowedWindow = isAnimateShowedWindow;
        _isRewardVideoLoaded = AdsManager.IsRewardedReady();
        _levelProgress = levelProgress;
        _levelPoints = levelPoint;
        _startPoints = ShopContainer.Instance.GetCurrencyCount(CurrencyType.Star, true);
        _isNeedLogAdsTriggerEvent = needAdsEvent;
        _rewards = rewards;

        SetUpperTitles(false);

        
        _descriptionText.text = string.Format(DescriptionTemplateKey.Translate(), GetRandomStatisticPercent());
        _starsPanel.SetValue(_startPoints);
        _isNeedAndShowedRewardAnimation = false;

        _playerLevel = AppData.PlayerLevel;
        var lastPlayerLevel = _playerLevel - 1;
        _allCategoriesList = _categoriesManager.AllCategories.Values.ToList();
        _nextCategory = _allCategoriesList.FirstOrDefault(category => category.OpenedFrom > lastPlayerLevel);

        SetRewards(rewards, _nextCategory);

        if (_isEvent)
        {
            _giftProgress.Initialize(LifeOpsManager.CurrentLevel - 1, null, null,true);
        }
        else
        {
            _giftProgress.Initialize(lastPlayerLevel, _nextCategory, _allCategoriesList);
        }
        _defaultGameobject.SetActive(!RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.christmas_on));
        _christmasGameobject.SetActive(RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.christmas_on));
       
        
        _bgDecoration.gameObject.SetActive(LifeOpsManager.IsPlayerInEvent);
        if (LifeOpsManager.IsPlayerInEvent)
            _bgDecoration.sprite = LifeOpsManager.DecorationBackground;
        

        PrepareShowAnimation();

        _tapZone.onClick.AddListener(ContinueButton);
        _rewardBtn.onClick.AddListener(ShowRewardBtnListener);

        AnalyticsManager.EndLevelScreenShow(_levelProgress.Category, _levelProgress.IsPremium,
            _levelProgress.Questions, _hasReward, _hasReward && _isRewardVideoLoaded);
        _bottomBtnsCanvasGroup.blocksRaycasts = false;
        _bottomBtnsCanvasGroup.interactable = false;
    }


    private void StartBounceAnimation()
    {
        _rewardBtnBounceAnimation?.Kill(true);
        _rewardBtnBounceAnimation = DOTween.Sequence();


        _rewardBtnBounceAnimation.AppendInterval(5);
        _rewardBtnBounceAnimation.Append(_rewardBtnRectTransform.DOScale(1.1f, 0.2f));
        _rewardBtnBounceAnimation.Append(_rewardBtnRectTransform.DOScale(1f, 0.2f));

        _rewardBtnBounceAnimation.SetLoops(-1);
    }
    
    
    private void ShowRewardBtnListener()
    {
        _rewardBtnBounceAnimation?.Kill(true);
        AdsManager.ShowRewardedOrInter(GameConstants.AdsPlacement.EndLevelWindow,rewardResult =>
            {
                if (rewardResult == RewardResult.Finished)
                {
                    OnRewardCompleted();
                }
                
                else if(rewardResult == RewardResult.Canceled)
                {
                    _contentCanvasGroup.blocksRaycasts = true;
                    
                }
                else
                {
                    _windowsManager.OpenWindow<OopsWindow>().Initialize(ShowRewardBtnListener,
                        () =>
                        {
                            _contentCanvasGroup.blocksRaycasts = true;
                        },
                        GameConstants.Analytics.Params.NoInternerKey);
                }
            });
    }

    private void OnRewardCompleted()
    {
        _tapZone.interactable = false;
        _bottomBtnsCanvasGroup.interactable = false;
        foreach (var reward in _rewards)
        {
            _shopContainer.AddCurrencyCount(reward.CurrencyType,reward.Count,false);
            AnalyticsManager.HintGet(new BuyProductSink(),
                new BuyProductSource(reward.CurrencyType == CurrencyType.Crystals ? 
                        GameConstants.Analytics.Params.GemsKey : 
                        GameConstants.Analytics.Params.LivesKey, GameConstants.Analytics.Params.EndLevelPlacementKey,
                    GameConstants.Analytics.Params.UnitKey, reward.Count));
        }
        
        _continueRewardAnimation = DOTween.Sequence();
        _continueRewardAnimation.Append(AnimationUpdateRewards());
        _continueRewardAnimation.Append(ContinueRewardAnimation());
        _continueRewardAnimation.Append(EndAnimation());
    }

    private void SetRewards(Reward[] rewards, CategoryInfo nextCategory)
    {
        if (rewards == null || nextCategory == null) return;
        _hasReward = true;

        
        _loading = true;
        _appData.LoadCategoryPreview(nextCategory.Key, SetTexture);

        for (var i = 0; i < rewards.Length; i++)
        {
            var reward = rewards[i];
            SetReward(reward.CurrencyType, reward.Count);
        }

        _space.SetActive(rewards.Length > 1);

        _rewardType = rewards.Length > 1 ? RewardType.Both :
            rewards[0].CurrencyType == CurrencyType.Crystals ? RewardType.Crystals : RewardType.Lives;
    }

    private Tween AnimationUpdateRewards()
    {
        var seq = DOTween.Sequence();
        
        var hasCrystals = _rewardType == RewardType.Crystals;
        var hasLives = _rewardType == RewardType.Lives;
        var hasBoth = _rewardType == RewardType.Both;


        if (hasCrystals || hasBoth)
        {
            var additionalCount = _rewards.FirstOrDefault(j => j.CurrencyType == CurrencyType.Crystals)!.Count;
            
            for (var i = 1; i <= additionalCount; i++)
            {
                var value = additionalCount + i;
                seq.AppendCallback(() => _rewardCrystalText.text = "+" + value);
                seq.AppendInterval(0.03f);
            }
        }

        if (hasLives || hasBoth)
        {
            var additionalCount = _rewards.FirstOrDefault(j => j.CurrencyType == CurrencyType.Life)!.Count;
            
            for (var i = 1; i <= additionalCount; i++)
            {
                var value = additionalCount + i;
                seq.AppendCallback(() => _rewardLifeText.text = "+" + value);
                seq.AppendInterval(0.03f);
            }
        }
        

        return seq;
    }

    private void SetUpperTitles(bool isReward)
    {
        if (isReward)
        {
            if(_isEvent)
            {
                _messageTitle.text = Title1Key.Translate();
                _messageTitle.fontSize = 78;
                _messageSubtitle.text = Subtitle2Key.Translate();
                _categoryTitleGameObject.SetActive(false);
                _messageSubtitle.gameObject.SetActive(true);
            }
            else
            {
                _messageTitle.text = RewardTitle1Key.Translate();
                _messageTitle.fontSize = 54;
                _categoryText.text = _nextCategory.Name;
                _categoryTitleGameObject.SetActive(true);
                _messageSubtitle.gameObject.SetActive(false);
            }
            
            
        }
        else
        {
            _messageTitle.text = Title1Key.Translate();
            _messageTitle.fontSize = 78;
            _messageSubtitle.text = Subtitle1Key.Translate();
            _categoryTitleGameObject.SetActive(false);
            _messageSubtitle.gameObject.SetActive(true);
        }
    }
    

    private void SetReward(CurrencyType currencyType, int count)
    {
        switch (currencyType)
        {
            case CurrencyType.Life:
                _rewardLife.gameObject.SetActive(true);
                _rewardLifeText.gameObject.SetActive(true);
                _rewardLifeText.text = string.Format(PlusTemplate, count);
                break;
            case CurrencyType.Crystals:
                _rewardCrystal.gameObject.SetActive(true);
                _rewardCrystalText.gameObject.SetActive(true);
                _rewardCrystalText.text = string.Format(PlusTemplate, count);
                break;
        }
    }


    private void SetTexture(Texture2D texture)
    {
        if (!_loading) return;

        _categoryImage.texture = texture;
    }

    private void ContinueButton()
    {
        _rewardBtnBounceAnimation?.Kill(true);
        if(!_isNeedAndShowedRewardAnimation && _hasReward)
        {
            var seq = DOTween.Sequence();

            seq.AppendCallback(() =>
            {
                _tapZone.interactable = false;
                _rewardBtn.interactable = false;
                _currencyPanelsCanvasGroup.interactable = false;
            });
            seq.Append(ContinueRewardAnimation());
            seq.AppendCallback(ExitWindow);
        }
        else
        {
            ExitWindow();
        }


        void ExitWindow()
        {
            _continueShowing.Complete(true);
            AnalyticsManager.EndLevelScreenAction(_levelProgress.Category, _levelProgress.IsPremium,
                _levelProgress.Questions, GameConstants.Analytics.Params.ContinueKey, _hasReward, _hasReward && _isRewardVideoLoaded);

            if (_isEvent)
            {
                _windowsManager.Close(this);
                LifeOpsManager.ShowHome();
            }
            else
            {
                if (SpecialOfferWindow.IsTimeToShow(GameConstants.SpecialOfferPlacement.LevelEnd))
                {
                    _windowsManager.OpenWindow<SpecialOfferWindow>().Initialize("winscreen", Continue);
                }
                else
                {
                    Continue();
                }
                
                void Continue()
                {
                    _windowsManager.Close(this);
                    var leaderboardWinWindow = _windowsManager.GetWindow<LeaderboardWinWindow>();
                    leaderboardWinWindow.PreInitializeAnimation(AnimationWindowType.alpha, Side.Right, Side.Right);
                    leaderboardWinWindow.Initialize();

                    _windowsManager.ShowWindow(leaderboardWinWindow);
                }
            }
        }
       
    }

    private int GetRandomStatisticPercent()
    {
        return Random.Range(40, 93);
    }

    private void PrepareShowAnimation()
    {
        var zero = Vector3.zero;
        var one = Vector3.one;
        var giftRewardPos = _giftRewardPanelRectTransform.position;
        var giftOpeningTransform = _giftOpeningAnimator.transform;

        _fireworkRectTransform.localScale = zero;
        _buttonsCanvasGroup.alpha = 0;
        _buttonsCanvasGroup.interactable = false;
        _currencyPanelsCanvasGroup.alpha = 0;
        _currencyPanelsCanvasGroup.interactable = false;
        _brainIconRectTransform.localScale = zero;
        _brainIconRectTransform.anchoredPosition = new Vector2(0, -900f);
        _brainIconRectTransformChristmas.localScale = zero;
        _brainIconRectTransformChristmas.anchoredPosition = new Vector2(0, -900f);
        
        
        _messageRectTransform.localScale = zero;
        _scorePanelCanvasGroup.alpha = 1;
        _starPanelCanvasGroup.alpha = 0;
        _starRectTransform.localScale = zero;
        _starPanelOverlayRectTransform.localScale = one;
        _starsCounterText.text = _startPoints.ToString();
        _starsAdditionalCanvasGroup.alpha = 0;
        _starsAdditionalText.text = string.Format(PlusTemplate, _levelPoints.ToString());
        _starsAdditionalRectTransform.SetLocalPositionY(StarsAdditionalPanelStartPosY);
        _progressPanelCanvasGroup.alpha = 0;
        _descriptionCanvasGroup.alpha = 0;
        _giftBoxCanvasGroup.alpha = 0;
        _giftOpeningAnimator.Dispose();
        giftOpeningTransform.localScale = _giftScorePanelRectTransform.localScale;
        giftOpeningTransform.position = _giftScorePanelRectTransform.position;
        _rewardsPanelCanvasGroup.alpha = 0;
        _cristalIconRectTransform.SetParent(_giftRewardPanelRectTransform);
        _cristalIconRectTransform.localPosition = zero;
        _cristalIconRectTransform.localScale = zero;
        _cristalIconCanvasGroup.alpha = 1;
        _cristalOverlayRectTransform.localScale = one;
        _cristalTextCanvasGroup.alpha = 0;
        _lifeIconRectTransform.SetParent(_giftRewardPanelRectTransform);
        _lifeIconRectTransform.localPosition = zero;
        _lifeIconCanvasGroup.alpha = 1;
        _lifeIconRectTransform.localScale = zero;
        _lifeOverlayRectTransform.localScale = one;
        _lifeTextCanvasGroup.alpha = 0;
        _tapToContinueCanvasGroup.alpha = 0;
        _tapToContinueCanvasGroup.interactable = false;
        _tapZone.interactable = false;
        _rewardBtn.interactable = true;
        _bottomBtnsCanvasGroup.alpha = 0;
        _noRewardBtncanvasGroup.alpha = 0;
        _defaultBottomPanelCanvasGroup.alpha = 1;
        

        _leftArm.localRotation = Quaternion.Euler(new Vector3(0, 0, 45));
        _rightArm.localRotation = Quaternion.Euler(new Vector3(0, 180, 45));
        _eyes[0].anchoredPosition = new Vector2(0, 132);
        _eyes[1].anchoredPosition = new Vector2(0, 132);
        _mouth.localScale = one;
        
        
    }

    private Sequence ShowAnimation()
    {

        var isChristmasIcon = RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.christmas_on);
        
        var sequence = DOTween.Sequence();
        sequence.Append(base.Show());
        sequence.Append(_canvasGroup.DOFade(1, 0.3f).SetEase(Ease.OutQuad));

        sequence.AppendCallback(() => AudioManager<AudioKeys.SoundClip>.Play(AudioKeys.SoundClip.LevelWin)).SetDelay(0.15f);

        
        _fireworkRectTransform.gameObject.SetActive(true);
        sequence.Append(ShowBrainAnimation());
        sequence.Append(_messageRectTransform.DOScale(1, 0.3f));
        if(!isChristmasIcon)sequence.Join(HandAnimation());
        sequence.Join(_fireworkRectTransform.DOScale(1, 0.2f).OnComplete(() => _fireworkRectTransform.DOScale(2, 30)));
        sequence.AppendInterval(0.3f);
        
        

        // Content Panel:
        sequence.Append(_starRectTransform.DOScale(1, 0.3f).SetEase(Ease.OutBack)
            .OnStart(() => _starPanelCanvasGroup.alpha = 1));
        sequence.Append(_starPanelOverlayRectTransform.DOScaleX(0, 0.3f));
        sequence.Join(UpdateStarsCounter(_startPoints, _levelPoints));
        sequence.Append(_progressPanelCanvasGroup.DOFade(1, 0.3f));
        if (_giftProgress.gameObject.activeSelf)
        {
            sequence.Join(_giftBoxCanvasGroup.DOFade(1, 0.3f));
        }

        if(!isChristmasIcon) sequence.Append(EyesAnimation());
        sequence.Join(_descriptionCanvasGroup.DOFade(1, 0.5f));
        if (_isEvent)
        {
            sequence.Append(_giftProgress.PlayFillAnimation(LifeOpsManager.CurrentLevel));
        }
        else
        {
            sequence.Append(_giftProgress.PlayFillAnimation(_playerLevel));
        }

        if (_hasReward)
        {
            sequence.Append(_scorePanelCanvasGroup.DOFade(0, 0.3f));
            sequence.Join(_giftOpeningAnimator.transform.DOMove(_giftRewardPanelRectTransform.position, 0.3f));
            sequence.Join(_giftOpeningAnimator.transform.DOScale(1.2f, 0.3f));
            sequence.Append(_giftOpeningAnimator.Play());
            if(!isChristmasIcon)sequence.Join(EyesAnimation());
            sequence.Join(_currencyPanelsCanvasGroup.DOFade(1, 0.6f));
            sequence.Append(RewardsShowAnimation());
            if(!isChristmasIcon)sequence.Join(ArmsCongratAnimation());
            if (_isRewardVideoLoaded)
            {
                sequence.Append(_bottomBtnsCanvasGroup.DOFade(1, 0.4f));
                sequence.Join(_defaultBottomPanelCanvasGroup.DOFade(0, 0.4f));
                sequence.Join(_noRewardBtncanvasGroup.DOFade(1, 0.4f));
                sequence.AppendCallback(StartBounceAnimation);
                sequence.AppendCallback(() =>
                {
                    _bottomBtnsCanvasGroup.blocksRaycasts = true;
                    _bottomBtnsCanvasGroup.interactable = true;
                    _tapZone.interactable = true;
                    _tapToContinueCanvasGroup.interactable = true;
                });  
            }
            else
            {
                sequence.Append(_tapToContinueCanvasGroup.DOFade(1, 0.4f));
                sequence.AppendCallback(() =>
                {
                    _tapZone.interactable = true;
                    _tapToContinueCanvasGroup.interactable = true;
                });  
            }
            
        }
        else
        {
            sequence.Append(EndAnimation());
        }

        return sequence;
    }

    private Tween ShowBrainAnimation()
    {
        var seq = DOTween.Sequence();

        
        
        if (!RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.christmas_on))
        {
            seq.Append(_brainIconRectTransform.DOAnchorPosY(-579.5f, 0.3f));
            seq.Join(_brainIconRectTransform.DOScale(1, 0.3f));
        }
        else
        {
            seq.Append(_brainIconRectTransformChristmas.DOAnchorPosY(-579.5f, 0.3f));
            seq.Join(_brainIconRectTransformChristmas.DOScale(1, 0.3f));
        }
        

        return seq;
    }

    private Tween ArmsCongratAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_leftArm.DORotate(new Vector3(0, 0, 45), 0.3f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
        seq.Join(_rightArm.DORotate(new Vector3(0, 0, 45), 0.3f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
        seq.Join(_messageRectTransform.DOScale(0, 0.5f).SetEase(Ease.Linear));
        seq.AppendCallback(() =>
        {
            SetUpperTitles(true);
        });
        seq.Append(_leftArm.DORotate(new Vector3(0, 0, -45), 0.3f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
        seq.Join(_mouth.DOScale(new Vector2(0.6f, 1.25f), 0.5f));
        seq.Join(_rightArm.DORotate(new Vector3(0, 0, -45), 0.3f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
        seq.Join(_messageRectTransform.DOScale(1, 0.5f).SetEase(Ease.Linear));
        seq.AppendInterval(0.5f);
        seq.Append(_mouth.DOScale(Vector3.one, 0.5f));
        return seq;
    }

    private void EyesCycleAnimation()
    {
        _eyesCycleAnimation?.Kill(true);
        _eyesCycleAnimation = DOTween.Sequence();

        _eyesCycleAnimation.Append(EyesAnimation());
        _eyesCycleAnimation.AppendInterval(2.5f);

        _eyesCycleAnimation.SetLoops(-1);
    }

    private Tween HandAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_leftArm.DORotate(new Vector3(0, 0, -45), 0.3f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
        seq.Join(_rightArm.DORotate(new Vector3(0, 0, -45), 0.3f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));

        return seq;
    }

    private Tween EyesAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_eyes[0].DOAnchorPosY(0, 0.3f));
        seq.Join(_eyes[1].DOAnchorPosY(0, 0.3f));
        seq.Append(_eyes[0].DOAnchorPosY(132, 0.3f));
        seq.Join(_eyes[1].DOAnchorPosY(132, 0.3f));

        return seq;
    }


    private Tween UpdateStarsCounter(int startCount, int additionalCount)
    {
        var sequence = DOTween.Sequence();

        sequence.AppendInterval(0.15f);
        sequence.Append(_starsAdditionalCanvasGroup.DOFade(1, 0.15f));
        sequence.AppendInterval(1);
        sequence.AppendCallback(() => AudioManager<AudioKeys.SoundClip>.Play(AudioKeys.SoundClip.Collect));
        sequence.Append(_starsAdditionalRectTransform.DOLocalMoveY(0, 0.5f));
        sequence.Join(_starsAdditionalCanvasGroup.DOFade(0, 0.3f));
        sequence.Join(_starsPanel.IncreaseCounterAnimation(startCount, additionalCount));

        return sequence;
    }




    private Tween RewardsShowAnimation()
    {
        var sequence = DOTween.Sequence();

        var hasCrystals = _rewardType == RewardType.Crystals;
        var hasLives = _rewardType == RewardType.Lives;
        var hasBoth = _rewardType == RewardType.Both;

        var movePath = new[]
        {
            new Vector3(-200, -600),
            Vector3.zero
        };

        sequence.AppendCallback(() =>
        {
            _rewardsPanelCanvasGroup.alpha = 1;
            _cristalIconRectTransform.SetParent(_cristalIconWrapperRectTransform);
            _lifeIconRectTransform.SetParent(_lifeIconWrapperRectTransform);
        });

        if (hasCrystals || hasBoth)
        {
            sequence.Append(_cristalIconRectTransform.DOScale(1, 0.3f));
            sequence.Join(_cristalIconRectTransform.DOLocalMove(Vector3.zero, 0.5f));
            sequence.AppendCallback(() => _cristalTextCanvasGroup.alpha = 1);
            sequence.Append(_cristalOverlayRectTransform.DOScaleX(0, 0.3f));
        }

        if (hasLives || hasBoth)
        {
            sequence.Append(_lifeIconRectTransform.DOScale(1, 0.3f));
            sequence.Join(_lifeIconRectTransform.DOLocalMove(Vector3.zero, 0.5f));
            sequence.AppendCallback(() => _lifeTextCanvasGroup.alpha = 1);
            sequence.Append(_lifeOverlayRectTransform.DOScaleX(0, 0.3f));
        }


        return sequence;
    }

    private Sequence ContinueRewardAnimation()
    {
        var sequence = DOTween.Sequence();

        var hasCrystals = _rewardType == RewardType.Crystals;
        var hasLives = _rewardType == RewardType.Lives;
        var hasBoth = _rewardType == RewardType.Both;

        var movePath = new[]
        {
            new Vector3(-200, -600),
            Vector3.zero
        };
        
        sequence.AppendCallback(() =>
        {
            _cristalIconRectTransform.SetParent(_cristalsTopPanelRectTransform);
            _lifeIconRectTransform.SetParent(_livesTopPanelRectTransform);
        });

        if (hasCrystals || hasBoth)
        {
            sequence.AppendInterval(0.2f);
            sequence.Append(_cristalOverlayRectTransform.DOScaleX(1, 0.3f));
            sequence.AppendCallback(() => _cristalTextCanvasGroup.alpha = 0);
            sequence.Append(_cristalIconRectTransform.DOLocalPath(movePath, 0.5f, PathType.CatmullRom));
            sequence.Join(_cristalIconRectTransform.DOScale(0.3f, 0.4f).SetDelay(0.1f));
            sequence.Join(_cristalIconCanvasGroup.DOFade(0f, 0.1f).SetDelay(0.3f));
            sequence.AppendCallback(() =>
            {
                AudioManager<AudioKeys.SoundClip>.Play(AudioKeys.SoundClip.Collect);
                ShopContainer.Instance.UpdateVisible(CurrencyType.Crystals);
            });
        }

        if (hasLives || hasBoth)
        {
            sequence.AppendInterval(0.2f);
            sequence.Append(_lifeOverlayRectTransform.DOScaleX(1, 0.3f));
            sequence.AppendCallback(() => _lifeTextCanvasGroup.alpha = 0);
            sequence.Append(_lifeIconRectTransform.DOLocalPath(movePath, 0.5f, PathType.CatmullRom));
            sequence.Join(_lifeIconRectTransform.DOScale(0.3f, 0.4f).SetDelay(0.1f));
            sequence.Join(_lifeIconCanvasGroup.DOFade(0f, 0.1f).SetDelay(0.3f));
            sequence.AppendCallback(() =>
            {
                AudioManager<AudioKeys.SoundClip>.Play(AudioKeys.SoundClip.Collect);
                ShopContainer.Instance.UpdateVisible(CurrencyType.Life);
            });
        }

        sequence.AppendInterval(0.3f);
        sequence.AppendCallback(() =>
        {
            _isNeedAndShowedRewardAnimation = true;
        });

        return sequence;
    }
    
  

    private Tween EndAnimation()
    {
        var isChristmasIcon = RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.christmas_on);
        
        var sequence = DOTween.Sequence();
        
        sequence.AppendCallback(() => { _currencyPanelsCanvasGroup.interactable = true; });
        sequence.Append(_tapToContinueCanvasGroup.DOFade(1, 0.5f));
        sequence.Join(_bottomBtnsCanvasGroup.DOFade(0, 0.5f));
        sequence.Join(_defaultBottomPanelCanvasGroup.DOFade(1, 0.5f));
        sequence.AppendCallback(() =>
        {
            _tapZone.interactable = true;
            _tapToContinueCanvasGroup.interactable = true;
        });
        sequence.Join(_buttonsCanvasGroup.DOFade(1, 0.5f).SetDelay(0.2f));
        
        
        sequence.AppendCallback(() =>
        {
            if(!isChristmasIcon)EyesCycleAnimation();
            _buttonsCanvasGroup.interactable = true;
        });


        return sequence;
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
        if (_isAnimateShowedWindow) AnimateAfterShow();
    }

    public override void OnHided()
    {
        base.OnHided();
   
        Dispose();
    }

    public void AnimateAfterShow()
    {
        _continueShowing = ShowAnimation();
    }

    private void Dispose()
    {
        if (_categoryImage.texture != null)
        {
            _categoryImage.texture = null;
        }

        _loading = false;
        _hasReward = false;

        _livesPanel.OnDeactivate();
        _starsPanel.OnDeactivate();
        _crystalPanel.OnDeactivate();

        _fireworkRectTransform.DOKill();

        _space.SetActive(false);
        _rewardCrystal.SetActive(false);
        _rewardCrystalText.gameObject.SetActive(false);
        _rewardLife.SetActive(false);
        _rewardLifeText.gameObject.SetActive(false);

        _tapZone.onClick.RemoveListener(ContinueButton);
        _rewardBtn.onClick.RemoveListener(ShowRewardBtnListener);

        _playerLevel = -1;
        _nextCategory = null;
        _allCategoriesList?.Clear();
        _allCategoriesList = null;
        _levelProgress = null;
        _eyesCycleAnimation?.Kill(true);
    }
}