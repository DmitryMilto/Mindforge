using System;
using Severex.Windows;
using UI;
using UnityEngine;

namespace Client.Windows
{
    public class LoadingWindow : BaseWindowAnimatedAlpha
    {
        [SerializeField] private LoaderAnimation _loaderAnimation;

        private Action _onShowed;




        public void Initialize(Action onShowed = null)
        {
            _onShowed = onShowed;
        }
        public override void OnShowed()
        {
            base.OnShowed();
            _loaderAnimation.Play();
            _onShowed?.Invoke();
        }

        public override void OnHided()
        {
            base.OnHided();
            _loaderAnimation.Stop();
        }
    }
}