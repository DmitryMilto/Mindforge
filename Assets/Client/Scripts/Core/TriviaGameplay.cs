using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Client.Core.Boosters;
using Client.Managers;
using Client.RemoteConfig;
using Client.UI;
using DG.Tweening;
using Firebase.Crashlytics;
using Severex;
using Severex.Analytics;
using Severex.RemoteConfig;
using Severex.Tools;
using Severex.Tools.Extensions;
using Severex.Vibration;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Client.Core
{
    public class TriviaGameplay : AGameplay, IBoosterGameplay,IPausebleGameplay
    {
        #region Main

        private GameManager _gameManager;
        private BoostersManager _boostersManager;
        private AppData _appData;
        private Field _field;
        

        private int _rightAnswerId;
        private int _userAnswerId;
        private bool _isFastAnswer = true;

        private Sequence _endGameAnimation;
        private List<string> _allAnswers;

        public bool IsFastAnswer => _isFastAnswer;

        private CurrentLevelProgress _currentLevelProgress =>
            IsLifeOpsEvent ? _gameManager.LevelProgressEvent : _gameManager.LevelProgress;

        public TriviaGameplay(GameManager gameManager, Field field, BoostersManager boostersManager,
            AppData appData)
        {
            DDebug.Log("[TriviaGameplay] Create gameplay");
            _gameManager = gameManager;
            _boostersManager = boostersManager;
            _appData = appData;
            _field = field;

            _field.OnSelectAnswer += OnSelectedAnswer;
            _boostersManager.OnClickedBooster += OnClickBooster;

            InitializeBoosters();
            InitializeTimer();
        }

        public override void Prepare()
        {
            base.Prepare();
            _field.Dispose();

            var currentQuestion = _currentLevelProgress.Questions[_currentLevelProgress.QuestionId];
            PrepareAnswers(currentQuestion.Wrong, currentQuestion.Right);

            _field.Initialize(currentQuestion, _currentLevelProgress.Category, _allAnswers,
                _currentLevelProgress.HideWords, _currentLevelProgress.RightAnswerChance, _appData, () =>
                {
                    _endGameAnimation?.Complete(true);
                },IsLifeOpsEvent);

            PrepareBoosters();
            PrepareTimer();

            _isFastAnswer = true;
            MainTimer.Subscribe(GameConstants.TimerKey.FastAnswer, (() => _isFastAnswer = false),
                DateTime.Now.AddSeconds(5));

            if (_currentLevelProgress.IsStarted[_currentLevelProgress.QuestionId]) return;
            
            AnalyticsManager.StartQuestion(_currentLevelProgress.Category, _currentLevelProgress.IsPremium,
                currentQuestion.Key, _currentLevelProgress.QuestionId + 1);
                
            _currentLevelProgress.IsStarted[_currentLevelProgress.QuestionId] = true;
            _userAnswerId = -1;//don't select answer
        }
        

        private void PrepareAnswers(string[] wrong, string right)
        {
            _allAnswers ??= new List<string>();
            _allAnswers.Clear();
            var correctlyWrong = ValidateWrongAnswers(wrong);
            _allAnswers.AddRange(correctlyWrong);
            _allAnswers.Add(right);

            _allAnswers = _allAnswers.GetShuffled();
            _rightAnswerId = _allAnswers.FindIndex(answer => answer == right);
        }

        private string[] ValidateWrongAnswers(string[] wrong)
        {
            if (wrong.Length == 3) return wrong;
            Crashlytics.LogException(new Exception($"[Trivia Gameplay] Count of wrong answers != 3. Real count is {wrong.Length}"));
            if (wrong.Length > 3)
            {
                string[] res = new string[3];
                for (int i = 0; i < 3; i++)
                {
                    res[i] = wrong[i];
                }

                return res;
            }

            return wrong;

        }

        private int[] PrepareAnswersPercent(int minValue, int maxValue, int numElements)
        {
            const int maxSumValue = 100;
            var percents = new List<int>(numElements)
            {
                Random.Range(minValue, maxValue)
            };

            var isValid = false;
            while (!isValid)
            {
                var firstValue = percents[0];
                percents.Clear();
                percents.Add(firstValue);
                
                for (var i = 1; i < numElements; i++)
                {
                    if (i < numElements - 1)
                    {
                        int nextValue;
                        do
                        {
                            nextValue = Random.Range(1, maxSumValue - percents.Sum());
                        } while (nextValue >= percents[0]);

                        percents.Add(nextValue);
                    }
                    else
                    {
                        var lastValue = maxSumValue - percents.Sum();
                        if (lastValue >= percents[0]) continue;
                        
                        percents.Add(lastValue);
                        isValid = true;
                    }
                }
            }

            var result = new int[percents.Count];
            
            result[_rightAnswerId] = percents[0];
            percents.RemoveAt(0);
            
            percents = percents.GetShuffled();
            
            for (var i = 0; i < numElements; i++)
            {
                if (i == _rightAnswerId) continue;
            
                result[i] = percents[0];
                percents.RemoveAt(0);
            }
            
            percents.Clear();
            
            return result;
        }

        public override void Start()
        {
            base.Start();

            StartTimer();

            _isFastAnswer = true;
            MainTimer.Subscribe(GameConstants.TimerKey.FastAnswer, (() => _isFastAnswer = false),
                DateTime.Now.AddSeconds(5));
        }

        private void OnSelectedAnswer(int answerId)
        {
            _field.SetActiveInput(false);

            var currentQuestion = _currentLevelProgress.Questions[_currentLevelProgress.QuestionId];

            var isRightAnswer = answerId == _rightAnswerId;
            _userAnswerId = answerId;
            if (isRightAnswer)
            {
                //_field.SetButtonState(answerId, AnswerButton.AnswerSelectState.Right);
                DDebug.LogWarning($"[Core] You're right! Right answer is: {currentQuestion.Right}");
            }
            else
            {
                //_field.SetButtonState(answerId, AnswerButton.AnswerSelectState.Wrong);
                //_field.SetButtonState(_rightAnswerId, AnswerButton.AnswerSelectState.Right);
                DDebug.LogWarning(
                    $"[Core] You're wrong! Your answer is: {_allAnswers[answerId]}, Right answer is: {currentQuestion.Right}");
            }
            _field.SetButtonState(answerId,AnswerButton.AnswerSelectState.Selected);

            AnalyticsManager.EndQuestion(_currentLevelProgress.Category, _currentLevelProgress.IsPremium,
                currentQuestion.Key, _currentLevelProgress.QuestionId + 1, _currentLevelProgress.Timer,
                true, _allAnswers[answerId], isRightAnswer);

            EndStep(isRightAnswer);
        }

        public override void EndStep(bool success)
        {
            _currentLevelProgress.QuestionId++;
            
            _currentLevelProgress.HideWords = null;
            _currentLevelProgress.RightAnswerChance = null;
            
            MainTimer.Unsubscribe(GameConstants.TimerKey.FastAnswer);
            StopTimer();
            
            _field.BoostersAnimator.StopAll();
            
            base.EndStep(success);
        }

        private Tween StartPercentAnimation()
        {
            var sequence = DOTween.Sequence();
            sequence.Append(_field.PercentsAnimation());
            return sequence;
        }

        public void EndGameWithAnimation(Action onComplete,bool isNeedQuestionAnimation = true)
        {
            _endGameAnimation?.Kill();
            _endGameAnimation = DOTween.Sequence();
            if (!_usedBoosters.Contains(CurrencyType.PeopleVoice))
            {
#if RT_DEV
                _field.SetAnswersPercent(PrepareAnswersPercent(DevMenu.AnswerPercentMin, DevMenu.AnswerPercentMax,
                    _allAnswers.Count));
#else      
                _field.SetAnswersPercent(PrepareAnswersPercent(40, 95, _allAnswers.Count));
#endif
                
                _endGameAnimation.Append(StartPercentAnimation());
            }
            
            if (_rightAnswerId == _userAnswerId)
            {
                _endGameAnimation.Append(_field.PulseAnswersBtnAnimation(_userAnswerId, AnswerButton.AnswerSelectState.Right));
                _endGameAnimation.AppendCallback(() => AudioManager<AudioKeys.SoundClip>.Play(AudioKeys.SoundClip.Correct));
            }
            else
            {
                if(_userAnswerId != -1)_endGameAnimation.Append(_field.PulseAnswersBtnAnimation(_userAnswerId, AnswerButton.AnswerSelectState.Wrong));
                _endGameAnimation.Join(_field.PulseAnswersBtnAnimation(_rightAnswerId, AnswerButton.AnswerSelectState.Right));
                _endGameAnimation.AppendCallback(() =>
                {
                    AudioManager<AudioKeys.SoundClip>.Play(AudioKeys.SoundClip.Wrong);
                    VibrationManager.VibrateIfSupportAndEnabled(VibrationManager.VibrationType.FAILURE);
                });
            }
            if(isNeedQuestionAnimation)_endGameAnimation.Append(_field.QuestionAnimation(GetAnimationType()));
            _endGameAnimation.Append(_field.ContinueButtonAnimation(RemoteConfigManager<RemoteKey>.GetFloat(RemoteKey.continue_interval)));
            _endGameAnimation.AppendCallback(() => onComplete?.Invoke());
        }

        private QuestionAnimation.QuestionAnimationType GetAnimationType()
        {
            if(_rightAnswerId != _userAnswerId)
            {
                if (_gameManager.LivesController.IsUnlimited)
                {
                    return QuestionAnimation.QuestionAnimationType.none;
                }
                return QuestionAnimation.QuestionAnimationType.brokeHeart;
            }

            return _isFastAnswer ? QuestionAnimation.QuestionAnimationType.star : QuestionAnimation.QuestionAnimationType.none;
        }
        public override void End(EndVariant endVariant)
        {
            StopTimer();
            
            
            switch (endVariant)
            {
                case EndVariant.Successful:
                    break;
                case EndVariant.Failed:
                    break;
                case EndVariant.Quit:
                    if (IsLifeOpsEvent)
                    {
                        _appData.SaveCurrentProgressEvent(_gameManager.LevelProgressEvent);
                    }
                    else
                    {
                        _appData.SaveCurrentProgress(_gameManager.LevelProgress);
                    }
                    _endGameAnimation?.Kill();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(endVariant), endVariant, null);
            }

            base.End(endVariant);
        }

        public void UpdateLivesPanelState(bool state)
        {
            _field.SetLivesPanelUpdatingEnabled(state);
        }

        public void UpdateLivesPanelView()
        {
            _field.UpdateLivesPanelView();
        }

        public override void Dispose()
        {
            DDebug.Log("[TriviaGameplay] Dispose gameplay");
            
            _endGameAnimation?.Kill();

            _field.OnSelectAnswer -= OnSelectedAnswer;
            _boostersManager.OnClickedBooster -= OnClickBooster;

            StopTimer();
            _field.QuestionTimer.Dispose();
            _timerCoroutine = null;
            _timerWaiter = null;
            _questionTime = 0;

            _usedBoosters.Clear();
            _boostersManager = null;
            _gameManager = null;
            _appData = null;
            _allAnswers = null;
            _field.Dispose();
            _field = null;

            base.Dispose();
        }

        #endregion

        #region Boosters

        public event Action<CurrencyType> OnBoosterCompleted;
        public event Action<CurrencyType> OnBoosterStartUsed;

        private List<CurrencyType> _usedBoosters;

        private void InitializeBoosters()
        {
            _usedBoosters = new List<CurrencyType>();
        }

        private void PrepareBoosters()
        {
            _usedBoosters.Clear();
            if(_currentLevelProgress.HideWords != null)_usedBoosters.Add(CurrencyType.HalfAnswers);
            if(_currentLevelProgress.RightAnswerChance != null) _usedBoosters.Add(CurrencyType.PeopleVoice);
        }
        

        private void OnClickBooster(CurrencyType boosterCurrencyType)
        {
            if (!CanUse(boosterCurrencyType)) return;

            UseBooster(boosterCurrencyType);
        }
        

        public bool CanUse(CurrencyType boosterCurrencyType)
        {
            if (_usedBoosters.Contains(boosterCurrencyType)) return false;

            switch (boosterCurrencyType)
            {
                case CurrencyType.HalfAnswers:
                    return CanUseBoosterHalfAnswers();
                case CurrencyType.PeopleVoice:
                    return CanUseBoosterPeopleVoice();
                default:
                    return false;
            }
        }

        public void UseBooster(CurrencyType boosterCurrencyType)
        {
            switch (boosterCurrencyType)
            {
                case CurrencyType.HalfAnswers:
                    UseBoosterHalfAnswers();
                    break;
                case CurrencyType.PeopleVoice:
                    UseBoosterPeopleVoice();
                    break;
            }
            
            _field.BoostersAnimator.StopBoosterAnimation(boosterCurrencyType);
            
            _usedBoosters.Add(boosterCurrencyType);
            if (IsLifeOpsEvent)
            {
                _appData.SaveCurrentProgressEvent(_currentLevelProgress);
            }
            else
            {
                _appData.SaveCurrentProgress(_currentLevelProgress);
            }
            OnBoosterStartUsed?.Invoke(boosterCurrencyType);
        }

        private bool CanUseBoosterHalfAnswers()
        {
            return _allAnswers.Count > 3;
        }

        private void UseBoosterHalfAnswers()
        {
            var answerButtons = _field.GetButtons();

            var idsToHideCount = _allAnswers.Count / 2;
            var idsToHide = new List<int>(idsToHideCount);

            while (idsToHideCount > 0)
            {
                var idToHide = Random.Range(0, _allAnswers.Count);
                if (idToHide == _rightAnswerId) continue;
                if (idsToHide.Contains(idToHide)) continue;

                idsToHide.Add(idToHide);
                idsToHideCount--;
            }

            _currentLevelProgress.HideWords = new string[idsToHide.Count];
            for (var i = 0; i < idsToHide.Count; i++)
            {
                _currentLevelProgress.HideWords[i] = _allAnswers[idsToHide[i]];
                answerButtons[idsToHide[i]].SetActiveInput(false);
            }

            OnBoosterCompleted?.Invoke(CurrencyType.HalfAnswers);
        }

        private bool CanUseBoosterPeopleVoice()
        {
            return true;
        }

        private void UseBoosterPeopleVoice()
        {
            var percents = PrepareAnswersPercent(80, 94, _allAnswers.Count);
            var answerButtons = _field.GetButtons();
            _currentLevelProgress.RightAnswerChance = new Dictionary<string, int>();
            for (var index = 0; index < answerButtons.Length; index++)
            {
                _currentLevelProgress.RightAnswerChance.Add(answerButtons[index].GetAnswer,percents[index]);
            }
            
            _field.SetAnswersPercent(percents);

            var sequence = DOTween.Sequence();
            sequence.Append(StartPercentAnimation());
            sequence.AppendCallback(() => OnBoosterCompleted?.Invoke(CurrencyType.PeopleVoice));
        }

        #endregion

        #region Timer

        private int _questionTime;
        private bool _isPausedTimer;
        private bool _isStoppedTimer;
        private WaitForSeconds _timerWaiter;
        private Coroutine _timerCoroutine;

        public int QuestionTime => _questionTime;

        private void InitializeTimer()
        {
            _timerWaiter = new WaitForSeconds(1);
            _questionTime = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.question_time);
        }

        private void PrepareTimer()
        {
            _field.QuestionTimer.Dispose();
            _currentLevelProgress.Timer = _currentLevelProgress.Timer < 1 ? _questionTime : _currentLevelProgress.Timer;

            _field.QuestionTimer.Prepare(_currentLevelProgress.Timer, (int) (_questionTime * 0.3f));
        }

        private void StartTimer()
        {
            _isPausedTimer = false;
            _isStoppedTimer = false;
            _timerCoroutine = CoroutineManager.StartCoroutineStatic(StartTimerCoroutine());
        }

        private IEnumerator StartTimerCoroutine()
        {
            while (_currentLevelProgress.Timer >= 1)
            {
                yield return _timerWaiter;

                if (_isStoppedTimer) break;
                if (_isPausedTimer) continue;

                _currentLevelProgress.Timer--;
                OnUpdateTimer(_currentLevelProgress.Timer);
            }

            if (_isStoppedTimer) yield break;
            
            OnEndTime();
        }

        private void PauseTimer(bool pause)
        {
            _isPausedTimer = pause;
        }

        private void StopTimer()
        {
            if (_timerCoroutine == null) return;

            CoroutineManager.StopCoroutineStatic(_timerCoroutine);
            _isStoppedTimer = true;
        }

        private void OnUpdateTimer(int seconds)
        {
            _field.QuestionTimer.UpdateView(seconds);
            _currentLevelProgress.Timer = seconds;

            if (seconds % 3 == 0)
            {
                if (IsLifeOpsEvent)
                {
                    _appData.SaveCurrentProgressEvent(_currentLevelProgress);
                }
                else
                {
                    _appData.SaveCurrentProgress(_currentLevelProgress);
                }
                
            }

            if (seconds <= 10 && _usedBoosters.Count == 0)
            {
                _field.BoostersAnimator.Play();
            }
        }

        private void OnEndTime()
        {
            StopTimer();

            AnalyticsManager.EndQuestion(_currentLevelProgress.Category, _currentLevelProgress.IsPremium,
                _currentLevelProgress.Questions[_currentLevelProgress.QuestionId].Key,
                _currentLevelProgress.QuestionId + 1, _currentLevelProgress.Timer,
                false, string.Empty, false);

            _field.SetActiveInput(false);
            EndStep(false);
        }

        #endregion

        #region Dev

        public void CompleteQuestion(bool success)
        {
            var randomWrongAnswer = _allAnswers.GetRandom(new List<string> {_allAnswers[_rightAnswerId]});

            OnSelectedAnswer(success ? _rightAnswerId : _allAnswers.IndexOf(randomWrongAnswer));
        }

        #endregion
        
        public bool IsLifeOpsEvent { get; set; }

        public void SetPause(bool isPause)
        {
            PauseTimer(isPause);
        }
    }
}