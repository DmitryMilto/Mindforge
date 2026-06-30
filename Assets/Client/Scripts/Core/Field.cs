using System;
using System.Collections.Generic;
using System.Linq;
using Client.Core.Boosters;
using Client.Data;
using Client.UI;
using DG.Tweening;
using Severex.Localizations;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Core
{
    public class Field : MonoBehaviour
    {
        [SerializeField] private LivesPanel _livesPanel;
        [SerializeField] private CrystalPanel _crystalPanel;

        [Header("Question:")] [SerializeField] private QuestionView _questionView;

        [Header("Boosters:")] [SerializeField] private BoosterView[] _boosterViews;
        [SerializeField] private CanvasGroup _boostersCanvasGroup;

        [Header("Answers:")] [SerializeField] private AnswerButton[] _answerButtons;

        [Header("Timer:")] [SerializeField] private QuestionTimerView _questionTimer;

        [Header("Continue Button:")] [SerializeField]
        private Button _continueButton;

        [SerializeField] private Image _animationBg;
        [SerializeField] private CanvasGroup _continueButtonCanvasGroup;
        [SerializeField] private Button _continueScreenButton;

        [Header("Animation")] [SerializeField] private QuestionAnimation _questionAnimation;
        [SerializeField] private BoostersAnimator _boostersAnimator;

        [Header("Dev:")] [SerializeField] private CanvasGroup _devPanelCanvasGroup;

        public QuestionTimerView QuestionTimer => _questionTimer;
        public BoostersAnimator BoostersAnimator => _boostersAnimator;

        public event Action OnPrepared;
        public event Action<int> OnSelectAnswer;

        private List<string> _allAnswers;
        private AppData _appData;

        private bool _loading;
        private Action _onContinueBtnClick;
        private bool _isEvent;

        public void Initialize(QuestionInfo questionInfo, string categoryKey, List<string> answers, string[] hideWords,
            Dictionary<string, int> rightAnswerChance, AppData appData, Action onContinueBtnClick,bool isEvent)
        {
            _questionAnimation.PrepareAnimation();
            _questionView.Initialize(PrepareQuestionViewInfo(categoryKey, questionInfo,isEvent));
            _appData = appData;
            _livesPanel.OnActivate();
            _onContinueBtnClick = onContinueBtnClick;
            InitializeBottomPanel();
            SetActiveInput(true);
            InitializeBoosteView(hideWords != null, rightAnswerChance != null);


            if (isEvent)
            {
                if (!string.IsNullOrEmpty(questionInfo.Image))
                {
                    _loading = true;
                    _appData.LoadQuestionPreviewEvent(questionInfo.Key,questionInfo.Image ,SetTexture);
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(questionInfo.Image))
                {
                    _loading = true;
                    _appData.LoadQuestionPreview(categoryKey, questionInfo.Key,questionInfo.Image ,SetTexture);
                }
            }
            

            SetAnswers(answers, hideWords);
            if (rightAnswerChance != null) SetAnswersPercent(rightAnswerChance, true);

            OnPrepared?.Invoke();

#if RT_DEV
            _devPanelCanvasGroup.interactable = true;
#endif
        }
        
        private void InitializeBottomPanel()
        {
            foreach (var boosterView in _boosterViews)
            {
                boosterView.gameObject.SetActive(true);
            }

            _boostersCanvasGroup.alpha = 1;
            _boostersCanvasGroup.interactable = true;

            _continueButton.onClick.RemoveListener(OnClickContinue);
            _continueButton.onClick.AddListener(OnClickContinue);
            _continueButton.gameObject.SetActive(false);
            _continueButtonCanvasGroup.alpha = 0;
            _continueButtonCanvasGroup.interactable = false;

            _continueScreenButton.onClick.RemoveListener(OnClickContinue);
            _continueScreenButton.onClick.AddListener(OnClickContinue);
            _continueScreenButton.gameObject.SetActive(false);

            _animationBg.fillAmount = 0;
        }

        private void InitializeBoosteView(bool hasHideWords, bool hasRightAnswerPercent)
        {
            foreach (var boosterView in _boosterViews)
            {
                if (boosterView.CurrencyType == CurrencyType.HalfAnswers && hasHideWords)
                    boosterView.SetActiveInput(false);
                else if (boosterView.CurrencyType == CurrencyType.PeopleVoice && hasRightAnswerPercent)
                    boosterView.SetActiveInput(false);

                else boosterView.SetActiveInput(true);
            }
        }

        private void OnClickContinue()
        {
            _onContinueBtnClick?.Invoke();
        }

        private QuestionViewInitData PrepareQuestionViewInfo(string category, QuestionInfo questionInfo,bool isEvent)
        {
            return new QuestionViewInitData()
            {
                CategoryKey = category,
                IsHasImage = !string.IsNullOrEmpty(questionInfo.Image),
                Question = questionInfo.Question,
                IsEvent = isEvent,
                ColorOfQuestion = questionInfo.ColorHEX
            };
        }

        private void SetAnswers(List<string> answers, string[] hideWords)
        {
            _allAnswers = answers;
            for (var i = 0; i < _answerButtons.Length; i++)
            {
                var id = i;
                if (id < answers.Count)
                {
                    _answerButtons[id].gameObject.SetActive(true);
                    _answerButtons[id].Initialize(id, answers[id], hideWords, OnClick);
                }
                else
                {
                    _answerButtons[id].gameObject.SetActive(false);
                }
            }
        }

        public void SetAnswersPercent(int[] percents, bool fast = false)
        {
            for (var i = 0; i < percents.Length; i++)
            {
                _answerButtons[i].PrepareAnswersPercent(percents[i]);
                if (fast) _answerButtons[i].ShowPercent();
            }
        }

        public void SetAnswersPercent(Dictionary<string, int> percents, bool fast = false)
        {
            foreach (var percent in percents)
            {
                var button = _answerButtons.FirstOrDefault(answerButton => answerButton.GetAnswer == percent.Key);
                if (button != null)
                {
                    button.PrepareAnswersPercent(percent.Value);
                    if (fast) button.ShowPercent();
                }
            }
        }

        private void SetTexture(Texture2D texture)
        {
            if (!_loading) return;

            _questionView.SetImageActive(texture);
        }

        private void DisposeAnswerButtons()
        {
            for (var i = 0; i < _answerButtons.Length; i++)
            {
                _answerButtons[i].Dispose();
            }
        }

        private void OnClick(int id)
        {
            OnSelectAnswer?.Invoke(id);
        }

        public void SetButtonState(int id, AnswerButton.AnswerSelectState state)
        {
            _answerButtons[id].SetState(state);
        }

        public Tween PulseAnswersBtnAnimation(int id, AnswerButton.AnswerSelectState state)
        {
            var seq = DOTween.Sequence();

            seq.Append(_answerButtons[id].PulseAnimation(() => _answerButtons[id].SetState(state)));

            return seq;
        }


        public Tween QuestionAnimation(QuestionAnimation.QuestionAnimationType type)
        {
            var seq = DOTween.Sequence();
            seq.AppendCallback(() =>
            {
                if (type == global::QuestionAnimation.QuestionAnimationType.brokeHeart)
                {
                    SetLivesPanelUpdatingEnabled(true);
                    _livesPanel.UpdateView(CurrencyType.Life);
                }
            });

            seq.Append(_questionAnimation.GetAnimation(type));

            return seq;
        }

        public void SetLivesPanelUpdatingEnabled(bool state)
        {
            _livesPanel.SetUpdatingEnabledState(state);
        }

        public void UpdateLivesPanelView()
        {
            _livesPanel.SetUpdatingEnabledState(true);
            _livesPanel.UpdateView(CurrencyType.Life);
            _livesPanel.SetUpdatingEnabledState(false);
        }

        public Tween PercentsAnimation()
        {
            var sequence = DOTween.Sequence();
            for (var i = 0; i < _allAnswers.Count; i++)
            {
                sequence.Join(_answerButtons[i].StartAnswersPercentAnimation());
            }

            return sequence;
        }

        public Tween ContinueButtonAnimation(float duration)
        {
            var sequence = DOTween.Sequence();
            sequence.AppendCallback(() =>
            {
                _boostersCanvasGroup.interactable = false;
                _continueButtonCanvasGroup.interactable = false;
                _continueButton.gameObject.SetActive(true);
                _continueScreenButton.gameObject.SetActive(true);
            });
            sequence.Append(_boostersCanvasGroup.DOFade(0, 0.5f));
            sequence.Append(_continueButtonCanvasGroup.DOFade(1, 0.5f));
            sequence.AppendCallback(() => { _continueButtonCanvasGroup.interactable = true; });
            sequence.Append(_animationBg.DOFillAmount(1, duration).SetEase(Ease.Linear));

            return sequence;
        }

        public AnswerButton[] GetButtons()
        {
            return _answerButtons.Where(button => button.gameObject.activeSelf).ToArray();
        }


        public void SetActiveInput(AnswerButton button, bool active)
        {
            button.SetActiveInput(active);
        }


        public void SetActiveInput(bool active)
        {
#if RT_DEV
            _devPanelCanvasGroup.interactable = active;
#endif

            for (var i = 0; i < _answerButtons.Length; i++)
            {
                if (!_answerButtons[i].isActiveAndEnabled) continue;

                SetActiveInput(_answerButtons[i], active);
            }

            foreach (var boosterView in _boosterViews)
            {
                boosterView.SetActiveInput(active);
            }
            
            _livesPanel.SetActiveInput(active);
            _crystalPanel.SetActiveInput(active);
        }

        public void Dispose()
        {
            _boostersAnimator.StopAll();
            _questionView.Dispose();
            _continueButton.onClick.RemoveListener(OnClickContinue);
            _continueScreenButton.onClick.RemoveListener(OnClickContinue);

            _loading = false;

            DisposeAnswerButtons();

            _livesPanel.OnDeactivate();

            _appData = null;
            _allAnswers = null;
            _onContinueBtnClick = null;
        }
    }
}