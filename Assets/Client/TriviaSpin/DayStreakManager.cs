using System;
using System.Collections;
using System.Collections.Generic;
using Client;
using Client.Core;
using Client.RemoteConfig;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Session;
using Severex.Store;
using Severex.Tools;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public enum DayStreakState
{
    not_first_session,
    
    first_open,
    increase_day,
    
    lose_one_streak,
    lose_more_streak,
    
    finish_streak,
    finish_streak_one,
    finish_streak_more,
}

public class DayStreakManager : IInitializable
{
    [Inject] public  AppData _appData;
    [Inject] public  ShopContainer _shopContainer;

    public bool IsNewStreakSession => _isNewStreakSession;
    public DayStreakState CurrentDayStreakState => _currentDayStreakState;
    public int StreakWeekReward => _streakWeekReward;
    
    private bool _isThisFirstSessionToday;
    private bool _isNewStreakSession;
    private DayStreakState _currentDayStreakState;

    private int _streakWeekReward;
  

    public void Initialize()
    {
        OnUpdateValues(false);
        RemoteConfigManager<RemoteKey>.OnFetchComplete += OnUpdateValues;
        
        UpdateDayStreak(false);
    }

    private void UpdateDayStreak(bool auto)
    {
        _isNewStreakSession = _appData.LastDateUpdateStreak.Date != DateTime.Today.Date;

        _appData.LastDateUpdateStreak = DateTime.Today.Date;
        
        if(_isNewStreakSession)
        {
            if(_appData.StartDayStreakDate == DateTime.MinValue)
            {
                _appData.DayStreakCounter = 1;
                _appData.StartDayStreakDate = DateTime.Now.Date;
                _currentDayStreakState = DayStreakState.first_open;
                
                DDebug.Log($"[{this}] Set streak to first open ({_appData.DayStreakCounter}/{_appData.StartDayStreakDate}/{_currentDayStreakState})");
            }
            else
            {
                var hasStreakCounter = _appData.DayStreakCounter;
                var leftDaysAfterStartStreak = DateTime.Now.Date.Subtract(_appData.StartDayStreakDate.Date).Days;

                if(leftDaysAfterStartStreak - hasStreakCounter == 0)
                {
                    if((hasStreakCounter + 1) % 7 == 0)
                    {
                        _appData.DayStreakCounter += 1;
                        _currentDayStreakState = DayStreakState.finish_streak;
                        
                        AddReward();
                        
                        DDebug.Log($"[{this}] Set streak to finish ({_appData.DayStreakCounter}/{_appData.StartDayStreakDate}/{_currentDayStreakState})");
                    }
                    else
                    {
                        _appData.DayStreakCounter += 1;
                        _currentDayStreakState = DayStreakState.increase_day;
                        
                        DDebug.Log($"[{this}] Set streak to normal increase ({_appData.DayStreakCounter}/{_appData.StartDayStreakDate}/{_currentDayStreakState})");
                    }
                }
                else if(leftDaysAfterStartStreak - hasStreakCounter == 1)
                {
                    _currentDayStreakState = DayStreakState.lose_one_streak;
                    
                    if(auto)
                    {
                        _appData.DayStreakCounter = 1;
                        _appData.StartDayStreakDate = DateTime.Now.Date;
                    }
                    
                    DDebug.Log($"[{this}] Set streak to lose one day(auto lose) ({_appData.DayStreakCounter}/{_appData.StartDayStreakDate}/{_currentDayStreakState})");
                }
                else if(leftDaysAfterStartStreak - hasStreakCounter > 1)
                {
                    _appData.DayStreakCounter = 1;
                    _appData.StartDayStreakDate = DateTime.Now.Date;
                    _currentDayStreakState = DayStreakState.lose_more_streak;
                    
                    DDebug.Log($"[{this}] Set streak to lose more days and reset ({_appData.DayStreakCounter}/{_appData.StartDayStreakDate}/{_currentDayStreakState})");
                }
            }
        }
        else
        {
            if(_appData.StartDayStreakDate == DateTime.MinValue)
            {
                _appData.DayStreakCounter = 1;
                _appData.StartDayStreakDate = DateTime.Now.Date;
                _currentDayStreakState = DayStreakState.first_open;
            }
            else
            {
                var hasStreakCounter = _appData.DayStreakCounter;
                var leftDaysAfterStartStreak = DateTime.Now.Date.Subtract(_appData.StartDayStreakDate.Date).Days;
                
                if(leftDaysAfterStartStreak - hasStreakCounter == 1)
                {
                    _appData.DayStreakCounter = 1;
                    _appData.StartDayStreakDate = DateTime.Now.Date;
                    _currentDayStreakState = DayStreakState.lose_one_streak;
                    
                    DDebug.Log($"[{this}] Set streak to lose one day after bad exit ({_appData.DayStreakCounter}/{_appData.StartDayStreakDate}/{_currentDayStreakState})");
                }
                else
                {
                    _currentDayStreakState = DayStreakState.not_first_session;
                }
            }
            
            DDebug.Log($"[{this}] This is not first session today ({_appData.DayStreakCounter}/{_appData.StartDayStreakDate}/{_currentDayStreakState})");
        }
    }

    private void OnUpdateValues(bool status)
    {
        _streakWeekReward = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.day_week_streak_reward);
    }

    public void UpdateStreakCounterTo(bool safeStreak)
    {
        if(_currentDayStreakState == DayStreakState.lose_one_streak)
        {
            if(safeStreak)
            {
                var hasStreakCounter = _appData.DayStreakCounter;
                
                
                if((hasStreakCounter + 1) % 7 == 0)
                {
                    _appData.DayStreakCounter += 2;
                    _currentDayStreakState = DayStreakState.finish_streak_one;
                    
                    AddReward();
                    
                    DDebug.Log($"[{this}] Set streak to finish streak but lose one day and set 1 ({_appData.DayStreakCounter}/{_appData.StartDayStreakDate}/{_currentDayStreakState})");
                }
                else if((hasStreakCounter + 2) % 7 == 0)
                {
                    _appData.DayStreakCounter += 2;
                    _currentDayStreakState = DayStreakState.finish_streak_more;
                    
                    AddReward();
                    
                    DDebug.Log($"[{this}] Set streak to finish streak but lose one day and set 2 ({_appData.DayStreakCounter}/{_appData.StartDayStreakDate}/{_currentDayStreakState})");
                }
                else
                {
                    _appData.DayStreakCounter += 2;
                    _currentDayStreakState = DayStreakState.increase_day;
                    
                    DDebug.Log($"[{this}] Set streak to increase ({_appData.DayStreakCounter}/{_appData.StartDayStreakDate}/{_currentDayStreakState})");
                }
            }
            else
            {
                _appData.DayStreakCounter = 1;
                _appData.StartDayStreakDate = DateTime.Now.Date;
                
                DDebug.Log($"[{this}] Set streak to lose streak ({_appData.DayStreakCounter}/{_appData.StartDayStreakDate}/{_currentDayStreakState})");
            }
        }
    }
    
    public void AddReward()
    {
        _shopContainer.AddCurrencyCount(CurrencyType.Crystals, _streakWeekReward, false);
        AnalyticsManager.HintGet(new BuyProductSink(),
                new BuyProductSource(GameConstants.Analytics.Params.GemsKey, GameConstants.Analytics.Params.StreakPlacementKey,
                    GameConstants.Analytics.Params.UnitKey, _streakWeekReward));
        
    }

    public int GetStreakNumber()
    {
        var hasStreak = _appData.DayStreakCounter % 7 == 0
            ? (_currentDayStreakState == DayStreakState.lose_one_streak 
                ? 0 
                : 7)
            : (_currentDayStreakState == DayStreakState.finish_streak_one
                ? 7
                : _appData.DayStreakCounter % 7);

        return hasStreak;
    }
}
