using System;
using System.Linq;
using Client.RemoteConfig;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Store;
using Severex.Tools;
using Severex.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Windows
{
    public class SpecialOfferWindow : BaseWindowAnimatedPosAlpha
    {
        [SerializeField] private TextMeshProUGUI _livesCounterText;
        [SerializeField] private TextMeshProUGUI _crystalsCounterText;
        [SerializeField] private TextMeshProUGUI _priceText;
        [SerializeField] private Button _buyButton;
        [SerializeField] private Button _backButton;

        private bool _isBuying;
        private int _livesCount;
        private int _crystalsCount;
        private Action _onHidden;
        private string _placement;

        
        private void Start()
        {
            _backButton.onClick.AddListener(() =>
            {
                AnalyticsManager.SpecialOfferAction("close",_placement);
                Close();
            });
        }
        public static bool IsTimeToShow(string placement)
        {
            if (!RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.special_offer_enable)) return false;
            if (StoreManager.IsNoAds) return false;

            switch (placement)
            {
                case GameConstants.SpecialOfferPlacement.LevelEnd:
                    var levelsString = RemoteConfigManager<RemoteKey>.GetString(RemoteKey.special_offer_levels);
                    if (string.IsNullOrEmpty(levelsString)) return false;
                    var levels = levelsString.Split(',');
                    var playerLevelString = AppData.PlayerLevel.ToString();
                    return levels.Contains(playerLevelString);
                case GameConstants.SpecialOfferPlacement.TutorialEnd:
                    return RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.special_offer_enable_after_tutor);
            }

            return false;
        }

        public void Initialize(string placement,Action onHidden)
        {
            _onHidden = onHidden;
            _livesCount = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.special_offer_lives_count);
            _livesCounterText.text = _livesCount.ToString();

            _crystalsCount = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.special_offer_crystals_count);
            _crystalsCounterText.text = _crystalsCount.ToString();

            _priceText.text = StoreManager.GetPriceString(GameConstants.Products.SpecialOfferKey);

            _placement = placement;

            AnalyticsManager.SpecialOfferPopupShow();
        }

        private void OnClickBuy()
        {
            if (_isBuying) return;
            AnalyticsManager.SpecialOfferAction("buy",_placement);

            if (!NetworkConnectionChecker.IsConnected || !StoreManager.IsInitialized)
            {
                _windowsManager.OpenWindow<OopsWindow>().Initialize(() =>
                    {
                        _isBuying = false;
                        OnClickBuy();
                    },
                    () => _isBuying = false,
                    GameConstants.Analytics.Params.NoInternerKey);
                return;
            }

            _isBuying = true;

            _windowsManager.OpenWindow<LoadingWindow>();
            
            StoreManager.BuyProduct(GameConstants.Products.SpecialOfferKey,
                GameConstants.PurchasePlacement.SpecialOffer,
                new BuyProductSink(GameConstants.Analytics.Params.SpecialKey, GameConstants.Products.SpecialOfferKey),
                new[]
                {
                    new BuyProductSource(GameConstants.Analytics.Params.SpecialKey, GameConstants.Products.SpecialOfferKey,
                        GameConstants.Analytics.Params.UnitKey, GameConstants.Products.LivesSmallPackCount)
                }, OnBought);
        }

        private void OnBought(bool success)
        {
            _windowsManager.Close<LoadingWindow>();
            if (success)
            {
                Close();
            }

            _isBuying = false;
        }

        private void OnPurchaseProductFailed(PurchaseResultType purchaseResultType, SeverexProduct product, SeverexPurchaseFailureReason reason)
        {
            switch (reason)
            {
                case SeverexPurchaseFailureReason.UserCancelled:
                case SeverexPurchaseFailureReason.ProductUnavailable:
                case SeverexPurchaseFailureReason.PurchasingUnavailable:
                    Close();
                    break;
            }
        }

        public override void OnShowed()
        {
            base.OnShowed();
            _buyButton.onClick.AddListener(OnClickBuy);
            StoreManager.OnPurchaseProductFailed += OnPurchaseProductFailed;
        }

        public override void OnStartHide()
        {
            base.OnStartHide();
            _buyButton.onClick.RemoveListener(OnClickBuy);
            StoreManager.OnPurchaseProductFailed -= OnPurchaseProductFailed;
        }

        public override void OnHided()
        {
            _onHidden?.Invoke();
            _onHidden = null;
            
            base.OnHided();
            _isBuying = false;
        }
    }
}