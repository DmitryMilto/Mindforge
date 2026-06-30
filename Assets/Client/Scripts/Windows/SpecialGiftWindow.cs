using System;
using Client.RemoteConfig;
using Client.Scripts.UI;
using Client.UI;
using DG.Tweening;
using Severex.Ads;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Store;
using Severex.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using Random = UnityEngine.Random;

namespace Client.Windows
{
    public class SpecialGiftWindow: BaseWindowAnimatedPosAlpha
    {
        [Inject] public  ShopContainer _shopContainer;

        [SerializeField] private CanvasGroup _crystalPanelCanvasGroup;
        [SerializeField] private CrystalPanel _crystalPanel;

        [Header("Step 1:")] 
        [SerializeField] private RectTransform _selectorRectTransform;
        [SerializeField] private CanvasGroup _selectorCanvasGroup;
        [SerializeField] private GiftWrapper[] _gifts;

        [Header("Step 2:")] 
        [SerializeField] private CanvasGroup _cristalIconCanvasGroup;
        [SerializeField] private RectTransform _cristalIconRectTransform;
        [SerializeField] private RectTransform _cristalIconWrapperRectTransform;
        [SerializeField] private RectTransform _cristalsTopPanelRectTransform;
        [SerializeField] private RectTransform _selectedGiftPlace;
        [SerializeField] private RectTransform _rewardEndPlace;
        [SerializeField] private RectTransform _confettiEndPlace;
        [SerializeField] private CanvasGroup _confettiCanvasGroup;
        [SerializeField] private CanvasGroup _rewardCanvasGroup;
        [SerializeField] private TextMeshProUGUI _rewardText;
        
        [Header("Step 3:")] 
        [SerializeField] private CanvasGroup _buttonsCanvasGroup;
        [SerializeField] private Button _rewardButton;
        [SerializeField] private Button _noThanksButton;
        [SerializeField] private Button _backButton;


        [Header("Halloween")]
        [SerializeField] private GameObject[] _defaultObjects;
       

        private bool _isBuying;
        private int _crystalsCount;
        
        private void Start()
        {
            _noThanksButton.onClick.AddListener(() =>
            {
                AnalyticsManager.SpecialGiftAction("no");
                Close();
            });
            _backButton.onClick.AddListener(() =>
            {
                AnalyticsManager.SpecialGiftAction("close");
                CloseNative();
            });
        }

        public void Initialize()
        {
            _contentCanvasGroup.blocksRaycasts = true;
            
            _crystalPanel.OnActivate();

            var halloweenEnabled = RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.halloween_enabled);

            foreach (var defaultObject in _defaultObjects)
            {
                defaultObject.SetActive(!halloweenEnabled);
            }
            
            
            
            _crystalsCount = Random.Range(RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.special_gift_reward_min),
                RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.special_gift_reward_max) + 1);

            _rewardText.text = $"+{_crystalsCount}";

            AppData.LastGiftPopUp = GiftPopUpType.SpecialGift;
            
            _rewardButton.onClick.AddListener(OnRewardBtnClick);

            for (var i = 0; i < _gifts.Length; i++)
            {
                var id = i;
                _gifts[i].Button.onClick.AddListener(() => OnGiftClick(id));
            }

            AnalyticsManager.SpecialGiftPopupShow();
        }

        private void OnGiftClick(int id)
        {
            _contentCanvasGroup.blocksRaycasts = false;
            _rewardCanvasGroup.blocksRaycasts = false;
            _shopContainer.AddCurrencyCount(CurrencyType.Crystals, _crystalsCount, false);
            AnalyticsManager.HintGet(new BuyProductSink(),
                new BuyProductSource(GameConstants.Analytics.Params.GemsKey, GameConstants.Analytics.Params.SpecialGiftPlacementKey,
                    GameConstants.Analytics.Params.UnitKey, _crystalsCount));
            AnalyticsManager.SpecialGiftAction("gift");
            SelectGiftAnimation(id);
        }

        public override Sequence Close()
        {
            _contentCanvasGroup.blocksRaycasts = false;
            _crystalPanelCanvasGroup.alpha = 1;

            return DOTween.Sequence().Append(RewardAnimation()).Append(CloseNative());
        }

        public override Sequence Hide()
        {
            return base.Hide().OnStart(() => _crystalPanelCanvasGroup.DOFade(0, 0.3f));
        }

        private void OnRewardBtnClick()
        {
            if (_isBuying) return;
            _contentCanvasGroup.blocksRaycasts = false;
            AnalyticsManager.SpecialGiftAction("get");

            _isBuying = true;

            AdsManager.ShowRewardedOrInter(GameConstants.AdsPlacement.SpecialGift, rewardResult =>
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
            _shopContainer.AddCurrencyCount(CurrencyType.Crystals, _crystalsCount, false);
            _rewardText.text = $"+{_crystalsCount * 2}";
            
            AnalyticsManager.HintGet(new BuyProductSink(),
                new BuyProductSource(GameConstants.Analytics.Params.GemsKey, GameConstants.Analytics.Params.SpecialGiftRewardPlacementKey,
                    GameConstants.Analytics.Params.UnitKey, _crystalsCount));

            DOTween.Sequence().Append(RewardAnimation()).Append(CloseNative());
        }

        private void PrepareAnimation()
        {
            _backButton.gameObject.SetActive(false);
            var confettiTransform = _confettiCanvasGroup.transform;
            var selectedGiftPos = _selectedGiftPlace.position;
            confettiTransform.position = selectedGiftPos;
            confettiTransform.localScale = Vector3.zero;
            _confettiCanvasGroup.alpha = 1;

            _rewardCanvasGroup.transform.position = selectedGiftPos;
            _rewardCanvasGroup.blocksRaycasts = true;
            for (var i = 0; i < _gifts.Length; i++)
            {
                var gift = _gifts[i];
                gift.Animator.Dispose();
                gift.RectTransform.localScale = Vector3.one;
                gift.CanvasGroup.alpha = 1;
            }
        }

        private Tween SelectGiftAnimation(int id)
        {
            PrepareAnimation();
            
            var gift = _gifts[id];
            var sequence = DOTween.Sequence();

            sequence.Append(_selectorRectTransform.DOScale(gift.SelectorPlace.localScale, 0.3f));
            sequence.Join(_selectorRectTransform.DOMove(gift.SelectorPlace.position, 0.3f));

            sequence.Append(gift.RectTransform.DOScale(1.1f, 0.1f));
            sequence.Append(gift.RectTransform.DOScale(1f, 0.1f));

            for (var i = 0; i < _gifts.Length; i++)
            {
                if (i == id) continue;

                var giftToHide = _gifts[i];
                sequence.Join(giftToHide.RectTransform.DOScale(0, 0.3f));
                sequence.Join(giftToHide.CanvasGroup.DOFade(0, 0.3f));
            }
            
            sequence.Append(_selectorCanvasGroup.DOFade(0, 0.2f));
            sequence.Join(gift.RectTransform.DOMove(_selectedGiftPlace.position, 0.3f));

            sequence.Append(gift.Animator.Play());
            sequence.Append(_confettiCanvasGroup.transform.DOMove(_confettiEndPlace.position, 0.2f).OnComplete(
                () =>
                {
                    _confettiCanvasGroup.transform.DOScale(1.5f, 0.5f);
                    _confettiCanvasGroup.DOFade(0, 0.5f);
                }));
            sequence.Join(_confettiCanvasGroup.transform.DOScale(1, 0.2f));
            sequence.Join(_rewardCanvasGroup.transform.DOMove(_rewardEndPlace.position, 0.3f));
            sequence.Join(_rewardCanvasGroup.transform.DOScale(1f, 0.3f));
            
            sequence.Append(_rewardCanvasGroup.transform.DOScale(1.2f, 0.1f));
            sequence.Append(_rewardCanvasGroup.transform.DOScale(1f, 0.1f));
            sequence.Append(gift.RectTransform.DOScale(0, 0.3f));
            sequence.Join(gift.CanvasGroup.DOFade(0, 0.3f));
            sequence.Join(_crystalPanelCanvasGroup.DOFade(1, 0.3f));

            sequence.Append(_buttonsCanvasGroup.DOFade(1, 0.3f));

            sequence.AppendCallback(() =>
            {
                _buttonsCanvasGroup.blocksRaycasts = true;
                _contentCanvasGroup.blocksRaycasts = true;
            });

            return sequence;
        }

        private Sequence RewardAnimation()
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
            base.OnHided();
            
            _rewardButton.onClick.RemoveListener(OnRewardBtnClick);
            for (var i = 0; i < _gifts.Length; i++)
            {
                _gifts[i].Button.onClick.RemoveAllListeners();
            }

            _crystalPanelCanvasGroup.alpha = 0;
            _crystalPanelCanvasGroup.blocksRaycasts = false;
            _backButton.gameObject.SetActive(true);

            _isBuying = false;
        }

        [Serializable]
        private class GiftWrapper
        {
            public Button Button;
            public GiftOpeningAnimator Animator;
            public CanvasGroup CanvasGroup;
            public RectTransform RectTransform;
            public RectTransform SelectorPlace;
        }
    }
}