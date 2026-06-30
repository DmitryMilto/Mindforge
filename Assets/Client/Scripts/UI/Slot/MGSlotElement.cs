using System;
using Severex.Tools;
using UnityEngine;
using UnityEngine.UI;

namespace MiniGames
{
    public class MGSlotElement : MonoBehaviour, IDynamicItem
    {
        [SerializeField] private RawImage _icon;
        
        private int _currentIndex = -1;

        public event Action<int> OnChangeView;

        public RawImage Icon => _icon;

        public int CurrentIndex => _currentIndex;

        private RectTransform _rectTransform;

        public RectTransform RectTransform =>
            _rectTransform ? _rectTransform : _rectTransform = transform as RectTransform;

        public void Init(Texture2D texture2D)
        {
            _icon.texture = texture2D;
            gameObject.SetActive(true);
        }

        public void OnSetView(int index)
        {
            _currentIndex = index;
            OnChangeView?.Invoke(index);
        }

        public void Deactivate()
        {
            
        }
    }
}