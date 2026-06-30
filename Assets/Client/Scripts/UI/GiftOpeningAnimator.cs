using DG.Tweening;
using UnityEngine;

namespace Client.Scripts.UI
{
    public class GiftOpeningAnimator : MonoBehaviour
    {
        [SerializeField] private RectTransform _boxCover;
        [SerializeField] private CanvasGroup _shadowStart;
        [SerializeField] private CanvasGroup _shadowEnd;

        [SerializeField] private Vector3 _pos1;
        [SerializeField] private Vector3 _shadowPos;
        [SerializeField] private Vector3 _pos2;
        [SerializeField] private Vector3 _pos3;
        [SerializeField] private Vector3 _rotate1;

        public Tween Play()
        {
            var sequence = DOTween.Sequence();

            sequence.Append(_boxCover.DOLocalMove(_pos1, 0.3f));
            sequence.Join(_shadowStart.transform.DOLocalMove(_shadowPos, 0.3f));
            sequence.Join(_shadowStart.DOFade(0, 0.2f));
            sequence.AppendCallback(() =>
            {
                _boxCover.DOLocalRotate(_rotate1, 0.6f);
            });
            sequence.Append(_boxCover.DOLocalMove(_pos2, 0.3f));
            sequence.Append(_boxCover.DOLocalMove(_pos3, 0.3f));
            sequence.Join(_shadowEnd.DOFade(1, 0.1f).SetDelay(0.2f));

            return sequence;
        }

        public void Dispose()
        {
            var zero = Vector3.zero;
            _boxCover.localPosition = zero;
            _boxCover.localEulerAngles = zero;
            _shadowStart.transform.localPosition = zero;
            _shadowStart.alpha = 1;
            _shadowEnd.alpha = 0;
        }
        
#if UNITY_EDITOR
        [ContextMenu("Play")]
        public void PlayTest()
        {
            Play();
        }
        
        [ContextMenu("Reset")]
        public void ResetView()
        {
            Dispose();
        }
#endif
    }
}