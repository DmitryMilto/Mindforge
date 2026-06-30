using System;
using System.Collections;
using System.Collections.Generic;
using Client.Managers;
using Client.RemoteConfig;
using Client.Scripts.Ads;
using Client.Store;
using Client.Tools;
using Client.UI;
using DG.Tweening;
using Firebase.Crashlytics;
using RoadMap;
using Severex.Ads;
using Severex.Analytics;
using Severex.DataManager;
using Severex.FirebaseManagers;
using Severex.Legal;
using Severex.Localizations;
using Severex.Notifications;
using Severex.RemoteConfig;
using Severex.Session;
using Severex.Store;
using Severex.Tools;
using Severex.VContainer;
using Severex.Versions;
using Severex.Vibration;
using Severex.Windows;
using Severex.Wrappers.StatusBar;
using SeverexLifeOpsModule;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;


namespace Client
{
    public class InitializeInstaller : MonoBehaviour
    {
        [Inject] public WindowsManager _windowsManager;
        [Inject] public GameManager _gameManager;
        [Inject] public LifeOpsManager _lifeOpsManager;

        [SerializeField] private Splash _splash;
        [SerializeField] private WindowsConfig _windowsConfig;
        [SerializeField] private LifetimeScope _sceneContext;
        [SerializeField] private GDPRWindow _gdprWindow;
       
        
        private LifetimeScope _createdSceneContext;
        private static TriviaAdsController _triviaAdsController;

        private bool _gdprGoogleShowedEvent;
        private static bool _isTutorCompleted;

        private void Awake()
        {
            Debug.developerConsoleVisible = false;
            Debug.developerConsoleEnabled = false;
            StatusBarWrapper.Initialize();
            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                Debug.Log("...");
            });
            MainTimer.Exists();
        }

        private IEnumerator Start()
        {
            SendReleaseLog("[InitializeInstaller] Start 1 " + Time.realtimeSinceStartup);
            
            DontDestroyOnLoad(gameObject);

            Input.multiTouchEnabled = false;

            Application.targetFrameRate = 60;
            Screen.sleepTimeout = 90;
            StatusBarWrapper.SetActive(true, StatusBarTheme.Light);

            VersionManager.Initialize(1, SessionManager.SessionNumber > 1);
            
            _triviaAdsController = new TriviaAdsController(AdsManager.Platform);
            AdsManager.SetController(_triviaAdsController);
            DM.Initialize();

            AnalyticsManager.PreInitialize(
                AnalyticPlatforms.Adjust | AnalyticPlatforms.Firebase | AnalyticPlatforms.Facebook,
                AnalyticPlatforms.Firebase);

            var curLang = AppData.CurrentLanguage;
            AppData.SetCurrentLanguagePrefsOnly(curLang);
            yield return StartCoroutine(LocalizationManager.Initialize(languageSeverex:curLang));
            
#if UNITY_IOS
            var idfaEnd = true;
            if (SeverexLegal.IsIdfaNeed)
            {
                idfaEnd = false;
                SeverexLegal.OnIdfaRequested += () => { idfaEnd = true; };
                SeverexLegal.IdfaHelper.RequestIDFA();
            }

            yield return new WaitUntil(() => idfaEnd);
#endif
            
            
            SendReleaseLog("[InitializeInstaller] Start 2 " + Time.realtimeSinceStartup);

            StoreManager.Initialize(new IapController(StoreManager.Platform));
            
            if(AppData.InstallDate == DateTime.MinValue && SessionManager.IsThisFirstSession)AppData.InstallDate = DateTime.Now.Date;

            _isTutorCompleted = AppData.TutorialCompleted;


       
            
            yield return _splash.ShowLogo();


            
            SendReleaseLog("[InitializeInstaller] Start 3 " + Time.realtimeSinceStartup);
            SeverexLegal.Initialize(_gdprWindow, null, false, 
                () => RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.cmp_tcf_days),
                GameConstants.GdprAcceptValueKey,
                () =>
                {
                    _gdprWindow.gameObject.SetActive(true);
                    _gdprWindow.Show();
                },
                _ => StartCoroutine(AfterGdprAccepted()));
        }

        
        private IEnumerator AfterGdprAccepted()
        {
            
            SendReleaseLog("[InitializeInstaller] AfterGdprAccepted 1 " + Time.realtimeSinceStartup);
            
            NotificationsManager.Instance.Initialize("brainblitztrivia");
            UnityEngine.Analytics.Analytics.ResumeInitialization();

#if !NO_FIREBASE
            FirebaseManager.Initialize();
#endif
            RemoteConfigManager<RemoteKey>.OnFetchComplete += OnRemoteConfigFetched;
            RemoteConfigManager<RemoteKey>.Initialize(RemoteInfo._defaults);
            OnRemoteConfigFetched(false);

#if !NO_FIREBASE
            yield return new WaitUntil(() =>
                FirebaseManager.IsInitialized && RemoteConfigManager<RemoteKey>.IsInitialized);
#endif
            
            SendReleaseLog("[InitializeInstaller] AfterGdprAccepted 2 " + Time.realtimeSinceStartup);
            
            
            
            DDebug.Log($"[RemoteConfig] start isActivated={RemoteConfigManager<RemoteKey>.FetchedAndActivated}");
            /*if (!RemoteConfigManager<RemoteKey>.FetchedAndActivated)
            {
                DDebug.Log($"[RemoteConfig] not active, start waiting");
                var endWait = Time.realtimeSinceStartup + 3;
                yield return new WaitUntil(() =>
                    RemoteConfigManager<RemoteKey>.FetchedAndActivated || Time.realtimeSinceStartup > endWait);
            }*/
            
            _createdSceneContext = Instantiate(_sceneContext);
            _createdSceneContext.Container.Inject(this);
            
            SendReleaseLog("[InitializeInstaller] AfterGdprAccepted 3 " + Time.realtimeSinceStartup);

            DDebug.Log($"[RemoteConfig] end waiting isActivated={RemoteConfigManager<RemoteKey>.FetchedAndActivated}");

           

            yield return null;

            DDebug.Log("[AfterGdprAccepted] InitializeFirebase 1");
            // _windowsManager.SetWindowsConfig(_windowsConfig);
           

            yield return null;
            DDebug.Log("[AfterGdprAccepted] InitializeFirebase 2");
            
            AnalyticsManager.Initialize();

            yield return null;
            
            DDebug.Log("[AfterGdprAccepted] InitializeFirebase 4");
            if (SessionManager.IsThisFirstSession)
            {
                AppData.FirstShowDayStreak = true;
            }
            

            if (!PlayerPrefs.HasKey(GameConstants.Analytics.NotificationPermissionAcceptKey))
            {
                PlayerPrefs.SetInt(GameConstants.Analytics.NotificationPermissionAcceptKey, 1);
                AnalyticsManager.SendNotificationPermissionAction(
                    NotificationsManager.Instance.IsNotificationsAllowed() ? "ok" : "cancel");
            }
            DDebug.Log("[AfterGdprAccepted] InitializeFirebase 6");
            
            yield return SceneManager.LoadSceneAsync((int)Scene.Main, LoadSceneMode.Additive);
            
            InstantiateManager.Instance._lifetimeScope = LifetimeScope.Find<MainSceneLifetimeScope>();

            DDebug.Log("[AfterGdprAccepted] InitializeFirebase 7");
            yield return new WaitWhile(() => !CategoriesManager.IsReady);

            
            
            
            
            
            var isHiddenSplash = false;
            yield return _splash.HideSplash().OnComplete(() =>
            {
                isHiddenSplash = true;
                if (_isTutorCompleted)
                {
                    StatusBarWrapper.SetActive(true, StatusBarTheme.Black);
                }
            });

            DDebug.Log("[AfterGdprAccepted] InitializeFirebase 8");
            yield return new WaitWhile(() => !isHiddenSplash);
            AppData.IsHidedSplashScreen = true;
            
            SendReleaseLog("[InitializeInstaller] AfterGdprAccepted 4 " + Time.realtimeSinceStartup);

          
            
            yield return _gameManager.StartInitializeCoroutine();
            
            
           
            
            AudioManager<AudioKeys.SoundClip>.Initialize(() => RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.music),
                () => RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.sounds));
            AudioManager<AudioKeys.SoundClip>.PlayMusic();
            AudioManager<AudioKeys.SoundClip>.StartPlayBackgroundMusic();

            VibrationManager.Initialize(() => RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.vibration));

            DeepLinksManager.Instance.OnReceiveDynamicLinkHandle += OnReceiveDynamicLinkHandle;
            DeepLinksManager.Instance.CheckStartApplication();
            
            LifeOpsManager.PreInitializeClient(() =>
                    AppData.PlayerLevel >=
                    RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.event_level_need), 
                _gameManager.HasProgressInfoEvent,
                ()=> RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.event_level_need),
                () => RemoteConfigManager<RemoteKey>.GetString(RemoteKey.event_supported_languages)
            );
            LifeOpsManager.OnClickButtonInWindows +=
                () => AudioManager<AudioKeys.SoundClip>.Play(AudioKeys.SoundClip.Tap);


            #if UNITY_EDITOR
            yield return new WaitForSeconds(5);
            #endif
            Destroy(gameObject);

            SceneManager.UnloadSceneAsync((int)Scene.Initialize, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
            Resources.UnloadUnusedAssets();
        }


        private static void UpdateAdsSettings()
        {
            AdsManager.SetCustomStartInterCheckGetter(() =>
                !SessionManager.IsThisFirstSession || AppData.PlayerLevel + 1  >
                RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.inter_start));
            AdsManager.SetRewardResetInterDelay(RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.reward_inter_delay));
            AdsManager.SetDefaultInterstitialDelay(RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.inter_delay));
            AdsManager.SetAfterRewardInterDelay(RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.time_reward_inter_delay));
            AdsManager.SetCustomRewardOrInterCondition(() => new Dictionary<AdType, bool> {
                {AdType.Rewarded, !AppData.SkipReward}, {AdType.Interstitial, !AppData.SkipInter}
            });
            AdsManager.SetInterAlwaysLoad(true);
            AdsManager.OnBeforeInterstitialShow += () =>
            {
                AudioManagerHelper.Instance._sourceBackgroundMusic.volume = 0;
            };
            AdsManager.OnInterstitialClosed += (info) =>
            {
                AudioManagerHelper.Instance._sourceBackgroundMusic.volume = 0.3f;
            };
            
            AdsManager.OnBeforeRewardShow += () =>
            {
                AudioManagerHelper.Instance._sourceBackgroundMusic.volume = 0;
            };
            AdsManager.OnRewardedClosed += (info) =>
            {
                AudioManagerHelper.Instance._sourceBackgroundMusic.volume = 0.3f;
            };

            _triviaAdsController.SetInterstitialPlacements();
            _triviaAdsController.SetCustomInterstitialDelays();
            AdsManager.ActivateAds();
            
            _triviaAdsController.IsReadyToShowBanner = true;
            _triviaAdsController.SetEnableBanner(RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.ads_on_banners));
            AdsManager.SetBannerActive(RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.ads_on_banners) && _isTutorCompleted);
        }
        

        private void OnRemoteConfigFetched(bool isFetched)
        {
            RemoteInfo.CheckAb(isFetched);
            _triviaAdsController.OnRemoteConfigFetched(isFetched);
            UpdateAdsSettings();

            if (!isFetched) return;

            InAppMessagingManager.SetInAppMEnabled(RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.in_app_messaging_enabled));
            
            AudioManager<AudioKeys.SoundClip>.OnFetchComplete(
                () => RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.music),
                () => RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.sounds));
        }

        
        

        private static void OnReceiveDynamicLinkHandle(string type, Dictionary<string, string> query)
        {
            DDebug.Log($"[InitializeInstaller] OnReceiveDynamicLinkHandle type is {type}");
            if (type != "notification") return;
            query.TryGetValue("key", out var key);
            query.TryGetValue("notification_time", out var notificationTime);

            AnalyticsManager.NotificationOpen(key, notificationTime);
        }
        
        
        private static void SendReleaseLog(string message)
        {
             //Debug.Log(message);
        }
        
    }
}