using System;
using Client.Windows;
using DG.Tweening;
using Severex.Analytics;
using Severex.Store;
using Severex.Tools;
using Severex.Tools.Extensions;
using Severex.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using VContainer;


namespace Client.Scripts.UI
{
    [RequireComponent(typeof(Button))]
    public class ProductView : MonoBehaviour, IAutoInjectable
    {
        [Inject] public WindowsManager _windowsManager;

        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private TextMeshProUGUI _counter;
        [SerializeField] private TextMeshProUGUI _price;
        [SerializeField] private Button _button;
        
        [SerializeField] private TextMeshProUGUI _originalPrice;
        [SerializeField] private TextMeshProUGUI _timerTitle;
        [SerializeField] private GameObject _saleObject;
        [SerializeField] private GameObject _timerObject;
        [SerializeField] private GameObject _originalPriceObject;
        [SerializeField] private Image _priceBg;
        [SerializeField] private Image _shadow;
        [SerializeField] private Gradient2 _bgGradient;
        
        
        [SerializeField] private Color _priceBgColor;
        [SerializeField] private Color _salePriceBgColor;
        
        

        public RectTransform RectTransform => _rectTransform;

        private string _productId;
        private string _productIdOriginal;
        private string _placement;
        private string _action;
        private bool _isBuying;
        private int _count;
        private DateTime _endTime;
        private string _subscribeKey;

        public void Initialize(string productId, string placement, string action,string originalProductId = null,bool isReview = false)
        {
            if (isReview)
            {
                InitializeForReview(productId,placement,action,originalProductId);
                return;
            }
            _productId = productId;
            _productIdOriginal = originalProductId;
            _placement = placement;
            _action = action;
            _button.onClick.AddListener(OnClick);
            UpdateOfferTime();
            UpdateView();
            Subscribe();
        }

        private void Subscribe()
        {
            if (_endTime != DateTime.MinValue)
            {
                MainTimer.EverySecondTime += UpdateOfferTime;
                _subscribeKey = _productId;
                MainTimer.Subscribe(_subscribeKey,ResetOffer,_endTime);
            }
        }

        private void ResetOffer()
        {
            var oldProduct = _productId;
            _productId = _productIdOriginal;
            _productIdOriginal = null;
            UpdateView();
            Unsubscribe();
        }

        private void Unsubscribe()
        {
            MainTimer.EverySecondTime -= UpdateOfferTime;
            MainTimer.Unsubscribe(_subscribeKey);
        }

        private void UpdateOfferTime()
        {
            var timeSpan = _endTime - DateTime.Now;
            
            if (timeSpan.TotalHours >= 1)
            {
                _timerTitle.text = string.Format(AppData.GetHoursFormat(), timeSpan.Hours, timeSpan.Minutes);
            }
            else
            {
                _timerTitle.text = string.Format(AppData.GetMinutesFormat(), timeSpan.Minutes, timeSpan.Seconds);
            }
        }

        private void UpdateView(bool isNeedTimer = true)
        {
            _price.text = StoreManager.GetPriceString(_productId);
            _count = GameConstants.Products.GetCount(_productId);
            _counter.text = _count.ToString();
            
            if (_productIdOriginal == null)
            {
                _originalPriceObject.SetActive(false);
                _timerObject.SetActive(false);
                _saleObject.SetActive(false);
                _bgGradient.enabled = false;
                _priceBg.color = _priceBgColor;
                _shadow.color = _priceBgColor;
                _shadow.SetAlpha(0.24f);
            }
            else
            {
                _originalPriceObject.SetActive(true);
                _timerObject.SetActive(isNeedTimer);
                _saleObject.SetActive(true);
                _bgGradient.enabled = true;
                _priceBg.color = _salePriceBgColor;
                _shadow.color = _salePriceBgColor;
                _shadow.SetAlpha(0.24f);
                _originalPrice.text = StoreManager.GetPriceString(_productIdOriginal);
            }
        }

        

        private void OnClick()
        {
            if (_isBuying) return;

            AnalyticsManager.ShopScreenAction(_placement, _action, _count);
            
            if (!NetworkConnectionChecker.IsConnected || !StoreManager.IsInitialized)
            {
                _windowsManager.OpenWindow<OopsWindow>().Initialize(OnClick,
                    null,
                    GameConstants.Analytics.Params.NoInternerKey);
                return;
            }

            _isBuying = true;
            _windowsManager.OpenWindow<LoadingWindow>();

            StoreManager.BuyProduct(_productId, GameConstants.PurchasePlacement.Shop, GetSinkByProductId(_productId),
                new[] {GetSourceByProductId(_productId)}, OnBought);
        }

        private void OnBought(bool success)
        {
            _windowsManager.Close<LoadingWindow>();
            
            _isBuying = false;
            if(_productIdOriginal != null && success)ResetOffer();
        }

        private static BuyProductSink GetSinkByProductId(string productId)
        {
            switch (productId)
            {
                case GameConstants.Products.LivesBigPackOfferKey:
                case GameConstants.Products.LivesSmallPackKey:
                case GameConstants.Products.LivesMediumPackKey:
                case GameConstants.Products.LivesBigPackKey:
                    return new BuyProductSink(GameConstants.Analytics.Params.LivesKey, productId);
                case GameConstants.Products.CristalsBigPackOfferKey:
                case GameConstants.Products.CristalsSmallPackKey:
                case GameConstants.Products.CristalsMediumPackKey:
                case GameConstants.Products.CristalsBigPackKey:
                    return new BuyProductSink(GameConstants.Analytics.Params.GemsKey, productId);
                case GameConstants.Products.CoinsSmallPackKey:
                case GameConstants.Products.CoinsMediumPackKey:
                case GameConstants.Products.CoinsBigPackKey:
                case GameConstants.Products.CoinsBigPackOfferKey:
                    return new BuyProductSink(GameConstants.Analytics.Params.GemsKey, productId);
                default:
                    return new BuyProductSink();
            }
        }
        
        private static BuyProductSource GetSourceByProductId(string productId)
        {
            switch (productId)
            {
                case GameConstants.Products.LivesSmallPackKey:
                    return new BuyProductSource(GameConstants.Analytics.Params.LivesKey, productId,
                        GameConstants.Analytics.Params.UnitKey, GameConstants.Products.LivesSmallPackCount);
                case GameConstants.Products.LivesMediumPackKey:
                    return new BuyProductSource(GameConstants.Analytics.Params.LivesKey, productId,
                        GameConstants.Analytics.Params.UnitKey, GameConstants.Products.LivesMediumPackCount);
                case GameConstants.Products.LivesBigPackOfferKey:
                case GameConstants.Products.LivesBigPackKey:
                    return new BuyProductSource(GameConstants.Analytics.Params.LivesKey, productId,
                        GameConstants.Analytics.Params.UnitKey, GameConstants.Products.LivesBigPackCount);
                case GameConstants.Products.CristalsSmallPackKey:
                    return new BuyProductSource(GameConstants.Analytics.Params.GemsKey, productId,
                        GameConstants.Analytics.Params.UnitKey, GameConstants.Products.CristalsSmallPackCount);
                case GameConstants.Products.CristalsMediumPackKey:
                    return new BuyProductSource(GameConstants.Analytics.Params.GemsKey, productId,
                        GameConstants.Analytics.Params.UnitKey, GameConstants.Products.CristalsMediumPackCount);
                case GameConstants.Products.CristalsBigPackOfferKey:
                case GameConstants.Products.CristalsBigPackKey:
                    return new BuyProductSource(GameConstants.Analytics.Params.GemsKey, productId,
                        GameConstants.Analytics.Params.UnitKey, GameConstants.Products.CristalsBigPackCount);
                
                case GameConstants.Products.CoinsSmallPackKey:
                    return new BuyProductSource(GameConstants.Analytics.Params.GemsKey, productId,
                        GameConstants.Analytics.Params.UnitKey, GameConstants.Products.CristalsSmallPackCount);
                case GameConstants.Products.CoinsMediumPackKey:
                    return new BuyProductSource(GameConstants.Analytics.Params.GemsKey, productId,
                        GameConstants.Analytics.Params.UnitKey, GameConstants.Products.CristalsMediumPackCount);
                case GameConstants.Products.CoinsBigPackOfferKey:
                case GameConstants.Products.CoinsBigPackKey:
                    return new BuyProductSource(GameConstants.Analytics.Params.GemsKey, productId,
                        GameConstants.Analytics.Params.UnitKey, GameConstants.Products.CristalsBigPackCount);
                default:
                    return new BuyProductSource();
            }
        }

        public void Dispose()
        {
            _productId = null;
            _action = null;
            _placement = null;
            _button.onClick.RemoveListener(OnClick);
            _isBuying = false;
            Unsubscribe();
        }
        
        
        #region Review

        public void InitializeForReview(string productId, string placement, string action,string originalProductId)
        {
            _productId = productId;
            _productIdOriginal = originalProductId;
            _placement = placement;
            _action = action;
            _button.onClick.AddListener(OnClick);
            UpdateView(false);
        }
        
        #endregion
        

#if UNITY_EDITOR
        private void OnValidate()
        {
            _button ??= GetComponent<Button>();
            _rectTransform ??= GetComponent<RectTransform>();
        }
#endif
    }
}