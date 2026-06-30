using System;
using System.Collections.Generic;
using System.Linq;
using Client.Core;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Tools;
using UnityEngine;

namespace Client.RemoteConfig
{
    public enum RemoteKey
    {
        ads_on_banners,
        inter_start,
        inter_delay,
        ad_inter_placements_off,
        revenue_threshold_steps,
        stars_for_correct_answer,
        stars_for_incorrect_answer,
        stars_for_correct_answer_quiz,
        stars_for_incorrect_answer_quiz,
        fast_aswer_bonus,
        fast_aswer_bonus_time,
        new_category_bonus,
        question_time,
        continue_interval,
        boosters_cost_new,
        re_roll_price,
        premium_category_price,
        crystals_count,
        lifes_count,
        lifes_restore_time,
        not_enough_crystal_reward_count,
        rate_us_counts,
        ab_test_name,
        ab_test_group,
        revenue_threshold,
        revenue_threshold_steps_days,
        completion_n_level,
        cpe_n_all,
        vibration,
        music,
        sounds,
        tutorial,
        reward_inter_delay,
        special_offer_enable,
        special_offer_enable_after_tutor,
        special_offer_levels,
        special_offer_lives_count,
        special_offer_crystals_count,
        free_gems_enable,
        free_gems_count,
        special_gift_enable,
        special_gift_reward_min,
        special_gift_reward_max,
        game_rewards,
        game_count_last_reward,
        one_event_in_session_enabled,
        one_event_simultaneously_enabled,
        review_shop_enabled,
        more_game_android_url,
        more_game_ios_url,
        more_game_menu_enabled,
        in_app_messaging_enabled,
        daily_quiz_enable,
        try_daily_popup_enabled,
        try_daily_challenge_popup_enabled,
        halloween_enabled,
        diff_answer_level_enabled,
        diff_answer_every_level_count,
        date_unlim_started,
        unlim_time_add,
        classic_server_groups,
        quiz_server_groups,
        event_server_groups,
        inter_delay_special,
        days_of_special_inter_delay,
        winscreen_inter,
        last_fact_screen_inter,
        settings_inter,
        no_lives_inter,
        time_reward_inter_delay,
        new_popup_no_lives,
        count_shop_rewards,
        bonus_gift_gems_count,
        bonus_gift_lives_count,
        bonus_gift_enabled,
        ads_interstitial_start,
        ads_rewarded_start,
        daily_challenge_enable,
        fact_new,
        day_week_streak_reward,
        strike_on,
        math_category_use,
        onboarding_game_n_end,
        cmp_tcf_days,
        leaderboard_leagues_points_new,
        christmas_on,
        
        event_level_need,
        event_supported_languages,
    }

    public class RemoteInfo
    {
        public static readonly Dictionary<RemoteKey, RemoteConfigValue> _defaults =
            new Dictionary<RemoteKey, RemoteConfigValue>()
            {
                {
                    RemoteKey.ads_on_banners,
                    new RemoteConfigValue(1, "ads_on_banners", value => RemoteValueValidators.IsRange(value, 0, 1))
                },
                {
                    RemoteKey.inter_start,
                    new RemoteConfigValue(2, "inter_start",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.inter_delay,
                    new RemoteConfigValue(60, "inter_delay",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                
                {
                    RemoteKey.days_of_special_inter_delay,
                    new RemoteConfigValue(0, "days_of_special_inter_delay",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.inter_delay_special,
                    new RemoteConfigValue(30, "inter_delay_special",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.ad_inter_placements_off,
                    new RemoteConfigValue(string.Empty, "ad_inter_placements_off",
                        value => RemoteValueValidators.IsSplitedBy(value, ','))
                },
                { RemoteKey.revenue_threshold_steps, new RemoteConfigValue("0", "revenue_threshold_steps") },
                {
                    RemoteKey.stars_for_correct_answer,
                    new RemoteConfigValue(5, "stars_for_correct_answer",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.stars_for_incorrect_answer,
                    new RemoteConfigValue(1, "stars_for_incorrect_answer",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.bonus_gift_gems_count,
                    new RemoteConfigValue(20, "bonus_gift_gems_count",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 1))
                },
                {
                    RemoteKey.bonus_gift_lives_count,
                    new RemoteConfigValue(7, "bonus_gift_lives_count",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 1))
                },
                {
                    RemoteKey.stars_for_correct_answer_quiz,
                    new RemoteConfigValue(10, "stars_for_correct_answer_quiz",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.stars_for_incorrect_answer_quiz,
                    new RemoteConfigValue(1, "stars_for_incorrect_answer_quiz",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.count_shop_rewards,
                    new RemoteConfigValue(5, "count_shop_rewards",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.fast_aswer_bonus,
                    new RemoteConfigValue(5, "fast_aswer_bonus",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.fast_aswer_bonus_time,
                    new RemoteConfigValue(5, "fast_aswer_bonus_time",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.new_category_bonus,
                    new RemoteConfigValue(2, "new_category_bonus",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.question_time,
                    new RemoteConfigValue(30, "question_time", value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.leaderboard_leagues_points_new, new RemoteConfigValue(
                        "1000,2000,3000,4000,5000,6000,7000,8000,9000", "leaderboard_leagues_points_new",
                        value => RemoteValueValidators.IsSplitedBy(value,','))
                },{
                    RemoteKey.onboarding_game_n_end, new RemoteConfigValue(
                        "[]", "onboarding_game_n_end",
                        RemoteValueValidators.IsValidJson<List<int>>)
                },
                {
                    RemoteKey.continue_interval,
                    new RemoteConfigValue(5f, "continue_interval",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.boosters_cost_new,
                    new RemoteConfigValue("20,10,21,20", "boosters_cost_new",
                        value => RemoteValueValidators.IsSplitedBy(value, ','))
                },
                {
                    RemoteKey.game_rewards,
                    new RemoteConfigValue(
                        "[[{\"CurrencyType\":0,\"MinValue\":3,\"MaxValue\":5}],[{\"CurrencyType\":2,\"MinValue\":30,\"MaxValue\":50}],[{\"CurrencyType\":0,\"MinValue\":1,\"MaxValue\":3},{\"CurrencyType\":2,\"MinValue\":10,\"MaxValue\":30}]]",
                        "game_rewards",
                        RemoteValueValidators.IsValidJson<List<Reward.RandomRules[]>>)
                },
                {
                    RemoteKey.re_roll_price,
                    new RemoteConfigValue(30, "re_roll_price", value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.premium_category_price,
                    new RemoteConfigValue(20, "premium_category_price",
                        value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.crystals_count,
                    new RemoteConfigValue(50, "crystals_count", value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.lifes_count,
                    new RemoteConfigValue(5, "lifes_count", value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.unlim_time_add,
                    new RemoteConfigValue(24, "unlim_time_add", value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.lifes_restore_time,
                    new RemoteConfigValue(120, "lifes_restore_time",
                        value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.not_enough_crystal_reward_count,
                    new RemoteConfigValue(10, "not_enough_crystal_reward_count",
                        value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.rate_us_counts,
                    new RemoteConfigValue("10,30,50,70,100", "rate_us_counts",
                        value => RemoteValueValidators.IsSplitedBy(value, ','))
                },
                { RemoteKey.ab_test_name, new RemoteConfigValue(string.Empty, "ab_test_name") },
                { RemoteKey.ab_test_group, new RemoteConfigValue(string.Empty, "ab_test_group") },
                {
                    RemoteKey.revenue_threshold,
                    new RemoteConfigValue(0.004f, "revenue_threshold",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0f))
                },
                {
                    RemoteKey.revenue_threshold_steps_days,
                    new RemoteConfigValue(14, "revenue_threshold_steps_days",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.completion_n_level,
                    new RemoteConfigValue(5, "completion_n_level",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.cpe_n_all,
                    new RemoteConfigValue(30, "cpe_n_all",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.vibration,
                    new RemoteConfigValue(1, "vibration", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.music,
                    new RemoteConfigValue(1, "music", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.sounds,
                    new RemoteConfigValue(1, "sounds", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.tutorial,
                    new RemoteConfigValue(1, "tutorial", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                { RemoteKey.reward_inter_delay, new RemoteConfigValue(1, "reward_inter_delay") },
                {
                    RemoteKey.special_offer_enable,
                    new RemoteConfigValue(0, "special_offer_enable",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.special_offer_enable_after_tutor,
                    new RemoteConfigValue(0, "special_offer_enable_after_tutor",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },{
                    RemoteKey.date_unlim_started,
                    new RemoteConfigValue(string.Empty, "date_unlim_started",couldBeEmptyString:true)
                },
                {
                    RemoteKey.day_week_streak_reward,
                    new RemoteConfigValue(100, "day_week_streak_reward",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.strike_on,
                    new RemoteConfigValue(0, "strike_on",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.daily_challenge_enable,
                    new RemoteConfigValue(0, "daily_challenge_enable",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.special_offer_levels,
                    new RemoteConfigValue(string.Empty, "special_offer_levels",
                        value => RemoteValueValidators.IsSplitedBy(value, ','))
                },
                {
                    RemoteKey.special_offer_lives_count,
                    new RemoteConfigValue(10, "special_offer_lives_count",
                        value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.special_offer_crystals_count,
                    new RemoteConfigValue(100, "special_offer_crystals_count",
                        value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.free_gems_enable,
                    new RemoteConfigValue(1, "free_gems_enable",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.bonus_gift_enabled,
                    new RemoteConfigValue(1, "bonus_gift_enabled",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.fact_new,
                    new RemoteConfigValue(0, "fact_new",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.ads_rewarded_start,
                    new RemoteConfigValue(1, "ads_rewarded_start",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.ads_interstitial_start,
                    new RemoteConfigValue(1, "ads_interstitial_start",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.free_gems_count,
                    new RemoteConfigValue(30, "free_gems_count", value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.special_gift_enable,
                    new RemoteConfigValue(1, "special_gift_enable",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.special_gift_reward_min,
                    new RemoteConfigValue(5, "special_gift_reward_min",
                        value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.game_count_last_reward,
                    new RemoteConfigValue(3, "game_count_last_reward",
                        value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.special_gift_reward_max,
                    new RemoteConfigValue(10, "special_gift_reward_max",
                        value => RemoteValueValidators.IsGreaterThen(value, 0))
                },
                {
                    RemoteKey.one_event_in_session_enabled,
                    new RemoteConfigValue(1, "one_event_in_session_enabled", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.one_event_simultaneously_enabled,
                    new RemoteConfigValue(1, "one_event_simultaneously_enabled", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.review_shop_enabled,
                    new RemoteConfigValue(0, "review_shop_enabled", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.more_game_menu_enabled,
                    new RemoteConfigValue(1, "more_game_menu_enabled", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.in_app_messaging_enabled,
                    new RemoteConfigValue(1, "in_app_messaging_enabled", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.winscreen_inter,
                    new RemoteConfigValue(1, "winscreen_inter", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.last_fact_screen_inter,
                    new RemoteConfigValue(1, "last_fact_screen_inter", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.settings_inter,
                    new RemoteConfigValue(0, "settings_inter", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.no_lives_inter,
                    new RemoteConfigValue(1, "no_lives_inter", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.time_reward_inter_delay,
                    new RemoteConfigValue(0, "time_reward_inter_delay", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.halloween_enabled,
                    new RemoteConfigValue(0, "halloween_enabled", value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.new_popup_no_lives,
                    new RemoteConfigValue(0, "new_popup_no_lives",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.daily_quiz_enable,
                    new RemoteConfigValue(0, "daily_quiz_enable",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.diff_answer_level_enabled,
                    new RemoteConfigValue(2, "diff_answer_level_enabled",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },{
                    RemoteKey.classic_server_groups,
                   // new RemoteConfigCashedValue<RemoteKey>("{\"10\":\"s_new\",\"14\":\"fr\",\"28\":\"pt\",\"34\":\"es\",\"37\":\"tr\",\"6\":\"zh\",\"30\":\"ru\"}", "classic_server_groups", 
                    //new RemoteConfigCashedValue<RemoteKey>("{\"10\":\"s_new\",\"14\":\"fr\",\"28\":\"pt\",\"34\":\"es\",\"37\":\"tr\",\"6\":\"zh\",\"30\":\"ru\",\"42\":\"hi\",\"36\":\"th\"}", "classic_server_groups",
                    new RemoteConfigValue("{\"10\":\"s_new\",\"14\":\"fr\",\"28\":\"pt\",\"34\":\"es\",\"37\":\"tr\",\"6\":\"zh\",\"30\":\"ru\",\"42\":\"hi\",\"100\":\"ms\"}", "classic_server_groups",

                        RemoteValueValidators.IsValidJson<Dictionary<SystemLanguage, string>>)
                    
                     //ms - малазийский - нет циферки, такого языка нет в Юнити
                     // hi - хинди
                     // th - тайский
                },
                {
                    RemoteKey.quiz_server_groups,
                    new RemoteConfigValue("{\"10\":\"s\"}", "quiz_server_groups",
                        RemoteValueValidators.IsValidJson<Dictionary<SystemLanguage, string>>)
                },
                {
                    RemoteKey.event_server_groups,
                    new RemoteConfigValue("{\"10\":\"s\",\"14\":\"fr\",\"34\":\"es\",\"30\":\"ru\"}", "event_server_groups",
                        RemoteValueValidators.IsValidJson<Dictionary<SystemLanguage, string>>)
                },
                {
                    RemoteKey.diff_answer_every_level_count,
                    new RemoteConfigValue(2, "diff_answer_every_level_count",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.try_daily_popup_enabled,
                    new RemoteConfigValue(0, "try_daily_popup_enabled",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.try_daily_challenge_popup_enabled,
                    new RemoteConfigValue(0, "try_daily_challenge_popup_enabled",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                }, 
                {
                    RemoteKey.math_category_use,
                    new RemoteConfigValue(0, "math_category_use",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.christmas_on,
                    new RemoteConfigValue(0, "christmas_on",
                        value => RemoteValueValidators.IsGreaterOrEqualThen(value, 0))
                },
                {
                    RemoteKey.more_game_android_url,
                    new RemoteConfigValue("https://ftp0.europosit.com/cross-promotion/Puzzles_Android/page37239514.html", "more_game_android_url")
                },
                {
                    RemoteKey.more_game_ios_url,
                    new RemoteConfigValue("https://ftp0.europosit.com/cross-promotion/Puzzles_iOS/page39022213.html", "more_game_ios_url")
                },
                { RemoteKey.cmp_tcf_days , new RemoteConfigValue(-1, "cmp_tcf_days") },
                { RemoteKey.event_level_need , new RemoteConfigValue(5, "event_level_need") },
                { RemoteKey.event_supported_languages , new RemoteConfigValue("en, es, ru, fr", "event_supported_languages")},

            };

        public static void CheckAb(bool isFetched)
        {
#if !NO_FIREBASE
            if (!isFetched) return;

            var remoteTest = RemoteConfigManager<RemoteKey>.GetString(RemoteKey.ab_test_name);
            var localTest = RemoteConfigManager<RemoteKey>.GetLocalString(RemoteKey.ab_test_name);
            var remoteGroup = RemoteConfigManager<RemoteKey>.GetString(RemoteKey.ab_test_group);
            var localGroup = RemoteConfigManager<RemoteKey>.GetLocalString(RemoteKey.ab_test_group);
            DDebug.Log(
                $"[CheckAb] remoteTest={remoteTest}!=localTest={localTest} && remoteGroup={remoteGroup}!=localGroup={localGroup} && !HasLocalKey(RemoteKey.ab_test_name)={!RemoteConfigManager<RemoteKey>.HasLocalKey(RemoteKey.ab_test_name)} && !HasLocalKey(RemoteKey.ab_group_name)={!RemoteConfigManager<RemoteKey>.HasLocalKey(RemoteKey.ab_test_group)} all={!string.IsNullOrEmpty(remoteTest) && !string.IsNullOrEmpty(remoteGroup) && (remoteTest != localTest || remoteGroup != localGroup || !RemoteConfigManager<RemoteKey>.HasLocalKey(RemoteKey.ab_test_name) || !RemoteConfigManager<RemoteKey>.HasLocalKey(RemoteKey.ab_test_group))}");
            if (!string.IsNullOrEmpty(remoteTest) && !string.IsNullOrEmpty(remoteGroup) && (remoteTest != localTest ||
                    remoteGroup != localGroup || !RemoteConfigManager<RemoteKey>.HasLocalKey(RemoteKey.ab_test_name) ||
                    !RemoteConfigManager<RemoteKey>.HasLocalKey(RemoteKey.ab_test_group)))
            {
                RemoteConfigManager<RemoteKey>.SetLocalString(RemoteKey.ab_test_name, remoteTest);
                RemoteConfigManager<RemoteKey>.SetLocalString(RemoteKey.ab_test_group, remoteGroup);

                Firebase.Analytics.FirebaseAnalytics.SetUserProperty("ab_test_name", remoteTest);
                Firebase.Analytics.FirebaseAnalytics.SetUserProperty("ab_group_name", remoteGroup);

                AnalyticsManager.SendABTest(remoteTest, remoteGroup);
                
                PlayerPrefs.Save();
            }
#endif
        }

        public static bool IsTimeForRateDialog()
        {
            if (AppData.RateUsSubmitted)
            {
                DDebug.Log("IsTimeForRateDialog: User tapped 'yes'");
                return false; //user tapped 'yes'
            }

            var remoteValue = RemoteConfigManager<RemoteKey>.GetString(RemoteKey.rate_us_counts);
            if (string.IsNullOrEmpty(remoteValue)) return false;

            try
            {
                var levels = remoteValue
                    .Split(',')
                    .Where(value => int.TryParse(value, out int ignore))
                    .Select(int.Parse)
                    .ToArray();

                var playerLevel = AppData.PlayerLevel;
                DDebug.Log("[RateUs] " + playerLevel + " / " + remoteValue);

                if (!levels.Contains(playerLevel))
                {
                    DDebug.Log("IsTimeForRateDialog: No this level: " + playerLevel);
                    return false; //no this count
                }
            }
            catch
            {
                return false; //something wrong happened during parsing
            }

            return true;
        }
    }
}