using DG.Tweening;
using Severex.Tools.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionAnimation : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _title;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private RectTransform _rectTransform;

    [SerializeField] private Sprite _starSprite;
    [SerializeField] private Sprite _heartSprite;
    [SerializeField] private Sprite _timeSprite;
    
    
    [SerializeField] private Color _starTitleColor;
    [SerializeField] private Color _heartTitleColor;
    [SerializeField] private Color _timeTitleColor;
    [SerializeField] private Color _timerTitleColor;

    [SerializeField] private GameObject _timerObject;
    [SerializeField] private Image _sand1;
    [SerializeField] private Image _sand2;
    [SerializeField] private RectTransform _timer;

    private Sequence _timerTween;
    private Sequence _arrowTween;
    
    
    public Tween GetAnimation(QuestionAnimationType type)
    {
        var seq = DOTween.Sequence();

        if (type == QuestionAnimationType.none) return seq;
        
        seq.AppendCallback(() =>
        {
            PrepareAnimation();
            _timerObject.SetActive(false);
            _icon.gameObject.SetActive(true);
            _title.fontSize = 26 * 3;
            
            switch (type)
            {
                case QuestionAnimationType.star:
                    _icon.sprite = _starSprite;
                    _title.text = "game_wnd_fast_answer_animation_title".Translate();
                    _title.color = _starTitleColor;
                    break;
                case QuestionAnimationType.brokeHeart:
                    _icon.sprite = _heartSprite;
                    _title.text = "game_wnd_lose_animation_title".Translate();
                    _title.color = _heartTitleColor;
                    break;
                case QuestionAnimationType.time_over:
                    _icon.sprite = _timeSprite;
                    _title.text = "battle_game_wnd_timer_animation_title".Translate();
                    _title.color = _timeTitleColor;
                    break;
            }
        });

        seq.Append(_canvasGroup.DOFade(1, 0.4f));
        seq.Join(_rectTransform.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
        seq.AppendInterval(2f);
        seq.Append(_canvasGroup.DOFade(0, 0.4f));
        seq.Join(_rectTransform.DOScale(0.5f, 0.4f).SetEase(Ease.OutQuad));
        
        return seq;
    }

    public void PrepareAnimation()
    {
        _rectTransform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        _canvasGroup.alpha = 0;
        PrepareTimerAnimation();
    }

    private void PrepareTimerAnimation()
    {
        _sand1.fillAmount = 0f;
        _sand2.fillAmount = 0.5f;
        _sand1.fillOrigin = 1;// 1 is top, 0 is bottom
        _sand2.fillOrigin = 1;// 1 is top, 0 is bottom
        _timer.localRotation = Quaternion.Euler(Vector3.zero);
    }

    public void ShowTimerAnimation()
    {
        PrepareAnimation();
        
        _title.text = "battle_game_wait_bots_tittle".Translate();
        _title.color = _timerTitleColor;
        _title.fontSize = 20 * 3;
        _timerObject.SetActive(true);
        _icon.gameObject.SetActive(false);

        _timerTween = DOTween.Sequence();
        _timerTween.Append(_canvasGroup.DOFade(1, 0.4f));
        _timerTween.Join(_rectTransform.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
        _timerTween.OnComplete(() =>
        {
            _arrowTween = DOTween.Sequence();
            _arrowTween.Append(_timer.DORotate(new Vector3(0, 0, -180), 0.8f)
                .SetEase(Ease.InOutBack));
            _arrowTween.Insert(0.5f,_sand2.DOFillAmount(1, 0.4f));
            _arrowTween.AppendCallback(() =>
            {
                _sand2.fillOrigin = 0;// 1 is top, 0 is bottom
            });
            _arrowTween.Append(_sand1.DOFillAmount(0.5f, 1.2f));
            _arrowTween.Join(_sand2.DOFillAmount(0.5f, 1.2f));
            _arrowTween.AppendCallback(PrepareTimerAnimation);
        
            _arrowTween.SetLoops(-1);
        });
        
        
    }

    public Tween HideTimerAnimation()
    {
        if (_timerTween == null) return DOTween.Sequence();
        _timerTween.Kill(true);
        _arrowTween.Kill(true);
        _timerTween = DOTween.Sequence();
        _timerTween.Append(_canvasGroup.DOFade(0, 0.4f));
        _timerTween.Join(_rectTransform.DOScale(0.5f, 0.4f).SetEase(Ease.OutQuad));
        _timerTween.OnComplete(() =>
        {
            _timerTween = null;
        });
        

        return _timerTween;
    }


    public enum QuestionAnimationType
    {
        none = 0,
        brokeHeart = 1,
        star = 2,
        time_over = 3
    }

}
