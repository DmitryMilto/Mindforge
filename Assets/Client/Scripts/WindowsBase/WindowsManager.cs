using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Severex.Ads;
using Severex.Tools;
using Severex.Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Severex.Windows
{
    public class WindowsManager : MonoBehaviour
    {
        private int MIN_ORDER = 10;
        private float SHADOW_ALPHA = 0.7f;
        private float SHADOW_FADE_IN_TIME = 0.2f;

        [SerializeField] private Graphic _shadow;
        [SerializeField] private GraphicRaycaster _shadowRaycaster;
        [SerializeField] private Canvas _mainCanvas;
        [SerializeField] private GraphicRaycaster _mainRaycaster;
        
        [SerializeField] private float _shadowAlphaValue = 1;
        
        public event Action<bool> OnOpenWindow; 
        public event Action<bool> OnCloseWindow;
        public event Action OnHidedWindow;
        public event Action<bool> OnChangeShadowFade; 
        
        private readonly List<BaseWindow> _windows = new List<BaseWindow>();
        private readonly Dictionary<string, BaseWindow> _cacheWindows = new Dictionary<string, BaseWindow>();
        [SerializeField] private WindowsConfig _windowsConfig;

        public BaseWindow TopWindow => _windows.LastOrDefault(w => w != null);
        private int TopOrder
        {
            get
            {
                var topWindow = TopWindow;
                return topWindow == null ? MIN_ORDER : topWindow.SortingOrder;
            }
        }

        private Canvas _shadowCanvas;

        private Sequence _showTween;
        private Sequence _hideTween;

        public void SetWindowsConfig(WindowsConfig windowsConfig) => _windowsConfig = windowsConfig;
        
        public void SetWindowsFromEvent(BaseWindow[] windows) => _windowsConfig?.AddWindowsFromLifeOpsModule(windows);

        public bool IsOpened<T>() where T : BaseWindow => _windows.Any(window => window is T);
        
        public bool IsOpenedAny() => _windows.Count > 0;

        public T GetWindow<T>() where T : BaseWindow
        {
            string windowName = typeof(T).Name.ToString();
            T window;
            if (_cacheWindows.ContainsKey(windowName))
            {
                window = _cacheWindows[windowName] as T;
                if (window != null) {
                    window.ResetDefaultValuesOnWindow();
                    return window;
                }
            }

            var windowPrefab = _windowsConfig != null ? _windowsConfig.GetWindow<T>(windowName) : Resources.Load<T>("Windows/" + windowName);
            
            window = InstantiateManager.InstantiateAndInject(windowPrefab, _mainCanvas.transform, false);
            window.InitializeWindow(this);

            if (!window.IsDestroyAfterClose) _cacheWindows[windowName] = window;
            window.HideFast();
            if (window.IsDestroyAfterClose) window.OnHidedCallback += () => Destroy(window.gameObject, 0.5f);

            return window;
        }

#region ShowWindow

        public T OpenWindow<T>(Action<T> callbackBeforeShow = null) where T : BaseWindow
        {
            T window = GetWindow<T>();
            callbackBeforeShow?.Invoke(window);
            ShowWindow(window);
            return window;
        }

        public Sequence ShowWindow(BaseWindow window)
        {
            var last = TopWindow;
            if (_windows.Count > 0 && window == last) return DOTween.Sequence();
            var tween = Show(window);
            
            if (!_windows.Contains(window)) _windows.Add(window);
            else
            {
                _windows.Remove(window);
                _windows.Add(window);
            }
            
            return tween;
        }


        public void ShowFastWindow(BaseWindow window)
        {
            var last = TopWindow;
            if (_windows.Count > 0 && window == last) return;
            
            ShowFast(window);
            
            if (!_windows.Contains(window)) _windows.Add(window);
            else
            {
                _windows.Remove(window);
                _windows.Add(window);
            }
            
        }

#endregion
        

        public Sequence Close<T>() where T : BaseWindow
        {
            var window = _windows.FirstOrDefault(w => w is T);
            if (window == null) return DOTween.Sequence();

            return Close(window);
        }

        public Sequence Close(BaseWindow window)
        {
            if (window != null) _windows.Remove(window);
            _windows.RemoveAll(w => w == null);
            
            OnCloseWindow?.Invoke(window.UseActivity);
            
            return Hide(window);
        }

        public Sequence CloseAll(bool competeActiveShowCloseAnimation = true)
        {
            if (competeActiveShowCloseAnimation)
            {
                _hideTween.Complete(true);
                _showTween.Complete(true);
            }

            var sequence = DOTween.Sequence();
            for (var i = _windows.Count - 1; i >= 0; i--)
            {
                var iInner = i;
                sequence.Append(Close(_windows[i]));
            }

            return sequence;
        }

        public void CloseFast(BaseWindow window)
        {
            if (window != null) _windows.Remove(window);
            _windows.RemoveAll(w => w == null);
            
            HideFast(window);
        }

        public void CloseAllFast()
        {
            for (var i = _windows.Count - 1; i >= 0; i--)
            {
                CloseFast(_windows[i]);
            }
        }
        
        private void Awake()
        {
            _mainCanvas.enabled = false;
            _mainRaycaster.enabled = false;
            
            //todo need?
            // _mainCanvas.worldCamera = OnceOnScene.UICamera;
            
            _shadowCanvas = _shadow.GetComponent<Canvas>();
            _shadowCanvas.overrideSorting = true;
            _shadowCanvas.enabled = false;
            _shadowRaycaster.enabled = false;
            if(Math.Abs(_shadowAlphaValue - 1) > 0.001f){
                SHADOW_ALPHA = _shadowAlphaValue;
            }
            _shadow.SetAlpha(0);

            // gameObject.SetActive(false);
        }

        private void DisableInterations()
        {
            //todo
            // _screen.DisableInteractions();
        }

        private void EnableInterations()
        {
            //todo
            // _screen.EnableInteractions();
        }

        private Sequence Hide(BaseWindow window)
        {
            _hideTween = DOTween.Sequence();
            if (window == null) return _hideTween;
            
            _hideTween.AppendCallback(DisableInterations);
            _hideTween.AppendCallback(window.OnStartHide);
            _hideTween.Append(window.Hide());
            _hideTween.AppendCallback(window.OnHided);
            _hideTween.AppendCallback(window.CallHidedCallback);
            
#if !NO_APPLOVIN
            if(AdsManager.GetController<AdsDefaultController>() != null)AdsManager.SetWindowsHidden(_windows.Count <= 0 || TopWindow.IsShowBanner);
#endif

            if (_windows.Count > 0)
            {
                var isShadow = window.IsNeedShadow;
                if (!TopWindow.IsNeedShadow && isShadow) if(!window.IsShadowWaitNewWindow) _hideTween.Append(_shadow.DOFade(0, SHADOW_FADE_IN_TIME));
                
                // // open all needed windows from top
                // for (var i = _windows.Count - 1; i >= 0; i--)
                // {
                //     var openWindow = _windows[i];
                //     if (openWindow.IsShowing)
                //     {
                //         _hideTween.AppendCallback(() =>
                //         {
                //             if (openWindow.IsNeedShadow && !isShadow) _shadow.SetAlpha(SHADOW_ALPHA);
                //             openWindow.ShowFast();
                //         });
                //     }
                //     
                //     // if (openWindow.IsTopAlone) break;
                // }
            }
            else
            {
                if (window.IsNeedShadow) if(!window.IsShadowWaitNewWindow) _hideTween.Append(_shadow.DOFade(0, SHADOW_FADE_IN_TIME));
            }
            
            _hideTween.AppendCallback(() =>
            {
                if (!window.IsShadowWaitNewWindow) _shadowCanvas.sortingOrder = TopOrder - 1;
            });

            if (_windows.Count == 0)
            {
                if(!window.IsShadowWaitNewWindow) _hideTween.AppendCallback(OnLastClosed);
            }
            
            _hideTween.AppendCallback(EnableInterations);
            _hideTween.OnComplete(() =>
            {
                OnHidedWindow?.Invoke();
            });

            return _hideTween;
        } 

        private void HideFast(BaseWindow window)
        {
            if (window == null) return;
            
            window.OnStartHide();
            window.HideFast();
            window.OnHided();
            window.CallHidedCallback();
            
            if(!window.IsShadowWaitNewWindow)_shadowCanvas.sortingOrder = TopOrder - 1;
            
#if !NO_APPLOVIN
            if(AdsManager.GetController<AdsDefaultController>() != null)AdsManager.SetWindowsHidden(_windows.Count <= 0 || TopWindow.IsShowBanner);
#endif

            if (_windows.Count > 0)
            {
                var isShadow = window.IsNeedShadow;
                if (!TopWindow.IsNeedShadow && isShadow) if(!window.IsShadowWaitNewWindow)  _shadow.SetAlpha(0);

                // // open all needed windows from top
                // for (var i = _windows.Count - 1; i >= 0; i--)
                // {
                //     var openWindow = _windows[i];
                //     if (openWindow.IsShowing)
                //     {
                //         if (openWindow.IsNeedShadow && !isShadow) _shadow.SetAlpha(SHADOW_ALPHA);
                //         openWindow.ShowFast();
                //     }
                //     
                //     // if (openWindow.IsTopAlone) break;
                // }
            }
            else
            {
                if (window.IsNeedShadow) if(!window.IsShadowWaitNewWindow)  _shadow.SetAlpha(0);

                if(!window.IsShadowWaitNewWindow) OnLastClosed();
            }
        }

        private Sequence Show(BaseWindow window)
        {
            _showTween = DOTween.Sequence();
            if (window == null) return _showTween;
            
            _showTween.AppendCallback(DisableInterations);
            
#if !NO_APPLOVIN
            if(AdsManager.GetController<AdsDefaultController>() != null)AdsManager.SetWindowsHidden(window.IsShowBanner);
#endif

            if (_windows.Count == 0)
            {
                _showTween.AppendCallback(() => OnFirstOpened(window));
            }
            // else if (window.IsTopAlone)
            // {
            //     for (var i = _windows.Count - 1; i >= 0; i--)
            //     {
            //         if (_windows[i] == null || !_windows[i].IsShowing) continue;
            //
            //         var iInner = i;
            //         _showTween.AppendCallback(() =>
            //         {
            //             _windows[iInner].HideFast();
            //         });
            //     }
            // }
            // else
            // {
            //     var topWindow = TopWindow;
            //     if (topWindow.IsTopAlone && topWindow.IsShowing) topWindow.HideFast();
            // }

            _showTween.AppendCallback(window.OnStartShow);

            var order = TopOrder;
            _shadowCanvas.sortingOrder = order + 1;
            window.SortingOrder = order + 2;

            if (window.IsNeedShadow) if(!window.IsShadowWaitNewWindow) _showTween.Append(_shadow.DOFade(SHADOW_ALPHA, SHADOW_FADE_IN_TIME));

            _showTween.Append(window.Show());
            _showTween.AppendCallback(() => {
                OnOpenWindow?.Invoke(window.UseActivity);
                window.OnShowed();
            });
            _showTween.AppendCallback(window.CallShowedCallback);
            _showTween.AppendCallback(EnableInterations);

            return _showTween;
        }

        private void ShowFast(BaseWindow window)
        {
            if (window == null) return;
            
#if !NO_APPLOVIN
            if(AdsManager.GetController<AdsDefaultController>() != null)AdsManager.SetWindowsHidden(window.IsShowBanner);
#endif

            if (_windows.Count == 0) OnFirstOpened(window);
            // else if (window.IsTopAlone)
            // {
            //     for (var i = _windows.Count - 1; i >= 0; i--)
            //     {
            //         if (_windows[i] == null || !_windows[i].IsShowing) continue;
            //
            //         var iInner = i;
            //         _windows[iInner].HideFast();
            //     }
            // }
            // else
            // {
            //     var topWindow = TopWindow;
            //     if (topWindow.IsTopAlone && topWindow.IsShowing) topWindow.HideFast();
            // }

            window.OnStartShow();

            var order = TopOrder;
            _shadowCanvas.sortingOrder = order + 1;
            window.SortingOrder = order + 2;

            if (window.IsNeedShadow) if(!window.IsShadowWaitNewWindow) _shadow.SetAlpha(SHADOW_ALPHA);

            window.ShowFast();
            window.OnShowed();
            window.CallShowedCallback();
        }

        private void OnLastClosed()
        {
            _mainCanvas.enabled = false;
            _shadowCanvas.enabled = false;

            _mainRaycaster.enabled = false;
            _shadowRaycaster.enabled = false;
        }

        private void OnFirstOpened(BaseWindow window)
        {
            _mainCanvas.enabled = true;
            _shadowCanvas.enabled = true;

            _mainRaycaster.enabled = true;
            _shadowRaycaster.enabled = true;
        }

        public void ShowOrHideShadowWhileOpenWindow(BaseWindow window, bool isShadowShow) {
            var needShadow = window.IsNeedShadow;
            if(needShadow && !isShadowShow){
                _shadow.SetAlpha(0);
            }
            else if(needShadow){
                _shadow.SetAlpha(SHADOW_ALPHA);
            }
            OnChangeShadowFade?.Invoke(isShadowShow);
        }

        public Sequence ShowOrHideShadow(float endValue){
            var sequence = DOTween.Sequence();

            sequence.Append(_shadow.DOFade(endValue, SHADOW_FADE_IN_TIME));
            
            return sequence;
        }
    }

}