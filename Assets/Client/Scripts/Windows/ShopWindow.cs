using System;
using System.Collections;
using Client.RemoteConfig;
using Client.Scripts.UI;
using Client.UI;
using DG.Tweening;
using Severex.Ads;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Store;
using Severex.Tools;
using Severex.Tools.Extensions;
using Severex.Windows;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Screen = Severex.Screen.Screen;

namespace Client.Windows
{
    public class ShopWindow : BaseWindowAnimatedPos
    {
        [SerializeField] private LivesPanel _livesPanel;
        [SerializeField] private CrystalPanel _crystalPanel;
        [SerializeField] private ProductView[] _productViews;
        [SerializeField] private RemoveAdsProductView _removeAdsProductView;
        [SerializeField] private RectTransform _removeAdsBlick;
        [SerializeField] private HorizontalLayoutGroup _livesHorizontalLayoutGroup;
        [SerializeField] private HorizontalLayoutGroup _crystalsHorizontalLayoutGroup;
        [SerializeField] private VerticalLayoutGroup _bigLayoutGroup;
        [SerializeField] private ContentSizeFitter _contentSizeFitterBigLayout;
        [SerializeField] private RectTransform _contentScrollRectTransform;
        
        
        [SerializeField] private GameObject _bgForFrameLag;
        [SerializeField] private Button _closeBtn;

        private bool _isBuying;
        private Action _onClose;
        private string _placement;
        private bool _isReview;
        
        [SerializeField] private ChristmasLightsAnimation[] _christmasLightsAnimation;

        

        public static event Action OnClosedWindow;


        private void Start()
        {
            _closeBtn.onClick.AddListener(OnBackBtn);
        }

        private void OnBackBtn()
        {
            if (AdsManager.IsRewardedReady())
            {
                if (RewardsAfterShopLogic.IsCanShowReward() && RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.bonus_gift_enabled))
                {
                    _windowsManager.OpenWindow<BonusGiftWindow>().Initialize(()=>Close());
                }
                else
                {
                    if (RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.bonus_gift_enabled) &&
                        AppData.LastWatchNoRewardsWnd.Date != DateTime.Now.Date && RewardsAfterShopLogic.CountRewardsForToday == 0)
                    {
                        _windowsManager.OpenWindow<NoRewardsTodayWindow>().Initialize(()=>Close());
                        AppData.LastWatchNoRewardsWnd = DateTime.Now.Date;
                    }
                    else
                    {
                        Close();
                    }
                }
            }
            else
            {
                Close();
            }
            
        }

        public void Initialize(string placement, Action onClose = null)
        {
            _placement = placement;
            AnalyticsManager.ShopScreenShow(_placement);
            
            
            _isReview = RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.review_shop_enabled);
            
            _livesPanel.OnActivate();
            _crystalPanel.OnActivate();
            
            InitializeSimpleProducts();
            SetLayoutsState(true);

            _bgForFrameLag.SetActive(true);
            _onClose = onClose;
            _contentScrollRectTransform.anchoredPosition =
                new Vector2(_contentScrollRectTransform.anchoredPosition.x, 0);

            foreach (var l in _christmasLightsAnimation)
            {
                if (RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.christmas_on))
                {
                    l.StartAnimation();
                    l.gameObject.SetActive(true);
                }
                else
                {
                    l.Dispose();
                    l.gameObject.SetActive(false);
                }
            }
        }


        private void SetLayoutsState(bool state)
        {
            _livesHorizontalLayoutGroup.enabled = state;
            _crystalsHorizontalLayoutGroup.enabled = state;
            
            _bigLayoutGroup.enabled = state;
            _contentSizeFitterBigLayout.enabled = state;
        }

        
        public void TurnOnContentCanvasGroup()
        {
            if(_contentCanvasGroup != null) _contentCanvasGroup.blocksRaycasts = true;
        }

        private void InitializeSimpleProducts()
        {
            (string, string)
                GetProductOfferInfo(
                    string productId) // get current product in first item and original product if it's offer
            {
                return new ValueTuple<string, string>(productId, null);
            }


            _productViews[0].Initialize(GameConstants.Products.CristalsSmallPackKey, _placement,
                GameConstants.Analytics.Params.GemsKey);
            _productViews[1].Initialize(GameConstants.Products.CristalsMediumPackKey, _placement,
                GameConstants.Analytics.Params.GemsKey);

            var info = GetProductOfferInfo(GameConstants.Products.CristalsBigPackKey);
            _productViews[2].Initialize(info.Item1, _placement,
                GameConstants.Analytics.Params.GemsKey,
                info.Item2,_isReview);


            _productViews[3].Initialize(GameConstants.Products.LivesSmallPackKey, _placement,
                GameConstants.Analytics.Params.LivesKey);
            _productViews[4].Initialize(GameConstants.Products.LivesMediumPackKey, _placement,
                GameConstants.Analytics.Params.LivesKey);

            info = GetProductOfferInfo(GameConstants.Products.LivesBigPackKey);
            _productViews[5].Initialize(info.Item1, _placement,
                GameConstants.Analytics.Params.LivesKey,
                info.Item2,_isReview);

            
            info = GetProductOfferInfo(GameConstants.Products.RemoveAdsKey);
            _removeAdsProductView.Initialize(info.Item1, _placement,
                GameConstants.Analytics.Params.NoAdsKey,
                info.Item2,_isReview);
        }

        private void PrepareAnimation()
        {
            _removeAdsProductView.RectTransform.localScale = Vector3.zero;

            var blickPosition = _removeAdsBlick.anchoredPosition;
            blickPosition.x -= _removeAdsProductView.RectTransform.rect.width;
            _removeAdsBlick.anchoredPosition = blickPosition;
        }

        private void PrepareProductsPosition()
        {
            SetLayoutsState(false);

            var screenWidth = Screen.ScreenWidth;
            for (var i = 0; i < _productViews.Length; i++)
            {
                var startPos = _productViews[i].RectTransform.localPosition;
                _productViews[i].RectTransform.localPosition = new Vector3(screenWidth, startPos.y);
            }
            
            _bgForFrameLag.SetActive(false);
        }

        public override Sequence Show()
        {
            PrepareAnimation();
            _windowTransform.anchoredPosition = GetPos(_showSide);

            var sequence = DOTween.Sequence();

            sequence.Append(base.Show());

            CoroutineManager.StartCoroutineStatic(ShowAnimation());

            return sequence;
        }

        public override void OnShowed()
        {
            GiftMenuButton.UpdateLastOpenedShopWindowTime();
        }

        

        private IEnumerator ShowAnimation()
        {
            yield return null;
            PrepareProductsPosition();

            var sequence = DOTween.Sequence();


            var productWidth = _productViews[0].RectTransform.sizeDelta.x;
          

          
            var index = 0;
            
            for (var i = 0; i < 3; i++)
            {
                var productPos = (i) * productWidth + productWidth / 2 + (i) * 24;
                var delay = (i + index) * 0.1f;

                var livesProductViewId = i;
                sequence.Insert(delay, _productViews[livesProductViewId].
                    RectTransform.DOAnchorPosX(productPos, 0.4f).SetEase(Ease.OutCirc));

                var cristalProductViewId = 3 + i;
                sequence.Insert(delay,_productViews[cristalProductViewId].
                    RectTransform.DOAnchorPosX(productPos, 0.4f).SetEase(Ease.OutCirc));
                
            }

            if (!StoreManager.IsNoAds)
            {
                var sequenceInner = DOTween.Sequence();
                
                sequenceInner.Append(_removeAdsProductView.RectTransform.DOScale(1, 0.5f).SetEase(Ease.OutBack));
                sequenceInner.Append(_removeAdsBlick.DOAnchorPosX(-85f, 0.3f).SetEase(Ease.Linear));

                sequence.Insert(0.2f, sequenceInner);

            }


            sequence.OnComplete(() =>
            {
                SetLayoutsState(true);
                _contentCanvasGroup.blocksRaycasts = true;
            });
        }

        public override Sequence Close()
        {
            AnalyticsManager.ShopScreenAction(_placement, GameConstants.Analytics.Params.CloseKey, 0);
            
            return base.Close();
        }

        public override void OnStartHide()
        {
            base.OnStartHide();

            for (var i = 0; i < _productViews.Length; i++)
            {
                _productViews[i].Dispose();
            }

            _removeAdsProductView.Dispose();
            
            foreach (var l in _christmasLightsAnimation)
            {
                l.Dispose();
            }
        }

        public override void OnHided()
        {
            base.OnHided();

            _isBuying = false;
            _livesPanel.OnDeactivate();
            _crystalPanel.OnDeactivate();

            _onClose?.Invoke();
            OnClosedWindow?.Invoke();
            _onClose = null;
            _placement = null;
        }
    }
}