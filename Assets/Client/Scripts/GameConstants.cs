using System;
using System.Collections.Generic;
using System.Linq;
using Client.Core;
using Newtonsoft.Json;
using TriviaSpin;
using UnityEngine;

namespace Client
{
    public class GameConstants
    {
        public static class GameColors
        {
            public static readonly Color32 TimerRegular = new Color32(45,51,105,255);
            public static readonly Color32 TimerWarning = new Color32(239,83,80,255);

            public static readonly Color32[] Leagues =
            {
                new Color32(76, 175, 80, 255),
                new Color32(139, 195, 74, 255),
                new Color32(197, 214, 31, 255),
                new Color32(255, 184, 0, 255),
                new Color32(251, 91, 41, 255),
                new Color32(233, 30, 99, 255),
                new Color32(156, 39, 176, 255),
                new Color32(103, 58, 183, 255),
                new Color32(63, 81, 181, 255)
            };



            public static readonly Color32 WinterColor = new Color32(121, 214, 220, 225);
            public static readonly Color32 SpringColor = new Color32(189, 225, 103, 225);
            public static readonly Color32 SummerColor = new Color32(255, 214, 107, 225);
            public static readonly Color32 AutumnColor = new Color32(246, 157, 107, 225);
        }

        public static Color32 GetMonthColor(DateTime date)
        {
            var month = date.Month;
            switch (month)
            {
                case 1: return GameColors.WinterColor;
                case 2: return GameColors.WinterColor;
                case 3: return GameColors.SpringColor;
                case 4: return GameColors.SpringColor;
                case 5: return GameColors.SpringColor;
                case 6: return GameColors.SummerColor;
                case 7: return GameColors.SummerColor;
                case 8: return GameColors.SummerColor;
                case 9: return GameColors.AutumnColor;
                case 10: return GameColors.AutumnColor;
                case 11: return GameColors.AutumnColor;
                case 12: return GameColors.WinterColor;
                default:return GameColors.WinterColor;
            }
        }
        
        public static class PlayerPrefsKeys
        {
            public const string PlayerLevelKey = "cpl";
            public const string PlayerName = "pln";
            public const string PlayerAvatarType = "plat";
            public const string PlayerAvatarFace = "plaf";
            public const string LastUnfocus = "luf";
            public const string PlayerTotalPoint = "ptp";
            public const string CategoryProgress = "cqp";
            public const string CategoryExpected = "cqpe";
            public const string CategoryExpectedUpdated = "cqpeu";
            public const string CrystalCurrencyPrefsKey = "ccp";
            public const string RateUsSubmittedPrefsKey = "rus";
            public const string TutorialCompletedPrefsKey = "tc";
            public const string LastGiftShowedPrefsKey = "lgs";
            public const string BattleGamesPrefsKey = "bg";
            public const string ForceCategoryShowed = "fcs_{0}";
            public const string InstallDateKey = "innstdk";
            public const string PrivacyPoliceAccepted = "ppa";
            public const string GDPRCompletedPrefsKey = "gdprck";
        }

        public static class TimerKey
        {
            public const string FastAnswer = "fast_answer_time";
        }

        public static class Lives
        {
            public const string CurrencyPrefsKey = "lcc";
            public const string LastRestoreTimePrefsKey = "llrt";
            public const string EndUnlimitedTimePrefsKey = "leut";
            public const string SkipInterstitialPrefsKey = "lsi";
            public const string AllLivesRestoreTimeKey = "alrt";
            public const string LifeRestoreTimeSaveKey = "lrts";
            public const string StartRestoreTimerKey = "srt";

            public const int RewardCount = 1;
        }

        public static class Coins
        {
            public const string CurrencyPrefsKey = "ccc";
            public const string LastRestoreTimePrefsKey = "lcrt";
            public const string EndUnlimitedTimePrefsKey = "ceut";
            public const string SkipInterstitialPrefsKey = "csi";
            public const string AllCoinsRestoreTimeKey = "acrt";
            public const string CoinRestoreTimeSaveKey = "crts";
            public const string StartRestoreTimerKey = "csrt";
            
            public const int RewardCount = 1;
        }
        
        public static class Products
        {
            // Lives
            public const string LivesSmallPackKey = "lives_small_pack";
            public const string LivesMediumPackKey = "lives_medium_pack";
            public const string LivesBigPackKey = "lives_big_pack";
            public const string LivesBigPackOfferKey = "lives_big_pack_offer";
            
            public const int LivesSmallPackCount = 3;
            public const int LivesMediumPackCount = 10;
            public const int LivesBigPackCount = 20;
            
            // Crystals
            public const string CristalsSmallPackKey = "cristal_small_pack";
            public const string CristalsMediumPackKey = "cristal_medium_pack";
            public const string CristalsBigPackKey = "cristal_big_pack";
            public const string CristalsBigPackOfferKey = "cristal_big_pack_offer";

            public const int CristalsSmallPackCount = 100;
            public const int CristalsMediumPackCount = 350;
            public const int CristalsBigPackCount = 600;
            
            // Coins
            public const string CoinsSmallPackKey = "coins_small_pack";
            public const string CoinsMediumPackKey = "coins_medium_pack";
            public const string CoinsBigPackKey = "coins_big_pack";
            public const string CoinsBigPackOfferKey = "coins_big_pack_offer";

            public const int CoinsSmallPackCount = 3;
            public const int CoinsMediumPackCount = 10;
            public const int CoinsBigPackCount = 20;
            
            
            // Other
            public const string RemoveAdsKey = "remove_ads";
            public const string RemoveAdsOfferKey = "remove_ads_offer";
            public const string SpecialOfferKey = "special_offer";
            public const string UnlimPackKey = "unlim_today";
            
            public const string StarterPackKey = "starter_pack";
            public const string ChampionPackKey = "champion_pack";
            public const string StarterKitKey = "starter_kit";
            public const string ChampionKitKey = "champion_kit";

            public const int CoinsStarterPackCount = 5;
            public const int CoinsChampionPackCount = 10;
            
            public const int LivesStarterPackCount = 5;
            public const int LivesChampionPackCount = 10;
            public const int LivesStarterKitCount = 6;
            public const int LivesChampionKitCount = 10;
            
            public const int CristalsStarterPackCount = 150;
            public const int CristalsChampionPackCount = 350;
            public const int CristalsStarterKitCount = 200;
            public const int CristalsChampionKitCount = 400;
            
            
            
            
            
            
            

            public static int GetCount(string productId)
            {
                switch (productId)
                {
                    case LivesSmallPackKey: return LivesSmallPackCount;
                    case LivesMediumPackKey: return LivesMediumPackCount;
                    case LivesBigPackOfferKey:
                    case LivesBigPackKey: return LivesBigPackCount;
                    case CristalsSmallPackKey: return CristalsSmallPackCount;
                    case CristalsMediumPackKey: return CristalsMediumPackCount;
                    case CristalsBigPackOfferKey:
                    case CristalsBigPackKey: return CristalsBigPackCount;
                    case CoinsSmallPackKey: return CoinsSmallPackCount;
                    case CoinsMediumPackKey: return CoinsMediumPackCount;
                    case CoinsBigPackOfferKey:
                    case CoinsBigPackKey: return CoinsBigPackCount;
                    default: return 0;
                }
            }
        }
        
        public static class PurchasePlacement
        {
            public const string NotEnoughLivesPopup = "not_enough_lives_popup";
            public const string NotEnoughCristalsPopup = "not_enough_cristals_popup";
            public const string NotEnoughCoinsPopup = "not_enough_coins_popup";
            public const string MainMenu = "main_menu";
            public const string Settings = "settings";
            public const string Shop = "shop";
            public const string SpecialOffer = "special_offer";
        }

        public static class AdsPlacement
        {
            public const string LevelStart = "level_start";
            public const string LevelDailyStart = "daily_level_start";
            public const string LevelEnd = "end_level";
            public const string DailyWinWindow = "daily_win_window";
            public const string DailyLevelEnd = "daily_end_level";
            public const string QuestionEnd = "end_question";
            public const string SettingsClose = "settings_close";
            public const string BackToMain = "main";
            public const string UseBooster = "booster";
            public const string LoseBattle = "fail_battle";
            public const string WinBattle = "win_battle";
            public const string ExitBattle = "main_battle";
            

            public const string GameScreenBoosterHalf = "game_screen_booster_half";
            public const string GameScreenBoosterVote = "game_screen_booster_vote";
            public const string CategoryScreenReRoll = "category_screen_reroll";
            public const string CategoryScreenPremium = "category_screen_premium";
            public const string CategoryScreenNoLives = "category_screen_no_lives";
            public const string EndQuestionScreenNoLives = "end_question_screen_no_lives";
            public const string MenuScreenNoLives = "menu_screen_no_lives";
            public const string FreeGems = "free_gems";
            public const string BonusGift = "bonus_gift_rewarded";
            public const string SpecialGift = "special_gift";
            public const string MenuScreenNoCoins = "battle_out_coins";
            public const string EndLevelWindow = "double_present";
            public const string GetRestoreDayStreak = "streak_miss";

            public const string GetMultiplyReward = "diamonds_x2";
        }

        public static class TutorialPlacement
        {
            public const string Main = "main";
            public const string Settings = "settings";
        }
        
        public static class SpecialOfferPlacement
        {
            public const string TutorialEnd = "end_tutor";
            public const string LevelEnd = "end_level";
        }

        public static class Analytics
        {
            public const string NotificationPermissionAcceptKey = "anpa";
            
            public static class Params
            {
                public const string MainScreenKey = "main_screen";
                public const string ContinueKey = "continue";
                public const string NextLevelKey = "next_level";
                public const string BuyKey = "buy";
                public const string AdsKey = "ads";
                public const string CloseKey = "close";
                public const string NoAdsKey = "no_ads";
                public const string GemsKey = "gems";
                public const string LivesKey = "lives";
                public const string HintKey = "hint";
                public const string UnitKey = "unit";
                public const string NoInternerKey = "no_internet";
                public const string NoLevelsKey = "no_levels";
                public const string ChooseKey = "choose";
                public const string RerollKey = "reroll";
                public const string SpecialKey = "special";
                public const string OfferKey = "offer";
                public const string PremiumCategoryKey = "premium_category";
                public const string PremiumErrorLoadingKey = "error_loading_premium_category";
                public const string LoseGameKey = "mistake";
                public const string ClassicKey = "classic";
                public const string EventKey = "event";
                public const string BattleKey = "battle";

                public const string LivesRewardPlacementKey = "live_rewarded";
                public const string GemsRewardPlacementKey = "diamonds_rewarded";
                public const string SpecialGiftPlacementKey = "special_gift";
                public const string SpecialGiftRewardPlacementKey = "special_gift_rewarded";
                public const string LevelCompletedPlacementKey = "level_completed";
                public const string FreeGemsRewardPlacementKey = "free_gems_rewarded";
                public const string BonusGiftPlacementKey = "bonus_gift_rewarded";
                public const string EndLevelPlacementKey = "end_level_x2_rewarded";
                public const string StreakPlacementKey = "streak";
                
                public const string VoteBoosterKey = "vote";
                public const string HalfBoosterKey = "half";

                public const string NullKey = "null";
                
                public const string NoConnectionGameKey = "no_connection_game";
                public const string NoConnectionResultsKey = "no_connection_results";
            }
        }
        
        public class Localization
        {
            public const string LanguageCurrentKey = "lang";
            public const string LanguageNameKey = "language_{0}";
        }

        public const string ServerPassPhrase = "ThWmZq4t7w!z%C*F";
        public const string LeagueNameKeyTemplate = "leaderboard_league_{0}";

        public const int QuestionsInLevelCount = 5;
        
        public const string DailyDateTimeFormat = "yyyy-MM-dd";

        public const string PrivacyUrl = "https://severex.io/privacy/";
        public const string TermsUrl = "https://severex.io/terms/";
        public const string GdprAcceptValueKey = "gdpr_accept_value";


        public const int EventGiftLevels = 5;
    }
    
    public enum MainTimerKeys
    {
        LifeRestore,
        LifeUnlimitedFinished,
        CoinRestore,
        CoinUnlimitedFinished
    }
    
   
    
    



[Serializable]
public class QuestionsCategoryCountInfo
{
    [JsonProperty("id")] public string CategoryId;
    [JsonProperty("count")] public int Count;
}



}