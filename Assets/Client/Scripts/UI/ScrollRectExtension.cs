using System.Collections;
using Severex.Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Client.UI
{
    public class ScrollRectExtension : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private CanvasGroup _scrollBarCanvasGroup;
        [SerializeField] private int _bottomOffset;

        public ScrollRect ScrollRect => _scrollRect;
        
        private bool _showedScrollbar;
        private Coroutine _prepareScrollRectCoroutine;
        private Coroutine _hideScrollbarCoroutine;

        public void Initialize()
        {
            _prepareScrollRectCoroutine = CoroutineManager.StartCoroutineStatic(PrepareScrollRect());
        }

        private IEnumerator PrepareScrollRect()
        {
            yield return null;

            _scrollRect.enabled = _scrollRect.content.rect.height > _scrollRect.viewport.rect.height - _bottomOffset;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_scrollRect.enabled) return;

            TryShow();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (_hideScrollbarCoroutine != null)
            {
                CoroutineManager.StopCoroutineStatic(_hideScrollbarCoroutine);
                _hideScrollbarCoroutine = null;
            }

            if (_showedScrollbar)
            {
                _hideScrollbarCoroutine = CoroutineManager.StartCoroutineStatic(HideScrollbarCoroutine());
            }
        }

        private void TryShow()
        {
            if (!_showedScrollbar)
            {
                _scrollBarCanvasGroup.alpha = 1;
                _showedScrollbar = true;
            }

            if (_hideScrollbarCoroutine != null)
            {
                CoroutineManager.StopCoroutineStatic(_hideScrollbarCoroutine);
                _hideScrollbarCoroutine = null;
            }
        }

        private IEnumerator HideScrollbarCoroutine()
        {
            yield return new WaitForSeconds(1);

            _scrollBarCanvasGroup.alpha = 0;
            _hideScrollbarCoroutine = null;

            yield return null;

            _showedScrollbar = false;
        }

        public void Dispose()
        {
            _scrollRect.enabled = false;

            if (_prepareScrollRectCoroutine != null)
            {
                CoroutineManager.StopCoroutineStatic(_prepareScrollRectCoroutine);
                _prepareScrollRectCoroutine = null;
            }

            if (_hideScrollbarCoroutine != null)
            {
                CoroutineManager.StopCoroutineStatic(_hideScrollbarCoroutine);
                _hideScrollbarCoroutine = null;
            }

            var scrollPos = _scrollRect.content.anchoredPosition;
            scrollPos.y = 0;
            _scrollRect.content.anchoredPosition = scrollPos;

            _scrollBarCanvasGroup.alpha = 0;
        }
    }
}