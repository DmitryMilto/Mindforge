using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ShtangaBrainAnimation : ABrainAnimation
{
    [SerializeField] private RectTransform _shatangaObject;
    [SerializeField] private RectTransform _brainObject;
    [SerializeField] private RectTransform _shadow;
    [SerializeField] private RectTransform[] _arms;
    [SerializeField] private RectTransform[] _eyes;

    private const float WaitTimeout = 0.7f;
    private const float DoneTime = 0.45f;

    public override void StartAnimation()
    {
        _animation = DOTween.Sequence();

        //_animation.Append(BrainAnimation());
        _animation.Append(ShtangaAnimation());

        _animation.AppendInterval(1f);
        _animation.SetLoops(-1);
    }

    private Tween BrainAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_brainObject.DOAnchorPosY(-6, DoneTime).SetEase(Ease.Linear));
        seq.AppendInterval(WaitTimeout);
        seq.Append(_brainObject.DOAnchorPosY(0, DoneTime).SetEase(Ease.Linear));

        return seq;
    }

    private Tween ShtangaAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_shatangaObject.DOAnchorPosY(93, DoneTime).SetEase(Ease.Linear));
        seq.Join(_arms[0].DOScaleY(1f, DoneTime).SetEase(Ease.Linear));
        seq.Join(_arms[1].DOScaleY(1f, DoneTime).SetEase(Ease.Linear));
        seq.Join(_shadow.DOScaleX(1.2f, DoneTime).SetEase(Ease.Linear));
        seq.Insert(DoneTime, OpenEyesAnimation());
        seq.AppendInterval(WaitTimeout);
        seq.Append(CloseEyesAnimation());
        seq.Append(_shatangaObject.DOAnchorPosY(73, DoneTime).SetEase(Ease.Linear));
        seq.Join(_arms[0].DOScaleY(0.6f, DoneTime).SetEase(Ease.Linear));
        seq.Join(_arms[1].DOScaleY(0.6f, DoneTime).SetEase(Ease.Linear));
        seq.Join(_shadow.DOScaleX(1f, DoneTime).SetEase(Ease.Linear));

        return seq;
    }

    private Tween OpenEyesAnimation()
    {
        var seq = DOTween.Sequence();

        seq.Append(_eyes[0].DOScaleY(1f, 0.1f));
        seq.Join(_eyes[1].DOScaleY(1f, 0.1f));
        seq.AppendCallback(() =>
        {
            _eyes[0].gameObject.SetActive(true);
            _eyes[1].gameObject.SetActive(true);
        });


        return seq;
    }

    private Tween CloseEyesAnimation()
    {
        var seq = DOTween.Sequence();

        seq.AppendCallback(() =>
        {
            _eyes[0].localScale = new Vector3(1, 0.6f);
            _eyes[1].localScale = new Vector3(1, 0.6f);
            _eyes[0].gameObject.SetActive(false);
            _eyes[1].gameObject.SetActive(false);
        });


        return seq;
    }

    public override void PrepareAnimation()
    {
        _brainObject.anchoredPosition = Vector2.zero;
        _shatangaObject.anchoredPosition = new Vector2(_shatangaObject.anchoredPosition.x, 73);
        _arms[0].localScale = new Vector3(1, 0.6f);
        _arms[1].localScale = new Vector3(1, 0.6f);
        _eyes[0].localScale = Vector3.one;
        _eyes[1].localScale = Vector3.one;
        _eyes[0].gameObject.SetActive(false);
        _eyes[1].gameObject.SetActive(false);
        _shadow.localScale = Vector3.one;
        _animation.AppendCallback(() =>
        {
            foreach (var eye in _eyes)
            {
                eye.gameObject.SetActive(false);
            }
        });
    }
}