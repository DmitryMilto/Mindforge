using System;
using Client;
using Client.RemoteConfig;
using Severex.RemoteConfig;
using Severex.Tools;
using VContainer;


namespace Severex
{
    public abstract class ACurrencyController : AObservable<CurrencyType>, IDisposable
    {
        [Inject] public  ShopContainer _shopContainer;
        
        public abstract CurrencyType CurrencyType { get; }
        
        public abstract int Count { get; }
        public abstract int LevelPrice { get; }

        protected abstract DateTime _lastRestoreTime { get; set; }
        protected abstract DateTime _unlimitedEndTime { get; set; }
        protected abstract bool _isSkipInterstitial { get; set; }
        
        public bool IsEnabled { get; protected set; }
        public bool IsUnlimited => _unlimitedEndTime > DateTime.Now;
        public bool IsSkipInterstitial => IsEnabled && IsUnlimited && _isSkipInterstitial;
        public int DefaultCount => _defaultCount;
        public TimeSpan UnlimitedTimer => _unlimitedEndTime - DateTime.Now;
        public TimeSpan RestoreTimer => _nextRestoreTime - DateTime.Now;

        public event Action<TimeSpan> OnUpdateUnlimitedTimer;
        public event Action<TimeSpan> OnUpdateRestoreTimer;
        public event Action<TimeSpan> OnStartRestoreTimer;
        public event Action<TimeSpan> OnStopRestoreTimer;
        
        public event Action OnRestore;

        protected int _defaultCount;
        protected int _restoreTime;
        protected bool _isActiveTimer;
        protected bool _isInitialized;
        protected DateTime _nextRestoreTime = DateTime.MaxValue;
        
        public abstract bool TryUse(int count = 1);
        public abstract void Add(int count, bool updateVisible = true);
        public abstract void ActivateUnlimited(int minutes, bool disableInterstitial);
        public abstract bool IsTimeToShowNotEnough();

        protected abstract void TryRestore();
        protected abstract void UpdateRemoteValues();
        protected abstract void StartRestoreTimer();
        protected abstract void StopRestoreTimer();

        public abstract void FastRestoreAllCurrency();

        /*protected virtual void OnPurchased(PurchaseType purchaseType)
        {
            if (purchaseType != PurchaseType.subscription_month) return;

            UpdateRemoteValues();
            RestartRestoreTimer();
        }*/

        protected virtual void OnFinishedUnlimited()
        {
            MainTimer.EverySecondTime -= UpdateUnlimitedTimer;
            UpdateObservers(CurrencyType);
            _isSkipInterstitial = false;
            StartRestoreTimer();
        }

        protected virtual void OnRestoreTimerCompleted()
        {
            StopRestoreTimer();
            TryRestore();
            StartRestoreTimer();
        }

        protected virtual void RestartRestoreTimer()
        {
            StopRestoreTimer();
            TryRestore();
            StartRestoreTimer();
        }

        public virtual void Dispose()
        {
            if (!IsEnabled) return;

            ApplicationPauseExecute.OnApplicationFocusEvent -= OnAppFocus;
            StopRestoreTimer();
            MainTimer.EverySecondTime -= UpdateUnlimitedTimer;
            MainTimer.EverySecondTime -= UpdateRestoreTimer;
            //_storeManager.OnPurcase -= OnPurchased;
        }
        
        protected void OnAppFocus(bool appFocus)
        {
            if (appFocus)
            {
                if (!IsEnabled) return;
                TryRestore();
            }
        }
        
        protected void UpdateUnlimitedTimer()
        {
            OnUpdateUnlimitedTimer?.Invoke(UnlimitedTimer);
        }
        
        protected void UpdateRestoreTimer()
        {
            OnUpdateRestoreTimer?.Invoke(RestoreTimer);
        }
        
        protected void OnUpdateUnlimitedTimerHandle(TimeSpan value)
        {
            OnUpdateUnlimitedTimer?.Invoke(value);
        }
        
        protected void OnUpdateRestoreTimerHandle(TimeSpan value)
        {
            OnUpdateRestoreTimer?.Invoke(value);
        }
        
        protected void StartRestoreTimerHandle(TimeSpan value)
        {
            OnStartRestoreTimer?.Invoke(value);
        }
        
        protected void StopRestoreTimerHandle(TimeSpan value)
        {
            OnStopRestoreTimer?.Invoke(value);
        }

        protected void OnRestoreHandle()
        {
            OnRestore?.Invoke();
        }
    }
}