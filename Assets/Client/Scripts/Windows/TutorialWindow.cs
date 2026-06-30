using System;
using System.Collections;
using System.Collections.Generic;
using Client.Core;
using Client.Scripts.Tutorial;
using Client.UI;
using DG.Tweening;
using Severex.Ads;
using Severex.Analytics;
using Severex.Legal;
using Severex.Tools;
using Severex.Tools.Extensions;
using Severex.Wrappers.StatusBar;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Client.Windows
{
    public class TutorialWindow : BaseWindowAnimatedMultiple, IAutoInjectable
    {
        [Inject] private readonly CategoriesManager _categoriesManager;

        [Header("Buttons:")] 
        [SerializeField] private Button _skipBtn;
        [SerializeField] private Button _nextBtn;
        [SerializeField] private Button _startBtn;

        [Header("Start Page:")] 
        [SerializeField] private CanvasGroup _startPageGroup;

        [Header("Main Pages:")]
        [SerializeField] private CanvasGroup _mainPageGroup;
        [SerializeField] private TextMeshProUGUI _mainTitleText;
        [SerializeField] private LevelProgressPanel _progressPanel;
        [SerializeField] private TextMeshProUGUI _mainDescriptionText;
        [SerializeField] private CanvasGroup _handGroup;
        [SerializeField] private RectTransform _handRectTransform;
        [SerializeField] private TextMeshProUGUI _startButtonText;

        [Header("Categories Page:")]
        [SerializeField] private CanvasGroup _categoriesPageGroup;
        [SerializeField] private AnimatedMaskButton[] _categoryButtons;
        [SerializeField] private Button _reRollButton;

        [Header("Boosters:")]
        [SerializeField] private CanvasGroup _boostersPageGroup;
        [SerializeField] private AnswerButton[] _answerButtons;
        [SerializeField] private TutorialBoosterView[] _boosterViews;
        
        [Header("Stars:")]
        [SerializeField] private CanvasGroup _starsPageGroup;
        [SerializeField] private TextMeshProUGUI _starsTitleText;
        [SerializeField] private TextMeshProUGUI _starsCounterText;
        [SerializeField] private TextMeshProUGUI _starsAdditionalText;
        [SerializeField] private RectTransform _starsAdditionalRectTransform;
        [SerializeField] private CanvasGroup _starsAdditionalCanvasGroup;

        [Header("Leaderboard Map:")]
        [SerializeField] private CanvasGroup _leaderboardMapPageGroup;
        [SerializeField] private RectTransform _leaderboardMapArrowRectTransform;
        [SerializeField] private CanvasGroup _leaderboardMapFirework;

        #region Main

        private int _currentStep;
        private Tween _currentAnimation;
        private string _placement;

        private Action _onSkip;
        private Action _onContinue;

        private const string MainPageTitleTemplateKey = "tutor_step_{0}_title";
        private const string MainPageDescriptionTemplateKey = "tutor_step_{0}_description";
        private const string StartButtonMainKey = "tutor_start_btn";
        private const string StartButtonSettingsKey = "tutor_start_1_btn";

        private Coroutine _consentCoroutine;
        

        public void Initialize(string placement, Action onSkip, Action onContinue)
        {
            _placement = placement;
            _onSkip = onSkip;
            _onContinue = onContinue;
            _skipBtn.onClick.AddListener(OnClickSkipButton);
            _nextBtn.onClick.AddListener(OnClickNextButton);
            _startBtn.onClick.AddListener(OnClickStartButton);

            switch (placement)
            {
                case GameConstants.TutorialPlacement.Main:
                    _startButtonText.text = StartButtonMainKey.Translate();
                    AnalyticsManager.TutorialStart();
                  
                    break;
                case GameConstants.TutorialPlacement.Settings:
                    _startButtonText.text = StartButtonSettingsKey.Translate();
                    break;
            }

            
        }


        public override void OnShowed()
        {
            base.OnShowed();
            if(SeverexLegal.IsConsentNeed)SeverexLegal.ShowConsent(null);
        }

        public override void OnHided()
        {
            KillAnimations();
            
            base.OnHided();
            if (_placement == GameConstants.TutorialPlacement.Main)
            {
                AnalyticsManager.TutorialEnd();
            }
            
            _skipBtn.onClick.RemoveListener(OnClickSkipButton);
            _nextBtn.onClick.RemoveListener(OnClickNextButton);
            _startBtn.onClick.RemoveListener(OnClickStartButton);
            
            _onSkip = null;
            _onContinue = null; 
            
            if(_placement == GameConstants.TutorialPlacement.Main)AdsManager.SetBannerActive(true);
            StatusBarWrapper.SetActive(true, StatusBarTheme.Black); 
        }
        
        
        private IEnumerator ConsentCoroutine(Action onEnd)
        {
            while (SeverexLegal.IsConsentNeed)
            {
                var shown = false;
                SeverexLegal.ShowConsent(_ => shown = true);
                
                yield return new WaitUntil(() => shown);
                yield return new WaitForSeconds(1);
                    
                if (SeverexLegal.IsConsentNeed)
                {
                    var isShowingError = true;
                    void OnCloseError()
                    {
                        isShowingError = false;
                    }
                        
                    _windowsManager.OpenWindow<OopsWindow>().Initialize(OnCloseError, OnCloseError);
                        
                    yield return new WaitWhile(() => isShowingError);
                }
            }
                
            onEnd?.Invoke();
        }
        
        
        

        private void OnClickSkipButton()
        {
            if (!SeverexLegal.IsConsentNeed)
            {
                KillAnimations();
                Close();
                _onSkip?.Invoke();
            }
            else
            {
                _windowsManager.OpenWindow<OopsWindow>().Initialize(()=> SeverexLegal.ShowConsent(null),()=> SeverexLegal.ShowConsent(null));
            }
            
        }
        
        private void OnClickStartButton()
        {
            if (!SeverexLegal.IsConsentNeed)
            {
                KillAnimations();
                Close();
                _onContinue?.Invoke();
            }
            else
            {
                _windowsManager.OpenWindow<OopsWindow>().Initialize(()=> SeverexLegal.ShowConsent(null),()=> SeverexLegal.ShowConsent(null));
            }
        }

        private void OnClickNextButton()
        {
            _progressPanel.SetActiveAnimation(_currentStep, true, true);

            KillAnimations();
            switch (++_currentStep)
            {
                case 1:
                    ShowCategories();
                    break;
                case 2:
                    ShowBoosterHalf();
                    break;
                case 3:
                    ShowBoosterVoice();
                    break;
                case 4:
                    ShowStars();
                    break;
                case 5:
                    ShowLeaderboardMap();
                    break;
            }
        }

        private Tween PressButton(Button button)
        {
            return DOTween.Sequence()
                .AppendCallback(() => button.animator.Play("Pressed"))
                .AppendInterval(0.3f)
                .AppendCallback(() => button.animator.Play("Normal"));
        }

        private Tween HandAnimation(Vector2 startPos, Vector2 endPos)
        {
            var sequence = DOTween.Sequence();

            sequence.AppendCallback(() =>
            {
                _handRectTransform.localScale = Vector3.one * 1.1f;
                _handRectTransform.position = startPos;
                _handRectTransform.gameObject.SetActive(true);
            });
            sequence.Append(_handGroup.DOFade(1, 0.15f));
            sequence.Join(_handRectTransform.DOMove(endPos, 0.5f));
            sequence.Append(_handRectTransform.DOScale(1, 0.3f));
            sequence.Append(_handGroup.DOFade(0, 0.15f).OnComplete(() =>
                _handRectTransform.gameObject.SetActive(false)));

            return sequence;
        }

        private Tween ChangeText(TMP_Text textComponent, string newText)
        {
            var sequence = DOTween.Sequence();

            sequence.Append(textComponent.DOFade(0, 0.15f));
            sequence.AppendCallback(() => textComponent.text = newText);
            sequence.Append(textComponent.DOFade(1, 0.15f));
            
            return sequence;
        }

        private void KillAnimations()
        {
            _categoriesShowAnimation?.Kill(true);
            _categoriesFillAnimation?.Kill(true);
            _boosterAnimation?.Kill(true);
            _starsAnimation?.Kill(true);
            _leaderboardMapAnimation?.Kill(true);
            _currentAnimation?.Kill(true);
        }

        #endregion

        #region Categories
        
        private int _categoriesState;
        private Vector2 _categoriesHandStartPos;
        private Vector2 _categoriesHandEndPos;
        private Tween _categoriesShowAnimation;
        private Tween _categoriesFillAnimation;

        private static readonly string[] CategoriesKeysRegular =
        {
            "geographic",
            "food",
            "sport",
            "pop",
            "Animals",
            "history"
        };

        private static readonly string[] CategoriesKeysPremium =
        {
            "Cartoons",
            "Brands"
        };

        private void ShowCategories()
        {
            PrepareCategories();

            _mainPageGroup.gameObject.SetActive(true);
            _categoriesPageGroup.gameObject.SetActive(true);
            _categoriesPageGroup.alpha = 1;
            _mainTitleText.text = string.Format(MainPageTitleTemplateKey, 1).Translate();
            _mainDescriptionText.text = string.Format(MainPageDescriptionTemplateKey, 1).Translate();
            _categoriesShowAnimation = DOTween.Sequence()
                .Append(_startPageGroup.DOFade(0, 0.3f))
                .Join(_mainPageGroup.DOFade(1, 0.3f))
                .AppendCallback(() =>
                {
                    _startPageGroup.gameObject.SetActive(false);
                    _currentAnimation = PlayCategories().SetLoops(int.MaxValue);
                });
        }

        private void PrepareCategories()
        {
            foreach (var btn in _categoryButtons)
            {
                btn.SetDefaultState();
            }

            var reRollBtnPos = _reRollButton.transform.position;
            _categoriesHandStartPos = reRollBtnPos + new Vector3(200, -400);
            _categoriesHandEndPos = reRollBtnPos + new Vector3(100, 0);
        }

        private Tween PlayCategories()
        {
            var sequence = DOTween.Sequence();

            sequence.Append(HandAnimation(_categoriesHandStartPos, _categoriesHandEndPos));
            sequence.Insert(0.8f, PressButton(_reRollButton));
            sequence.AppendCallback(() =>
            {
                FillCategories();
                _categoriesFillAnimation = StartMaskAnimation();
            });
            sequence.AppendInterval(4);

            return sequence;
        }

        private void FillCategories()
        {
            var regularCategoriesCount = _categoryButtons.Length - 1;

            for (var i = 0; i < _categoryButtons.Length; i++)
            {
                _categoryButtons[i].Dispose();
            }

            // Regular
            var startCategoriesId = _categoriesState * regularCategoriesCount;
            for (var i = 0; i < regularCategoriesCount; i++)
            {
                var categoryInfo =
                    _categoriesManager.GetCategoryInfo(CategoriesKeysRegular[startCategoriesId + i]);
                if (categoryInfo == null) continue;

                _categoryButtons[i].Initialize(categoryInfo, null);
                _categoryButtons[i].PrepareAnimation(categoryInfo.Color, categoryInfo.Name, categoryInfo.Key);
            }

            // Premium
            var premiumCategory = _categoriesManager.GetCategoryInfo(CategoriesKeysPremium[_categoriesState]);
            _categoryButtons[^1].Initialize(premiumCategory, null, true);
            _categoryButtons[^1].PrepareAnimation(premiumCategory.Color, premiumCategory.Name, premiumCategory.Key);
            
            _categoriesState = _categoriesState == 0 ? 1 : 0;
        }

        private Tween StartMaskAnimation()
        {
            var sequence = DOTween.Sequence();

            foreach (var btn in _categoryButtons)
            {
                sequence.Append(btn.MaskAnimation(withSound: false));
            }

            return sequence;
        }

        #endregion

        #region Boosters

        private Sequence _boosterAnimation;

        private const string BoostersAnswersKey = "tutor_answer";

        private void PrepareAnswers()
        {
            for (var i = 0; i < _answerButtons.Length; i++)
            {
                _answerButtons[i].Dispose();
            }
            
            SetAnswers(new List<string>()
            {
                string.Format(BoostersAnswersKey.Translate(), 1),
                string.Format(BoostersAnswersKey.Translate(), 2),
                string.Format(BoostersAnswersKey.Translate(), 3),
                string.Format(BoostersAnswersKey.Translate(), 4),
            });
        }

        private void SetAnswers(List<string> answers)
        {
            for (var i = 0; i < _answerButtons.Length; i++)
            {
                var id = i;
                if (id < answers.Count)
                {
                    _answerButtons[id].gameObject.SetActive(true);
                    _answerButtons[id].Initialize(id, answers[id], null,null);
                }
                else
                {
                    _answerButtons[id].gameObject.SetActive(false);
                }
            }
        }

        #region Half
        
        private Vector2 _boosterHalfHandStartPos;
        private Vector2 _boosterHalfHandEndPos;

        private void PrepareBoosterHalf()
        {
            PrepareAnswers();
            
            var halfBtnPos = _boosterViews[0].transform.position;
            _boosterHalfHandStartPos = halfBtnPos + new Vector3(200, -400);
            _boosterHalfHandEndPos = halfBtnPos + new Vector3(100, 0);
        }

        private void ShowBoosterHalf()
        {
            PrepareBoosterHalf();
            
            _boostersPageGroup.gameObject.SetActive(true);
            _boosterAnimation = DOTween.Sequence()
                .Append(_categoriesPageGroup.DOFade(0, 0.3f))
                .Join(_boostersPageGroup.DOFade(1, 0.3f))
                .Join(ChangeText(_mainTitleText, string.Format(MainPageTitleTemplateKey, 2).Translate()))
                .Join(ChangeText(_mainDescriptionText, string.Format(MainPageDescriptionTemplateKey, 2).Translate()))
                .AppendCallback(() =>
                {
                    _categoriesPageGroup.gameObject.SetActive(false);
                    _currentAnimation = PlayBoosterHalf().SetLoops(int.MaxValue);
                });
        }

        private Tween PlayBoosterHalf()
        {
            var sequence = DOTween.Sequence();

            sequence.AppendCallback(() =>
            {
                _boosterViews[0].SetState(TutorialBoosterView.BoosterState.Active);
                _answerButtons[0].SetActiveInput(true);
                _answerButtons[2].SetActiveInput(true);
            });
            sequence.Append(HandAnimation(_boosterHalfHandStartPos, _boosterHalfHandEndPos));
            sequence.Insert(0.8f, PressButton(_boosterViews[0].Button));
            sequence.AppendCallback(() =>
            {
                _boosterViews[0].SetState(TutorialBoosterView.BoosterState.Inactive);
                _answerButtons[0].SetActiveInput(false);
                _answerButtons[2].SetActiveInput(false);
            });
            sequence.AppendInterval(1);

            return sequence;
        }

        #endregion
        
        #region Voice
        
        private Vector2 _boosterVoiceHandStartPos;
        private Vector2 _boosterVoiceHandEndPos;

        private void PrepareBoosterVoice()
        {
            PrepareAnswers();
            
            _answerButtons[0].PrepareAnswersPercent(3);
            _answerButtons[1].PrepareAnswersPercent(86);
            _answerButtons[2].PrepareAnswersPercent(8);
            _answerButtons[3].PrepareAnswersPercent(3);
            
            var voiceBtnPos = _boosterViews[1].transform.position;
            _boosterVoiceHandStartPos = voiceBtnPos + new Vector3(200, -400);
            _boosterVoiceHandEndPos = voiceBtnPos + new Vector3(100, 0);
        }

        private void ShowBoosterVoice()
        {
            PrepareBoosterVoice();

            _boosterAnimation = DOTween.Sequence()
                .Append(ChangeText(_mainTitleText, string.Format(MainPageTitleTemplateKey, 3).Translate()))
                .Join(ChangeText(_mainDescriptionText, string.Format(MainPageDescriptionTemplateKey, 3).Translate()))
                .AppendCallback(() => _currentAnimation = PlayBoosterVoice().SetLoops(int.MaxValue));
        }

        private Tween PlayBoosterVoice()
        {
            var sequence = DOTween.Sequence();

            sequence.AppendCallback(() =>
            {
                for (var i = 0; i < _answerButtons.Length; i++)
                {
                    _answerButtons[i].SetActiveCounter(false);
                }
                _boosterViews[1].SetState(TutorialBoosterView.BoosterState.Active);
            });
            sequence.Append(HandAnimation(_boosterVoiceHandStartPos, _boosterVoiceHandEndPos));
            sequence.Insert(0.8f, PressButton(_boosterViews[1].Button));
            sequence.AppendCallback(() =>
            {
                _boosterViews[1].SetState(TutorialBoosterView.BoosterState.Inactive);
            });
            sequence.Append(BoosterVoicePercentsAnimation());
            sequence.AppendInterval(1);

            return sequence;
        }
        
        private Tween BoosterVoicePercentsAnimation()
        {
            var sequence = DOTween.Sequence();
            for (var i = 0; i < _answerButtons.Length; i++)
            {
                sequence.Join(_answerButtons[i].StartAnswersPercentAnimation());
            }

            return sequence;
        }

        #endregion

        #endregion

        #region Stars

        private Sequence _starsAnimation;

        private string[] _starsMessages;
        private readonly int[] _starsCounter = {999, 1004, 1011, 1021};
        private readonly int[] _starsAdditional = {5, 7, 10, 1};
        
        private const int StarsAdditionalPanelStartPosY = 151;
        private const string StarsAdditionalTemplate = "+{0}";

        private void ShowStars()
        {
            PrepareStars();

            _starsPageGroup.gameObject.SetActive(true);
            _starsAnimation = DOTween.Sequence()
                .Append(_boostersPageGroup.DOFade(0, 0.3f))
                .Join(_starsPageGroup.DOFade(1, 0.3f).OnStart(() =>
                {
                    _boostersPageGroup.gameObject.SetActive(false);
                    _currentAnimation = PlayStars().SetLoops(int.MaxValue);
                }))
                .Join(ChangeText(_mainTitleText, string.Format(MainPageTitleTemplateKey, 4).Translate()))
                .Join(ChangeText(_mainDescriptionText, string.Format(MainPageDescriptionTemplateKey, 4).Translate()));
        }

        private void PrepareStars()
        {
            _starsMessages ??= new[]
            {
                "tutor_step_4_message_1".Translate(),
                "tutor_step_4_message_2".Translate(),
                "tutor_step_4_message_3".Translate(),
                "tutor_step_4_message_4".Translate(),
            };
        }

        private Tween PlayStars()
        {
            var sequence = DOTween.Sequence();

            for (var i = 0; i < _starsMessages.Length; i++)
            {
                sequence.Append(ChangeText(_starsTitleText, _starsMessages[i]));
                sequence.Join(UpdateStarsCounter(_starsCounter[i], _starsAdditional[i]));
                sequence.AppendInterval(1);
            }

            return sequence;
        }

        private Tween UpdateStarsCounter(int startCount, int additionalCount)
        {
            var sequence = DOTween.Sequence();

            sequence.AppendCallback(() =>
            {
                _starsCounterText.text = startCount.ToString();
                _starsAdditionalText.text = string.Format(StarsAdditionalTemplate, additionalCount.ToString());
                _starsAdditionalRectTransform.SetLocalPositionY(StarsAdditionalPanelStartPosY);
            });

            sequence.AppendInterval(0.15f);
            sequence.Append(_starsAdditionalCanvasGroup.DOFade(1, 0.15f));
            sequence.AppendInterval(1);
            sequence.Append(_starsAdditionalRectTransform.DOLocalMoveY(0, 0.5f));
            sequence.Join(_starsAdditionalCanvasGroup.DOFade(0, 0.3f));
            sequence.Join(IncreaseStars(startCount, additionalCount));

            return sequence;
        }

        private Tween IncreaseStars(int startCount, int additionalCount)
        {
            var sequence = DOTween.Sequence();

            for (var i = 1; i <= additionalCount; i++)
            {
                var stars = startCount + i;
                sequence.AppendCallback(() => _starsCounterText.text = stars.ToString());
                sequence.AppendInterval(0.05f);
            }

            return sequence;
        }

        #endregion

        #region Leaderboard Map
        
        private Sequence _leaderboardMapAnimation;
        private readonly Vector3 _leaderboardMapArrowRotate = new Vector3(0,0, 85);

        private void ShowLeaderboardMap()
        {
            _currentAnimation?.Kill(true);
            PrepareLeaderboardMap();

            _leaderboardMapPageGroup.gameObject.SetActive(true);
            _leaderboardMapAnimation = DOTween.Sequence()
                .Append(_starsPageGroup.DOFade(0, 0.3f))
                .Join(_leaderboardMapPageGroup.DOFade(1, 0.3f))
                .Join(ChangeText(_mainTitleText, string.Format(MainPageTitleTemplateKey, 5).Translate()))
                .Join(ChangeText(_mainDescriptionText, string.Format(MainPageDescriptionTemplateKey, 5).Translate()))
                .AppendCallback(() =>
                {
                    _starsPageGroup.gameObject.SetActive(false);
                    _currentAnimation = PlayLeaderboardMap().SetLoops(int.MaxValue);
                });
        }

        private void PrepareLeaderboardMap()
        {
            _nextBtn.gameObject.SetActive(false);
            _startBtn.gameObject.SetActive(true);
        }

        private Tween PlayLeaderboardMap()
        {
            var sequence = DOTween.Sequence();

            sequence.AppendCallback(() =>
            {
                _leaderboardMapFirework.transform.DOKill(true);
                _leaderboardMapFirework.transform.localScale = Vector3.zero;
                _leaderboardMapFirework.alpha = 1;
            });

            sequence.AppendInterval(0.5f);

            sequence.Append(_leaderboardMapArrowRectTransform.DOLocalRotate(-_leaderboardMapArrowRotate, 2)
                .SetEase(Ease.OutBack, 0.75f));

            sequence.Append(_leaderboardMapFirework.transform.DOScale(0.75f, 0.2f)
                .OnComplete(() => _leaderboardMapFirework.transform.DOScale(1.5f, 5)));

            sequence.Join(_leaderboardMapFirework.DOFade(0, 2)
                .OnComplete(() => _leaderboardMapFirework.transform.DOKill(true)));

            sequence.Append(_leaderboardMapArrowRectTransform.DOLocalRotate(_leaderboardMapArrowRotate, 0.3f)
                .SetEase(Ease.OutBack, 0.75f));

            return sequence;
        }

        #endregion
        
    }
}