using System;
using Client;
using Client.Managers;
using Client.RemoteConfig;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Store;
using Severex.Tools;
using Severex.Tools.Extensions;
using UnityEngine;
using VContainer;

namespace Severex
{
    public class LivesController : ACurrencyController, IAutoInjectable
    {
        [Inject] public  AppData _appData;
        public GameManager _gameManager;
        
        public static LivesController Instance { get; private set; }

        public override CurrencyType CurrencyType => CurrencyType.Life;
        public override int Count => _shopContainer.GetCurrencyCount(CurrencyType, true);
        public override int LevelPrice => 1;
        
        protected override DateTime _lastRestoreTime
        {
            get => PlayerPrefsExtensions.GetDate(GameConstants.Lives.LastRestoreTimePrefsKey, DateTime.MinValue);
            set => PlayerPrefsExtensions.SetDate(GameConstants.Lives.LastRestoreTimePrefsKey, value);
        }

        protected override DateTime _unlimitedEndTime
        {
            get => PlayerPrefsExtensions.GetDate(GameConstants.Lives.EndUnlimitedTimePrefsKey, DateTime.MinValue);
            set => PlayerPrefsExtensions.SetDate(GameConstants.Lives.EndUnlimitedTimePrefsKey, value);
        }

        private DateTime _allLivesRestoreTime
        {
            get => PlayerPrefsExtensions.GetDate(GameConstants.Lives.AllLivesRestoreTimeKey, DateTime.MinValue);
            set => PlayerPrefsExtensions.SetDate(GameConstants.Lives.AllLivesRestoreTimeKey, value);
            
        }
        
        private DateTime _startRestoreTimer
        {
            get => PlayerPrefsExtensions.GetDate(GameConstants.Lives.StartRestoreTimerKey, DateTime.MinValue);
            set => PlayerPrefsExtensions.SetDate(GameConstants.Lives.StartRestoreTimerKey, value);
        }
        
        private int _lifeRestoreTimeSave
        {
            get => PlayerPrefs.GetInt(GameConstants.Lives.LifeRestoreTimeSaveKey, 0);
            set => PlayerPrefs.SetInt(GameConstants.Lives.LifeRestoreTimeSaveKey, value);
    }

        protected override bool _isSkipInterstitial
        {
            get => PlayerPrefs.GetInt(GameConstants.Lives.SkipInterstitialPrefsKey, 0) == 1;
            set => PlayerPrefs.SetInt(GameConstants.Lives.SkipInterstitialPrefsKey, value ? 1 : 0);
        }



        public void SetGameManager(GameManager gameManager)
        {
            _gameManager = gameManager;
        }
        public void Initialize(bool success = true)
        {
            if (!_isInitialized)
            {
                Instance = this;
                //StoreManager.OnPurchaseProductSuccess += OnPurchased;
                _isInitialized = true;
            }
            

            UpdateRemoteValues();

            if (IsEnabled)
            {
                TryRestore();
                StartRestoreTimer();

                ApplicationPauseExecute.OnApplicationFocusEvent += OnAppFocus;
                
                if (IsUnlimited && !MainTimer.ExistSubscription(MainTimerKeys.LifeUnlimitedFinished.ToString()))
                {
                    MainTimer.Subscribe(MainTimerKeys.LifeUnlimitedFinished.ToString(), OnFinishedUnlimited,
                        _unlimitedEndTime);
                    UpdateObservers(CurrencyType);

                    MainTimer.EveryRealtimeSecondTime += UpdateUnlimitedTimer;

                    DDebug.Log($"[Life] Set unlimited to: {_unlimitedEndTime}");
                }
                else
                {
                    _isSkipInterstitial = false;
                }

                _appData.Lives.OnVisibleChanged += OnVisibleChanged;
            }

            if (RemoteConfigManager<RemoteKey>.FetchedAndActivated)
            {
                RemoteConfigManager<RemoteKey>.OnSetDefaultValues -= Initialize;
            }
            else
            {
                RemoteConfigManager<RemoteKey>.OnSetDefaultValues += Initialize;
            }
        }

        private void OnVisibleChanged(int value)
        {
            UpdateObservers(CurrencyType);
        }
        
        protected override void UpdateRemoteValues()
        {
            IsEnabled = true;
            if (!IsEnabled) return;

            _defaultCount = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.lifes_count);
            _restoreTime = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.lifes_restore_time);
        }
        
#if RT_DEV
        public void SetRestoreTimeForTests(int sec)
        {
            _restoreTime = sec;
            if(sec <= 0) _restoreTime = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.lifes_restore_time);
        }
#endif  

        public override bool TryUse(int count = 1)
        {
            if (IsUnlimited)
            {
                DDebug.Log($"[Life] Try to use - Unlimited to: {_unlimitedEndTime}");
                return true;
            }
            
            var result = _shopContainer.UseCurrencyCount(CurrencyType.Life);
            DDebug.Log($"[Life] Try to use - {result}");

            if (result)
            {
                UpdateObservers(CurrencyType);
                StartRestoreTimer();
                var progress = _gameManager.LevelProgress;
                if (progress != null && AnalyticsManager.GameMode == GameMode.Classic)
                {
                    if (progress.QuestionId >= 0)
                    {
                        AnalyticsManager.HintSpend(progress.Category, progress.IsPremium,
                            progress.Questions[progress.QuestionId - 1].Key, progress.QuestionId, // questionId++ before eevent
                            progress.Timer,
                            new BuyProductSink(GameConstants.Analytics.Params.LivesKey, GameConstants.Analytics.Params.LoseGameKey)
                            {
                                Amount = 1,
                                Currency = GameConstants.Analytics.Params.UnitKey
                            }, new BuyProductSource());
                    }
                }
                else
                {
                    AnalyticsManager.HintSpend(string.Empty, true,
                        string.Empty, -1,
                        -1,
                        new BuyProductSink(GameConstants.Analytics.Params.LivesKey, GameConstants.Analytics.Params.LoseGameKey)
                        {
                            Amount = 1,
                            Currency = GameConstants.Analytics.Params.UnitKey
                        }, new BuyProductSource());
                }
               
            }

            return result;
        }

        public override void Add(int count, bool updateVisible = true)
        {
            DDebug.Log($"[Life] Add - {count}");
            
            _shopContainer.AddCurrencyCount(CurrencyType, count, updateVisible);
            UpdateObservers(CurrencyType);
            
            if(Count >= _defaultCount) StopRestoreTimer();
        }

        public override void FastRestoreAllCurrency()
        {
            DDebug.Log($"[Life] Restore All");

            var delta = _defaultCount - Count;
            
            
            _shopContainer.AddCurrencyCount(CurrencyType, delta);
            StopRestoreTimer();
        }
        
        
        

        public override void ActivateUnlimited(int minutes, bool disableInterstitial)
        {
            if (!IsEnabled) return;
            
            FastRestoreAllCurrency();
            MainTimer.EveryRealtimeSecondTime -= UpdateUnlimitedTimer;
            var now = DateTime.Now;
            _unlimitedEndTime = _unlimitedEndTime < now 
                ? now.AddMinutes(minutes) 
                : _unlimitedEndTime.AddMinutes(minutes);
            _isSkipInterstitial = disableInterstitial;

            MainTimer.Subscribe(MainTimerKeys.LifeUnlimitedFinished.ToString(), OnFinishedUnlimited, _unlimitedEndTime);
            UpdateObservers(CurrencyType);
            
            MainTimer.EveryRealtimeSecondTime += UpdateUnlimitedTimer;

            DDebug.Log($"[Life] Set unlimited to: {_unlimitedEndTime}");
        }

        public override bool IsTimeToShowNotEnough()
        {
            return IsEnabled && !IsUnlimited && Count < 1;
        }

        protected override void OnFinishedUnlimited()
        {
            DDebug.Log($"[Life] Finished unlimited");
            base.OnFinishedUnlimited();
        }

        protected override void TryRestore()
        {

            if (Count >= _defaultCount) return;

            var now = DateTime.Now;

            if (_lastRestoreTime == DateTime.MinValue)
            {
                Add(_defaultCount);
                _lastRestoreTime = now;
                return;
            }


            var passedSeconds = (now - _startRestoreTimer).TotalSeconds;
            if (passedSeconds < _restoreTime && _nextRestoreTime == DateTime.MaxValue)
            {
                _lifeRestoreTimeSave = Convert.ToInt32(passedSeconds);
                return;
            }


            var restoreCount = (int) (passedSeconds / _restoreTime);
            if (restoreCount < 1) return;

            var needToMax = _defaultCount - Count;
            if (needToMax < 1) return;

            if (restoreCount > needToMax) restoreCount = needToMax;

            DDebug.Log($"[Life] Restore - {restoreCount}");

            Add(restoreCount);
            _lifeRestoreTimeSave = 0;

            if (Count < _defaultCount && _nextRestoreTime == DateTime.MaxValue)
            {
                var spendTime = passedSeconds - (_restoreTime * restoreCount);
                _lifeRestoreTimeSave = Convert.ToInt32(spendTime);
            }

            AnalyticsManager.RestoreLife(new BuyProductSink(),
                new BuyProductSource(GameConstants.Analytics.Params.LivesKey, string.Empty,
                    GameConstants.Analytics.Params.UnitKey, restoreCount));

            OnRestoreHandle();

            _lastRestoreTime = now;
        }

        protected override void StartRestoreTimer()
        {
            if (_isActiveTimer)
            {
                _allLivesRestoreTime = _startRestoreTimer.AddSeconds((_defaultCount - Count) * _restoreTime);
                return;
            }
            if (Count >= _defaultCount)
            {
                _allLivesRestoreTime = DateTime.MinValue;
                return;
            }
            
            MainTimer.EveryRealtimeSecondTime -= UpdateRestoreTimer;
            
            
            var now = DateTime.Now;
            _startRestoreTimer = now;
            
            _isActiveTimer = true;
            _nextRestoreTime = _lastRestoreTime.AddSeconds(_restoreTime);
            _allLivesRestoreTime = _startRestoreTimer.AddSeconds((_defaultCount - Count) * _restoreTime);
            
            if (_nextRestoreTime < now || (_nextRestoreTime - now).TotalSeconds <= _restoreTime)
            {
                var restoreTime = _lifeRestoreTimeSave != 0 ? _restoreTime - _lifeRestoreTimeSave : _restoreTime;

                _startRestoreTimer = now.Subtract(new TimeSpan(0, 0, _lifeRestoreTimeSave));
                _nextRestoreTime = now.AddSeconds(restoreTime);
                _allLivesRestoreTime = _startRestoreTimer.AddSeconds((_defaultCount - Count) * _restoreTime);
            }


            DDebug.Log($"[Life] Now {DateTime.Now}, _nextRestoreTime {_nextRestoreTime}, _lifeRestoreTimeSave {_lifeRestoreTimeSave}, _startRestoreTimer {_startRestoreTimer}");
            MainTimer.Subscribe(MainTimerKeys.LifeRestore.ToString(), OnRestoreTimerCompleted, _nextRestoreTime);
            MainTimer.EveryRealtimeSecondTime += UpdateRestoreTimer;
            UpdateObservers(CurrencyType);
            
            StartRestoreTimerHandle(RestoreTimer);
        }

        protected override void StopRestoreTimer()
        {
            MainTimer.EveryRealtimeSecondTime -= UpdateRestoreTimer;
           // _nextRestoreTime = DateTime.MaxValue;
           _lifeRestoreTimeSave = 0;

           DDebug.Log($"[Life] Stop restore timer");
            MainTimer.Unsubscribe(MainTimerKeys.LifeRestore.ToString());
            _isActiveTimer = false;
            
           StopRestoreTimerHandle(RestoreTimer);
        }

        protected override void OnRestoreTimerCompleted()
        {
            _allLivesRestoreTime = DateTime.MinValue;
            _lifeRestoreTimeSave = 0;

            DDebug.Log($"[Life] Timer completed");
            base.OnRestoreTimerCompleted();
        }

        public override void Dispose()
        {
            base.Dispose();
            _appData.Lives.OnVisibleChanged -= OnVisibleChanged;
        }
    }
}