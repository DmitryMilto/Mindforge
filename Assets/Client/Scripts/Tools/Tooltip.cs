using DG.Tweening;
using TMPro;
using UnityEngine;

public class Tooltip : MonoBehaviour
{
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TextMeshProUGUI _messageTMP;

    private Sequence _sequence;

    public void Show(string text)
    {
        WhiteScreen.Instance.SetStateClickDetected(true);
        WhiteScreen.OnScreenClick += Hide;
        
        _messageTMP.text = text;
            
        _sequence?.Kill();
        _sequence = DOTween.Sequence()
            .AppendCallback(() =>
            {
                _canvasGroup.gameObject.SetActive(true);
                _canvasGroup.alpha = 0;
            })
            .Append(_canvasGroup.DOFade(1, 0.15f))
            .AppendInterval(3)
            .Append(_canvasGroup.DOFade(0, 0.15f))
            .AppendCallback(() => _canvasGroup.gameObject.SetActive(false));
    }

    private void Hide()
    {
        _sequence?.Kill();
        _sequence = DOTween.Sequence()
            .Append(_canvasGroup.DOFade(0, 0.1f))
            .AppendCallback(() => _canvasGroup.gameObject.SetActive(false));
        
        WhiteScreen.Instance.SetStateClickDetected(false);
        WhiteScreen.OnScreenClick -= Hide;
    }
}