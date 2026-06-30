using System;
using System.Text;
using Client;
using Client.FileManager;
using Client.RemoteConfig;
using Client.UI;
using Client.Windows;
using DG.Tweening;
using Severex.Ads;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Session;
using Severex.Store;
using Severex.Tools;
using Severex.Tools.Extensions;
using Severex.Vibration;
using Severex.Windows;
using Severex.Wrappers.StatusBar;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

public class SettingsWindow : BaseWindowAnimatedPosAlpha
{
#if UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern string get_build_number();
#endif

    [Inject] public AppData _appData;

    [SerializeField] private LanguageIcons _languageIcons;

    [Header("MainPanel")] 
    [SerializeField] private Button _soundsButton;
    [SerializeField] private ASwitcher _soundsButtonSwitcher;
    [SerializeField] private Button _musicButton;
    [SerializeField] private ASwitcher _musicButtonSwitcher;
    [SerializeField] private Button _vibrationButton;
    [SerializeField] private ASwitcher _vibrationButtonSwitcher;

    [Header("Additional panel")] 
    [SerializeField] private Button _inputNicknameButton;
    [SerializeField] private SettingsLanguageButton _languageButton;
    [SerializeField] private BotSelectProfileView _userView;
    [SerializeField] private TextMeshProUGUI _nickName;
    [SerializeField] private SettingsButton _faqButton;
    [SerializeField] private SettingsButton _restoreButton;
    [SerializeField] private GameObject _restoreButtonLine;
    [SerializeField] private SettingsButton _aboutButton;
    
    [SerializeField] private Button _removeAdsButton;
    [SerializeField] private Button _removeAdsButton2;
    [SerializeField] private Button _contactButton;
    [SerializeField] private Button _moreGamesButton;
    [SerializeField] private Button _moreGamesButton2;
    [SerializeField] private Button _exitButton;

    [SerializeField] private GameObject _languageBtn;
    [SerializeField] private GameObject _languageLine;

    [Header("Stupid verstka elements")] 
    [SerializeField] private GameObject _bottomPanel1Element;
    [SerializeField] private GameObject _bottomPanel2Elements;
    [SerializeField] private GameObject _bottomPanel1ElementsAndroid;
    [SerializeField] private GameObject _bottomSpace;
    [SerializeField] private GameObject _vibrationPanel;
    [SerializeField] private ASwitcher _musicBgSwitcher;

    private const string LanguageKeyTemplate = "settings_wnd_language_btn";

    private Action _onClose;
    private bool _isLangBtnOn;

    private void Start()
    {
        _soundsButton.onClick.AddListener(() =>
        {
            _soundsButtonSwitcher.SetState(!AudioManager<AudioKeys.SoundClip>.SoundsEnabled);
            AudioManager<AudioKeys.SoundClip>.SetSoundsEnabled(!AudioManager<AudioKeys.SoundClip>.SoundsEnabled);
        });
        _musicButton.onClick.AddListener(() =>
        {
            _musicButtonSwitcher.SetState(!AudioManager<AudioKeys.SoundClip>.MusicEnabled);
            AudioManager<AudioKeys.SoundClip>.SetMusicEnabled(!AudioManager<AudioKeys.SoundClip>.MusicEnabled);
        });

        _vibrationButton.onClick.AddListener(() =>
        {
            _vibrationButtonSwitcher.SetState(!VibrationManager.EnabledSettings);
            VibrationManager.SetEnabledSettings(!VibrationManager.EnabledSettings);
        });
        _restoreButton.AddListener(OnClickRestore);
        _faqButton.AddListener(OnClickFAQ);
        
        _removeAdsButton.onClick.AddListener(OnClickRemoveAds);
        _removeAdsButton2.onClick.AddListener(OnClickRemoveAds);
        _contactButton.onClick.AddListener(OnClickContact);
        _moreGamesButton.onClick.AddListener(OpenMoreGamesWebView);
        _moreGamesButton2.onClick.AddListener(OpenMoreGamesWebView);
       
        _inputNicknameButton.onClick.AddListener(OnClickNickname);
        _languageButton.AddListener(OnClickLanguage);
        _exitButton.onClick.AddListener(() =>
        {
            var placement = GameConstants.AdsPlacement.SettingsClose;
            if (RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.settings_inter))
            {
                WhiteScreen.Instance.Show(() =>
                {
                    _windowsManager.CloseFast(this);
                    AdsManager.ShowInterstitial(placement, (res) =>
                    {
                        WhiteScreen.Instance.Hide(() =>
                        {
                            _onClose?.Invoke();
                            _onClose = null;
                        });
                    });
                });
            }
            else
            {
                CloseAnimation();
            }



            void CloseAnimation()
            {
                Close(() =>
                {
                    _onClose?.Invoke();
                    _onClose = null;
                });
            }

            
        });
        
        _aboutButton.AddListener(() => Close(() => _windowsManager.OpenWindow<AboutWindow>()));
    }
    
    

    public void Initialize(Action onClose = null,bool isLangButtonOn = true)
    {
#if UNITY_IOS
        _restoreButton.gameObject.SetActive(true);
        _restoreButtonLine.SetActive(true);
#endif
        
        UpdateRemoveAdsButtonsView();

        _isLangBtnOn = isLangButtonOn;
        _musicButtonSwitcher.SetState(AudioManager<AudioKeys.SoundClip>.MusicEnabled);
        _soundsButtonSwitcher.SetState(AudioManager<AudioKeys.SoundClip>.SoundsEnabled);
        _vibrationButtonSwitcher.SetState(VibrationManager.EnabledSettings);
        
        _languageBtn.SetActive(_isLangBtnOn);
        _languageLine.SetActive(_isLangBtnOn);

        _onClose = onClose;

        if (VibrationManager.IsSupport())
        {
            _vibrationPanel.SetActive(true);
            _musicBgSwitcher.SetState(true);
        }
        else
        {
            _vibrationPanel.SetActive(false);
            _musicBgSwitcher.SetState(false);
        }

        _userView.Initialize(_appData.GetPlayerViewInfo(), APlayerView.StateBotView.none);
        _nickName.text = AppData.PlayerName;

        var currentLanguage = AppData.CurrentLanguage;
        _languageButton.Initialize(string.Format(LanguageKeyTemplate.Translate(),
                string.Format(GameConstants.Localization.LanguageNameKey, (int)currentLanguage).Translate()));
        _languageButton.Select(true);
    }

    private void UpdateRemoveAdsButtonsView()
    {
        #if UNITY_IOS
        _bottomPanel1Element.gameObject.SetActive(StoreManager.IsNoAds);
        _bottomPanel2Elements.gameObject.SetActive(!StoreManager.IsNoAds);
        _bottomPanel1ElementsAndroid.gameObject.SetActive(false);
        _bottomSpace.gameObject.SetActive(true);
        #endif
        
        #if UNITY_ANDROID
        _bottomPanel1Element.gameObject.SetActive(false);
        _bottomPanel2Elements.gameObject.SetActive(false);
        _bottomPanel1ElementsAndroid.gameObject.SetActive(!StoreManager.IsNoAds);
        _bottomSpace.gameObject.SetActive(!StoreManager.IsNoAds);
        #endif
    }

    private void OnClickRestore()
    {
        StoreManager.RestorePurchases();
    }

    private void OnClickFAQ()
    {
        _windowsManager.OpenWindow<TutorialWindow>().Initialize(GameConstants.TutorialPlacement.Settings, null, null);
        StatusBarWrapper.SetActive(true, StatusBarTheme.Light); 
    }

    private void OnClickNickname()
    {
        IsShadowWaitNewWindow = true;
        Close(() => { _windowsManager.OpenWindow<SelectProfileWindow>().Initialize(_isLangBtnOn); });
    }

    private void OnClickRemoveAds()
    {
        if (!NetworkConnectionChecker.IsConnected || !StoreManager.IsInitialized)
        {
            _windowsManager.OpenWindow<OopsWindow>().Initialize(OnClickRemoveAds,null,
                GameConstants.Analytics.Params.NoInternerKey);
            return;
        }

        _windowsManager.OpenWindow<LoadingWindow>();

        StoreManager.BuyProduct(GameConstants.Products.RemoveAdsKey, GameConstants.PurchasePlacement.Settings,
            new BuyProductSink(GameConstants.Analytics.Params.NoAdsKey, GameConstants.Products.RemoveAdsKey),
            new[]
            {
                new BuyProductSource(GameConstants.Analytics.Params.NoAdsKey, GameConstants.Products.RemoveAdsKey,
                    GameConstants.Analytics.Params.UnitKey, 1)
            },
            OnBoughtRemoveAds);
    }

    private void OnBoughtRemoveAds(bool success)
    {
        UpdateRemoveAdsButtonsView();
        _windowsManager.Close<LoadingWindow>();
    }
    private void OpenMoreGamesWebView()
    {
        if (NetworkConnectionChecker.IsConnected)
        {
            AnalyticsManager.MoreAppsAction("settings");
            _windowsManager.OpenWindow<MoreGamesWebViewWindow>().Initialize();
        }
        else
        {
            _windowsManager.OpenWindow<OopsWindow>().Initialize(OpenMoreGamesWebView,
                null,
                GameConstants.Analytics.Params.NoInternerKey);
        }
    }

    private void OnClickContact()
    {
        if (AppData.PrivacyPoliceAccepted)
        {
            OpenMail();
        }
        else
        {
            _windowsManager.OpenWindow<PrivacyPoliceWindow>().Initialize(OpenMail);
        }



        void OpenMail()
        {
            Application.OpenURL(GetMailUrl());
        }
       

        string GetMailUrl()
        {
            string email = "support@severex.io";
            string subject = Application.productName.UrlEscape();
            string body = MakeBody().UrlEscape();
            string fullPath = "mailto:" + email + "?subject=" + subject + "&body=" + body;
            return fullPath;
        }

        string MakeBody()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("\n\n\n\n\n------DO NOT DELETE------\n");
            sb.Append("UTC Time: " + DateTime.UtcNow.ToString("G") + "\n");
            sb.Append("OS: " + SystemInfo.operatingSystem + "\n");
            sb.Append("Device Type: " + SystemInfo.deviceType + "\n");
            sb.Append("Device Model: " + SystemInfo.deviceModel + "\n");
            sb.Append("Device ID: " + SystemInfo.deviceUniqueIdentifier + "\n");
            sb.Append($"App Version: {Application.version}({GetBuildNumber()})\n");
            sb.Append("Session ID: " + SessionManager.SessionID + "\n");
            sb.Append("-------------------------");
            return sb.ToString();
        }
    }

    private static string GetBuildNumber()
    {
#if UNITY_IOS && !UNITY_EDITOR
        return get_build_number();
#elif UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaClass contextCls = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject context = contextCls.GetStatic<AndroidJavaObject>("currentActivity"); 
        AndroidJavaObject packageMngr = context.Call<AndroidJavaObject>("getPackageManager");
        string packageName = context.Call<string>("getPackageName");
        AndroidJavaObject packageInfo = packageMngr.Call<AndroidJavaObject>("getPackageInfo", packageName, 0);
        return packageInfo.Get<int>("versionCode").ToString();
#elif UNITY_EDITOR
        return PlayerSettings.Android.bundleVersionCode.ToString();
#endif
    }

    private void OnClickLanguage()
    {
        IsShadowWaitNewWindow = true;
        Close(() =>
        {
            _windowsManager.OpenWindow<LanguagesWindow>().Initialize(_onClose);
            _onClose = null;
        });
    }
    

    public override void OnHided()
    {
        base.OnHided();

        _languageButton.Dispose();
    }
    
}