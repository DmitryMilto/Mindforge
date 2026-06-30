using System;
using Client.Managers;
using Client.Windows;
using Severex.Tools;
using Severex.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;


namespace Client.Core.Boosters
{
    [RequireComponent(typeof(Button))]
    public class BoosterView : MonoBehaviour, IAutoInjectable
    {
        [Inject] public  ShopContainer _shopContainer;
        [Inject] public  WindowsManager _windowsManager;
        [Inject] public  GameManager _gameManager;

        [SerializeField] private CurrencyType _currencyType;
        [SerializeField] private Button _button;
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private TextMeshProUGUI _costTitle;
        [SerializeField] private GameObject _costGameObject;
        [SerializeField] private GameObject _shadowGameObject;

        //only active and inactive because of same colors
        [SerializeField] private Color _activeColor;
        [SerializeField] private Color _inactiveColor;

        [Header("Animations:")] 
        [SerializeField] private RectTransform _mainRectTransform;
        [SerializeField] private RectTransform _wrapperRectTransform;

        public RectTransform MainRectTransform => _mainRectTransform;
        public RectTransform WrapperRectTransform => _wrapperRectTransform;
        public CurrencyType CurrencyType => _currencyType;

        private enum BoosterState
        {
            Active,
            Inactive
        }

        private void Start()
        {
            _button.onClick.AddListener(OnClick);
            _costTitle.text = AppData.GetBoosterCost(_currencyType).ToString();
        }
        
        private void OnClick()
        {
            if (CanUseBooster())
            {
                AudioManager<AudioKeys.SoundClip>.Play(AudioKeys.SoundClip.Hint);
                BoostersManager.Instance.ClickBooster(_currencyType);
                SetActiveInput(false);
            }
            else
            {
                AudioManager<AudioKeys.SoundClip>.Play(AudioKeys.SoundClip.Tap);
                _gameManager.SetPauseGameplay(true);

                void UnpauseGameplay()
                {
                    _gameManager.SetPauseGameplay(false);
                }
                
                string placement;
                switch (_currencyType)
                {
                    case CurrencyType.HalfAnswers:
                        placement = GameConstants.AdsPlacement.GameScreenBoosterHalf;
                        break;
                    case CurrencyType.PeopleVoice:
                        placement = GameConstants.AdsPlacement.GameScreenBoosterVote;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                
                _windowsManager.OpenWindow<NotEnoughCrystalsWindow>().Initialize(placement, UnpauseGameplay);
            }
        }

        public void SetActiveInput(bool active)
        {
            _button.interactable = active;
            SetState(active ? BoosterState.Active : BoosterState.Inactive);
        }

        private bool CanUseBooster()
        {
            var cost = AppData.GetBoosterCost(_currencyType);
            return cost <= _shopContainer.GetCurrencyCount(CurrencyType.Crystals);
        }

        private void SetState(BoosterState state)
        {
            switch (state)
            {
                case BoosterState.Active:
                    _icon.color = _activeColor;
                    _title.color = _activeColor;
                    _costGameObject.SetActive(true);
                    _shadowGameObject.SetActive(true);
                    break;
                case BoosterState.Inactive:
                    _icon.color = _inactiveColor;
                    _title.color = _inactiveColor;
                    _costGameObject.SetActive(false);
                    _shadowGameObject.SetActive(false);
                    break;
            }
        }

#if UNITY_EDITOR

        private void OnValidate()
        {
            _button ??= GetComponent<Button>();
        }

#endif
    }
}