using System.Collections.Generic;
using System.Linq;
using Client;
using Client.Data;
using Client.RemoteConfig;
using Client.Tools;
using Newtonsoft.Json;
using Severex.RemoteConfig;
using Severex.Session;
using Severex.Store;
using Severex.Tools;
using SeverexLifeOpsModule;

namespace Severex.Analytics
{
	public static partial class AnalyticsManager
	{
		public static GameMode _gameMode;
		public static GameMode GameMode
		{
			get => _gameMode;
			set
			{
				DDebug.Log($"GameMode is changed to {value}");
				_gameMode = value;
			}
		}

		private static void InitializeClient()
		{
			_revenueThreshold = () => RemoteConfigManager<RemoteKey>.GetFloat(RemoteKey.revenue_threshold);

			// _revenueThresholdCurrentStep = () => GetCurrentStepForRevenueThresholdSteps(RemoteKey.revenue_threshold_steps);
			//
			// _revenueThresholdStepsDays = () => RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.revenue_threshold_steps_days);
			//
			// _completionNLevel = () => RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.completion_n_level);
			_cpeNAll = () => RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.cpe_n_all);
			_isAdsRewardShownActive = () => RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.ads_rewarded_start);
			_isAdsInterShownActive = () => RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.ads_interstitial_start);

			AdjustAnalyticsPlatform.SetTokens(AdjustTokens);
			
			_defaultParamsGetters.Add("count_stars", () => ShopContainer.Instance.GetCurrencyCount(CurrencyType.Star));
			_defaultParamsGetters.Add("count_gems", () => ShopContainer.Instance.GetCurrencyCount(CurrencyType.Crystals));
			_defaultParamsGetters.Add("count_lives", () => ShopContainer.Instance.GetCurrencyCount(CurrencyType.Life));
			_defaultParamsGetters.Add("level_user", () => AppData.PlayerLevel);
			_defaultParamsGetters.Add("mode", GetGameMode);
			_defaultParamsGetters.Add("language_local", () => AppData.CurrentLanguage.ToAnalyticString());
			_defaultParamsGetters.Add("language_level_classic", () => AppData.ClassicServerGroup);
			
			
			_adsAdditionalParams.Add("mode", GetGameMode);

			_isSendRestoreEvent = true;
		}

		private static string GetGameMode()
		{
			switch (GameMode)
			{
				case GameMode.Classic:
					return GameConstants.Analytics.Params.ClassicKey;
				case GameMode.Event:
					return GameConstants.Analytics.Params.EventKey;
				default:
					return GameConstants.Analytics.Params.NullKey;
			}
		}

		#region Tutorial
		
		public static void TutorialStart()
		{
			LogEvent("onboarding_tutorial_start");
		}
		
		public static void TutorialEnd()
		{
			LogEvent("onboarding_tutorial_end");
		}

		#endregion

		#region Gameplay

		public static void StartGame(string categoryID, bool typePremium, QuestionInfo[] questionList)
		{
			if (AppData.PlayerLevel == 0)
			{
				LogEvent("onboarding_game_1_start");
			}

			LogEvent("game_start", new Dictionary<string, object>
			{
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0},
				{"question_list", GetQuestionsKeys(questionList)},
			});
		}
		
		public static void StartGameEvent(QuestionInfo[] questionList)
		{
			LogEvent("game_start", new Dictionary<string, object>
			{
				{"category_id", "event"},
				{"type_premium", 0},
				{"question_list", GetQuestionsKeys(questionList)},
			});
		}

		public static void ContinueGame(string categoryID, bool typePremium, string questionId, int question,
			int timeLeft)
		{
			LogEvent("game_continue", new Dictionary<string, object>
			{
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0},
				{"question_id", questionId},
				{"question", question},
				{"time_left", timeLeft},
			});
		}
		
		public static void ContinueGameEvent(string questionId, int question,
			int timeLeft)
		{
			LogEvent("game_continue", new Dictionary<string, object>
			{
				{"category_id", "event"},
				{"type_premium", 0},
				{"question_id", questionId},
				{"question", question},
				{"time_left", timeLeft},
			});
		}

		public static void EndGame(string categoryID, bool typePremium, QuestionInfo[] questionList, int correctAnswers,
			bool present, string newCategory, int startsEarned)
		{
			LogEvent("game_win", new Dictionary<string, object>
			{
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0},
				{"question_list", GetQuestionsKeys(questionList)},
				{"correct_answers", correctAnswers},
				{"present", present ? 1 : 0},
				{"new_category", string.IsNullOrEmpty(newCategory) ? "0" : newCategory},
				{"starts_earned", startsEarned},
				{"level_user", AppData.PlayerLevel - 1},
			});


			var playerLevel = AppData.PlayerLevel;
			var gamesPlayed = AppData.GamePlayed;
			SendOnboardintGameEnd(playerLevel);
			// SendCompletionNLevel(playerLevel);
			SendCPEnAll(gamesPlayed);
		}
		
		public static void EndGameEvent(QuestionInfo[] questionList, int correctAnswers,
			bool present, int startsEarned)
		{
			LogEvent("game_win", new Dictionary<string, object>
			{
				{"category_id", "event"},
				{"type_premium", 0},
				{"question_list", GetQuestionsKeys(questionList)},
				{"correct_answers", correctAnswers},
				{"present", present ? 1 : 0},
				{"new_category", "0"},
				{"starts_earned", startsEarned},
				{"level_user", AppData.PlayerLevel},
			});
			
		}

		private static void SendOnboardintGameEnd(int playerLevel)
		{
			var parametres = new Dictionary<string, object>
			{
				{ "session_id", SessionManager.SessionID },
			};


			List<int> alwaysSendEventsLevel = new List<int>{2, 5, 10, 15, 20, 25};
			var conditionSendEventsLevel =
				RemoteConfigManager<RemoteKey>.GetClass<List<int>>(RemoteKey.onboarding_game_n_end);


			if (playerLevel == 1)
			{
				LogEvent("onboarding_game_1_end",parametres,true);
				return;
			}
			
			if (alwaysSendEventsLevel.Contains(playerLevel) || conditionSendEventsLevel.Contains(playerLevel))
			{

				string name = $"onboarding_game_{playerLevel}_end";
				LogEvent(name,parametres,
					_mainAnalyticsPlatforms | AnalyticPlatforms.Adjust,true);
			}
			
			
		}
		

		public static void StartQuestion(string categoryID, bool typePremium, string questionKey, int question)
		{
			LogEvent("game_start_question", new Dictionary<string, object>
			{
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0},
				{"question_id", questionKey},
				{"question", question},
			});
		}

		public static void EndQuestion(string categoryID, bool typePremium, string questionKey, int question,
			int timeLeft, bool isAnswered, string answer, bool isCorrect)
		{
			LogEvent("game_answer", new Dictionary<string, object>
			{
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0},
				{"question_id", questionKey},
				{"question", question},
				{"time_left", timeLeft},
				{"is_answered", isAnswered ? 1 : 0},
				{"answer", answer},
				{"is_correct", isCorrect ? 1 : 0},
			});
		}
		
		public static void EndLevelScreenShow(string categoryID, bool typePremium, QuestionInfo[] questionList, bool isReward, bool isX2Btn)
		{
			LogEvent("win_screen_show", new Dictionary<string, object>
			{
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0},
				{"question_list", GetQuestionsKeys(questionList)},
				{"level_user", AppData.PlayerLevel - 1},
				{"present", isReward? 1 : 0},
				{"get_x2", isX2Btn ? 1 : 0},
			});
		}
		
		public static void EndLevelScreenAction(string categoryID, bool typePremium, QuestionInfo[] questionList, string action, bool isReward, bool isX2Btn)
		{
			LogEvent("win_screen_action", new Dictionary<string, object>
			{
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0},
				{"question_list", GetQuestionsKeys(questionList)},
				{"action", action},
				{"level_user", AppData.PlayerLevel - 1},
				{"present", isReward? 1 : 0},
				{"get_x2", isX2Btn ? 1 : 0},
			});
		}

		public static void EndQuestionScreenShow(string categoryID, bool typePremium, string questionKey, int question,
			bool isCorrect,bool isLast)
		{
			LogEvent("fact_show", new Dictionary<string, object>
			{
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0},
				{"question_id", questionKey},
				{"question", question},
				{"isCorrect", isCorrect ? 1 : 0},
				{"level_user", isLast ? AppData.PlayerLevel - 1 : AppData.PlayerLevel},
			});
		}
		
		public static void EndQuestionScreenAction(string categoryID, bool typePremium, string questionKey,
			int question, bool isCorrect, string emotion, string action,bool isLast)
		{
			LogEvent("fact_action", new Dictionary<string, object>
			{
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0},
				{"question_id", questionKey},
				{"question", question},
				{"isCorrect", isCorrect ? 1 : 0},
				{"emotion", emotion},
				{"action", action},
				{"level_user", isLast ? AppData.PlayerLevel - 1 : AppData.PlayerLevel},
			});
		}

		private static string GetQuestionsKeys(QuestionInfo[] questionList)
		{
			if (questionList == null) return string.Empty;
			var questionsKeys = new string[questionList.Length];
			for (var i = 0; i < questionList.Length; i++)
			{
				questionsKeys[i] = questionList[i].Key;
			}

			return string.Join(",", questionsKeys);
		}
		
		
		

		#endregion

		#region Leaderboard

		public static void LeaderboardShow(string placement)
		{
			LogEvent("leaderboard_show",new Dictionary<string, object>
			{
				{"placement", placement},
			});
		}

		public static void LeaderboardAction(string action)
		{
			LogEvent("leaderboard_action", new Dictionary<string, object>
			{
				{"action", action},
			});
		}

		public static void SkillLevelsShow()
		{
			LogEvent("skill_levels_show");
		}

		#endregion

		#region Not Enough

		public static void OutOfLivesPopupShow()
		{
			LogEvent("out_of_lives_popup_show");
		}
		
		public static void OutOfLivesPopupAction(string action)
		{
			LogEvent("out_of_lives_popup_action", new Dictionary<string, object>
			{
				{"action", action},
			});
		}

		public static void OutOfGemsPopupShow()
		{
			LogEvent("out_of_gems_popup_show");
		}
		
		public static void OutOfGemsPopupAction(string action)
		{
			LogEvent("out_of_gems_popup_action", new Dictionary<string, object>
			{
				{"action", action},
			});
		}
		
		public static void OutOfCoinsPopupShow()
		{
			LogEvent("out_of_coins_popup_show");
		}
		
		public static void OutOfCoinsPopupAction(string action)
		{
			LogEvent("out_of_coins_popup_action", new Dictionary<string, object>
			{
				{"action", action},
			});
		}

		#endregion

		#region Rate Us

		public static void RateUsShow()
		{
			LogEvent("rate_us_show");
		}
		
		public static void RateUsAction(string action)
		{
			LogEvent("rate_us_action", new Dictionary<string, object>
			{
				{"action", action},
			});
		}

		#endregion

		#region Other

		
		

		public static void DifficultWindowShow()
		{
			LogEvent("difficult_lvl_popup_show");
		}
		public static void UnlimWindowShow()
		{
			LogEvent("unlimited_lives_popup_show");
		}
		
		public static void UnlimStarted(int time)
		{
			LogEvent("infinite_lives_start",new Dictionary<string, object>
			{
				{"time_minutes", time},
			});
		}
		
		
		public static void MoreAppsAction(string placement)
		{
			LogEvent("more_apps_action",new Dictionary<string, object>
			{
				{"placement", placement},
			});
		}
		
		
		public static void CategoryPopupShow()
		{
			LogEvent("category_popup_show");
		}
		
		public static void SpecialGiftPopupShow()
		{
			LogEvent("special_gift_popup_show");
		}
		
		public static void FreeGemsPopupShow()
		{
			LogEvent("free_gems_popup_show");
		}
		
		public static void SpecialOfferPopupShow()
		{
			LogEvent("special_offer_popup_show");
		}
		
		
		
		public static void CategoryPopupAction(string action, string categoryID, bool typePremium)
		{
			LogEvent("category_popup_action", new Dictionary<string, object>
			{
				{"action", action},
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0}
			});
		}

		public static void SpecialGiftAction(string action)
		{
			LogEvent("special_gift_popup_action", new Dictionary<string, object>
			{
				{"action", action}
			});
		}
		public static void SpecialOfferAction(string action,string placement)
		{
			LogEvent("special_offer_popup_action", new Dictionary<string, object>
			{
				{"action", action},
				{"placement", placement},
			});
		}
		
		
		
		
		
		public static void FreeGemsAction(string action)
		{
			LogEvent("free_gems_popup_action", new Dictionary<string, object>
			{
				{"action", action}
			});
		}
		
		public static void SettingsScreenShow(string categoryID, bool typePremium, string questionKey, int question, int timeLeft)
		{
			LogEvent("settings_screen", new Dictionary<string, object>
			{
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0},
				{"question_id", questionKey},
				{"question", question},
				{"time_left", timeLeft},
			});
		}
		
		public static void MainScreenShow(string categoryID, bool typePremium, string questionKey, int question, int timeLeft)
		{
			LogEvent("main_screen", new Dictionary<string, object>
			{
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0},
				{"question_id", questionKey},
				{"question", question},
				{"time_left", timeLeft},
			});
		}
		
		public static void UsernameEdit(string oldName, string newName)
		{
			LogEvent("username_edit", new Dictionary<string, object>
			{
				{"old_name", oldName},
				{"new_name", newName},
			});
		}
		
		public static void ShopScreenShow(string placement)
		{
			LogEvent("shop_show", new Dictionary<string, object>
			{
				{"placement", placement},
			});
		}
		
		public static void ShopScreenAction(string placement, string action, int amount)
		{
			LogEvent("shop_action", new Dictionary<string, object>
			{
				{"placement", placement},
				{"action", action},
				{"amount", amount},
			});
		}
		
		public static void NoConnectionShow(string reason)
		{
			LogEvent("no_connection_show", new Dictionary<string, object>
			{
				{"type", reason},
			});
		}
		
		public static void NotificationOpen(string key, string notificationTime)
		{
			LogEvent("push_open", new Dictionary<string, object>
			{
				{"key", key},
				{"notification_time", notificationTime},
			});
		}
		
		public static void AvatarEdit(string oldAvatar, string newAvatar)
		{
			LogEvent("avatar_edit", new Dictionary<string, object>
			{
				{"old_avatar", oldAvatar},
				{"new_avatar", newAvatar},
			});
		}
		
		public static void ABTestIgnor(string placement)
		{
			LogEvent("ab_test_ignore", new Dictionary<string, object>
			{
				{"placement", placement},
			});
		}
		
		

		#endregion

		#region Game Economy

		public static void HintSpend(string categoryID, bool typePremium, string questionKey, int question,
			int timeLeft, BuyProductSink sink, BuyProductSource source)
		{
			LogEvent("ss_hint_spend", new Dictionary<string, object>
			{
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0},
				{"question_id", questionKey},
				{"question", question == -1 ? "null" : question},
				{"time_left", timeLeft == -1 ? "null" : timeLeft},
				{"sink", JsonConvert.SerializeObject(sink)},
				{"source", JsonConvert.SerializeObject(source)},
			});
		}
		
		public static void HintGet(BuyProductSink sink, BuyProductSource source)
		{
			LogEvent("ss_hint_get", new Dictionary<string, object>
			{
				{"sink", JsonConvert.SerializeObject(sink)},
				{"source", JsonConvert.SerializeObject(source)},
			});
		}
		
		public static void RestoreLife(BuyProductSink sink, BuyProductSource source)
		{
			LogEvent("ss_life_time", new Dictionary<string, object>
			{
				{"sink", JsonConvert.SerializeObject(sink)},
				{"source", JsonConvert.SerializeObject(source)},
			});
		}
		public static void RestoreCoin(BuyProductSink sink, BuyProductSource source)
		{
			LogEvent("ss_coin_time", new Dictionary<string, object>
			{
				{"sink", JsonConvert.SerializeObject(sink)},
				{"source", JsonConvert.SerializeObject(source)},
			});
		}

		#endregion

		#region Battle
		
		public static void StartBattleGame(QuestionInfo[] questionList)
		{
			LogEvent("game_start", new Dictionary<string, object>
			{
				{"category_id", string.Empty},
				{"type_premium", string.Empty},
				{"question_list", GetQuestionsKeys(questionList)},
			});
		}
		
		public static void EndQuestionBattle(string categoryID, bool typePremium, string questionKey, int question,
			int timeLeft, bool isAnswered, string answer, bool isCorrect, int fastRivals, int correctRivals)
		{
			LogEvent("game_answer", new Dictionary<string, object>
			{
				{"category_id", categoryID},
				{"type_premium", typePremium ? 1 : 0},
				{"question_id", questionKey},
				{"question", question},
				{"time_left", timeLeft},
				{"is_answered", isAnswered ? 1 : 0},
				{"answer", answer},
				{"is_correct", isCorrect ? 1 : 0},
				{"fast_rivals", fastRivals},
				{"correct_rivals", correctRivals},
			});
		}
		
		public static void WinGameBattle(BattleQuestionInfo[] questionList, int correctAnswers, int startsEarned, int finalPlace)
		{
			LogEvent("game_win", new Dictionary<string, object>
			{
				{"category_id", GameConstants.Analytics.Params.NullKey},
				{"type_premium", GameConstants.Analytics.Params.NullKey},
				{"question_list", GetQuestionsKeys(questionList)},
				{"correct_answers", correctAnswers},
				{"present", GameConstants.Analytics.Params.NullKey},
				{"new_category", GameConstants.Analytics.Params.NullKey},
				{"starts_earned", startsEarned},
				{"final_place", finalPlace}
			});


			/*var playerLevel = AppData.PlayerLevel;
			SendOnboardintGameEnd(playerLevel);
			SendCompletionNLevel(playerLevel);
			SendCPEnAll(playerLevel);*/
		}
		
		
		public static void GameHintSpend(string category_id,bool type_premium,string questionKey,int question,int time_left,string type_hint)
		{
			LogEvent("game_hint_spend", new Dictionary<string, object>
			{
				{"category_id", category_id},
				{"type_premium", type_premium ? 1 : 0},
				{"question_id", questionKey},
				{"question", question},
				{"time_left", time_left},
				{"type_hint", type_hint},
			});

		}
		
		public static void FailGameBattle(BattleQuestionInfo[] questionList, int correctAnswers, int totalAnswers)
		{
			LogEvent("game_fail", new Dictionary<string, object>
			{
				{"question_list", GetQuestionsKeys(questionList)},
				{"correct_answers", correctAnswers},
				{"total_answers", totalAnswers}
			});
		}
		
		public static void ExitBattleShow()
		{
			LogEvent("exit_battle_popup_show");
		}
		
		public static void ExitBattleAction(string action, int leftTime)
		{
			LogEvent("exit_battle_popup_action", new Dictionary<string, object>
			{
				{"action", action},
				{"time_left", leftTime}
			});
		}
		
		public static void PlayBattleShow()
		{
			LogEvent("play_online_popup_show");
		}
		public static void BonusGiftShow()
		{
			LogEvent("bonus_gift_popup_show");
		}
		
		public static void BonusGiftAction(string action)
		{
			LogEvent("bonus_gift_popup_action", new Dictionary<string, object>
			{
				{"action", action},
			});
		}

		public static void PlayBattleAction(string action)
		{
			LogEvent("play_online_popup_action", new Dictionary<string, object>
			{
				{"action", action},
			});
		}

		public static void InterruptBattleShow(string reason,string title)
		{
			
			LogEvent("interrupt_battle_show", new Dictionary<string, object>
			{
				{"reason", reason},
				{"title", title},
			});
		}

		

		#endregion

		#region Localization

		public static void ChangeLanguage(string oldLang, string newLang)
		{
			LogEvent("language_update", new Dictionary<string, object>
			{
				{ "old", oldLang },
				{ "new", newLang },
			});
		}

		#endregion
		
		
	
		
		
		
		#region Streak

		public static void IncreaseStreakDayShow(int streakDay)
		{
			LogEvent("streak_popup_show", new Dictionary<string, object>
			{
				{"streak", streakDay},
			});
		}
		
		public static void LoseStreakDayShow()
		{
			LogEvent("streak_miss_popup_show");
		}
		
		public static void LoseStreakDayAction(string action, int streakDay)
		{
			LogEvent("streak_miss_popup_action", new Dictionary<string, object>
			{
				{"action", action},
				{"streak", streakDay},
			});
		}
		
		#endregion
		
		
		
		
		
	}
}