using System;
using System.Collections.Generic;
using UnityEngine;

namespace Severex.Windows
{
    [CreateAssetMenu(fileName = "WindowsConfig", menuName = "Severex/WindowsConfig", order = 0)]
    public class WindowsConfig : ScriptableObject
    {
        [SerializeField] private BaseWindow[] _windows;

        private Dictionary<string, BaseWindow> _windowsById = new Dictionary<string, BaseWindow>();

        public T GetWindow<T>(string windowName) where T : BaseWindow
        {
            if (_windowsById.ContainsKey(windowName)) return _windowsById[windowName] as T;

            for (var i = 0; i < _windows.Length; i++)
            {
                if (_windows[i] is not T) continue;
                
                _windowsById.Add(windowName, _windows[i]);
                break;
            }
#if LIFE_OPS
            if(_windowsEvent != null)
            {
                for (var i = 0; i < _windowsEvent.Length; i++)
                {
                    if (_windowsEvent[i] is not T) continue;
                    if (_windowsById.ContainsKey(windowName)) break;

                    _windowsById.Add(windowName, _windowsEvent[i]);
                    break;
                }
            }
#endif
            
            return _windowsById.ContainsKey(windowName) ? _windowsById[windowName] as T : null;
        }
        
#if LIFE_OPS
        private BaseWindow[] _windowsEvent;
        public void AddWindowsFromLifeOpsModule(BaseWindow[] windowsEvent)
        {
            _windowsEvent = windowsEvent;
        }
#endif
    }
}