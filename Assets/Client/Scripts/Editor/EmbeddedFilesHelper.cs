using System.Collections.Generic;
using System.IO;
using Client.Data;
using Client.FileManager;
using Client.Leaderboard;
using Newtonsoft.Json;
using Severex.Localizations;
using Tmtxt.StaticHelpers;
using UnityEditor;
using UnityEngine;

namespace Client.Editor
{
    public static class EmbeddedFilesHelper
    {
        [MenuItem("Tools/Update/Embedded Files")]
        public static void UpdateCategories()
        {
            var embeddedPaths =
                Resources.Load<ScriptableObject>(Path.Combine("Configs", "EmbeddedPaths")) as EmbeddedPath;
            embeddedPaths.Clear();

            
            // IT NEED BE EQUAL REMOTE PARAMETER classic_server_groups
            Dictionary<SystemLanguageSeverex, string> classicServerGroups = new Dictionary<SystemLanguageSeverex, string>()
            {
                {SystemLanguageSeverex.English,"s_new"},
                {SystemLanguageSeverex.French,"fr"},
                {SystemLanguageSeverex.Portuguese,"pt"},
                {SystemLanguageSeverex.Spanish,"es"},
                {SystemLanguageSeverex.Turkish,"tr"},
                {SystemLanguageSeverex.Chinese,"zh"},
                {SystemLanguageSeverex.Russian,"ru"},
                {SystemLanguageSeverex.Hindi,"hi"},//TRIV-1025
                {SystemLanguageSeverex.Malay,"ms"}, //TRIV-1025 //TODO not exist in system CHECK and test!
            };
            
            for(var i = 0; i < AppData.SupportLanguages.Count; i++)
            {
                UpdateCategories(classicServerGroups[AppData.SupportLanguages[i]]);
            }


            Debug.Log($"[Embedded] Embedded files updated!");
        }
        
        public static void UpdateCategories(string serverGroup)
        {
            var filePaths =
                Resources.Load<ScriptableObject>(Path.Combine("Configs", "ScriptablePaths")) as ScriptablePaths;

            var embeddedPaths =
                Resources.Load<ScriptableObject>(Path.Combine("Configs", "EmbeddedPaths")) as EmbeddedPath;

            var embeddedInfo = new List<string>();

            if (filePaths == null)
            {
                Debug.LogError($"[Embedded] ScriptablePaths is null!");
                return;
            }

            var path = Path.Combine(filePaths.ServerDefaultUrls[0], filePaths.ServerApi, filePaths.ServerCategoryNames,
                serverGroup);
            var encryptedString = BaseEditorTools.GetString(path);

            if (string.IsNullOrEmpty(encryptedString))
            {
                Debug.LogError($"[Embedded] Categories json is null or empty!");
                return;
            }

            var decryptedString = CryptoJsStaticHelper.DecryptAes(encryptedString, GameConstants.ServerPassPhrase);
            var categories = JsonConvert.DeserializeObject<Dictionary<string, CategoryInfo>>(decryptedString);

            if (categories == null)
            {
                Debug.LogError($"[Embedded] Categories dictionary is null!");
                return;
            }

            var validCategories = new Dictionary<string, CategoryInfo>();
            foreach (var categoryInfo in categories)
            {
                if (categoryInfo.Value.OpenedFrom > 0) continue;
                validCategories.Add(categoryInfo.Key, categoryInfo.Value);
            }

            var dirPath = Path.Combine(Application.streamingAssetsPath, filePaths.CategoriesPath,
                filePaths.CategoriesGroupsPath, serverGroup);

            if (Directory.Exists(dirPath))
            {
                Directory.Delete(dirPath, true);
            }

            Directory.CreateDirectory(dirPath);

            var categoriesMetaJson = BaseEditorTools.GetString(Path.Combine(filePaths.ServerDefaultUrls[0],
                filePaths.ServerApi,
                filePaths.GetMetaUrl(serverGroup)));

            var categoriesMeta = JsonConvert.DeserializeObject<MetaInfo>(categoriesMetaJson);

            if (categoriesMeta == null)
            {
                Debug.LogError($"[Embedded] Categories meta is null!");
                return;
            }

            var filePath = Path.Combine(dirPath, filePaths.CategoriesFilename);
            BaseEditorTools.SaveJson(filePath,
                new CategoriesInfo { Categories = validCategories, LastUpdate = 0 });

            Debug.Log($"[Embedded] Categories file saved! {serverGroup}");

            const int levelsToEmbedded = 1;
            var mainServerPath = Path.Combine(filePaths.ServerDefaultUrls[0], filePaths.ServerApi);

            foreach (var categoryInfo in validCategories)
            {
                for (var i = 0; i < levelsToEmbedded; i++)
                {
                    var categoryFolderPath = Path.Combine(Application.streamingAssetsPath, filePaths.CategoriesPath,
                        categoryInfo.Key);

                    if (!Directory.Exists(categoryFolderPath)) Directory.CreateDirectory(categoryFolderPath);

                    // Questions
                    var questionsPath = Path.Combine(mainServerPath, string.Format(filePaths.ServerLevelPathTemplate,
                        serverGroup, categoryInfo.Key, i * GameConstants.QuestionsInLevelCount,i * GameConstants.QuestionsInLevelCount,((i+1) * GameConstants.QuestionsInLevelCount).ToString(),
                        GameConstants.QuestionsInLevelCount.ToString()));

                    var encryptedQuestionsString = BaseEditorTools.GetString(questionsPath);

                    if (string.IsNullOrEmpty(encryptedQuestionsString))
                    {
                        Debug.LogError($"[Embedded] Level json is null or empty! {questionsPath}");
                        return;
                    }

                    var decryptedQuestionString =
                        CryptoJsStaticHelper.DecryptAes(encryptedQuestionsString, GameConstants.ServerPassPhrase);
                    var questions = JsonConvert.DeserializeObject<QuestionInfo[]>(decryptedQuestionString);

                    if (questions == null)
                    {
                        Debug.LogError($"[Embedded] Questions list is null!");
                        return;
                    }

                    var categoryGroupFolderPath = Path.Combine(categoryFolderPath, serverGroup);
                    if (!Directory.Exists(categoryGroupFolderPath)) Directory.CreateDirectory(categoryGroupFolderPath);

                    var levelQuestionPath = Path.Combine(categoryGroupFolderPath,
                        string.Format(filePaths.QuestionsFilenameTemplate, i));
                    BaseEditorTools.SaveJson(levelQuestionPath, questions);

                    embeddedInfo.Add(levelQuestionPath);

                    // Icons
                    var categoryPreviewBigServerPath = Path.Combine(mainServerPath,
                        string.Format(filePaths.ServerCategoryPreviewBigTemplatePath, categoryInfo.Key));
                    var categoryPreviewBigLocalPath = Path.Combine(categoryFolderPath,
                        string.Format(filePaths.CategoryPreviewBigFilenameTemplate, categoryInfo.Key));
                    if (!LoadAndSaveImage(categoryPreviewBigServerPath, categoryPreviewBigLocalPath))
                    {
                        Debug.LogError($"[Embedded] Loaded image is null! Path: {categoryPreviewBigServerPath}");
                        return;
                    }

                    embeddedInfo.Add(categoryPreviewBigLocalPath);

                    var categoryPreviewServerPath = Path.Combine(mainServerPath,
                        string.Format(filePaths.ServerCategoryPreviewTemplatePath, categoryInfo.Key));
                    var categoryPreviewLocalPath = Path.Combine(categoryFolderPath,
                        string.Format(filePaths.CategoryPreviewFilenameTemplate, categoryInfo.Key));
                    if (!LoadAndSaveImage(categoryPreviewServerPath, categoryPreviewLocalPath))
                    {
                        Debug.LogError($"[Embedded] Loaded image is null! Path: {categoryPreviewServerPath}");
                        return;
                    }

                    embeddedInfo.Add(categoryPreviewLocalPath);

                    // Images
                    for (var j = 0; j < questions.Length; j++)
                    {
                        var question = questions[j];
                        if (string.IsNullOrEmpty(question?.Image)) continue;

                        var questionImageServerPath = Path.Combine(mainServerPath, question.Image);
                        var questionImageLocalPath = Path.Combine(categoryFolderPath, serverGroup,
                            string.Format(filePaths.QuestionPreviewFilenameTemplate, question.Key));
                        if (!LoadAndSaveImage(questionImageServerPath, questionImageLocalPath))
                        {
                            Debug.LogError($"[Embedded] Loaded image is null! Path: {questionImageServerPath}");
                            return;
                        }

                        embeddedInfo.Add(questionImageLocalPath);
                    }
                }
            }

            embeddedPaths.AddPaths(embeddedInfo);


            EditorUtility.SetDirty(embeddedPaths);
        }

        private static bool LoadAndSaveImage(string loadPath, string savePath)
        {
            var data = BaseEditorTools.GetBytes(loadPath);

            if (data == null || data.Length == 0) return false;

            BaseEditorTools.SaveBytes(savePath, data);
            return true;
        }

        [MenuItem("Tools/Update/Player Nicknames File")]
        public static void
            //Ники ботов, что нашел в слаке Алекс https://docs.google.com/spreadsheets/d/126V5XmMrwVOl4phHqR9qlxnHcOr-ukKsIBpavUhBHyU/edit?gid=0#gid=0
            //Ники ботов, что позже скинула Аня https://docs.google.com/spreadsheets/d/1yeQUQr8giBUIUyT3iWvFUDzka-0dcWis8-7qDcezDzY/edit?gid=0#gid=0
            //Export to csv -> export to json -> Tools/Update/Bots NickNameFile
            UpdatePlayerNicknames() // Before use this you need convert CSV to JSON https://csvjson.com/csv2json and pick Array check box, others turn off
        {
            var filePath = EditorUtility.OpenFilePanel("Choose json file", Application.dataPath, "json");

            var json = LoadLocalJson(filePath);

            var temp = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);
            var result = new LeaderboardNames.NicknamesDictionary();

            foreach (var language in AppData.SupportLanguages)
            {
                result.Add(language, new LeaderboardNames.NicknameList());
            }

            foreach (var names in temp)
            {
                foreach (var pair in names)
                {
                    if (string.IsNullOrEmpty(pair.Value)) continue;
                    var lang = LocalizationManager.GetSystemLanguageSeverex(pair.Key);
                    if (!result.ContainsKey(lang)) continue;
                    if (pair.Value.Length > 10) continue;
                    result[lang].nicknames.Add(pair.Value);
                }
            }

            var scriptableObject = Resources.Load<LeaderboardNames>(Path.Combine("Configs", "LeaderboardNames"));
            scriptableObject.SetPlayerNames(result);
            EditorUtility.SetDirty(scriptableObject);
            Debug.Log($"[Leaderboard Names] Player names file is updated!");
        }

        [MenuItem("Tools/Update/Bots Nicknames File")]
        public static void
            UpdateBotsNicknames() // Before use this you need convert CSV to JSON https://csvjson.com/csv2json and pick Array check box, others turn off
        {
            var filePath = EditorUtility.OpenFilePanel("Choose json file", Application.dataPath, "json");

            var json = LoadLocalJson(filePath);

            var temp = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);
            var result = new LeaderboardNames.NicknamesDictionary();

            foreach (var language in AppData.SupportLanguages)
            {
                result.Add(language, new LeaderboardNames.NicknameList());
            }

            foreach (var names in temp)
            {
                foreach (var pair in names)
                {
                    if (string.IsNullOrEmpty(pair.Value)) continue;
                    var lang = LocalizationManager.GetSystemLanguageSeverex(pair.Key);
                    if (!result.ContainsKey(lang)) continue;
                    if (pair.Value.Length > 10) continue;
                    result[lang].nicknames.Add(pair.Value);
                }
            }

            var scriptableObject = Resources.Load<LeaderboardNames>(Path.Combine("Configs", "LeaderboardNames"));
            scriptableObject.SetBotNames(result);
            EditorUtility.SetDirty(scriptableObject);
            Debug.Log($"[Leaderboard Names] Bots names file is updated!");
        }

        private static string LoadLocalJson(string url)
        {
            if (!File.Exists(url))
            {
                Debug.LogError($"File not found! {url}");
                return string.Empty;
            }

            return File.ReadAllText(url);
        }
    }
}