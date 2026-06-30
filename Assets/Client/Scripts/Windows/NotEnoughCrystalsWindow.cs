using System;
using Client.RemoteConfig;
using DG.Tweening;
using Severex.Ads;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Store;
using Severex.Tools;
using Severex.Tools.Extensions;
using Severex.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Client.Windows
{
    public class NotEnoughCrystalsWindow : BaseWindowAnimatedPosAlpha
    {
        [Inject] public  ShopContainer _shopContainer;
        [Inject] public  AppData _appData;

        [Header("Buy button:")] 
        [SerializeField] private TextMeshProUGUI _priceText;
        [SerializeField] private Button _buyButton;

        [Header("Reward button:")] 
        [SerializeField] private TextMeshProUGUI _rewardTitleText;
        [SerializeField] private Button _rewardButton;

        private Action _onClosed;
        private string _placement;
        private bool _isBuying;

        private const string RewardButtonTitleTemplateKey = "not_enough_crystals_btn_2";

        public void Initialize(string placement, Action onClosed)
        {
            _contentCanvasGroup.blocksRaycasts = true;
            _placement = placement;
            _onClosed = onClosed;

            _priceText.text = StoreManager.GetPriceString(GameConstants.Products.CristalsSmallPackKey);
            _rewardTitleText.text = string.Format(RewardButtonTitleTemplateKey.Translate(),
                RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.not_enough_crystal_reward_count));

            _buyButton.onClick.AddListener(OnClickBuyByMoney);
            _rewardButton.onClick.AddListener(OnRewardBtnClick);

            AnalyticsManager.OutOfGemsPopupShow();
            
            _isBuying = false;
        }

        private void OnBought(bool success)
        {
            if (success)
            {
                _isBuying = false;
                Close();
            }
            else
            {
                _isBuying = false;
                _contentCanvasGroup.blocksRaycasts = true;
            }
        }

        private void OnClickBuyByMoney()
        {
            if (_isBuying) return;
            
            AnalyticsManager.OutOfGemsPopupAction(GameConstants.Analytics.Params.BuyKey);

            if (!NetworkConnectionChecker.IsConnected || !StoreManager.IsInitialized)
            {
                _windowsManager.OpenWindow<OopsWindow>().Initialize(() =>
                    {
                        _isBuying = false;
                        OnClickBuyByMoney();
                    },
                    () => _isBuying = false,
                    GameConstants.Analytics.Params.NoInternerKey);
                return;
            }

            _isBuying = true;
            _contentCanvasGroup.blocksRaycasts = false;
            

            StoreManager.BuyProduct(GameConstants.Products.CristalsSmallPackKey,
                GameConstants.PurchasePlacement.NotEnoughCristalsPopup,
                new BuyProductSink(GameConstants.Analytics.Params.GemsKey, GameConstants.Products.CristalsSmallPackKey),
                new[]
                {
                    new BuyProductSource(GameConstants.Analytics.Params.GemsKey,
                        GameConstants.Products.CristalsSmallPackKey,
                        GameConstants.Analytics.Params.UnitKey, GameConstants.Products.CristalsSmallPackCount)
                },
                OnBought);
        }

        private void OnRewardBtnClick()
        {
            if (_isBuying) return;
            _contentCanvasGroup.blocksRaycasts = false;

            AnalyticsManager.OutOfGemsPopupAction(GameConstants.Analytics.Params.AdsKey);

            _isBuying = true;

            AdsManager.ShowRewardedOrInter(_placement, rewardResult =>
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
            var amount = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.not_enough_crystal_reward_count);
            _shopContainer.AddCurrencyCount(CurrencyType.Crystals,amount);
                    
            AnalyticsManager.HintGet(new BuyProductSink(),
                new BuyProductSource(GameConstants.Analytics.Params.GemsKey, GameConstants.Analytics.Params.GemsRewardPlacementKey,
                    GameConstants.Analytics.Params.UnitKey, amount));

            Close(() =>
            {
                _onClosed?.Invoke();
                _onClosed = null;
            });
            
        }

        public override Sequence Close()
        {
            if (_isBuying) return DOTween.Sequence();
            _contentCanvasGroup.blocksRaycasts = false;

            AnalyticsManager.OutOfGemsPopupAction(GameConstants.Analytics.Params.CloseKey);

            return base.Close(() =>
            {
                _onClosed?.Invoke();
                _onClosed = null;
            });
        }

        public override void OnStartHide()
        {
            base.OnStartHide();
            _buyButton.onClick.RemoveListener(OnClickBuyByMoney);
            _rewardButton.onClick.RemoveListener(OnRewardBtnClick);
        }

        public override void OnHided()
        {
            base.OnHided();
            _isBuying = false;
        }
    }
}