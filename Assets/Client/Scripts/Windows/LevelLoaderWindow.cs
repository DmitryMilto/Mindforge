using System;
using System.Collections;
using Client.UI;
using Firebase.Crashlytics;
using Severex.DataManager.Provider;
using Severex.Tools;
using Severex.Windows;
using UnityEngine;

namespace Client.Windows
{
    public class LevelLoaderWindow : BaseWindowAnimatedAlpha
    {
        [SerializeField] private LoadingAnimator _loadingAnimator;

        private Coroutine _coroutineCrashlytics;
        private DateTime _timeStartLoad;
       

        
        
        public override void OnStartShow()
        {
            base.OnStartShow();
            
            _loadingAnimator.Prepare();
        }

        public override void OnShowed()
        {
            base.OnShowed();

            _loadingAnimator.Play();
           
        }
        

        public override void OnHided()
        {
            base.OnHided();
            _loadingAnimator.Stop();
        }
    }
}