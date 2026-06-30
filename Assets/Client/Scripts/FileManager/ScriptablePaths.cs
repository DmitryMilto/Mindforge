using System.Collections.Generic;
using System.IO;
using Client.RemoteConfig;
using Severex.DataManager;
using Severex.Localizations;
using Severex.RemoteConfig;
using UnityEngine;

namespace Client.FileManager
{
	[CreateAssetMenu(menuName = "Severex/ScriptablePaths", fileName = "ScriptablePaths")]
	public class ScriptablePaths : ScriptableObject, IScriptablePaths
	{
		public string MainFolder => "LocalContainer";
		public string SavesSubfolder => "Saves";
		public string LockitGoogleUrl => "https://script.google.com/macros/s/AKfycbyuKV3Nl-FJSLtP3V_JNgl_PBuxArBtG69FyiaBSBlMITWPPJjeo3gNyE7y65p6I_Fy/exec";

		[Header("Local Paths:")] 
		[SerializeField] private string _serversFileName = "ser.dat";
		[SerializeField] private string _progressSavePath = "p";
		[SerializeField] private string _progressSaveFilename = "p.dat";
		[SerializeField] private string _progressDailySavePath = "dp";
		[SerializeField] private string _progressDailySaveFilename = "dp.dat";
		[SerializeField] private string _categoriesPath = "c";
		[SerializeField] private string _dailyPath = "d";
		[SerializeField] private string _categoriesGroupsPath = "g";
		[SerializeField] private string _categorieFilename = "c.dat";
		[SerializeField] private string _categoryPreviewFilenameTemplate = "t_{0}.dat";
		[SerializeField] private string _categoryPreviewBigFilenameTemplate = "tb_{0}.dat";
		[SerializeField] private string _questionPreviewFilenameTemplate = "q_{0}.dat";
		[SerializeField] private string _leaderboardFilename = "l.dat";
		[SerializeField] private string _questionsFilenameTemplate = "qs_{0}.dat";
		[SerializeField] private string _progressEventSavePath = "ep";
		[SerializeField] private string _progressEventSaveFilename = "ep.dat";
		[SerializeField] private string _eventLevelsPath = "l_e";

		public string ServersFileName => _serversFileName;
		public string ProgressSaveFilename => _progressSaveFilename;
		public string ProgressSavePath => _progressSavePath;
		public string ProgressDailySaveFilename => _progressDailySaveFilename;
		public string ProgressDailySavePath => _progressDailySavePath;
		
		public string DailyPath => _dailyPath;
		public string CategoriesPath => _categoriesPath;
		public string CategoriesGroupsPath => _categoriesGroupsPath;
		public string CategoriesFilename => _categorieFilename;
		public string CategoryPreviewFilenameTemplate => _categoryPreviewFilenameTemplate;
		public string CategoryPreviewBigFilenameTemplate => _categoryPreviewBigFilenameTemplate;
		public string QuestionPreviewFilenameTemplate => _questionPreviewFilenameTemplate;
		public string LeaderboardFilename => _leaderboardFilename;
		public string QuestionsFilenameTemplate => _questionsFilenameTemplate;
		
		public string ProgressEventSaveFilename => _progressEventSaveFilename;
		public string ProgressEventSavePath => _progressEventSavePath;
		public string EventLevelPath => _eventLevelsPath;

		[Header("Server Paths:")] 
		[SerializeField] private List<string> _serverDefaultUrls = new List<string> {"https://trivia.word-puzzles.com"};
		[SerializeField] private string _serverDefaultApi = "db";
		[SerializeField] private string _serverTestApi = "db_test";
		[SerializeField] private string _serversPath = "servers";
		[SerializeField] private string _metaSuburl = "meta";
		[SerializeField] private string _serverCategoryNames = "get-category-names";
		[SerializeField] private string _serverCategoryPath = "categorygroup";
		[SerializeField] private string _serverDailyPath = "dailygroup";
		[SerializeField] private string _serverDailyImagePath = "dailygroup-file";
		[SerializeField] private string _serverCategoryPreviewTemplatePath = "categorie{0}.categories.{1}.icon.file";
		[SerializeField] private string _serverCategoryPreviewBigTemplatePath = "categorie{0}.categories.{1}.bigIcon.file";
		[SerializeField] private string _serverLevelPathTemplate = "{0}/{1}?start={2}&limit={3}";
		[SerializeField] private string _serverQuestionPreviewPathTemplate = "questions.questions.{0}.img.file";
		[SerializeField] private string _serverBattleQuestionsTemplate = "?count={0}&withPriority={1}&start={2}&end={3}";
		[SerializeField] private string _serverBattleTemplate = "battle-quiz";
		[SerializeField] private string _serverQuestionsCategoriesTemplate = "levels-in-categories";
		[SerializeField] private string _serverClassicLevelTemplateLastIndex = "last-category-index";
		[SerializeField] private string _serverEventPath = "event";
		[SerializeField] private string _serverEventLevelPathTemplate = "{0}/{1}?start={2}&limit={3}";
		[SerializeField] private string _serverEventLevelMetaPathTemplate = "{0}/{1}/lastupdate?start={2}&limit={3}";

		public List<string> ServerDefaultUrls => _serverDefaultUrls;
		public string ServerApi =>
#if DB_TEST
			_serverTestApi;
#else
			_serverDefaultApi;
#endif
		
		public string ServersPath => _serversPath;
		

		public string ClassicServerGroup
		{
			get
			{
				var serverGroup = AppData.ValidClassicServerGroups.TryGetValue(AppData.CurrentLanguage, out var group)
					? group
					: AppData.ValidClassicServerGroups[SystemLanguageSeverex.English];
				return serverGroup;
			}
		}
		
		public string EventServerGroup
		{
			get
			{
				var serverGroup = AppData.ValidEventServerGroups.TryGetValue(AppData.CurrentLanguage, out var group)
					? group
					: AppData.ValidEventServerGroups[SystemLanguageSeverex.English];
				return serverGroup;
			}
		}
		
		public string DailyServerGroup
		{
			get
			{
				return "s";
			}
		}
		public string ServerCategoryNames => _serverCategoryNames;
		public string ServerDailyPath => _serverDailyPath;
		public string ServerDailyImagePath => _serverDailyImagePath;
		public string ServerCategoryMetaPath => Path.Combine(_serverCategoryPath, ClassicServerGroup, _metaSuburl);
		public string ServerCategoryPreviewTemplatePath => _serverCategoryPreviewTemplatePath;
		public string ServerCategoryPreviewBigTemplatePath => _serverCategoryPreviewBigTemplatePath;
		public string ServerLevelPathTemplate => Path.Combine(_serverCategoryPath, _serverLevelPathTemplate);
		public string ServerEventLevelPathTemplate => Path.Combine(_serverEventPath, _serverEventLevelPathTemplate);
		public string ServerEventLevelMetaPathTemplate => Path.Combine(_serverEventPath, _serverEventLevelMetaPathTemplate);

		public string ServerBattleQuestionsTemplate =>
			Path.Combine(_serverBattleTemplate, ClassicServerGroup, _serverBattleQuestionsTemplate);
		
		public string ServerQuestionsCategoriesTemplate => 
			Path.Combine(_serverQuestionsCategoriesTemplate, ClassicServerGroup);
		
		public string ServerClassicLastIndexTemplate => 
			Path.Combine(_serverClassicLevelTemplateLastIndex, ClassicServerGroup);
		

		public string GetMetaUrl(string serverGroup)
		{
			return Path.Combine(_serverCategoryPath, serverGroup, _metaSuburl);
		} 
		
	}
}