using System;
using Client.FileManager;
using Client.Tools;
using DG.Tweening;
using Severex.Analytics;
using Severex.Localizations;
using Severex.Tools;
using Severex.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Windows
{
    public class LanguageWindows : BaseWindowAnimatedPos
    {
        [SerializeField] private LanguageIcons _languageIcons;
        
        [SerializeField] private Button _acceptButton;

        private SystemLanguageSeverex _newLang;
        
        private Action _onCloseSettingsWindow;

        private void Start()
        {
            _acceptButton.onClick.AddListener(ChangeLanguage);
        }

        public void Initialize(SystemLanguageSeverex newLanguage,Action onCloseStg = null)
        {
            //_onCloseSettingsWindow = (Action)onCloseStg?.Clone();
            _onCloseSettingsWindow = onCloseStg;
            
            _newLang = newLanguage;
        }

        private void ChangeLanguage()
        {
            if (!NetworkConnectionChecker.IsConnected)
            {
                _windowsManager.OpenWindow<OopsWindow>().Initialize(ChangeLanguage, () => Close(),
                    GameConstants.Analytics.Params.NoInternerKey);
                return;
            }

            var oldLanguage = AppData.CurrentLanguage;
            AppData.CurrentLanguage = _newLang;
            AnalyticsManager.ChangeLanguage(oldLanguage.ToAnalyticString(), _newLang.ToAnalyticString());
            Close(() =>
            {
                _windowsManager.OpenWindow<LevelLoaderWindow>();
                DOTween.Sequence()
                    .AppendInterval(4)
                    .Append(_windowsManager.Close<LevelLoaderWindow>())
                    .AppendCallback(() => _windowsManager.OpenWindow<SettingsWindow>().Initialize(_onCloseSettingsWindow));
            });
        }
        
        public override Sequence Close()
        {
            return Close(() => { _windowsManager.OpenWindow<LanguagesWindow>().Initialize(_onCloseSettingsWindow); });
        }

        public override void OnHided()
        {
            base.OnHided();

            _newLang = SystemLanguageSeverex.Unknown;
        }
    }
}