using System;
using Client;
using Client.Windows;
using DG.Tweening;
using Severex.Analytics;
using Severex.Localizations;
using Severex.Store;
using Severex.Tools;
using Severex.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class RemoveAdsProductView : MonoBehaviour,IAutoInjectable
{
    
    [Inject] public WindowsManager _windowsManager;

    [SerializeField] private RectTransform _rectTransform;
    [SerializeField] private TextMeshProUGUI _textRemoveAds;
    [SerializeField] private TextMeshProUGUI _price;
    [SerializeField] private Button _button;

    [SerializeField] private TextMeshProUGUI _originalPrice;
    [SerializeField] private TextMeshProUGUI _timerTitle;
    [SerializeField] private GameObject _saleObjectWrapper;
    [SerializeField] private GameObject _defaultObjectWrapper;
    [SerializeField] private GameObject _timerObject;
    [SerializeField] private GameObject _originalPriceObject;
    [SerializeField] private Image _bg;
    [SerializeField] private Sprite _bgDefaultSprite;
    [SerializeField] private Sprite _bgOfferSprite;

    public RectTransform RectTransform => _rectTransform;

    private string _productId;
    private string _productIdOriginal;
    private string _placement;
    private string _action;
    private bool _isBuying;
    private DateTime _endTime;
    private string _subscribeKey;
    
    public void Initialize(string productId, string placement, string action,string originalProductId = null,bool isReview = false)
    {
        if (StoreManager.IsNoAds)
        {
            gameObject.SetActive(false);
            return;
        }
        
        if (isReview)
        {
            InitializeForReview(productId,placement,action,originalProductId);
            return;
        }
        
        _productIdOriginal = originalProductId;
        _productId = productId;
        _placement = placement;
        _action = action;
        _button.onClick.AddListener(OnClick);
        UpdateOfferTime();
        UpdateView();
        Subscribe();
        
        
        //-3.2 default, 12 for hindi
        var curLang = LocalizationManager.CurrentLanguage;
        if (curLang == "hi")
        {
            DDebug.Log($"[{this}] : Initialize : curLang={curLang}, override characterSpacing");
            if(_textRemoveAds)_textRemoveAds.characterSpacing = 12;
            else DDebug.LogError($"[{this}] : Initialize : _textRemoveAds == NULL");
        }
        else
        {
            if(_textRemoveAds)_textRemoveAds.characterSpacing = -3.2F;
            else DDebug.LogError($"[{this}] : Initialize : _textRemoveAds == NULL");
        }
    }
    
    
    
    private void UpdateView(bool isNeedTimer = true)
    {
        _price.text = StoreManager.GetPriceString(_productId);
        

        if (_productIdOriginal == null)
        {
            _originalPriceObject.SetActive(false);
            _timerObject.SetActive(false);
            _saleObjectWrapper.SetActive(false);
            _defaultObjectWrapper.SetActive(true);
            _bg.sprite = _bgDefaultSprite;
        }
        else
        {
            _originalPriceObject.SetActive(true);
            _timerObject.SetActive(isNeedTimer);
            _saleObjectWrapper.SetActive(true);
            _defaultObjectWrapper.SetActive(false);
            _bg.sprite = _bgOfferSprite;
            _originalPrice.text = StoreManager.GetPriceString(_productIdOriginal);
        }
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
    
    
    private void OnClick()
    {
        if (_isBuying) return;

        AnalyticsManager.ShopScreenAction(_placement, _action, 1);
            
        if (!NetworkConnectionChecker.IsConnected || !StoreManager.IsInitialized)
        {
            _windowsManager.OpenWindow<OopsWindow>().Initialize(OnClick,
                null,
                GameConstants.Analytics.Params.NoInternerKey);
            return;
        }

        _isBuying = true;
        _windowsManager.OpenWindow<LoadingWindow>();

        StoreManager.BuyProduct(_productId, GameConstants.PurchasePlacement.Shop,
            new BuyProductSink(GameConstants.Analytics.Params.NoAdsKey, GameConstants.Products.RemoveAdsKey),
            new[]
            {
                new BuyProductSource(GameConstants.Analytics.Params.NoAdsKey, GameConstants.Products.RemoveAdsKey,
                    GameConstants.Analytics.Params.UnitKey, 1)
            },
            OnBought);
    }
    
    
    private void OnBought(bool success)
    {
        _windowsManager.Close<LoadingWindow>();
        _isBuying = false;
        gameObject.SetActive(!StoreManager.IsNoAds);
        if(_productIdOriginal != null && success)ResetOffer();
    }
    
    
    #region Review
    
    public void InitializeForReview(string productId, string placement, string action,string originalProductId = null)
    {
        if (StoreManager.IsNoAds)
        {
            gameObject.SetActive(false);
            return;
        }
        _productIdOriginal = originalProductId;
        _productId = productId;
        _placement = placement;
        _action = action;
        _button.onClick.AddListener(OnClick);
        UpdateView(false);
    }
    #endregion
    
    
    public void Dispose()
    {
        _productId = null;
        _action = null;
        _placement = null;
        _button.onClick.RemoveListener(OnClick);
        _isBuying = false;
        Unsubscribe();
    }
    
}
