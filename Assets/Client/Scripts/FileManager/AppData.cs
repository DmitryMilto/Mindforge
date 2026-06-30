using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Client.Core;
using Client.Data;
using Client.FileManager;
using Client.Leaderboard;
using Client.RemoteConfig;
using Firebase.Crashlytics;
using Newtonsoft.Json;
using Severex.Analytics;
using Severex.DataManager;
using Severex.DataManager.Order;
using Severex.DataManager.Provider;
using Severex.Localizations;
using Severex.RemoteConfig;
using Severex.Tools;
using Severex.Tools.Extensions;
using SeverexLifeOpsModule;
using Tmtxt.StaticHelpers;
using UnityEngine;
using VContainer;
using VContainer.Unity;


namespace Client
{
    public class AppData : SeverexAppData<ScriptablePaths>, IInitializable
    {
        public static string ClassicServerGroup => Instance?._filePaths.ClassicServerGroup ?? string.Empty;
        private static AppData Instance { get; set; }

        
        [Inject] public  BattlesConfig _battlesConfig;
        [Inject] public  EmbeddedPath _embeddedPath;

        private CategoriesManager _categoriesManager;

        private string _progressSavePath;
        private string _progressSaveFilePath;
        

        private string _categoriesSavePath;
        private string _categoriesSaveFilePath;
        
        private string _categoriesEmbeddedPath;
        private string _categoriesEmbeddedFilePath;
        
        protected string _levelsEventSavePath;
        protected string _levelsEventSaveFilePath;
        private string _progressEventSavePath;
        private string _progressEventSaveFilePath;
        
        protected override ScriptablePaths GetScriptablePaths() =>
            Resources.Load<ScriptablePaths>(Path.Combine("Configs", "ScriptablePaths"));


        [Preserve]
        public AppData() { }
        public void SetCategoryManager(CategoriesManager categoriesManager)
        {
            _categoriesManager = categoriesManager;
        }
        
        public override void Initialize()
        {
            base.Initialize();

            
            if (!RemoteConfigManager<RemoteKey>.FetchedAndActivated)
            {
                RemoteConfigManager<RemoteKey>.OnFetchComplete += OnRemoteConfigFetched;
            }

            InitializePaths();

            ServerProvider.InitializeDatabases(_filePaths.ServerDefaultUrls, _filePaths.ServerApi, string.Empty);

            LoadServersData();

            LocalizationManager.OnChangeLanguageEvent += OnChangeLanguage;

            Instance ??= this;
        }

        public void InitializePaths()
        {
            _progressSavePath = Path.Combine(SavesPath, _filePaths.ProgressSavePath);
            _progressSaveFilePath = Path.Combine(_progressSavePath, _filePaths.ProgressSaveFilename);
            DM.InitFolder(_progressSavePath);
            
            
            _categoriesSavePath = Path.Combine(SavesPath, _filePaths.CategoriesPath);
            DM.InitFolder(_categoriesSavePath);
            DM.InitFolder(Path.Combine(_categoriesSavePath, _filePaths.CategoriesGroupsPath, _filePaths.ClassicServerGroup));
            _categoriesSaveFilePath = Path.Combine(_categoriesSavePath, _filePaths.CategoriesGroupsPath,
                _filePaths.ClassicServerGroup, _filePaths.CategoriesFilename);

            _categoriesEmbeddedPath = Path.Combine(Application.streamingAssetsPath, _filePaths.CategoriesPath);
            _categoriesEmbeddedFilePath = Path.Combine(_categoriesEmbeddedPath, _filePaths.CategoriesGroupsPath,
                _filePaths.ClassicServerGroup, _filePaths.CategoriesFilename);
            
            _progressEventSavePath = Path.Combine(SavesPath, _filePaths.ProgressEventSavePath);
            DM.InitFolder(_progressEventSavePath);
            _progressEventSaveFilePath = Path.Combine(_progressEventSavePath, _filePaths.ProgressEventSaveFilename);
            
            _levelsEventSavePath = Path.Combine(SavesPath, _filePaths.EventLevelPath);
            DM.InitFolder(_levelsEventSavePath);
        
            UpdateEventPath();
        }

        private void OnRemoteConfigFetched(bool isFetched)
        {
            if (isFetched)
            {
                _validClassicServerGroups =
                    RemoteConfigManager<RemoteKey>.GetClass<Dictionary<SystemLanguageSeverex, string>>(RemoteKey
                        .classic_server_groups);

                foreach (var k in _validClassicServerGroups)
                {
                    DDebug.Log($"[ServerGroup]  Language is {k.Key}, group is {k.Value}");
                }
                
                _validEventServerGroups =
                    RemoteConfigManager<RemoteKey>.GetClass<Dictionary<SystemLanguageSeverex, string>>(RemoteKey
                        .event_server_groups);

                foreach (var k in _validEventServerGroups)
                {
                    DDebug.Log($"[ServerGroup] Event Language is {k.Key}, group is {k.Value}");
                }
                
                InitializePaths();
                _categoriesManager.LoadLocalData();
            }
        }

        private void LoadServersData()
        {
            var localPath = Path.Combine(SavesPath, _filePaths.ServersFileName);
            DM.Files.LoadJsonAsync<ServersInfo>(localPath, localInfo =>
            {
                if (localInfo != null && localInfo.Servers.Count > 0)
                {
                    ServerProvider.SetDatabaseHosts(localInfo.Servers);
                }

                DM.Server.LoadJsonAsync<ServersInfo>(
                    new ServerRequestParams(_filePaths.ServersPath, ServerPathType.AllHosts),
                    null,
                    serversInfo =>
                    {
                        if (serversInfo == null || serversInfo.Servers.Count < 1) return;

                        ServerProvider.SetDatabaseHosts(serversInfo.Servers);

                        DM.Files.SaveJsonAsync(localPath, serversInfo, null);
                    });
            });
        }

        #region Current Level Progress

        public void SaveCurrentProgress(CurrentLevelProgress levelProgress,Action<bool> onEnded = null)
        {
            DDebug.Log("[AppData] SaveCurrentProgress");
            DM.OrderTask
                .GetOrderTaskBuilder<CurrentLevelProgress>(OrderTaskProvider.Files, OrderTaskResultDataType.Binary, _progressSaveFilePath)
                .SetSaveObj(levelProgress)
                .SetCallback(onEnded)
                .BuildAndOrder();

#if UNITY_EDITOR
            DM.Files.SaveJsonAsync(_progressSaveFilePath + ".json", levelProgress, onEnded);
#endif
        }

        public void LoadCurrentProgress(Action<CurrentLevelProgress> onLoaded)
        {
            DDebug.Log("[AppData] LoadCurrentProgress");
            DM.Files.LoadBinaryAsync(_progressSaveFilePath, onLoaded);
        }
        
        public void RemoveCurrentProgress()
        {
            DDebug.Log("[AppData] RemoveCurrentProgress");
            DM.Files.ClearFolder(_progressSavePath);
        }

        public void UpdateCurrentProgress(CategoriesManager categoriesManager, Action<CurrentLevelProgress> onCompleted)
        {
            LoadCurrentProgress(progress =>
            {
                var categoryKey = progress.Category;
                if (!categoriesManager.AllCategories.ContainsKey(categoryKey))
                {
                    onCompleted?.Invoke(progress);
                    return;
                }
                
                
                var categoryState = GetCategoryState(categoryKey);
                var expectedCategoryState = GetCategoryExpectedState(categoryKey);
                var expectedCategoryStateUpdated = GetCategoryExpectedUpdated(categoryKey);

                if (expectedCategoryStateUpdated)
                {
                    var requestControl = new ServerRequestControl();
                    LoadQuestions(categoryKey, categoryState,expectedCategoryState, null, requestControl, result =>
                    { 
                        var playerLevel = PlayerLevel;
                        var nextCategory = categoriesManager.AllCategories.Values.FirstOrDefault(category =>
                            category.OpenedFrom >= playerLevel);
                        var levelReward = nextCategory?.OpenedFrom == playerLevel + 1
                            ? Reward.GetRandomRewards(categoriesManager.AllCategories.Values.Count(category =>
                                category.OpenedFrom > 0 && category.OpenedFrom < playerLevel))
                            : null;

                        var levelProgress = new CurrentLevelProgress
                        {
                            Questions = result,
                            Category = progress.Category,
                            IsPremium = progress.IsPremium,
                            Reward = levelReward,
                            HideWords = progress.HideWords,
                            RightAnswerChance = progress.RightAnswerChance,
                            Answers = progress.Answers,
                            QuestionId = progress.QuestionId,
                            Points = progress.Points,
                            Timer = progress.Timer,
                            IsStarted = progress.IsStarted,
                        };

                        if (progress.IsStarted[progress.QuestionId])
                            levelProgress.Questions[progress.QuestionId] = progress.Questions[progress.QuestionId];

                        onCompleted?.Invoke(levelProgress);
                        SaveCurrentProgress(levelProgress);
                    });
                }
                else
                {
                    LoadLastCategoryIndex(categoryKey, (st) =>
                    {
                        if (!string.IsNullOrEmpty(st))
                        {
                            var res = int.TryParse(st, out var count);
                            count++;
                            if (res)
                            {
                                SetCategoryExpectedState(categoryKey,
                                    Math.Min(count,
                                        GetCategoryState(categoryKey) * GameConstants.QuestionsInLevelCount));
                                SetCategoryExpectedUpdated(categoryKey);
                                
                                UpdateClassicLevelsAfterDownloadExpectedIndex(categoryKey,GetCategoryState(categoryKey),
                                    GetCategoryExpectedState(categoryKey),null, () =>
                                    {
                                        var requestControl = new ServerRequestControl();
                                LoadQuestions(categoryKey, categoryState,expectedCategoryState, null, requestControl, result =>
                                {
                                    var playerLevel = PlayerLevel;
                                    var nextCategory = categoriesManager.AllCategories.Values.FirstOrDefault(category =>
                                        category.OpenedFrom >= playerLevel);
                                    var levelReward = nextCategory?.OpenedFrom == playerLevel + 1
                                        ? Reward.GetRandomRewards(categoriesManager.AllCategories.Values.Count(category =>
                                            category.OpenedFrom > 0 && category.OpenedFrom < playerLevel))
                                        : null;

                                    var levelProgress = new CurrentLevelProgress
                                    {
                                        Questions = result,
                                        Category = progress.Category,
                                        IsPremium = progress.IsPremium,
                                        Reward = levelReward,
                                        HideWords = progress.HideWords,
                                        RightAnswerChance = progress.RightAnswerChance,
                                        Answers = progress.Answers,
                                        QuestionId = progress.QuestionId,
                                        Points = progress.Points,
                                        Timer = progress.Timer,
                                        IsStarted = progress.IsStarted,
                                    };

                                    if (progress.IsStarted[progress.QuestionId])
                                        levelProgress.Questions[progress.QuestionId] = progress.Questions[progress.QuestionId];

                                    onCompleted?.Invoke(levelProgress);
                                    SaveCurrentProgress(levelProgress);
                                });
                                    });
                                
                            }
                        }
                    });
                }
                
                
            });
        }

        #endregion

        #region Current Level Progress Event
        public void RemoveCurrentProgressEvent()
        {
            DDebug.Log("[AppData] RemoveCurrentProgressEvent");
            DM.Files.ClearFolder(_progressEventSavePath);
        }
        public void LoadCurrentProgressEvent(Action<CurrentLevelProgress> onLoaded)
        {
            DDebug.Log("[AppData] LoadCurrentProgressEvent");
            DM.Files.LoadBinaryAsync(Path.Combine(_progressEventSaveFilePath), onLoaded);
        }
    
        public void SaveCurrentProgressEvent(CurrentLevelProgress levelProgress)
        {
            DDebug.Log("[AppData] SaveCurrentProgressEvent");
            DM.OrderTask
                .GetOrderTaskBuilder<CurrentLevelProgress>(OrderTaskProvider.Files, OrderTaskResultDataType.Binary, _progressEventSaveFilePath)
                .SetSaveObj(levelProgress)
                .BuildAndOrder();

#if UNITY_EDITOR
            DM.Files.SaveJsonAsync(_progressEventSaveFilePath + ".json", levelProgress, null);
#endif
        }
        protected virtual void LoadLocalLevelEvent(int levelIndex, Action<CurrentLevelProgress> onLoaded)
        {
            DDebug.Log($"[ServerAppData] LoadLocalLevelEvent level is  {levelIndex}");
    
            // Try load local files
            var localPath = string.Format(_levelsEventSaveFilePath, levelIndex);
        
            DM.Files.LoadJsonAsync<CurrentLevelProgress>(localPath,
                result =>
                {
                    if (result != null)
                    {
                        onLoaded?.Invoke(result);
                    }
                    else
                    {
                        onLoaded?.Invoke(null);
                    }
                });
        }
        

        #endregion
        
        #region Categories

        public void GetServerCategoriesVersion(Action<long> onLoaded)
        {
            DM.OrderTask.GetOrderTaskBuilder<MetaInfo>(OrderTaskProvider.ServersAll, OrderTaskResultDataType.Json,
                _filePaths.ServerCategoryMetaPath)
                .SetCallback(metaInfo => onLoaded?.Invoke(metaInfo?.LastUpdate ?? -1))
                .BuildAndOrder();
        }

        public void LoadServerCategories(Action<Dictionary<string, CategoryInfo>> onLoaded)
        {
            var path = Path.Combine(_filePaths.ServerCategoryNames, _filePaths.ClassicServerGroup);
            DM.Server.LoadStringAsync(new ServerRequestParams(path, ServerPathType.AllHosts), null, encryptedString =>
            {
                if (string.IsNullOrEmpty(encryptedString))
                {
                    onLoaded?.Invoke(null);
                    return;
                }

                var decryptedString = CryptoJsStaticHelper.DecryptAes(encryptedString, GameConstants.ServerPassPhrase);
                var categories = JsonConvert.DeserializeObject<Dictionary<string, CategoryInfo>>(decryptedString);

                onLoaded?.Invoke(categories);
            });
        }

        public void LoadLocalCategories(Action<CategoriesInfo> onLoaded)
        {
            // Try load local file
            if (DM.Files.Exist(_categoriesSaveFilePath))
            {
                DM.Files.LoadJsonAsync(_categoriesSaveFilePath, onLoaded);
            }
            else // Try load embedded file
            {
                DM.Streaming.LoadJsonAsync<CategoriesInfo>(_categoriesEmbeddedFilePath,
                    (k) => { onLoaded?.Invoke(k); });
            }
        }

        public void SaveCategories(CategoriesInfo categoriesInfo)
        {
            DM.Files.SaveJsonAsync(_categoriesSaveFilePath, categoriesInfo, null);
        }

        public void LoadCategoryPreview(string categoryKey, Action<Texture2D> onLoaded) =>
            LoadCategoryPreview(categoryKey, onLoaded, false);

        public void LoadCategoryPreviewBig(string categoryKey, Action<Texture2D> onLoaded) =>
            LoadCategoryPreview(categoryKey, onLoaded, true);

        private void LoadCategoryPreview(string categoryKey, Action<Texture2D> onLoaded, bool isBigIcon)
        {
            LoadLocalCategoryPreview(categoryKey, localResult =>
            {
                if (localResult == null)
                {
                    LoadServerCategoryPreview(categoryKey, onLoaded, isBigIcon);
                }
                else
                {
                    onLoaded?.Invoke(localResult);
                }
            }, isBigIcon);
        }

        private void PreloadCategoryPreviewBig(string categoryKey, Action<bool> success,
            ServerRequestControl requestControl = null)
        {
            var localPath = GetLocalCategoryPath(categoryKey, true);
            var embeddedPath = GetEmbeddedCategoryPath(categoryKey, true);


            if (DM.Files.Exist(localPath)
                || _embeddedPath.IsFileExist(embeddedPath))
            {
                success?.Invoke(true);
                return;
            }

            var localDirectoryPath = Path.Combine(_categoriesSavePath, categoryKey); // folder can be no created
            if (!File.Exists(localDirectoryPath)) Directory.CreateDirectory(localDirectoryPath);

            LoadServerCategoryPreviewBytes(categoryKey,
                result =>
                {
                    if (requestControl != null)
                    {
                        requestControl.LastModifiedSaved = DateTime.MinValue;
                    }

                    DM.Files.SaveBytesAsync(localPath, result, success);
                }, true, requestControl);
        }

        public void UnloadCategoryPreview(string categoryKey)
        {
            TexturesManager.StopLoadingTexture(categoryKey);
            TexturesManager.UnloadImageTexture(categoryKey, true);
        }

        private void LoadServerCategoryPreview(string categoryKey, Action<Texture2D> onLoaded, bool isBigIcon = false)
        {
            var textureName = isBigIcon ? $"{categoryKey}_big" : categoryKey;
            if (TexturesManager.ContainsTexture(textureName))
            {
                onLoaded?.Invoke(TexturesManager.GetTexture(textureName));
                return;
            }

            LoadServerCategoryPreviewBytes(categoryKey,
                result =>
                {
                    TexturesManager.LoadTextureFromBytes(textureName, ref result, TextureFormat.RGB24,
                        Vector2Int.one, onLoaded, isRawTexture: false);

                    var localDirectoryPath = Path.Combine(_categoriesSavePath, categoryKey);
                    if (!File.Exists(localDirectoryPath)) Directory.CreateDirectory(localDirectoryPath);

                    DM.Files.SaveBytesAsync(GetLocalCategoryPath(categoryKey, isBigIcon), result, null);
                }, isBigIcon);
        }

        private void LoadServerCategoryPreviewBytes(string categoryKey, Action<byte[]> onLoaded, bool isBigIcon = false,
            ServerRequestControl requestControl = null)
        {
            var serverPath = string.Format(isBigIcon
                ? _filePaths.ServerCategoryPreviewBigTemplatePath
                : _filePaths.ServerCategoryPreviewTemplatePath,categoryKey);

            DM.Server.LoadBytesAsync(new ServerRequestParams(serverPath, ServerPathType.AllHosts), requestControl,
                result => onLoaded?.Invoke(result));
        }


        private void LoadLocalCategoryPreview(string categoryKey, Action<Texture2D> onLoaded, bool isBigIcon = false)
        {
            var textureName = isBigIcon ? $"{categoryKey}_big" : categoryKey;
            if (TexturesManager.ContainsTexture(textureName))
            {
                onLoaded?.Invoke(TexturesManager.GetTexture(textureName));
                return;
            }

            // Try get local file
            LoadLocalCategoryPreviewBytes(categoryKey, localResult =>
            {
                if (localResult == null || localResult.Length == 0)
                {
                    // Try get embedded file
                    LoadEmbeddedCategoryPreviewBytes(categoryKey, embeddedResult =>
                    {
                        if (embeddedResult == null || embeddedResult.Length == 0)
                        {
                            onLoaded?.Invoke(null);
                        }
                        else
                        {
                            TexturesManager.LoadTextureFromBytes(textureName, ref embeddedResult, TextureFormat.RGB24,
                                Vector2Int.one, onLoaded, isRawTexture: false);
                        }
                    }, isBigIcon);
                }
                else
                {
                    TexturesManager.LoadTextureFromBytes(textureName, ref localResult, TextureFormat.RGB24,
                        Vector2Int.one, onLoaded, isRawTexture: false);
                }
            }, isBigIcon);
        }

        private void LoadLocalCategoryPreviewBytes(string categoryKey, Action<byte[]> onLoaded, bool isBigIcon = false)
        {
            DM.Files.LoadBytesAsync(GetLocalCategoryPath(categoryKey, isBigIcon), onLoaded);
        }

        private void LoadEmbeddedCategoryPreviewBytes(string categoryKey, Action<byte[]> onLoaded,
            bool isBigIcon = false)
        {
            var path = GetEmbeddedCategoryPath(categoryKey, isBigIcon);
            DM.Streaming.LoadBytesAsync(path, onLoaded);
        }

        private string GetLocalCategoryPath(string categoryKey, bool isBigIcon) => Path.Combine(
            _categoriesSavePath, categoryKey,
            string.Format(
                isBigIcon ? _filePaths.CategoryPreviewBigFilenameTemplate : _filePaths.CategoryPreviewFilenameTemplate,
                categoryKey));

        private string GetEmbeddedCategoryPath(string categoryKey, bool isBigIcon) => Path.Combine(
            _categoriesEmbeddedPath, categoryKey,
            string.Format(
                isBigIcon ? _filePaths.CategoryPreviewBigFilenameTemplate : _filePaths.CategoryPreviewFilenameTemplate,
                categoryKey));

        public int GetCategoryState(string categoryKey)
        {
            return PlayerPrefs.GetInt($"{GameConstants.PlayerPrefsKeys.CategoryProgress}_{categoryKey}", 0);
        }
        
        public int GetCategoryExpectedState(string categoryKey)
        {
            return PlayerPrefs.GetInt($"{GameConstants.PlayerPrefsKeys.CategoryExpected}_{categoryKey}", 0);
        }
        
        public bool GetCategoryExpectedUpdated(string categoryKey)
        {
            return PlayerPrefsExtensions.GetBool($"{GameConstants.PlayerPrefsKeys.CategoryExpectedUpdated}_{categoryKey}", false);
        }

        public void IncreaseCategoryState(string categoryKey)
        {
            var prefsKey = $"{GameConstants.PlayerPrefsKeys.CategoryProgress}_{categoryKey}";
            PlayerPrefs.SetInt(prefsKey, PlayerPrefs.GetInt(prefsKey) + 1);
            PlayerPrefs.Save();
        }
        public void IncreaseCategoryExpectedState(string categoryKey,int count)
        {
            var prefsKey = $"{GameConstants.PlayerPrefsKeys.CategoryExpected}_{categoryKey}";
            PlayerPrefs.SetInt(prefsKey, PlayerPrefs.GetInt(prefsKey) + count);
            PlayerPrefs.Save();
        }
        public void SetCategoryExpectedState(string categoryKey,int count)
        {
            var prefsKey = $"{GameConstants.PlayerPrefsKeys.CategoryExpected}_{categoryKey}";
            PlayerPrefs.SetInt(prefsKey,count);
            PlayerPrefs.Save();
        }
        
        public void SetCategoryExpectedUpdated(string categoryKey)
        {
            PlayerPrefsExtensions.SetBool($"{GameConstants.PlayerPrefsKeys.CategoryExpectedUpdated}_{categoryKey}", true);
            PlayerPrefs.Save();
        }

        public bool IsPlayedCategory(string categoryKey)
        {
            return GetCategoryState(categoryKey) > 0;
        }

        public void LoadServerCategoriesDev(Action<Dictionary<string, CategoryInfo>> onLoaded)
        {
            var path = Path.Combine("categories", "categories");
            DM.Server.LoadStringAsync(new ServerRequestParams(path, ServerPathType.AllHosts), null, encryptedString =>
            {
                if (string.IsNullOrEmpty(encryptedString))
                {
                    onLoaded?.Invoke(null);
                    return;
                }

                var decryptedString = CryptoJsStaticHelper.DecryptAes(encryptedString, GameConstants.ServerPassPhrase);
                var categories = JsonConvert.DeserializeObject<Dictionary<string, CategoryInfo>>(decryptedString);

                if (categories == null)
                {
                    onLoaded?.Invoke(null);
                    return;
                }

                onLoaded?.Invoke(categories);
            });
        }

        #endregion

        #region Questions

        public void PreloadLevel(string categoryKey, int levelNumber, int expectedNumber ,ServerRequestControl requestControl,
            Action<bool> onLoaded = null)
        {
            DDebug.Log($"[File] Start Preloading Level: {categoryKey}, level number = {levelNumber}");

            var categoryFolderPath = Path.Combine(_categoriesSavePath, categoryKey);
            if (!Directory.Exists(categoryFolderPath)) Directory.CreateDirectory(categoryFolderPath);

            var categoryGroupFolderPath = Path.Combine(categoryFolderPath, _filePaths.ClassicServerGroup);
            if (!Directory.Exists(categoryGroupFolderPath)) Directory.CreateDirectory(categoryGroupFolderPath);

            var localFilePath = Path.Combine(categoryGroupFolderPath,
                string.Format(_filePaths.QuestionsFilenameTemplate, levelNumber));

            if (DM.Files.Exist(localFilePath))
            {
                DDebug.Log($"[File] Preloaded Level: {categoryKey}, level number = {levelNumber}, Is Exist!");
                onLoaded?.Invoke(true);
                return;
            }

            var embeddedFilePath = Path.Combine(_categoriesEmbeddedPath, categoryKey,
                _filePaths.ClassicServerGroup, string.Format(_filePaths.QuestionsFilenameTemplate, levelNumber));

            if (_embeddedPath.IsFileExist(embeddedFilePath))
            {
                DDebug.Log(
                    $"[File] Preloaded Level: {categoryKey}, level number = {levelNumber}, Is Exist! (Embedded)");
                onLoaded?.Invoke(true);
                return;
            }

            LoadServerQuestions(categoryKey, levelNumber, expectedNumber , null, requestControl, result =>
            {
                if (result == null || result.Any(q => q == null))
                {
                    onLoaded?.Invoke(false);
                    return;
                }

                DM.Files.SaveJsonAsync(localFilePath, result, isSaved =>
                {
                    DDebug.Log(
                        $"[File] Preloaded Level: {categoryKey}, level number = {levelNumber}, Saved = {isSaved}, {localFilePath}");
                    onLoaded?.Invoke(isSaved);
                });
            });
        }

        public void RemoveLevel(string categoryKey, int levelNumber, QuestionInfo[] questions)
        {
            var localFileDirectoryPath = Path.Combine(_categoriesSavePath, categoryKey);

            // Questions file
            var localFilePath = Path.Combine(localFileDirectoryPath, _filePaths.ClassicServerGroup,
                string.Format(_filePaths.QuestionsFilenameTemplate, levelNumber));
            DM.Files.Remove(localFilePath);

            // Questions images
            for (var i = 0; i < questions.Length; i++)
            {
                if (string.IsNullOrEmpty(questions[i].Image)) continue;

                var imageLocalFilePath = Path.Combine(localFileDirectoryPath, _filePaths.ClassicServerGroup,
                    string.Format(_filePaths.QuestionPreviewFilenameTemplate, questions[i].Key));
                DM.Files.Remove(imageLocalFilePath);
            }
        }

       

        public bool IsExistLevel(string categoryKey, int levelNumber)
        {
            var localFilePath = Path.Combine(_categoriesSavePath, categoryKey, _filePaths.ClassicServerGroup,
                string.Format(_filePaths.QuestionsFilenameTemplate, levelNumber));

            var embeddedFilePath = Path.Combine(_categoriesEmbeddedPath, categoryKey, _filePaths.ClassicServerGroup,
                string.Format(_filePaths.QuestionsFilenameTemplate, levelNumber));

            return File.Exists(localFilePath) || _embeddedPath.IsFileExist(embeddedFilePath);
        }
        
        public void LoadQuestions(string categoryKey, int levelNumber, int expectedNumber,Action<float> progress,
            ServerRequestControl requestControl, Action<QuestionInfo[]> onLoaded)
        {
            LoadLocalQuestions(categoryKey, levelNumber, localResult =>
            {
                if (localResult == null || localResult.Any(q => q == null))
                {
                    LoadServerQuestions(categoryKey, levelNumber, expectedNumber, progress, requestControl, onLoaded);
                }
                else
                {
                    onLoaded?.Invoke(localResult);
                }
            });
        }


        private void LoadLocalQuestions(string categoryKey, int levelNumber, Action<QuestionInfo[]> onLoaded,bool skipEmbedded = false)
        {
            // Try load local files
            var localPath = Path.Combine(_categoriesSavePath, categoryKey, _filePaths.ClassicServerGroup,
                string.Format(_filePaths.QuestionsFilenameTemplate, levelNumber));

            DM.Files.LoadJsonAsync<QuestionInfo[]>(localPath,
                result =>
                {
                    if (result == null || result.Any(q => q == null))
                    {
                        // Try load embedded file
                        if (skipEmbedded)
                        {
                            onLoaded?.Invoke(null);
                        }
                        else
                        {
                            LoadEmbeddedQuestions(categoryKey, levelNumber, embeddedResult =>
                            {
                                if (embeddedResult == null || embeddedResult.Any(q => q == null))
                                {
                                    onLoaded?.Invoke(null);
                                }
                                else
                                {
                                    onLoaded?.Invoke(embeddedResult);
                                }
                            });
                        }
                       
                    }
                    else
                    {
                        onLoaded?.Invoke(result);
                    }
                });
        }

        private void LoadEmbeddedQuestions(string categoryKey, int levelNumber, Action<QuestionInfo[]> onLoaded)
        {
            var embeddedPath = Path.Combine(_categoriesEmbeddedPath, categoryKey,
                _filePaths.ClassicServerGroup, string.Format(_filePaths.QuestionsFilenameTemplate, levelNumber));

            DM.Streaming.LoadJsonAsync(embeddedPath, onLoaded);
        }

        private void LoadServerQuestions(string categoryKey, int levelNumber, int expectedNumber,Action<float> progress,
                ServerRequestControl requestControl, Action<QuestionInfo[]> onLoaded)
            {
            var categoryFolderPath = Path.Combine(_categoriesSavePath, categoryKey);
            if (!Directory.Exists(categoryFolderPath)) Directory.CreateDirectory(categoryFolderPath);
            
            var categoryGroupFolderPath = Path.Combine(categoryFolderPath, _filePaths.ClassicServerGroup);
            if (!Directory.Exists(categoryGroupFolderPath)) Directory.CreateDirectory(categoryGroupFolderPath);
            
            var start = levelNumber * GameConstants.QuestionsInLevelCount;
            var limit = start + GameConstants.QuestionsInLevelCount;
            var path =
                string.Format(_filePaths.ServerLevelPathTemplate, _filePaths.ClassicServerGroup, categoryKey, start, expectedNumber, limit);

            
            DDebug.Log($"[File] Load ServerLevel request is {path}");
            DM.Server.LoadStringAsync(new ServerRequestParams(path, ServerPathType.AllHosts), requestControl,
                encryptedString =>
                {
                    if (string.IsNullOrEmpty(encryptedString))
                    {
                        onLoaded?.Invoke(null);
                        return;
                    }

                    var decryptedString =
                        CryptoJsStaticHelper.DecryptAes(encryptedString, GameConstants.ServerPassPhrase);
                    var questions = JsonConvert.DeserializeObject<QuestionInfo[]>(decryptedString);

                    if (questions == null || questions.Any(q => q == null))
                    {
                        onLoaded?.Invoke(null);
                        return;
                    }

                    PreloadLevelImages(categoryKey, questions, progress,
                        success => onLoaded?.Invoke(success ? questions : null));
                });
        }


        private void PreloadLevelImages(string categoryKey, QuestionInfo[] questionInfos, Action<float> progress,
            Action<bool> onComplete)
        {
            CoroutineManager.StartCoroutineStatic(PreloadLevelImagesCoroutine(categoryKey, questionInfos, progress,
                onComplete));
        }

        

        private IEnumerator PreloadLevelImagesCoroutine(string categoryKey, QuestionInfo[] questionInfos,
            Action<float> progress, Action<bool> onComplete)
        {
            // Preload questions images
            var totalProgress = 0f;
            var questionsCount = questionInfos.Length;

            var isWasError = false;
            int flags = 0;

            flags++;
            // Preload category big preview
            PreloadCategoryPreviewBig(categoryKey, result =>
            {
                isWasError = !result || isWasError;
                flags--;
            });

            for (var i = 0; i < questionInfos.Length; i++)
            {
                if (string.IsNullOrEmpty(questionInfos[i].Image))
                {
                    totalProgress++;
                    progress?.Invoke(totalProgress / questionsCount);
                    continue;
                }

                var questionKey = questionInfos[i].Key;
                var questionImage = questionInfos[i].Image;
                var localPath = Path.Combine(_categoriesSavePath, _filePaths.ClassicServerGroup,
                    string.Format(_filePaths.QuestionPreviewFilenameTemplate, questionKey));

                if (DM.Files.Exist(localPath))
                {
                    totalProgress++;
                    progress?.Invoke(totalProgress / questionsCount);
                    continue;
                }

                flags++;
                DM.Server.LoadBytesAsync(
                    new ServerRequestParams(questionImage,
                        ServerPathType.AllHosts),
                    null,
                    result =>
                    {
                        
                        DM.Files.SaveBytesAsync(Path.Combine(_categoriesSavePath, categoryKey, _filePaths.ClassicServerGroup,
                            string.Format(_filePaths.QuestionPreviewFilenameTemplate, questionKey)), result, success =>
                        {
                            flags--;
                            isWasError = !success || isWasError;
                            if (success)
                            {
                                totalProgress++;
                                progress?.Invoke(totalProgress / questionsCount);
                            }
                        });
                    });
            }

            yield return new WaitWhile(() =>  flags > 0);

            onComplete?.Invoke(!isWasError);
        }


        public void LoadQuestionPreview(string categoryKey, string questionKey, string questionImage,
            Action<Texture2D> onLoaded)
        {
            LoadLocalQuestionPreview(categoryKey, questionKey, localResult =>
            {
                if (localResult == null)
                {
                    LoadServerQuestionPreview(categoryKey, questionKey, questionImage, onLoaded);
                }
                else
                {
                    onLoaded?.Invoke(localResult);
                }
            });
        }
        
        

        public void UnloadQuestionPreview(string questionKey)
        {
            TexturesManager.StopLoadingTexture(questionKey);
            TexturesManager.UnloadImageTexture(questionKey, true);
        }

        private void LoadServerQuestionPreview(string categoryKey, string questionKey, string questionImage,
            Action<Texture2D> onLoaded)
        {
            DM.Server.LoadBytesAsync(
                new ServerRequestParams(questionImage,
                    ServerPathType.AllHosts),
                null,
                result =>
                {
                    TexturesManager.LoadTextureFromBytes(questionKey, ref result, TextureFormat.RGB24,
                        Vector2Int.one, onLoaded, isRawTexture: false);

                    DM.Files.SaveBytesAsync(Path.Combine(_categoriesSavePath, categoryKey, _filePaths.ClassicServerGroup,
                        string.Format(_filePaths.QuestionPreviewFilenameTemplate, questionKey)), result, null);
                });
        }

        private void LoadLocalQuestionPreview(string categoryKey, string questionKey, Action<Texture2D> onLoaded)
        {
            // Try load cached texture
            if (TexturesManager.ContainsTexture(questionKey))
            {
                onLoaded?.Invoke(TexturesManager.GetTexture(questionKey));
                return;
            }

            // Try load local files
            DM.Files.LoadBytesAsync(Path.Combine(_categoriesSavePath, categoryKey, _filePaths.ClassicServerGroup,
                    string.Format(_filePaths.QuestionPreviewFilenameTemplate, questionKey)),
                result =>
                {
                    if (result == null)
                    {
                        // Try load embedded file
                        LoadEmbeddedQuestionPreviewBytes(categoryKey, questionKey, embeddedResult =>
                        {
                            if (embeddedResult == null) onLoaded?.Invoke(null);
                            else
                            {
                                DDebug.Log("Take from embedded");
                                TexturesManager.LoadTextureFromBytes(questionKey, ref embeddedResult,
                                    TextureFormat.RGB24,
                                    Vector2Int.one, onLoaded, isRawTexture: false);
                            }
                        });
                    }
                    else
                    {
                        TexturesManager.LoadTextureFromBytes(questionKey, ref result, TextureFormat.RGB24,
                            Vector2Int.one, onLoaded, isRawTexture: false);
                    }
                });
        }

        private void LoadEmbeddedQuestionPreviewBytes(string categoryKey, string questionKey, Action<byte[]> onLoaded)
        {
            var embeddedFilePath = Path.Combine(_categoriesEmbeddedPath, categoryKey, _filePaths.ClassicServerGroup,
                string.Format(_filePaths.QuestionPreviewFilenameTemplate, questionKey));

            DM.Streaming.LoadBytesAsync(embeddedFilePath, onLoaded);
        }

        #endregion

        #region Questions Event
        
        public void RemoveLevelEvent(int levelNumber, QuestionInfo[] questions)
        {
            var nameEvent =  LifeOpsManager.IdEvents?.FirstOrDefault();

            if (nameEvent != null)
            {
                // Questions file
                var localFilePath = string.Format(_levelsEventSaveFilePath, levelNumber, _filePaths.EventServerGroup,
                    string.Format(_filePaths.QuestionsFilenameTemplate, levelNumber));
                DM.Files.Remove(localFilePath);

                // Questions images
                for (var i = 0; i < questions.Length; i++)
                {
                    if (string.IsNullOrEmpty(questions[i].Image)) continue;

                    var imageLocalFilePath = Path.Combine(_levelsEventSavePath, nameEvent, _filePaths.EventServerGroup,
                        string.Format(_filePaths.QuestionPreviewFilenameTemplate, questions[i].Key));
                    DM.Files.Remove(imageLocalFilePath);
                }
            }
            else
            {
                DDebug.LogError("[AppData] Try remove level with null nameEvent");
            }
           
        }
        public bool IsExistLevelEvent(int levelNumber)
        {
            var localFilePath = string.Format(_levelsEventSaveFilePath, levelNumber, _filePaths.EventServerGroup,
                string.Format(_filePaths.QuestionsFilenameTemplate, levelNumber));

            return File.Exists(localFilePath);
        }


        public void LoadMetaInfoLevelEvent(int levelNumber, Action<float> progress,
            ServerRequestControl requestControl, Action<List<QuestionMetaInfo>> onLoaded)
        {
            DDebug.Log($"[AppData] LoadMetaInfoLevelEvent level - {levelNumber}");
            
            var nameEvent =  LifeOpsManager.IdEvents?.FirstOrDefault();
            if (nameEvent == null)
            {
                onLoaded?.Invoke(null);
                return;
            }
            
            var start = levelNumber * GameConstants.QuestionsInLevelCount;
            var limit = start + GameConstants.QuestionsInLevelCount;
            var path =
                string.Format(_filePaths.ServerEventLevelMetaPathTemplate, _filePaths.EventServerGroup, nameEvent, start,
                    limit);

            DM.Server.LoadStringAsync(new ServerRequestParams(path, ServerPathType.AllHosts), requestControl,
                encryptedString =>
                {
                    if (string.IsNullOrEmpty(encryptedString))
                    {
                        onLoaded?.Invoke(null);
                        return;
                    }

                    var decryptedString =
                        CryptoJsStaticHelper.DecryptAes(encryptedString, GameConstants.ServerPassPhrase);
                    var questions = JsonConvert.DeserializeObject<List<QuestionMetaInfo>>(decryptedString);
                    
                    onLoaded?.Invoke(questions);
                }
            );


        }
        
        public void LoadQuestionsEvent(int levelNumber, Action<float> progress,
            ServerRequestControl requestControl, Action<QuestionInfo[]> onLoaded)
        {
            var nameEvent =  LifeOpsManager.IdEvents?.FirstOrDefault();
            if (nameEvent == null)
            {
                onLoaded?.Invoke(null);
                return;
            }
            LoadLocalQuestionsEvent(levelNumber, localResult =>
            {
                if (localResult == null || localResult.Any(q => q == null))
                {
                    LoadServerQuestionsEvent(nameEvent, levelNumber, progress, requestControl, (result) =>
                    {
                        var localPath = Path.Combine(_levelsEventSavePath, _filePaths.EventServerGroup, nameEvent,
                            string.Format(_filePaths.QuestionsFilenameTemplate, levelNumber));
                        DM.Files.SaveJsonAsync(localPath, result, isSaved =>
                        {
                            DDebug.Log(
                                $"[File] Preloaded Level: event, level number = {levelNumber}, Saved = {isSaved}, {localPath}");
                            onLoaded?.Invoke(result);
                        });
                    });
                }
                else
                {
                    onLoaded?.Invoke(localResult);
                }
            });
        }
        
        
        public void LoadLocalQuestionsEvent(int levelNumber, Action<QuestionInfo[]> onLoaded)
        {
            // Try load local files
            var localPath = string.Format(_levelsEventSaveFilePath, levelNumber);

            DM.Files.LoadJsonAsync<QuestionInfo[]>(localPath,
                result =>
                {
                    if (result == null || result.Any(q => q == null))
                    {
                        onLoaded?.Invoke(null);
                    }
                    else
                    {
                        onLoaded?.Invoke(result);
                    }
                });
        }
        
        
        private void LoadServerQuestionsEvent(string nameEvent, int levelNumber, Action<float> progress,
            ServerRequestControl requestControl, Action<QuestionInfo[]> onLoaded)
        {
            if (nameEvent != null)
            {
                var eventFolderPath = Path.Combine(_levelsEventSavePath, _filePaths.EventServerGroup, nameEvent);
                if (!Directory.Exists(eventFolderPath)) Directory.CreateDirectory(eventFolderPath);
                
                var start = levelNumber * GameConstants.QuestionsInLevelCount;
                var limit = start + GameConstants.QuestionsInLevelCount;
                var path =
                    string.Format(_filePaths.ServerEventLevelPathTemplate, _filePaths.EventServerGroup, nameEvent, start,
                        limit);
                
                DDebug.Log($"[File] Load ServerLevelEvent request is {path}");
                DM.Server.LoadStringAsync(new ServerRequestParams(path, ServerPathType.AllHosts), requestControl,
                    encryptedString =>
                    {
                        if (string.IsNullOrEmpty(encryptedString))
                        {
                            onLoaded?.Invoke(null);
                            return;
                        }

                        var decryptedString =
                            CryptoJsStaticHelper.DecryptAes(encryptedString, GameConstants.ServerPassPhrase);
                        var questions = JsonConvert.DeserializeObject<QuestionInfo[]>(decryptedString);

                        if (questions == null || questions.Any(q => q == null))
                        {
                            onLoaded?.Invoke(null);
                            return;
                        }

                        PreloadLevelImagesEvent(nameEvent, questions, progress,
                            success => onLoaded?.Invoke(success ? questions : null));
                    });
            }
            else
            {
                onLoaded?.Invoke(null);
            }
        }
        
        private void PreloadLevelImagesEvent(string nameEvent, QuestionInfo[] questionInfos, Action<float> progress,
            Action<bool> onComplete)
        {
            CoroutineManager.StartCoroutineStatic(PreloadLevelImagesEventCoroutine(nameEvent, questionInfos, progress,
                onComplete));
        }
        
        private IEnumerator PreloadLevelImagesEventCoroutine(string nameEvent, QuestionInfo[] questionInfos,
            Action<float> progress, Action<bool> onComplete)
        {
            // Preload questions images
            var totalProgress = 0f;
            var questionsCount = questionInfos.Length;

            var isWasError = false;
            int flags = 0;

            for (var i = 0; i < questionInfos.Length; i++)
            {
                if (string.IsNullOrEmpty(questionInfos[i].Image))
                {
                    totalProgress++;
                    progress?.Invoke(totalProgress / questionsCount);
                    continue;
                }

                var questionKey = questionInfos[i].Key;
                var questionImage = questionInfos[i].Image;
                var localPath = Path.Combine(_levelsEventSavePath, _filePaths.EventServerGroup, nameEvent,
                    string.Format(_filePaths.QuestionPreviewFilenameTemplate, questionKey));

                if (DM.Files.Exist(localPath))
                {
                    totalProgress++;
                    progress?.Invoke(totalProgress / questionsCount);
                    continue;
                }

                flags++;
                DM.Server.LoadBytesAsync(
                    new ServerRequestParams(questionImage,
                        ServerPathType.AllHosts),
                    null,
                    result =>
                    {
                        
                        DM.Files.SaveBytesAsync(localPath, result, success =>
                        {
                            flags--;
                            isWasError = !success || isWasError;
                            if (success)
                            {
                                totalProgress++;
                                progress?.Invoke(totalProgress / questionsCount);
                            }
                        });
                    });
            }

            yield return new WaitWhile(() =>  flags > 0);

            onComplete?.Invoke(!isWasError);
        }

        public void LoadQuestionPreviewEvent(string questionKey, string questionImage,
            Action<Texture2D> onLoaded)
        {
            var nameEvent =  LifeOpsManager.IdEvents?.FirstOrDefault();
            if (nameEvent != null)
            {
                LoadLocalQuestionPreviewEvent(nameEvent, questionKey, localResult =>
                {
                    if (localResult == null)
                    {
                        LoadServerQuestionPreviewEvent(nameEvent, questionKey, questionImage, onLoaded);
                    }
                    else
                    {
                        onLoaded?.Invoke(localResult);
                    }
                });
            }
            else
            {
                onLoaded?.Invoke(null);
            }
        }
        
        private void LoadLocalQuestionPreviewEvent(string nameEvent, string questionKey, Action<Texture2D> onLoaded)
        {
            // Try load cached texture
            if (TexturesManager.ContainsTexture(questionKey))
            {
                onLoaded?.Invoke(TexturesManager.GetTexture(questionKey));
                return;
            }

            // Try load local files
            var path = Path.Combine(_levelsEventSavePath, _filePaths.EventServerGroup, nameEvent,
                string.Format(_filePaths.QuestionPreviewFilenameTemplate, questionKey));
            DM.Files.LoadBytesAsync(path,
                result =>
                {
                    if (result == null)
                    {
                        onLoaded?.Invoke(null);
                    }
                    else
                    {
                        TexturesManager.LoadTextureFromBytes(questionKey, ref result, TextureFormat.RGB24,
                            Vector2Int.one, onLoaded, isRawTexture: false);
                    }
                });
        }
        
        private void LoadServerQuestionPreviewEvent(string nameEvent, string questionKey, string questionImage,
            Action<Texture2D> onLoaded)
        {
            DM.Server.LoadBytesAsync(
                new ServerRequestParams(questionImage,
                    ServerPathType.AllHosts),
                null,
                result =>
                {
                    TexturesManager.LoadTextureFromBytes(questionKey, ref result, TextureFormat.RGB24,
                        Vector2Int.one, onLoaded, isRawTexture: false);

                    var path = Path.Combine(_levelsEventSavePath, _filePaths.EventServerGroup, nameEvent,
                        string.Format(_filePaths.QuestionPreviewFilenameTemplate, questionKey));
                    DM.Files.SaveBytesAsync(path, result, null);
                });
        }

        #endregion

        #region Gameplay

        public static int PlayerLevel
        {
            get => PlayerPrefs.GetInt(GameConstants.PlayerPrefsKeys.PlayerLevelKey, 0);
            set
            {
                PlayerPrefs.SetInt(GameConstants.PlayerPrefsKeys.PlayerLevelKey, value);
                PlayerPrefs.Save();
            }
        }

        public static string PlayerName
        {
            get => PlayerPrefs.GetString(GameConstants.PlayerPrefsKeys.PlayerName);
            set
            {
                PlayerPrefs.SetString(GameConstants.PlayerPrefsKeys.PlayerName, value);
                PlayerPrefs.Save();
            }
        }


        public static int GetBoosterCost(CurrencyType type)
        {
            var allBoosters = RemoteConfigManager<RemoteKey>.GetString(RemoteKey.boosters_cost_new);
            var arr = allBoosters.Split(',');
            var allBoostersDic = new Dictionary<int, int>();

            for (int i = 0; i < arr.Length; i+=2)
            {
                if (i + 1 < arr.Length)
                {
                    allBoostersDic.Add(int.Parse(arr[i]), int.Parse(arr[i + 1]));
                }
            }

            if (allBoostersDic.ContainsKey((int)type))
            {
                return allBoostersDic[(int)type];
            }

            return 5;
        }

        public static bool RateUsSubmitted
        {
            get => PlayerPrefsExtensions.GetBool(GameConstants.PlayerPrefsKeys.RateUsSubmittedPrefsKey);
            set
            {
                PlayerPrefsExtensions.SetBool(GameConstants.PlayerPrefsKeys.RateUsSubmittedPrefsKey, value);
                PlayerPrefs.Save();
            }
        }

        public static bool TutorialCompleted
        {
            get => PlayerPrefsExtensions.GetBool(GameConstants.PlayerPrefsKeys.TutorialCompletedPrefsKey);
            set
            {
                PlayerPrefsExtensions.SetBool(GameConstants.PlayerPrefsKeys.TutorialCompletedPrefsKey, value);
                PlayerPrefs.Save();
            }
        }

        public static bool GDPRCompleted
        {
            get => PlayerPrefsExtensions.GetBool(GameConstants.PlayerPrefsKeys.GDPRCompletedPrefsKey);
            set
            {
                PlayerPrefsExtensions.SetBool(GameConstants.PlayerPrefsKeys.GDPRCompletedPrefsKey, value); 
                PlayerPrefs.Save();
            }
        }


        #endregion

        #region Leaderboard

        public void LoadLeaderboard(Action<LeaderboardInfo> onComplete)
        {
            DM.Files.LoadJsonAsync(Path.Combine(SavesPath, _filePaths.LeaderboardFilename), onComplete);
        }

        public void SaveLeaderboard(LeaderboardInfo leaderboardInfo)
        {
            DM.OrderTask
                .GetOrderTaskBuilder<LeaderboardInfo>(OrderTaskProvider.Files, OrderTaskResultDataType.Json, Path.Combine(SavesPath, _filePaths.LeaderboardFilename))
                .SetSaveObj(leaderboardInfo)
                .BuildAndOrder();

#if UNITY_EDITOR
            DM.Files.SaveJsonAsync(Path.Combine(SavesPath, _filePaths.LeaderboardFilename) + ".json", leaderboardInfo,
                null);
#endif
        }

        #endregion

        #region Currency

        public readonly ComplexPrefsInt Lives = new ComplexPrefsInt(GameConstants.Lives.CurrencyPrefsKey);
        
        public readonly ComplexPrefsInt Cristals = new ComplexPrefsInt(
            GameConstants.PlayerPrefsKeys.CrystalCurrencyPrefsKey,
            RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.crystals_count));

        public readonly ComplexPrefsInt Stars = new ComplexPrefsInt(GameConstants.PlayerPrefsKeys.PlayerTotalPoint);

        public static DateTime LivesEndRestore =>
            PlayerPrefsExtensions.GetDate(GameConstants.Lives.AllLivesRestoreTimeKey, DateTime.MinValue);

        public static DateTime CoinsEndRestore =>
            PlayerPrefsExtensions.GetDate(GameConstants.Coins.AllCoinsRestoreTimeKey, DateTime.MinValue);

        #endregion

        #region Others
        

        private static List<Reward.RandomRules[]> _gameRewardsRules;

        public static List<Reward.RandomRules[]> GameRewardsRules => _gameRewardsRules ??
                                                                     RemoteConfigManager<RemoteKey>
                                                                         .GetClass<List<Reward.RandomRules[]>>(
                                                                             RemoteKey.game_rewards);


        public bool IsShowedLogoMainScreen;
        public static bool IsHidedSplashScreen;

        public static GiftPopUpType LastGiftPopUp
        {
            get => (GiftPopUpType)PlayerPrefs.GetInt(GameConstants.PlayerPrefsKeys.LastGiftShowedPrefsKey,
                (int)GiftPopUpType.FreeGems);
            set
            {
                PlayerPrefs.SetInt(GameConstants.PlayerPrefsKeys.LastGiftShowedPrefsKey, (int)value);
                PlayerPrefs.Save();
            }
        }

        public static bool IsForceShowNewCategory(string key)
        {
            if (PlayerPrefs.HasKey(string.Format(GameConstants.PlayerPrefsKeys.ForceCategoryShowed, key)))
            {
                return true;
            }

            return false;
        }

        public static void SetForceShowNewCategory(string key)
        {
            PlayerPrefs.SetInt(string.Format(GameConstants.PlayerPrefsKeys.ForceCategoryShowed, key), 1);
            PlayerPrefs.Save();
        }
        

        #endregion
        
        
        private static int PlayerAvatarType
        {
            get => PlayerPrefs.GetInt(GameConstants.PlayerPrefsKeys.PlayerAvatarType);
            set
            {
                PlayerPrefs.SetInt(GameConstants.PlayerPrefsKeys.PlayerAvatarType, value);
                PlayerPrefs.Save();
            }
        }

        private static int PlayerAvatarFace
        {
            get => PlayerPrefs.GetInt(GameConstants.PlayerPrefsKeys.PlayerAvatarFace);
            set
            {
                PlayerPrefs.SetInt(GameConstants.PlayerPrefsKeys.PlayerAvatarFace, value);
                PlayerPrefs.Save();
            }
        }

        public APlayerView.PlayerViewInfo GetPlayerViewInfo()
        {
            var playerAvatarInfo = GetPlayerAvatarInfo();
            return new APlayerView.PlayerViewInfo
            {
                BodyColor = _battlesConfig.GetAvatarPresetById(playerAvatarInfo[0]).BodyColor,
                MordaSprite = _battlesConfig.GetAvatarPresetById(playerAvatarInfo[0]).Faces[playerAvatarInfo[1]],
                Name = PlayerName
            };
        }


        public static int[] GetPlayerAvatarInfo() // first int - id avatar, second int - id face
        {
            var infoInt = new[] { PlayerAvatarType, PlayerAvatarFace };
            return infoInt;
        }

        public static void SetPlayerAvatarInfo(int avatarType, int avatarFace)
        {
            AnalyticsManager.AvatarEdit($"{PlayerAvatarType}_{PlayerAvatarFace}", $"{avatarType}_{avatarFace}");

            PlayerAvatarType = avatarType;
            PlayerAvatarFace = avatarFace;
        }
        

        public static int GamePlayed => PlayerLevel;

        

       

        
        private static Dictionary<SystemLanguageSeverex, string> _validClassicServerGroups;
        public static Dictionary<SystemLanguageSeverex,string> ValidClassicServerGroups =>
            _validClassicServerGroups ??
            RemoteConfigManager<RemoteKey>.GetClass<Dictionary<SystemLanguageSeverex,string>>(RemoteKey.classic_server_groups);
        
        private static Dictionary<SystemLanguageSeverex, string> _validEventServerGroups;
        public static Dictionary<SystemLanguageSeverex,string> ValidEventServerGroups =>
            _validEventServerGroups ??
            RemoteConfigManager<RemoteKey>.GetClass<Dictionary<SystemLanguageSeverex,string>>(RemoteKey.event_server_groups);

        
        public void UpdateClassicLevelsAfterDownloadExpectedIndex(string categoryKey, int levelNumber, int lastIndex,
            Action<CurrentLevelProgress> updateProgressAction, Action onEnded = null)
        {
            UpdateClassicQuestionsInfoLastUpdate(categoryKey, levelNumber, lastIndex, updateProgressAction,
                () =>
                {
                    UpdateClassicQuestionsInfoLastUpdate(categoryKey, levelNumber + 1, lastIndex, updateProgressAction,
                        onEnded);
                });
        }
        
        private void UpdateClassicQuestionsInfoLastUpdate(string categoryKey, int levelNumber,int lastIndex,
            Action<CurrentLevelProgress> updateProgressAction, Action onEnded = null)
        {
            LoadLocalQuestions(categoryKey,levelNumber, (questions) =>
            {
                if (questions != null)
                {
                    var localPath = Path.Combine(_categoriesSavePath, categoryKey, _filePaths.ClassicServerGroup,
                        string.Format(_filePaths.QuestionsFilenameTemplate, levelNumber));
                    
                    var firstIndex = levelNumber * GameConstants.QuestionsInLevelCount;
                    
                    var i = firstIndex;
                    foreach (var q in questions)
                    {
                        if (i >= lastIndex)
                        {
                            q.IsLooped = true;
                        }  
                    }
                    
                    var json = JsonConvert.SerializeObject(questions);
                    
                    DM.Files.SaveJsonAsync(localPath, json, (res) =>
                    {
                        if (levelNumber == GetCategoryState(categoryKey))
                        {
                            LoadCurrentProgress((progress) =>
                            {
                                if (progress != null)
                                {
                                    var firstIndex1 = levelNumber * GameConstants.QuestionsInLevelCount;
                    
                                    var i1 = firstIndex1;
                                    foreach (var q in progress.Questions)
                                    {
                                        if (i1 >= lastIndex)
                                        {
                                            q.IsLooped = true;
                                        }  
                                    }
                    
                                    updateProgressAction?.Invoke(progress);
                                    SaveCurrentProgress(progress, (res1) =>
                                    {
                                        onEnded?.Invoke();
                                    });
                                }
                                else
                                {
                                    onEnded?.Invoke();
                                }
                            });
                        }
                        else
                        {
                            onEnded?.Invoke();
                        }
                    });
                }
                else
                {
                    onEnded?.Invoke();
                }
            },true);
        }
        

    

      

       
        
        
        public void LoadLastCategoryIndex(string categoryKey,Action<string> onLoaded)
        {
            var path = Path.Combine(_filePaths.ServerClassicLastIndexTemplate, categoryKey);
            DM.OrderTask.GetOrderTaskBuilder<string>(OrderTaskProvider.ServersAll,OrderTaskResultDataType.String,path)
                .SetCallback( 
                    (encryptedString) =>
                {
                    if (!string.IsNullOrEmpty(encryptedString))
                    {
                        var decryptedString =
                            CryptoJsStaticHelper.DecryptAes(encryptedString, GameConstants.ServerPassPhrase);
                        onLoaded?.Invoke(decryptedString);
                    }
                    else
                    {
                        onLoaded?.Invoke(string.Empty);
                    }
                })
                .BuildAndOrder();
        }
        

        #region Localization
        
        public static readonly List<SystemLanguageSeverex> SupportLanguages = new()
        {
            SystemLanguageSeverex.English,
            SystemLanguageSeverex.Portuguese,
            SystemLanguageSeverex.French,
            SystemLanguageSeverex.Spanish,
            SystemLanguageSeverex.Turkish,
            SystemLanguageSeverex.Chinese,
            SystemLanguageSeverex.Russian,//todo rework for 3 languages( change languages windows, change lockit/ change EmbeddedFilesHelper)
            SystemLanguageSeverex.Hindi, //42
            SystemLanguageSeverex.Malay, //100 aditional lang
        };

        private static readonly List<SystemLanguageSeverex> _doNotShowFactWndLanguagesList = new List<SystemLanguageSeverex>()
        {
           // "Chinese", "Turkish", "Hindi", "Thai", "Malay"
            //Todo check ChineseSimplified, ChineseTraditional
            SystemLanguageSeverex.Chinese,
            SystemLanguageSeverex.Turkish,
            SystemLanguageSeverex.Hindi,
            SystemLanguageSeverex.Malay,
        };

        public static SystemLanguageSeverex CurrentLanguage
        {
            get
            {
                var currentLanguage = (SystemLanguageSeverex)PlayerPrefs.GetInt(GameConstants.Localization.LanguageCurrentKey,
                    (int)LocalizationManager.GetSystemLanguageNative());

                if (currentLanguage == SystemLanguageSeverex.ChineseTraditional ||
                    currentLanguage == SystemLanguageSeverex.ChineseSimplified) return SystemLanguageSeverex.Chinese;

                return SupportLanguages.Contains(currentLanguage) ? currentLanguage : SystemLanguageSeverex.English;
            }
            set
            {
                var inValue = value;
                if (inValue == SystemLanguageSeverex.ChineseTraditional ||
                    inValue == SystemLanguageSeverex.ChineseSimplified) inValue = SystemLanguageSeverex.Chinese;
                
                
                if (!SupportLanguages.Contains(inValue)) return;

                PlayerPrefs.SetInt(GameConstants.Localization.LanguageCurrentKey, (int)inValue);

                LocalizationManager.SetLanguage(SystemLanguage.English,inValue);
            }
        }
       
        #endregion
        

        public static void SetCurrentLanguagePrefsOnly(SystemLanguageSeverex language) // only for first start after install
        {
            var inValue = language;
            if (inValue == SystemLanguageSeverex.ChineseTraditional ||
                inValue == SystemLanguageSeverex.ChineseSimplified) inValue = SystemLanguageSeverex.Chinese;
            
            if (!SupportLanguages.Contains(inValue)) return;
            if (PlayerPrefs.HasKey(GameConstants.Localization.LanguageCurrentKey)) return;

            PlayerPrefs.SetInt(GameConstants.Localization.LanguageCurrentKey, (int)inValue);
        }
        
        private void OnChangeLanguage()
        {
            InitializePaths();
            LoadQuestionsCountForCategories();
            UpdateTimeTemplates();
        }

        
        public static bool PrivacyPoliceAccepted
        {
            get => PlayerPrefsExtensions.GetBool(GameConstants.PlayerPrefsKeys.PrivacyPoliceAccepted, false);
            set
            {
                PlayerPrefsExtensions.SetBool(GameConstants.PlayerPrefsKeys.PrivacyPoliceAccepted, value);
                PlayerPrefs.Save();
            }
        }
        
        public static DateTime InstallDate
        {
            get => PlayerPrefsExtensions.GetDate(GameConstants.PlayerPrefsKeys.InstallDateKey,DateTime.MinValue);
            set
            {
                PlayerPrefsExtensions.SetDate(GameConstants.PlayerPrefsKeys.InstallDateKey, value);
                PlayerPrefs.Save();
            }
        }
        
        
        public static bool IsNeedUpdateCategoriesWeight;


        #region Dev

        public static bool SkipReward;
        public static bool SkipInter;
        public static bool TurnOffInterstitial;
        public static bool IsDevStartAvailable;
        public static float KoefSwipe = 10;


        
        public void SetCategoryState(string categoryKey,int value)
        {
            PlayerPrefs.SetInt($"{GameConstants.PlayerPrefsKeys.CategoryProgress}_{categoryKey}", value);
        }
        public static void DevSetServerGroups()
        {
            _validClassicServerGroups = new Dictionary<SystemLanguageSeverex, string>()
            {
                { SystemLanguageSeverex.English ,"test_qa"}
            };
        }

        #endregion

        #region Offers
        
        private const string TIMER_TEMPLATE_MINUTES = "{0:D2}m {1:D2}s";
        private const string TIMER_TEMPLATE_HOURS = "{0:D2}h {1:D2}m";
        private const string TIMER_TEMPLATE_DAYS = "{0:D1}d {1:D2}h";

        private static string _minTemplate = null;
        private static string _secTemplate = null;
        private static string _hoursTemplate = null;
        private static string _dayTemplate = null;
        
        
        private static string MinTemplate => _minTemplate ?? "timer_m".Translate();
        private static string SecTemplate => _secTemplate ?? "timer_s".Translate();
        private static string HoursTemplate => _hoursTemplate ?? "timer_h".Translate();
        private static string DayTemplate => _dayTemplate ?? "timer_d".Translate();


        private static void UpdateTimeTemplates()
        {
            _minTemplate = "timer_m".Translate();
            _secTemplate = "timer_s".Translate();
            _hoursTemplate = "timer_h".Translate();
            _dayTemplate = "timer_d".Translate();
        }

        public static string GetMinutesFormat()
        {
            var min = MinTemplate;
            var sec = SecTemplate;
            return "{0:D2}" + min + " {1:D2}" + sec;
        }

        public static string GetHoursFormat()
        {
            var min = MinTemplate;
            var hours = HoursTemplate;
            return "{0:D2}" + hours + " {1:D2}" + min;
        }
        
        public static string GetDaysFormat()
        {
            var day = DayTemplate;
            var hours = HoursTemplate;
            return "{0:D1}" + day + " {1:D2}" + hours;
        }

        public static string GetMonthName(DateTime time)
        {
            var month = time.Month;

            return month switch
            {
                1 => "January",
                2 => "February",
                3 => "March",
                4 => "April",
                5 => "May",
                6 => "June",
                7 => "July",
                8 => "August",
                9 => "September",
                10 => "October",
                11 => "November",
                12 => "December",
                _ => string.Empty
            };
        }

        public static DateTime LastTimeOfSendTriggerEventInMenu = DateTime.MinValue;

        public const string EndLevelKey = "fbsdk_packs_winscreen_{0}";
        public const string CountCoinsKey = "fbsdk_coins_0_or_1_main";
        public const string GemsCategoryKey = "fbsdk_gems_less10_category";
        public const string LivesCategoryKey = "fbsdk_lives_0_category";
        public const string GemsEndLevelKey = "fbsdk_gems_less10_end_question";
        public const string LivesEndLevelKey = "fbsdk_lives_0_end_question";
        public const string AdsEndLevelKey = "fbsdk_ads_inter_winscreen";
        
        public static List<int> LevelsForSend = new List<int>()
        {
            1, 5, 50, 150
        };

        public static List<int> CoinsForSend = new List<int>()
        {
            0, 1
        };

        public const int MaxGemsForSend = 9;

        #endregion


        private static string CategoryMaxQuestionKey = "category_max_questions_{0}";
        public void SetCategoryMaxQuestionClassicMode(string info,string serverGroup)
        {
            
            PlayerPrefs.SetString(string.Format(CategoryMaxQuestionKey,serverGroup),info);
            PlayerPrefs.Save();
        }

        private Dictionary<string, int> _categoriesQuestionsCountInfo;
        public Dictionary<string, int> GetCategoryMaxQuestionClassicMode(string serverGroup)
        {
            var infoString = PlayerPrefs.GetString(string.Format(CategoryMaxQuestionKey,serverGroup));
            if (!string.IsNullOrEmpty(infoString))
            {
                var info = JsonConvert.DeserializeObject<List<QuestionsCategoryCountInfo>>(infoString);
                var infoDictionary = new Dictionary<string, int>();
                foreach (var k in info)
                {
                    infoDictionary.Add(k.CategoryId,k.Count);
                }

                _categoriesQuestionsCountInfo = infoDictionary;
                return _categoriesQuestionsCountInfo;
            }

            return null;

        }
        
        
        
        public void LoadQuestionsCountForCategories()
        {
            var serverGroup = ClassicServerGroup;
            DM.Server.LoadStringAsync(new ServerRequestParams(_filePaths.ServerQuestionsCategoriesTemplate,ServerPathType.AllHosts),null,
                (encryptedString) =>
                {
                    if (!string.IsNullOrEmpty(encryptedString))
                    {
                        var decryptedString =
                            CryptoJsStaticHelper.DecryptAes(encryptedString, GameConstants.ServerPassPhrase);
                        SetCategoryMaxQuestionClassicMode(decryptedString,serverGroup);
                    }

                });
        }
        
        
        
        private static string DateKey = "last_no_reward_wnd";
        public static  DateTime LastWatchNoRewardsWnd
        {
            get => PlayerPrefsExtensions.GetDate(DateKey);
            set
            {
                PlayerPrefsExtensions.SetDate(DateKey,value);
                PlayerPrefs.Save();
            }
        }
        
        public static bool IsSpecialEndQuestionWindow(string fact)
        {
            if (_doNotShowFactWndLanguagesList.Contains(CurrentLanguage))
            {
                DDebug.Log($"[AppData] : IsSpecialEndQuestionWindow : {CurrentLanguage} : exist in _doNotShowFactWndLanguagesList. Not show fact");
                return true;
            }

            var isFactEmpty = string.IsNullOrEmpty(fact);
            var isManySymbols = fact is { Length: > 10 };

            var isEnabledNewFact = RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.fact_new);
            if (isFactEmpty || !isManySymbols) return true;
            
            return isEnabledNewFact;

        }
        
        #region DayStreak

        public DateTime StartDayStreakDate
        {
            get { return PlayerPrefsExtensions.GetDate("day_streak_start_date", DateTime.MinValue); }
            set { PlayerPrefsExtensions.SetDate("day_streak_start_date", value); PlayerPrefs.Save(); }
        }
        
        public DateTime LastDateUpdateStreak
        {
            get { return PlayerPrefsExtensions.GetDate("last_date_update_streak", DateTime.MinValue); }
            set { PlayerPrefsExtensions.SetDate("last_date_update_streak", value); PlayerPrefs.Save(); }
        }

        public int DayStreakCounter
        {
            get { return PlayerPrefs.GetInt("day_streak_counter"); }
            set { PlayerPrefs.SetInt("day_streak_counter", value); PlayerPrefs.Save(); }
        }
        
        public static bool FirstShowDayStreak
        {
            get => PlayerPrefsExtensions.GetBool("day_streak_first_show");
            set
            {
                PlayerPrefsExtensions.SetBool("day_streak_first_show", value);
                PlayerPrefs.Save();
            }
        }

        #endregion
        
        
        public void UpdateLevelsEventPath()
        {
            DDebug.Log("[AppData] LifeOps Manager Init");
            var eventId = LifeOpsManager.IdEvents?.FirstOrDefault();
            if (eventId != null)
            {
                _levelsEventSaveFilePath =
                    Path.Combine(_levelsEventSavePath, _filePaths.EventServerGroup, eventId, _filePaths.QuestionsFilenameTemplate);
            } 
            else
            {
                DDebug.Log("[AppData] LifeOps Manager Non active events");
            }
        }
        
        
        private void UpdateEventPath()
        {
            DDebug.Log("[AppData] LifeOps Manager UpdateEventPath");

            if (LifeOpsManager.IsLoaded)
            {
                UpdateLevelsEventPath();
                LifeOpsManager.OnCompletedInitializeModule -= UpdateEventPath;
            }
            else
            {
                LifeOpsManager.OnCompletedInitializeModule += UpdateEventPath;
            }
        }
    }
}