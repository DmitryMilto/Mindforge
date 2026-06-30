using System;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class AItemMover : MonoBehaviour
{
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private RectTransform _rectTransform;
    
    public int Value { get; set; }

    public Tween MoveScale(Vector2 from, Vector2 to, float duration)
    {
        var sequence = DOTween.Sequence();
        var halfDuration = duration / 2;

        sequence.AppendCallback(() =>
        {
            gameObject.SetActive(true);
            _canvasGroup.alpha = 0;
            _rectTransform.position = from;
            _rectTransform.localScale = Vector3.one;
        });
        sequence.Append(_canvasGroup.DOFade(1, 0.1f));
        sequence.Append(_rectTransform.DOMove(to, duration));
        sequence.Join(_rectTransform.DOScale(3, halfDuration));
        sequence.Join(_rectTransform.DOScale(1, halfDuration).SetDelay(halfDuration));
        sequence.Append(_rectTransform.DOScale(1.5f, 0.1f));
        sequence.AppendCallback(() => gameObject.SetActive(false));

        return sequence;
    }
    
    public Tween Move(Vector2 from, Vector2 to, float duration)
    {
        var sequence = DOTween.Sequence();

        sequence.AppendCallback(() =>
        {
            gameObject.SetActive(true);
            _canvasGroup.alpha = 0;
            _rectTransform.position = from;
            _rectTransform.localScale = Vector3.one;
        });
        sequence.Append(_rectTransform.DOMove(to, duration));
        sequence.Join(_canvasGroup.DOFade(1, 0.5f));
        sequence.AppendCallback(() => gameObject.SetActive(false));

        return sequence;
    }
    
#if UNITY_EDITOR
    private void Reset()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _rectTransform = GetComponent<RectTransform>();
    }
#endif
}