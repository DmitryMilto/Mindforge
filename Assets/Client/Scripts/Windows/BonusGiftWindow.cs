using System;
using System.Collections;
using System.Collections.Generic;
using Client;
using Client.RemoteConfig;
using Client.UI;
using Client.Windows;
using DG.Tweening;
using Severex.Ads;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Store;
using Severex.Tools;
using Severex.Tools.Extensions;
using Severex.Windows;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using VContainer;


public class BonusGiftWindow : BaseWindowAnimatedPosAlpha
{
    [Inject] public ShopContainer _shopContainer;
    
    [SerializeField] private Image _icon;
    [SerializeField] private Sprite _livesSprite;
    [SerializeField] private Sprite _gemsSprite;
    [SerializeField] private TextMeshProUGUI _descriptionTitle;
    [SerializeField] private TextMeshProUGUI _rewardBtnTitle;
    [SerializeField] private TextMeshProUGUI _page2GemsCounterText;
    [SerializeField] private TextMeshProUGUI _page2Description;
    [SerializeField] private Button _rewardBtn;
    [SerializeField] private Button _noBtn;
    [SerializeField] private Button _collectBtn;
    [SerializeField] private Button _closeBtn;

    [SerializeField] private CrystalPanel _crystalPanel;
    [SerializeField] private LivesPanel _livesPanel;

    [SerializeField] private GameObject _page1;
    [SerializeField] private GameObject _page2;
    
    [SerializeField] private CanvasGroup _cristalIconCanvasGroup;
    [SerializeField] private RectTransform _cristalIconRectTransform;
    [SerializeField] private RectTransform _cristalIconWrapperRectTransform;
    [SerializeField] private RectTransform _cristalsTopPanelRectTransform; 
    [SerializeField] private CanvasGroup _liveIconCanvasGroup;
    [SerializeField] private RectTransform _liveIconRectTransform;
    [SerializeField] private RectTransform _liveIconWrapperRectTransform;
    [SerializeField] private RectTransform _liveTopPanelRectTransform;
    [SerializeField] private GameObject _liveIcon;
    [SerializeField] private GameObject _cristalIcon;
    
   
    
    private bool _isBuying;
    private Action _onClose;
    private bool _isWorkCoroutine;


    private void Start()
    {
        _rewardBtn.onClick.AddListener(OnRewardBtnClick);
        _noBtn.onClick.AddListener(NoBtn);
        _collectBtn.onClick.AddListener(OnCollectBtnClick);
        _closeBtn.onClick.AddListener(CloseBtn);
    }
    
    private void NoBtn()
    {
        AnalyticsManager.BonusGiftAction("no ");
        Close(_onClose);
    }

    
    private void CloseBtn()
    {
        AnalyticsManager.BonusGiftAction("close");
        Close(_onClose);
        ShopContainer.Instance.UpdateVisible(CurrencyType.Crystals);
        ShopContainer.Instance.UpdateVisible(CurrencyType.Life);
    }
    
    private void OnCollectBtnClick()
    {
        _contentCanvasGroup.blocksRaycasts = false;
        _collectBtn.interactable = false;
        DOTween.Sequence().Append(RewardAnimation()).Append(Close(_onClose));
    }
    
    private void OnRewardBtnClick()
        {
            
            if (_isBuying) return;
            _contentCanvasGroup.blocksRaycasts = false;

            _isBuying = true;

            AnalyticsManager.BonusGiftAction("get");
            AdsManager.ShowRewardedOrInter(GameConstants.AdsPlacement.BonusGift, rewardResult =>
                {
                    if (rewardResult == RewardResult.Finished)
                    {
                        OnRewardCompleted();
                    }
                    else if (rewardResult == RewardResult.Canceled)
                    {
                        _isBuying = false;
                        _contentCanvasGroup.blocksRaycasts = true;
                    }
                    else 
                    {
                        _windowsManager.OpenWindow<OopsWindow>().Initialize(() =>
                            {
                                _isBuying = false;
                                OnRewardBtnClick();
                            },
                            () =>
                            {
                                _isBuying = false;
                                _contentCanvasGroup.blocksRaycasts = true;
                            },
                            GameConstants.Analytics.Params.NoInternerKey);
                    }
                });
        }

        private void OnRewardCompleted()
        {
            if (RewardsAfterShopLogic.LastTypeReward)
            {
                var count = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.bonus_gift_lives_count);
                _shopContainer.AddCurrencyCount(CurrencyType.Life,count
                    , false);
                AnalyticsManager.HintGet(new BuyProductSink(),
                    new BuyProductSource(GameConstants.Analytics.Params.LivesKey, GameConstants.Analytics.Params.BonusGiftPlacementKey,
                        GameConstants.Analytics.Params.UnitKey, count));
            }
            else
            {
                var count = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.bonus_gift_gems_count);
                _shopContainer.AddCurrencyCount(CurrencyType.Crystals,count
                    , false);
                AnalyticsManager.HintGet(new BuyProductSink(),
                    new BuyProductSource(GameConstants.Analytics.Params.GemsKey, GameConstants.Analytics.Params.BonusGiftPlacementKey,
                        GameConstants.Analytics.Params.UnitKey, count));
            }

            RewardsAfterShopLogic.SetWatchReward(); // changed LastType, then use inverse 
            ShowSecondPage();
        }

        private void ShowSecondPage()
        {
            _page2GemsCounterText.text = !RewardsAfterShopLogic.LastTypeReward ? $"+{RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.bonus_gift_lives_count)}"
                :$"+{RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.bonus_gift_gems_count)}";


            UpdateDescriptionTitle();
            CoroutineManager.StartCoroutineStatic(UpdateDescriptionCoroutine());
            
            _page1.SetActive(false);
            _page2.SetActive(true);
            _collectBtn.interactable = true;
            _contentCanvasGroup.blocksRaycasts = true;
        }

        private IEnumerator UpdateDescriptionCoroutine()
        {
            _isWorkCoroutine = true;
            while (_isWorkCoroutine)
            {
                yield return new WaitForSeconds(1);
                UpdateDescriptionTitle();
            }
        }

        private void UpdateDescriptionTitle()
        {
            var futureTime = RewardsAfterShopLogic.CountRewardsForToday == 0
                ? RewardsAfterShopLogic.LastWatchedTime.Date.AddDays(1)
                : RewardsAfterShopLogic.LastWatchedTime.AddHours(1);
        
            var time = futureTime - DateTime.Now;
            var subtitle = RewardsAfterShopLogic.CountRewardsForToday == 0
                ? "bonus_gift_reward_subtitle_2"
                : "bonus_gift_reward_subtitle";
            if (time.TotalHours >= 1)
            {
                var text = string.Format(AppData.GetHoursFormat(), time.Hours, time.Minutes);
                _page2Description.text = String.Format(subtitle.Translate(),RewardsAfterShopLogic.CountRewardsForToday,text);
            }
            else
            {
                var text = string.Format(AppData.GetMinutesFormat(), time.Minutes, time.Seconds);
                _page2Description.text = String.Format(subtitle.Translate(),RewardsAfterShopLogic.CountRewardsForToday,text);
            }
            
            if (time.TotalSeconds < 1) _isWorkCoroutine = false;

        }
        
        

        private Tween RewardAnimation()
        {
            var sequence = DOTween.Sequence();

            var movePath = new[]
            {
                new Vector3(-200, -600),
                Vector3.zero
            };
            
            sequence.AppendInterval(0.2f);
            sequence.AppendCallback(() =>
            {
                if (!RewardsAfterShopLogic.LastTypeReward)
                {
                    _liveIconRectTransform.SetParent(_liveTopPanelRectTransform);
                }
                else
                {
                    _cristalIconRectTransform.SetParent(_cristalsTopPanelRectTransform);
                }
                
            });

            sequence.AppendInterval(0.2f);
            if (!RewardsAfterShopLogic.LastTypeReward)
            {
                sequence.Append(_liveIconRectTransform.DOLocalPath(movePath, 0.5f, PathType.CatmullRom));
                sequence.Join(_liveIconRectTransform.DOScale(0.3f, 0.4f).SetDelay(0.1f));
                sequence.Join(_liveIconCanvasGroup.DOFade(0f, 0.1f).SetDelay(0.3f));
                sequence.AppendCallback(() =>
                {
                    AudioManager<AudioKeys.SoundClip>.Play(AudioKeys.SoundClip.Collect);
                    ShopContainer.Instance.UpdateVisible(CurrencyType.Life);
                });
            }
            else
            {
                sequence.Append(_cristalIconRectTransform.DOLocalPath(movePath, 0.5f, PathType.CatmullRom));
                sequence.Join(_cristalIconRectTransform.DOScale(0.3f, 0.4f).SetDelay(0.1f));
                sequence.Join(_cristalIconCanvasGroup.DOFade(0f, 0.1f).SetDelay(0.3f));
                sequence.AppendCallback(() =>
                {
                    AudioManager<AudioKeys.SoundClip>.Play(AudioKeys.SoundClip.Collect);
                    ShopContainer.Instance.UpdateVisible(CurrencyType.Crystals);
                });
            }
            

            return sequence;
        }


        public void Initialize(Action onClose)
        {
            AnalyticsManager.BonusGiftShow();
            
            _page1.SetActive(true);
            _page2.SetActive(false);
            
            var isLives = RewardsAfterShopLogic.LastTypeReward;
            _onClose = onClose;
            _livesPanel.gameObject.SetActive(isLives);
            _crystalPanel.gameObject.SetActive(!isLives);
            _liveIcon.gameObject.SetActive(isLives);
            _cristalIcon.gameObject.SetActive(!isLives);
            
            if (!isLives)
            {
                _liveIconRectTransform.SetParent(_liveIconWrapperRectTransform);
                _liveIconRectTransform.localPosition = Vector3.zero;
                _liveIconRectTransform.localScale = Vector3.one;
                _liveIconCanvasGroup.alpha = 1;
            }
            else
            {
                _cristalIconRectTransform.SetParent(_cristalIconWrapperRectTransform);
                _cristalIconRectTransform.localPosition = Vector3.zero;
                _cristalIconRectTransform.localScale = Vector3.one;
                _cristalIconCanvasGroup.alpha = 1;
            }
          
            _icon.sprite = isLives ? _livesSprite : _gemsSprite;
            _descriptionTitle.text = string.Format("bonus_gift_subtitle".Translate(),RewardsAfterShopLogic.CountRewardsForToday);
            _rewardBtnTitle.text = !isLives ? 
                    string.Format("bonus_gift_gems_btn".Translate(),RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.bonus_gift_gems_count)) :
                    string.Format("bonus_gift_lives_btn".Translate(),RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.bonus_gift_lives_count));

        }

        public override void OnHided()
        {
            base.OnHided();
            
            _isBuying = false;
            _isWorkCoroutine = false;
        }
}
