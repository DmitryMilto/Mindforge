using System;
using TMPro;
using UnityEngine;

namespace Client.UI
{
    public class QuestionTimerView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _timerText;
        
        private int _warningTime;
        private bool _isWarningTime;
        private const string TIMER_TEMPLATE_MINUTES = "{0:D2}:{1:D2}";
        private Func<bool> _customConditionForWarningTime;
        

        public void Prepare(int startTime, int warningTime,Func<bool> customCondition = null)
        {
            _customConditionForWarningTime = customCondition;
            _warningTime = warningTime;
            UpdateView(startTime);
        }

        public void UpdateView(int seconds)
        {
            var time = new TimeSpan(0, 0, seconds);
            _timerText.text = string.Format(TIMER_TEMPLATE_MINUTES, time.Minutes, time.Seconds);
            var customCondition = _customConditionForWarningTime?.Invoke();
            var flag = customCondition ?? true;
            
            if (!_isWarningTime && seconds <= _warningTime && flag)
            {
                _timerText.color = GameConstants.GameColors.TimerWarning;
                _isWarningTime = true;
            }
        }

        public void Dispose()
        {
            _isWarningTime = false;
            _warningTime = 0;
            _timerText.text = string.Empty;
            _timerText.color = GameConstants.GameColors.TimerRegular;
        }
    }
}