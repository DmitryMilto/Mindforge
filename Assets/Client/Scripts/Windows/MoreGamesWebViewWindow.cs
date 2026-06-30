using System;
using Severex.Windows;
using UnityEngine;

public class MoreGamesWebViewWindow : BaseWindow
{
    [SerializeField] private MoreGamesWebView _moreGameWebView;
    
    private Action _closeCallback;

    public void Initialize(Action closeCallback = null)
    {
        _closeCallback = closeCallback;
        _moreGameWebView.gameObject.SetActive(true);
        _moreGameWebView.Init(() =>
        {
            Close();
        });
    }
    
    public override void OnStartHide()
    {
        _moreGameWebView.CloseWebView();
        base.OnStartHide();
    }
    
    private void OnDestroy()
    {
        OnHided();
    }

    public override void OnHided()
    {
        base.OnHided();
        _closeCallback?.Invoke();
    }
}
