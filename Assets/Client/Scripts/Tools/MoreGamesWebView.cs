using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Client.RemoteConfig;
using DG.Tweening;
using Newtonsoft.Json;
using Severex.RemoteConfig;
using Severex.Tools;
using UI;
using UnityEngine;

public class MoreGamesWebView : MonoBehaviour
{
    [SerializeField] private WebViewObject _webViewObject;
    [SerializeField] private LoaderAnimation _loaderAnimation;
    

    private Action _closeCallback;
    
    private bool _loaded;
    private bool _isLoading;
    private bool _isBusy;
    private Coroutine _loaderCoroutine;
    private Coroutine _waitAndLoadLocalCoroutine;

    
    
    private void Awake()
    {
        _webViewObject.Init(cb: JSHandler
            , err: WebViewErrorHandler
            , httpErr: WebViewErrorHandler
            , ld: LoadedHandler
            , enableWKWebView: true
#if UNITY_EDITOR
            , separated: true
#endif
        );
        
    }
    
    public  void Init(Action closeCallback)
    {
        _loaderAnimation.Play();
        _closeCallback = closeCallback;
        _loaded = false;

        _webViewObject.SetMargins(0, 0, 0, 0);
        _webViewObject.SetVisibility(false);
        _webViewObject.gameObject.SetActive(true);

        var url =
#if UNITY_ANDROID
            RemoteConfigManager<RemoteKey>.GetString(RemoteKey.more_game_android_url);
#elif UNITY_IOS
            RemoteConfigManager<RemoteKey>.GetString(RemoteKey.more_game_ios_url);
#endif
        
        _webViewObject.LoadURL(url);
        _isBusy = false;
    }
    
     private void LoadedHandler(string s)
    {
        if (_webViewObject.Progress() < 100) return;
        DDebug.Log($"[JSHandler] LoadedHandler: {s}, progress: {_webViewObject.Progress()}");
        
        if (!_loaded)
        {
            _loaded = true;
        }

        if (!string.IsNullOrEmpty(s))
        {
            if (_waitAndLoadLocalCoroutine != null) CoroutineManager.StopCoroutineStatic(_waitAndLoadLocalCoroutine);
        }
        
        DOTween.Sequence().AppendInterval(0.3f).AppendCallback(() =>
        {
            _webViewObject.SetVisibility(true);
            _loaderAnimation.Stop();
        });
    }
    
    private void WebViewErrorHandler(string error)
    {
        DDebug.Log("[WebViewManager] WebViewErrorHandler: " + error);
        _webViewObject.SetVisibility(false);
        _webViewObject.gameObject.SetActive(false);
        _closeCallback?.Invoke();
        _closeCallback = null;
       
    }
    private void JSHandler(string data)
    {
        Debug.Log("[WebViewManager] JSHandler data: " + data);
        Match m = Regex.Match(data, @"action = ("")*(?<action>[^""]+)("")*;");
        var action = m.Groups["action"];
        switch(action.Value) {
            case "close":
                CloseButtonClick();
                break;
            //TODO: Check pressed button on page
            /*case "press":
            Debug.LogError("press");
            break;*/
        }
    }

    
    /*private void JSHandler(string data)
    {
        Debug.Log($"[{this}] JSHandler data: " + data);
        Match m = Regex.Match(data, @"action = ("")*(?<action>[^""]+)("")*;");
        var action = m.Groups["action"];

        if(action.Name == "action" && action.Value != "close")
        {
            Debug.Log($"[{this}] Click - {action.Value}");
            Application.OpenURL(action.Value);
        }
        else
        {
            Debug.Log($"[{this}] Click - close");
            CloseButtonClick();
        }
    }*/
    
    
    private void CloseButtonClick()
    {
        if (_isLoading || _isBusy) return;
        _isBusy = true;
        
        _webViewObject.SetVisibility(false);
        _webViewObject.gameObject.SetActive(false);
        _closeCallback?.Invoke();
        _closeCallback = null;
    }
    
    public void CloseWebView()
    {
        _webViewObject.SetVisibility(false);
        _webViewObject.gameObject.SetActive(false);
        
        if (_waitAndLoadLocalCoroutine != null) CoroutineManager.StopCoroutineStatic(_waitAndLoadLocalCoroutine);
        if (_loaderCoroutine != null) CoroutineManager.StopCoroutineStatic(_loaderCoroutine);
        _loaderAnimation.Stop();
    }
    
    
    
}
