using System;
using Client.RemoteConfig;
using Severex.RemoteConfig;
using Severex.Tools.Extensions;
using UnityEngine;

public static class RewardsAfterShopLogic
{
    private static string DateKey = "last_watch_date_key";
    private static string CountKey = "count_today_key";
    private static string TypeKey = "last_type_key";
   



    
    
    public static DateTime LastWatchedTime
    {
        get => PlayerPrefsExtensions.GetDate(DateKey);
        set
        {
            PlayerPrefsExtensions.SetDate(DateKey, value);
            PlayerPrefs.Save();
        }
    }

    public static int CountRewardsForToday
    {
        get => PlayerPrefs.GetInt(CountKey,RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.count_shop_rewards));
        set
        {
            PlayerPrefs.SetInt(CountKey,value);
            PlayerPrefs.Save();
        }
    }
    
    public static bool LastTypeReward
    {
        get => PlayerPrefsExtensions.GetBool(TypeKey,true);
        set
        {
            PlayerPrefsExtensions.SetBool(TypeKey,value);
            PlayerPrefs.Save();
        }
    }

    public static bool IsCanShowReward()
    {
        if (LastWatchedTime.Date != DateTime.Now.Date)
        {
            CountRewardsForToday = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.count_shop_rewards);
        }

        if (LastWatchedTime == DateTime.MinValue) return true;
        if(CountRewardsForToday == 0) return false;
        var delta = (DateTime.Now - LastWatchedTime);
        return (int)delta.TotalSeconds >= 60 * 60;
    }

    public static void SetWatchReward()
    {
        LastWatchedTime = DateTime.Now;
        CountRewardsForToday--;
        LastTypeReward = !LastTypeReward;
    }
}
