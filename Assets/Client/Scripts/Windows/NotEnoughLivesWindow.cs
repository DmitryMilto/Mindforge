using System;
using Client.RemoteConfig;
using DG.Tweening;
using Severex;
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

namespace Client.Windows
{
    public class NotEnoughLivesWindow : BaseWindowAnimatedPosAlpha
    {
        [Inject] public  LivesController _livesController;

        [Header("Buy button:")] 
        [SerializeField] private TextMeshProUGUI _priceText;
        [SerializeField] private TextMeshProUGUI _upperBtnTitle;
        [SerializeField] private TextMeshProUGUI _bottomBtnTitle;
        
        [SerializeField] private Button _buyButton;

        [Header("Reward button:")] 
        [SerializeField] private Button _rewardButton;

        [SerializeField] private LivesPanel _livesPanel;

        private Action _onClosed;
        private Action _onBuySuccess;
        private string _placement;
        private bool _isBuying;
        private bool _isNewPopup;

        public void Initialize(string placement, Action onClosed, Action onBuySuccess, bool needLivesPanel = false)
        {
            _isNewPopup = RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.new_popup_no_lives);


            _upperBtnTitle.text = _isNewPopup ? "not_enough_lives_btn_3".Translate() : "not_enough_lives_btn_1".Translate();
            _bottomBtnTitle.text = _isNewPopup ? "not_enough_lives_btn_4".Translate() : "not_enough_lives_btn_2".Translate();

            _contentCanvasGroup.blocksRaycasts = true;
            
            _placement = placement;
            _onClosed = onClosed;
            _onBuySuccess = onBuySuccess;

            _priceText.text = _isNewPopup 
                    ? StoreManager.GetPriceString(GameConstants.Products.UnlimPackKey)
                    : StoreManager.GetPriceString(GameConstants.Products.LivesSmallPackKey);

            _buyButton.onClick.AddListener(OnClickBuyByMoney);
            _rewardButton.onClick.AddListener(OnRewardBtnClick);
            
            AnalyticsManager.OutOfLivesPopupShow();
            
            _isBuying = false;

            _livesPanel.gameObject.SetActive(needLivesPanel);
            if (needLivesPanel)
            {
                _livesPanel.OnActivate();
            }
        }
        
        private void OnBought(bool success)
        {
            _windowsManager.Close<LoadingWindow>();
            if (success)
            {
                _windowsManager.Close(this).OnComplete(() => _onBuySuccess?.Invoke());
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

            AnalyticsManager.OutOfLivesPopupAction(GameConstants.Analytics.Params.BuyKey);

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
            
            _windowsManager.OpenWindow<LoadingWindow>();
            
            StoreManager.BuyProduct(_isNewPopup ? GameConstants.Products.UnlimPackKey : GameConstants.Products.LivesSmallPackKey, GameConstants.PurchasePlacement.NotEnoughLivesPopup,
                new BuyProductSink(GameConstants.Analytics.Params.LivesKey, GameConstants.Products.LivesSmallPackKey),
                new[]
                {
                    new BuyProductSource(GameConstants.Analytics.Params.LivesKey, GameConstants.Products.LivesSmallPackKey,
                        GameConstants.Analytics.Params.UnitKey, GameConstants.Products.LivesSmallPackCount)
                },
                OnBought);
        }

        private void OnRewardBtnClick()
        {
            if (_isBuying) return;
            _contentCanvasGroup.blocksRaycasts = false;

            AnalyticsManager.OutOfLivesPopupAction(GameConstants.Analytics.Params.AdsKey);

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
            var amount = 0;
            

            if (_isNewPopup)
            {
                amount = _livesController.DefaultCount - _livesController.Count;
                _livesController.FastRestoreAllCurrency();
            }
            else
            {
                amount = GameConstants.Lives.RewardCount;
                _livesController.Add(amount);
            }

            AnalyticsManager.HintGet(new BuyProductSink(),
                new BuyProductSource(GameConstants.Analytics.Params.LivesKey,
                    GameConstants.Analytics.Params.LivesRewardPlacementKey,
                    GameConstants.Analytics.Params.UnitKey, amount));

            _windowsManager.Close(this).OnComplete(() => _onBuySuccess?.Invoke());
        }

        public override Sequence Close()
        {
            if (_isBuying) return DOTween.Sequence();
            _contentCanvasGroup.blocksRaycasts = false;
            
            AnalyticsManager.OutOfLivesPopupAction(GameConstants.Analytics.Params.CloseKey);
            
            return base.Close(() => _onClosed?.Invoke());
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
            _livesPanel.OnDeactivate();
        }
    }
}