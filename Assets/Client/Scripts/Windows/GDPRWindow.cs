using System;
using Client;
using DG.Tweening;
using Severex.Analytics;
using Severex.Tools;
using UnityEngine;
using UnityEngine.UI;


public class GDPRWindow : MonoBehaviour,IGdprPlatformView
{
    public event Action OnGdprWindowAccept;
    public void Show()
    {
        throw new NotImplementedException();
    }

    [SerializeField] private Button _accept;
    [SerializeField] private TMProLinker _rules;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private VerticalLayoutGroup _verticalLayoutGroup;
    [SerializeField] private RectTransform _verticalLayoutGroupRect;

    private void OnShowed()
    {
        _accept.onClick.AddListener(AcceptGDPRInner);
        _rules.OnLink += OpenLink;
    }

    public void OnStartHide()
    {
        _accept.onClick.RemoveAllListeners();
        _rules.OnLink -= OpenLink;
    }

    public void Show(float bottomPadding)
    {
        _verticalLayoutGroup.padding.bottom = (int)bottomPadding + 48;
        LayoutRebuilder.ForceRebuildLayoutImmediate(_verticalLayoutGroupRect);
      
        var seq = DOTween.Sequence();
        seq.Append(_canvasGroup.DOFade(1, 0.5f));
        seq.OnComplete(OnShowed);
    }

    private void OpenLink(string id)
    {
        switch (id)
        {
            case "terms":
                Application.OpenURL(GameConstants.TermsUrl);
                break;
            case "privacy":
                Application.OpenURL(GameConstants.PrivacyUrl);
                break;
        }
    }

    private void AcceptGDPRInner()
    {
        Close(OnGdprWindowAccept);
    }

    private void Close(Action endCallback)
    {
        OnStartHide();
        var seq = DOTween.Sequence();
        seq.Append(_canvasGroup.DOFade(0, 0.5f));
        seq.AppendCallback(() => endCallback?.Invoke());
    }
}