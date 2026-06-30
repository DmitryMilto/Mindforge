using DG.Tweening;
using UnityEngine;

namespace UI
{
    public class LoaderAnimation : MonoBehaviour
    {
        [SerializeField] private RectTransform _rectTransform;

        private Sequence _sequence;

        public virtual void Play()
        {
            _sequence?.Kill(true);
            _rectTransform.gameObject.SetActive(true);
            _rectTransform.localEulerAngles = new Vector3(0, 180, 0);
            _sequence = DOTween.Sequence();
            _sequence.Append(Animation());
        }

        public virtual void Stop()
        {
            _rectTransform.gameObject.SetActive(false);
            OnDestroy();
        }

        private Tween Animation()
        {
            return _rectTransform.DOLocalRotate(new Vector3(0, 180, 360), 1.5f, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear)
                .SetLoops(int.MaxValue, LoopType.Restart);
        }

        private void OnDestroy()
        {
            _sequence?.Kill(true);
            _sequence = null;
        }
    }
}