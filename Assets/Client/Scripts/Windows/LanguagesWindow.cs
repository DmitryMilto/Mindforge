using System;
using Client.FileManager;
using Client.UI;
using DG.Tweening;
using Severex.Localizations;
using Severex.Tools;
using Severex.Tools.Extensions;
using Severex.Windows;
using UnityEngine;

namespace Client.Windows
{
    public class LanguagesWindow : BaseWindowAnimatedPos
    {
        [SerializeField] private LanguageIcons _languageIcons;
        [SerializeField] private SettingsLanguageButton[] _languageButtons;

        private Action _onCloseSettingsWindow;

        public void Initialize(Action onCloseStg = null)
        {
            //_onCloseSettingsWindow = (Action)onCloseStg?.Clone();
            _onCloseSettingsWindow = onCloseStg;
            
            var currentLanguage = AppData.CurrentLanguage;
            var supportLanguages = AppData.SupportLanguages;
            for (var i = 0; i < _languageButtons.Length; i++)
            {
                var button = _languageButtons[i];


                var state = i == 0 ? SettingsButtonState.top :
                    i == _languageButtons.Length-1 ? SettingsButtonState.bottom : SettingsButtonState.middle;
                button.SetState(state);
                
                var lang = supportLanguages[i];
                var LanguageNameKey = GameConstants.Localization.LanguageNameKey;
                button.Initialize(string.Format(LanguageNameKey, (int)lang).Translate());

                if (currentLanguage == lang) button.Select(true);
                else button.AddListener(() => SelectLanguage(lang));

                button.gameObject.SetActive(true);
            }
        }

        private void SelectLanguage(SystemLanguageSeverex language)
        {
            DDebug.Log($"[{this}] : SelectLanguage : {language}");
            Close(() => { _windowsManager.OpenWindow<LanguageWindows>().Initialize(language,_onCloseSettingsWindow); });
        }

        public override Sequence Close()
        {
            return Close(() => { _windowsManager.OpenWindow<SettingsWindow>().Initialize(_onCloseSettingsWindow); });
        }

        public override void OnHided()
        {
            base.OnHided();

            for (var i = 0; i < _languageButtons.Length; i++)
            {
                var btn = _languageButtons[i];
                btn.Dispose();
                btn.Button.onClick.RemoveAllListeners();
                btn.gameObject.SetActive(false);
            }
        }
    }
}