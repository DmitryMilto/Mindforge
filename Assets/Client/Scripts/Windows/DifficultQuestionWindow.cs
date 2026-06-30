using System;
using Severex.Analytics;
using Severex.Tools.Extensions;
using Severex.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;


public class DifficultQuestionWindow : BaseWindowAnimatedPosAlpha
{
   [SerializeField] private Button _continueBtn;

   private Action _onContinue;

   private void Start()
   {
      _continueBtn.onClick.AddListener(OnClickContinue);
   }

   public void Initialize(Action onContinue)
   {
      _onContinue = onContinue;

      AnalyticsManager.DifficultWindowShow();
   }

   private void OnClickContinue()
   {
      Close(()=>
      {
         _onContinue?.Invoke();
         _onContinue = null;
      });
   }
}
