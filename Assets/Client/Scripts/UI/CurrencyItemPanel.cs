using System;
using System.Buffers;
using Client;
using Client.Managers;
using Client.Windows;
using DG.Tweening;
using Severex.Tools;
using Severex.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace UI
{
    public class CurrencyItemPanel : MonoBehaviour, IObserver<CurrencyType>, IAutoInjectable
    {
        [Inject] public  WindowsManager _windowsManager;
        [Inject] public  GameManager _gameManager;

        private bool _isNeedPlusObject;

        public virtual CurrencyType CurrencyType { get; }
        
        [SerializeField] protected string _placement;
        [SerializeField] protected Button _button;
        [SerializeField] protected TextMeshProUGUI _text;
        [SerializeField] protected GameObject _plusGameObject;
        [SerializeField] protected GameObject _restoreTimerWrapper;
        [SerializeField] protected TextMeshProUGUI _restoreTimerText;
        [SerializeField] protected bool _isEnabledPlusObject;

        [Header("Animation")]
        [SerializeField] protected RectTransform _moveFrom;
        [SerializeField] protected RectTransform _moveTo;

        protected const string TIMER_TEMPLATE_MINUTES = "{0:D2}:{1:D2}";
        protected const string TIMER_TEMPLATE_HOURS = "{0:D2}:{1:D2}:{2:D2}";

        protected static readonly Vector3 RESTORE_ANIM_SCALE = new Vector3(1.1f, 1.1f, 1);
        
        private Sequence _animation;
        
        public RectTransform MoveTo => _moveTo;
        
        
        
        
        protected virtual void Start()
        {
            _button.onClick.AddListener(OnClick);
        }

        protected virtual void OnClick()
        {
            _button.interactable = false;
            _gameManager.SetPauseGameplay(true);
            _windowsManager.OpenWindow<ShopWindow>().Initialize(_placement, () =>
            {
                _gameManager.SetPauseGameplay(false);
                _button.interactable = true;
            });
        }

        public virtual void SetActiveInput(bool state)
        {
            _button.interactable = state;
        }
        
        
        public virtual void OnActivate()
        {
            UpdateView(CurrencyType);
        }
        
        public virtual void UpdateView(CurrencyType type) { }
        public virtual void OnDeactivate() { }
        
        public Tween IncreaseCounterAnimation(int startCount, int additionalCount)
        {
            var sequence = DOTween.Sequence();

            for (var i = 1; i <= additionalCount; i++)
            {
                var value = startCount + i;
                sequence.AppendCallback(() => _text.text = value.ToString());
                sequence.AppendInterval(0.01f);
            }

            sequence.AppendCallback(() => ShopContainer.Instance.UpdateVisible(CurrencyType));

            return sequence;
        }
        
        public void NotEnoughAnimation()
        {
            _animation?.Kill(true);
            _animation = DOTween.Sequence();

            var startLocalPosX = transform.localPosition.x;
        
            _animation.Append(transform.DOLocalMoveX(startLocalPosX -15, 0.05f));
            _animation.AppendInterval(0.01f);
            _animation.Append(transform.DOLocalMoveX(startLocalPosX +15, 0.1f));
            _animation.AppendInterval(0.01f);
            _animation.Append(transform.DOLocalMoveX(startLocalPosX -5, 0.1f));
            _animation.AppendInterval(0.01f);
            _animation.Append(transform.DOLocalMoveX(startLocalPosX +5, 0.1f));
            _animation.AppendInterval(0.01f);
            _animation.Append(transform.DOLocalMoveX(startLocalPosX, 0.05f));
        }
        
        protected virtual void RestoreAnimation()
        {
            _animation?.Kill(true);
            _animation = DOTween.Sequence();

            _animation.Append(transform.DOScale(RESTORE_ANIM_SCALE, 0.2f));
            _animation.AppendInterval(0.1f);
            _animation.Append(transform.DOScale(Vector3.one, 0.2f));
        }

        public virtual Sequence MoveCoinsAnimation<T>(int addingCount, AObjectPool<T> pool, Action<int> onStepComplete)
            where T : AItemMover
        {
            _animation?.Kill(true);
            _animation = DOTween.Sequence();
            var rewardCount = addingCount;
            var coinWeight = Mathf.CeilToInt(rewardCount / 4f);
            for (var i = 0; i < 4; i++)
            {
                var item = pool.Spawn();

                var insertPosition = i * 0.1f;
                _animation.Insert(insertPosition, item.Move(_moveFrom.position, _moveTo.position, 0.5f));

                var value = Mathf.Min(coinWeight, rewardCount);
                item.Value = value;
                rewardCount -= value;

                _animation.AppendCallback(() =>
                {
                    var coinValue = item.Value;
                    onStepComplete?.Invoke(coinValue);
                    pool.Despawn(item);
                    item.Value = 0;
                });
            }

            return _animation;
        }

        protected virtual void UpdateUnlimitedTimer(TimeSpan timeSpan)
        {
            if (timeSpan.TotalHours >= 1)
            {
                _restoreTimerText.text = string.Format(AppData.GetHoursFormat(), timeSpan.Hours, timeSpan.Minutes);
            }
            else
            {
                _restoreTimerText.text = string.Format(AppData.GetMinutesFormat(), timeSpan.Minutes, timeSpan.Seconds);
            }
        }

        protected virtual void UpdateRestoreTimer(TimeSpan timeSpan)
        {
            if (timeSpan.TotalHours >= 1)
            {
                _restoreTimerText.text = string.Format(TIMER_TEMPLATE_HOURS, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
            }
            else
            {
                _restoreTimerText.text = string.Format(TIMER_TEMPLATE_MINUTES, timeSpan.Minutes, timeSpan.Seconds);
            }
        }
    }
}