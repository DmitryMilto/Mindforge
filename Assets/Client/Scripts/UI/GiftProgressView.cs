using System.Collections.Generic;
using Client.Data;
using DG.Tweening;
using Severex.Tools.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.UI
{
    public class GiftProgressView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private Slider _slider;
        [SerializeField] private CanvasGroup _fillPartCanvasGroup;

        private const string TitleKey = "gift_progress_title";

        private int _previousCategoryLevel;
        private bool _isEvent;

        public void Initialize(int playerLevel, CategoryInfo nextCategory, List<CategoryInfo> allCategories,bool isEvent = false)
        {
            _isEvent = isEvent;
            if (_isEvent)
            {
                var curLevel = playerLevel % GameConstants.EventGiftLevels;
                SetView(curLevel, 0, GameConstants.EventGiftLevels);
            }
            else
            {
                if (nextCategory == null)
                {
                    gameObject.SetActive(false);
                    return;
                }

                gameObject.SetActive(true);
                int nextCategoryLevel;
                if (nextCategory != allCategories[^1])
                {
                    var nextCategoryIndex = allCategories.IndexOf(nextCategory);
                    nextCategoryLevel = nextCategory.OpenedFrom;
                    _previousCategoryLevel = nextCategoryIndex > 0
                        ? allCategories[nextCategoryIndex - 1].OpenedFrom
                        : 0;
                }
                else
                {
                    nextCategoryLevel = nextCategory.OpenedFrom;
                    _previousCategoryLevel = allCategories[^2].OpenedFrom;
                }

                // Hack to change min value on gift progress bar
                if (nextCategory.MinLevel.HasValue)
                {
                    if (_previousCategoryLevel < nextCategory.MinLevel)
                    {
                        _previousCategoryLevel = nextCategory.MinLevel.Value;
                    }
                }

                SetView(playerLevel - _previousCategoryLevel, 0, nextCategoryLevel - _previousCategoryLevel);
            }
           
        }
        
        
        

        private void SetView(int currentValue, int minValue, int maxValue)
        {
            SetText(currentValue, maxValue);
            _slider.minValue = minValue;
            _slider.maxValue = maxValue;
            _slider.value = currentValue;
            _fillPartCanvasGroup.alpha = currentValue > 0 ? 1 : 0 ;
        }

        public Tween PlayFillAnimation(int value)
        {
            var sequence = DOTween.Sequence();
            if (!gameObject.activeSelf) return sequence;
            
            if (_isEvent)
            {
                var curLevel = (value % GameConstants.EventGiftLevels) == 0 
                    ? GameConstants.EventGiftLevels 
                    : (value % GameConstants.EventGiftLevels);
                if (!gameObject.activeSelf) return sequence;
                sequence.Append(_slider.DOValue(curLevel, 0.3f));
                if (curLevel == 1) sequence.Join(_fillPartCanvasGroup.DOFade(1, 0.1f));
                sequence.AppendCallback(() => SetText(curLevel, (int)_slider.maxValue));
                
                
                return sequence;
            }
            else
            {
                value -= _previousCategoryLevel;

                sequence.Append(_slider.DOValue(value, 0.3f));
                if (value == 1) sequence.Join(_fillPartCanvasGroup.DOFade(1, 0.1f));
                sequence.AppendCallback(() => SetText(value, (int) _slider.maxValue));

                return sequence;
            }
        }

        private void SetText(int currentValue, int maxValue)
        {
            _title.text = string.Format(TitleKey.Translate(), currentValue, maxValue);
        }
    }
}