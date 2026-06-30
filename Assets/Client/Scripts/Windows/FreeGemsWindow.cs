using System;
using Client.RemoteConfig;
using Client.UI;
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
    public class FreeGemsWindow : BaseWindowAnimatedPosAlpha
    {
        [Inject] public  ShopContainer _shopContainer;

        [SerializeField] private CanvasGroup _crystalPanelCanvasGroup;
        [SerializeField] private CrystalPanel _crystalPanel;
        [SerializeField] private Button _backButton;
        
        [Header("Page 1:")] 
        [SerializeField] private GameObject _page1;
        [SerializeField] private TextMeshProUGUI _page1GemsCounterText;
        [SerializeField] private TextMeshProUGUI _page1DescriptionText;
        [SerializeField] private Button _page1Button;

        [Header("Page 2:")] 
        [SerializeField] private GameObject _page2;
        [SerializeField] private TextMeshProUGUI _page2GemsCounterText;
        [SerializeField] private Button _page2Button;

        [Header("Animation:")] 
        [SerializeField] private CanvasGroup _cristalIconCanvasGroup;
        [SerializeField] private RectTransform _cristalIconRectTransform;
        [SerializeField] private RectTransform _cristalIconWrapperRectTransform;
        [SerializeField] private RectTransform _cristalsTopPanelRectTransform;

        private const string Page1DescriptionTemplateKey = "free_gems_description";

        private Action _onClose;
        private bool _isBuying;
        private int _crystalsCount;

        private void Start()
        {
            _backButton.onClick.AddListener(() =>
            {
                AnalyticsManager.FreeGemsAction("close");
                Close();
            });
        }
        
        public void Initialize(Action onClose)
        {
            _contentCanvasGroup.blocksRaycasts = true;
            
            _onClose = onClose;
            _crystalPanel.OnActivate();

            _crystalsCount = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.free_gems_count);
            _page1GemsCounterText.text = _crystalsCount.ToString();
            _page1DescriptionText.text = string.Format(Page1DescriptionTemplateKey.Translate(), _crystalsCount);
            _page1Button.onClick.AddListener(OnRewardBtnClick);

            _page1.SetActive(true);

            AppData.LastGiftPopUp = GiftPopUpType.FreeGems;

            AnalyticsManager.FreeGemsPopupShow();
        }

        private void OnRewardBtnClick()
        {
            if (_isBuying) return;
            _contentCanvasGroup.blocksRaycasts = false;
            AnalyticsManager.FreeGemsAction("get");

            _isBuying = true;

            AdsManager.ShowRewardedOrInter(GameConstants.AdsPlacement.FreeGems, rewardResult =>
                {
                    DDebug.Log($"[FreeGemsWindow] rewardResult {rewardResult}");
                    if (rewardResult == RewardResult.Finished)
                    {
                        OnRewardCompleted();
                    }
                    else if(rewardResult == RewardResult.Canceled)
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
            _shopContainer.AddCurrencyCount(CurrencyType.Crystals, _crystalsCount, false);
            AnalyticsManager.HintGet(new BuyProductSink(),
                new BuyProductSource(GameConstants.Analytics.Params.GemsKey,
                    GameConstants.Analytics.Params.FreeGemsRewardPlacementKey,
                    GameConstants.Analytics.Params.UnitKey, _crystalsCount));

            ShowSecondPage();
        }

        private void ShowSecondPage()
        {
            _page2GemsCounterText.text = $"+{_crystalsCount}";
            
            _page1Button.onClick.RemoveListener(OnRewardBtnClick);
            _page2Button.onClick.AddListener(OnCollectBtnClick);

            _page1.SetActive(false);
            _page2.SetActive(true);
            
            _crystalPanelCanvasGroup.alpha = 1;
            _crystalPanelCanvasGroup.blocksRaycasts = true;

            _page2Button.interactable = true;
            _contentCanvasGroup.blocksRaycasts = true;
        }

        private void OnCollectBtnClick()
        {
            _contentCanvasGroup.blocksRaycasts = false;
            AnalyticsManager.FreeGemsAction("collect");
            _page2Button.interactable = false;
            _contentCanvasGroup.blocksRaycasts = false;
            _crystalPanelCanvasGroup.alpha = 1;

            DOTween.Sequence().Append(RewardAnimation()).Append(CloseNative());
        }

        private Tween RewardAnimation()
        {
            var sequence = DOTween.Sequence();

            var movePath = new[]
            {
                new Vector3(-200, -600),
                Vector3.zero
            };

            sequence.AppendCallback(() =>
            {
                _cristalIconRectTransform.SetParent(_cristalIconWrapperRectTransform);
                _cristalIconRectTransform.localPosition = Vector3.zero;
                _cristalIconRectTransform.localScale = Vector3.one;
                _cristalIconCanvasGroup.alpha = 1;
            });

            sequence.AppendInterval(0.2f);
            sequence.AppendCallback(() => _cristalIconRectTransform.SetParent(_cristalsTopPanelRectTransform));

            sequence.AppendInterval(0.2f);
            sequence.Append(_cristalIconRectTransform.DOLocalPath(movePath, 0.5f, PathType.CatmullRom));
            sequence.Join(_cristalIconRectTransform.DOScale(0.3f, 0.4f).SetDelay(0.1f));
            sequence.Join(_cristalIconCanvasGroup.DOFade(0f, 0.1f).SetDelay(0.3f));
            sequence.AppendCallback(() =>
            {
                AudioManager<AudioKeys.SoundClip>.Play(AudioKeys.SoundClip.Collect);
                ShopContainer.Instance.UpdateVisible(CurrencyType.Crystals);
            });

            return sequence;
        }

        public override void OnHided()
        {
            _onClose?.Invoke();
            _onClose = null;

            _page1Button.onClick.RemoveListener(OnRewardBtnClick);
            _page2Button.onClick.RemoveListener(OnCollectBtnClick);

            base.OnHided();

            _page1.SetActive(false);
            _page2.SetActive(false);

            _crystalPanelCanvasGroup.alpha = 0;
            _crystalPanelCanvasGroup.blocksRaycasts = false;
            
            _isBuying = false;
        }
    }
}