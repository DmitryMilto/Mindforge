using Client.Core;
using Client.Managers;
using Client.RemoteConfig;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Tabs;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Client.Windows
{
    public class GameWindow : BaseWindowAnimatedMultiple
    {
        [Inject] private GameManager _gameManager;

        [Header("Top Panel:")] 
        [SerializeField] private Button _backButton;
        [SerializeField] private Button _settingsButton;

        [Header("Content:")] 
        [SerializeField] private Field _field;
        
        [SerializeField] private ChristmasLightsAnimation _christmasLightsAnimation;
        

        [Header("Dev:")] 
        [SerializeField] private GameObject _devPanel;
        [SerializeField] private Button _completeQuestionBtn;
        [SerializeField] private Button _failQuestionBtn;
        
        

        public Field Field => _field;

        private bool _needStartGameOnShowedWindow;

        private void Start()
        {
            _gameManager.OnEndStep += OnStepEnd;
            _backButton.onClick.AddListener(OnClickBackButton);
            _settingsButton.onClick.AddListener(OnClickSettingsWindow);
            
#if RT_DEV
            _completeQuestionBtn.onClick.AddListener(OnClickCompleteDev);
            _failQuestionBtn.onClick.AddListener(OnClickFailDev);
#endif
        }

        public void Initialize(bool needGameStartAfterShow = true)
        {
            _needStartGameOnShowedWindow = needGameStartAfterShow;
            _backButton.interactable = true;
            _settingsButton.interactable = true;

            if (RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.christmas_on))
            {
                _christmasLightsAnimation.StartAnimation();
                _christmasLightsAnimation.gameObject.SetActive(true);
            }
            else
            {
                _christmasLightsAnimation.gameObject.SetActive(false);
            }

#if RT_DEV
            _devPanel.SetActive(true);
#endif
        }

        private void OnStepEnd(bool res)
        {
            _backButton.interactable = false;
            _settingsButton.interactable = false;
        }

#if RT_DEV
        private void OnClickCompleteDev()
        {
            _gameManager.CompleteQuestion(true);
        }

        private void OnClickFailDev()
        {
            _gameManager.CompleteQuestion(false);
        }
#endif

        public override void OnShowed()
        {
            base.OnShowed();
          
            if(_needStartGameOnShowedWindow)_gameManager.StartGame();
        }

        public override void OnHided()
        {
            base.OnHided();
            _christmasLightsAnimation.Dispose();
        }


        private void OnClickBackButton()
        {
            _gameManager.OnClickBackToMenu();
        }

        private void OnClickSettingsWindow()
        {
            _gameManager.SetPauseGameplay(true);
            _windowsManager.OpenWindow<SettingsWindow>().Initialize(() => _gameManager.SetPauseGameplay(false),false);

            if (AnalyticsManager.GameMode == GameMode.Event)
            {
                var progress = _gameManager.LevelProgressEvent;
                if ( progress != null)
                {
                    AnalyticsManager.SettingsScreenShow(progress.Category, progress.IsPremium,
                        progress.Questions[progress.QuestionId].Key, progress.QuestionId + 1, progress.Timer);
                }
            }
            else
            {
                var progress = _gameManager.LevelProgress;
                if ( progress != null)
                {
                    AnalyticsManager.SettingsScreenShow(progress.Category, progress.IsPremium,
                        progress.Questions[progress.QuestionId].Key, progress.QuestionId + 1, progress.Timer);
                }
            }
        }
    }
}