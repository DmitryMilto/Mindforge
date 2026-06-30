using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.UI
{
    [RequireComponent(typeof(ScrollRect))]
    public class ScrollRectSeparators : MonoBehaviour
    {
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private Graphic _topSeparator;
        //[SerializeField] private Graphic _bottomSeparator;

        private void OnValidate()
        {
            if (_scrollRect == null) _scrollRect = GetComponent<ScrollRect>();
        }

        private void OnDestroy()
        {
            _scrollRect.onValueChanged.RemoveAllListeners();
        }

        private void Start()
        {
            _scrollRect.onValueChanged.AddListener(OnChangedValue);
        }

        private void OnChangedValue(Vector2 position)
        {
            if (position.y >= 1)
            {
                _topSeparator?.gameObject.SetActive(false);
            }
            else if (position.y <= 0)
            {
               // _bottomSeparator?.gameObject.SetActive(false);
            }
            else
            {
                if (_topSeparator is not null && !_topSeparator.gameObject.activeSelf)
                {
                    _topSeparator.gameObject.SetActive(true);
                }
                
                /*if (_bottomSeparator is not null && !_bottomSeparator.gameObject.activeSelf)
                {
                    _bottomSeparator.gameObject.SetActive(true);
                }*/
            }
        }
    }
}