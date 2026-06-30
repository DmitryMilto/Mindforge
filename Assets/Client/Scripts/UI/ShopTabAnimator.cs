using Client.Windows;
using DG.Tweening;
using Severex.Tabs;
using Severex.Tools;
using UnityEngine;

public class ShopTabAnimator : AMonoPageAnimator
{
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private ShopWindow _shopWindow;
    
    public override void HideFast()
    {
        _canvasGroup.blocksRaycasts = false;
        _canvasGroup.alpha = 0;
    }

    public override void ShowFast()
    {
        _canvasGroup.blocksRaycasts = true;
        _canvasGroup.alpha = 1;
    }

    public override Tween Hide()
    {
        _canvasGroup.blocksRaycasts = false;
        _shopWindow.OnStartHide();
        return DOTween.Sequence()
            .Append(_canvasGroup.DOFade(0, 0.2f))
            .AppendCallback(() =>
            {
                _shopWindow.OnHided();
            });
        
    }

    public override Tween Show()
    {
        GiftMenuButton.UpdateLastOpenedShopWindowTime();
        _shopWindow.OnStartShow();
        _shopWindow.TurnOnContentCanvasGroup();
        return DOTween.Sequence()
            .Append(_canvasGroup.DOFade(1, 0.2f))
            .AppendCallback(() => _canvasGroup.blocksRaycasts = true);
    }

    public override void Prepare()
    {
        gameObject.SetActive(true);
    }
  
}
