using System;
using System.Collections.Generic;
using System.Linq;
using Client.Data;
using Client.Managers;
using Severex.Localizations;
using Severex.Tools;
using VContainer;
using VContainer.Unity;


namespace Client
{
    public class CategoriesManager : IInitializable
    {
        [Inject] public AppData _appData;
        private GameManager _gameManager;

        public Dictionary<string, CategoryInfo> AllCategories => _categoriesInfo.Categories;
        public List<CategoryInfo> RegularCategories => _regularCategories;
        public List<CategoryInfo> PremiumCategories => _premiumCategories;

        private static CategoriesInfo _categoriesInfo;
        private List<CategoryInfo> _regularCategories;
        private List<CategoryInfo> _premiumCategories;

        public event Action OnUpdated;

        public static bool IsReady { get; private set; }

        public void Initialize()
        {
            _appData.SetCategoryManager(this);
            
            LoadLocalData();

            LocalizationManager.OnChangeLanguageEvent += OnChangeLanguage;

#if RT_DEV
            PrintQuestionCount();
#endif
        }

        public void LoadLocalData(Action endCallback = null)
        {
            _appData.LoadLocalCategories((info)=>
            {
                OnLoadedLocalCategories(info,endCallback);
            });
        }

        public void SetGameManager(GameManager gameManager)
        {
            _gameManager = gameManager;
        }

        private void OnLoadedLocalCategories(CategoriesInfo result,Action endCallback = null)
        {
            if (result != null)
            {
                _categoriesInfo = result;
#if RT_DEV
                DDebug.Log($"[Categories] Loaded from local. Last update = {result.LastUpdate}. \n{PrintCategoriesInfo()}");
#endif
                InitializeCategoriesLists();
                IsReady = true;
            }

            if (!NetworkConnectionChecker.IsConnected)
            {
                NetworkConnectionChecker.OnInternetConnected += TryLoadServerData;
                return;
            }

            TryLoadServerData(endCallback);
        }

        private void TryLoadServerData()
        {
            TryLoadServerData(null);
        }
        
        private void TryLoadServerData(Action endCallback)
        {
            NetworkConnectionChecker.OnInternetConnected -= TryLoadServerData;
            
            _appData.GetServerCategoriesVersion(serverLastUpdate =>
            {
                _categoriesInfo ??= new CategoriesInfo();

                if (serverLastUpdate < 0 || serverLastUpdate <= _categoriesInfo.LastUpdate)
                {
                    endCallback?.Invoke();
                    return;
                }
                
                _appData.LoadServerCategories(resultCategories =>
                {
                    if (resultCategories == null)
                    {
                        endCallback?.Invoke();
                        return;
                    }
                    
                    _categoriesInfo.LastUpdate = serverLastUpdate;

                    // Hack to change min value on gift progress bar
                    if (_categoriesInfo.Categories != null)
                    {
                        var playerLevel = AppData.PlayerLevel;
                        foreach (var category in resultCategories)
                        {
                            if (_categoriesInfo.Categories.ContainsKey(category.Key)) continue;
                            if (playerLevel > category.Value.OpenedFrom) continue;

                            category.Value.MinLevel = playerLevel;
                        }
                    }

                    _categoriesInfo.Categories = resultCategories
                        .OrderBy(category => category.Value.OpenedFrom)
                        .ToDictionary(category => category.Key, category => category.Value);
#if RT_DEV
                    DDebug.Log($"[Categories] Loaded from server. Last update = {serverLastUpdate}. \n{PrintCategoriesInfo()}");
#endif
                    InitializeCategoriesLists();

                    AppData.IsNeedUpdateCategoriesWeight = true;

                    IsReady = true;
                    OnUpdated?.Invoke();
                    
                    _appData.SaveCategories(_categoriesInfo);
                    
                    endCallback?.Invoke();
                });
            });
        }

        private void InitializeCategoriesLists()
        {
            _premiumCategories = AllCategories.Values.Where(category => category.IsPremium).ToList();
            _regularCategories = AllCategories.Values.Where(category => !category.IsPremium).ToList();
            
            PreparePreviewTextures(_premiumCategories);
            PreparePreviewTextures(_regularCategories);
        }

        private void PreparePreviewTextures(List<CategoryInfo> categoryInfos)
        {
            for (var i = 0; i < categoryInfos.Count; i++)
            {
                var categoryKey = categoryInfos[i].Key;
                if (TexturesManager.ContainsTexture(categoryKey)) continue;

                _appData.LoadCategoryPreview(categoryKey, texture2D => { });
            }
        }

        public CategoryInfo GetCategoryInfo(string key)
        {
            if (_categoriesInfo.Categories.ContainsKey(key)) return _categoriesInfo.Categories[key];
            return null;
        }

        public static bool IsPremium(string key)
        {
            if (_categoriesInfo == null) return false;
            if (!_categoriesInfo.Categories.TryGetValue(key, out var result)) return false;

            return result.IsPremium;
        }

        private void OnChangeLanguage()
        {
            _categoriesInfo.Categories.Clear();
            _categoriesInfo.LastUpdate = long.MinValue;
            _regularCategories.Clear();
            _premiumCategories.Clear();

            LoadLocalData(()=>
            {
                _gameManager.OnChangeLanguage(); 
                OnUpdated?.Invoke();
            });
        }

        #region Dev
#if RT_DEV
        private string PrintCategoriesInfo()
        {
            var s = "";
            foreach (var categoryInfo in AllCategories.OrderBy(category => category.Value.OpenedFrom))
            {
                s += $"key = '{categoryInfo.Key}', name = '{categoryInfo.Value.Name}', open from = '{categoryInfo.Value.OpenedFrom}', is premium = {categoryInfo.Value.IsPremium}\n";
            }

            return s;
        }

        private void PrintQuestionCount()
        {
            _appData.LoadServerCategoriesDev(result =>
            {
                if (result == null) return;
                
                var s = "";
                foreach (var categoryInfo in result.OrderBy(category => category.Value.OpenedFrom))
                {
                    s += $"key = '{categoryInfo.Key}', name = '{categoryInfo.Value.Name}', count = '{categoryInfo.Value.Questions.Count}'\n";
                }

                DDebug.Log($"[Categories] Questions count: \n{s}");
            });
        }
#endif
        #endregion
    }
}