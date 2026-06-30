using System;
using System.Linq;
using DG.Tweening;
using Severex.Localizations;
using Severex.Tools;
using Severex.Tools.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Core
{
    [RequireComponent(typeof(Button))]
    public class AnswerButton : MonoBehaviour
    {
        public enum AnswerSelectState
        {
            None, Right, Wrong, Selected, Unused,
        }

        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private Animator _animator;
        [SerializeField] private Button _button;
        [SerializeField] private Image _bg;
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private TextMeshProUGUI _counterText;
        [SerializeField] private GameObject _counterGameObject;
        [SerializeField] private Image _counterBg;
        [SerializeField] private Text _chineseText;
        
        
        // sorry i hate const color define in code
        
        [Header("Colors")]
        #region Colors

        //bg
        [SerializeField] private Color _answerNoneBgColor;
        [SerializeField] private Color _answerWrongBgColor;
        [SerializeField] private Color _answerRightBgColor;
        [SerializeField] private Color _answerSelectedBgColor;
        [SerializeField] private Color _answerUnusedBgColor;
        //title
        [SerializeField] private Color _answerTitleNoneColor;
        [SerializeField] private Color _answerTitleUnusedColor;
        //counter 
        [SerializeField] private Color _answerCounterActiveColor;
        [SerializeField] private Color _answerCounterDeactiveColor;

        #endregion

        private int _id;
        private Action<int> _onClick;
        private int _currentPercent;
        private int _endPercent;
        
        private const int _defaultLineTextSettings = -40;
        private const int _turkishLineTextSettings = -20;
        
        public string GetAnswer => LocalizationManager.CurrentLanguage == "zh" ? _chineseText.text : _text.text;
        

        public void Initialize(int id, string text, string[] hideWords, Action<int> onClick)
        {
            _id = id;
            
            _onClick = onClick;


            if (LocalizationManager.CurrentLanguage == "zh")
            {
                _text.text = string.Empty;
                _text.gameObject.SetActive(false);
                _chineseText.gameObject.SetActive(true);
                _chineseText.text = text;
            }
            else
            {
                _text.text = text;
                _text.gameObject.SetActive(true);
                _chineseText.gameObject.SetActive(false);
                _chineseText.text = string.Empty;
            }
            
            _button.onClick.AddListener(OnClick);

            if (hideWords != null) SetActiveInput(!hideWords.Contains(text));
            else SetActiveInput(true);
            
            _text.lineSpacing = LocalizationManager.CurrentLanguage != "tr"
                ? _defaultLineTextSettings
                : _turkishLineTextSettings;
            
        }

        public void PrepareAnswersPercent(int percent)
        {
            _endPercent = percent;
            _currentPercent = 0;
            SetPercent(_currentPercent);
        }

        public Tween StartAnswersPercentAnimation()
        {
            var sequence = DOTween.Sequence();

            sequence.AppendCallback(() => _counterGameObject.SetActive(true));
            sequence.Append(_counterText.DOFade(1, 0.2f));
            sequence.Append(DOTween.To(()=> _currentPercent,SetPercent,_endPercent,1.5f).SetEase(Ease.Linear));
            
            return sequence;
        }

        private void SetPercent(int per)
        {
            _counterText.text = $"{per}%";
        }

        public void ShowPercent()
        {
            _counterGameObject.SetActive(true);
            _counterText.alpha = 1;
            _currentPercent = _endPercent;
            SetPercent(_endPercent);
        }

        public void SetState(AnswerSelectState answerSelectState)
        {
            switch (answerSelectState)
            {
                case AnswerSelectState.Right:
                    _bg.color = _answerRightBgColor;
                    _text.color = Color.white;
                    _chineseText.color = Color.white;
                    _counterBg.color = _answerCounterActiveColor;
                    break;
                case AnswerSelectState.Wrong:
                    _bg.color = _answerWrongBgColor;
                    _text.color = Color.white;
                    _chineseText.color = Color.white;
                    _counterBg.color = _answerCounterActiveColor;
                    break;
                case AnswerSelectState.Unused:
                    _bg.color = _answerUnusedBgColor;
                    _text.color = _answerTitleUnusedColor;
                    _chineseText.color = _answerTitleUnusedColor;
                    _counterBg.color = _answerCounterDeactiveColor;
                    break;
                case AnswerSelectState.Selected:
                    _bg.color = _answerSelectedBgColor;
                    _text.color = Color.white;
                    _chineseText.color = Color.white;
                    _counterBg.color = _answerCounterActiveColor;
                    break;
                default:
                    _bg.color = _answerNoneBgColor;
                    _text.color = _answerTitleNoneColor;
                    _chineseText.color = _answerTitleNoneColor;
                    _counterBg.color = _answerCounterDeactiveColor;
                    break;
            }
        }
        public void SetActiveInput(bool active)
        {
            _button.interactable = active;
            SetState(active ? AnswerSelectState.None : AnswerSelectState.Unused);
        }

        public void SetActiveCounter(bool active)
        {
            _counterGameObject.SetActive(active);
        }

        private void OnClick()
        {
            _onClick?.Invoke(_id);
        }

        public Tween PulseAnimation(Action callback)
        {
            var seq = DOTween.Sequence();
            seq.AppendCallback(() =>
            {
                _animator.enabled = false;
            });
            seq.Append(_rectTransform.DOScale(1.05f, 0.15f));
            seq.AppendCallback(()=>
            {
                callback?.Invoke();
            });
            seq.Append(_rectTransform.DOScale(1f, 0.15f));
            seq.OnComplete(()=>
            {
                _animator.enabled = true;
            });

            return seq;
        }
        

        public void Dispose()
        {
            _button.onClick.RemoveListener(OnClick);
            _id = -1;
            _text.text = string.Empty;
            _chineseText.text = string.Empty;
            _counterText.text = string.Empty;
            _counterText.SetAlpha(0);
            SetActiveCounter(false);
            SetState(AnswerSelectState.None);
            SetActiveInput(false);
            _onClick = null;
        }

#if UNITY_EDITOR

        private void OnValidate()
        {
            _button = GetComponent<Button>();
        }

#endif
    }
}