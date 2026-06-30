using DG.Tweening;
using UI;
using UnityEngine;

namespace Client.UI
{
    public class Splash : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _mainCanvasGroup;
        [SerializeField] private CanvasGroup _iconCanvasGroup;
        [SerializeField] private LoaderAnimation _loaderAnimation;

        private void Start()
        {
            _loaderAnimation.Play();
        }

        public Tween ShowLogo()
        {
            return _iconCanvasGroup.DOFade(1, 0.3f);
        }

        public Tween HideSplash()
        {
            _loaderAnimation.Stop();
            return DOTween.Sequence()
                .Append(_iconCanvasGroup.DOFade(0, 0.3f))
                .Append(_mainCanvasGroup.DOFade(0, 0.2f));
        }
    }
}