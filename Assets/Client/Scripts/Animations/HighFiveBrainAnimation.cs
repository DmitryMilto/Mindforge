using DG.Tweening;
using UnityEngine;

namespace Client.Animations
{
    public class HighFiveBrainAnimation : ABrainAnimation
    {
        [SerializeField] private CanvasGroup _splash;
        
        [Header("Left Brainy:")]
        [SerializeField] private RectTransform _leftBrainyBoby;
        [SerializeField] private RectTransform _leftBrainyArm1;
        [SerializeField] private RectTransform _leftBrainyArm2;
        [SerializeField] private RectTransform _leftBrainyEye1Main;
        [SerializeField] private RectTransform _leftBrainyEye2Main;
        [SerializeField] private RectTransform _leftBrainyEye2Fg;
        
        [Header("Right Brainy:")]
        [SerializeField] private RectTransform _rightBrainyBoby;
        [SerializeField] private RectTransform _rightBrainyArm1;
        [SerializeField] private RectTransform _rightBrainyArm2;
        [SerializeField] private RectTransform _rightBrainyEye1Main;
        [SerializeField] private RectTransform _rightBrainyEye2Main;
        [SerializeField] private RectTransform _rightBrainyEye2Fg;

        public override void StartAnimation()
        {
            base.StartAnimation();
            _animation = Animation().SetLoops(int.MaxValue);
        }

        public override void StopAnimation()
        {
            _animation?.Kill();
        }

        public override void PrepareAnimation()
        {
            base.PrepareAnimation();

            _leftBrainyBoby.localEulerAngles = new Vector3(0, 0, -4);
            _leftBrainyArm1.localEulerAngles = new Vector3(0, 0, -2);
            _leftBrainyArm2.localEulerAngles = Vector3.zero;
            _leftBrainyEye1Main.localPosition = new Vector3(-51f, 31f, 0);
            _leftBrainyEye2Main.localPosition = new Vector3(13f, 11f, 0);
            _leftBrainyEye2Fg.localScale = Vector3.one;
            
            _rightBrainyBoby.localEulerAngles = new Vector3(0, 0, -5);
            _rightBrainyArm1.localEulerAngles = new Vector3(0, 0, -15);
            _rightBrainyArm2.localEulerAngles = new Vector3(0, 0, -7);
            _rightBrainyEye1Main.localPosition = new Vector3(-51f, 31f, 0);
            _rightBrainyEye2Main.localPosition = new Vector3(13f, 11f, 0);
            _rightBrainyEye2Fg.localScale = Vector3.one;

            _splash.alpha = 0;
            _splash.transform.localScale = Vector3.zero;
        }

        private Sequence Animation()
        {
            var sequence = DOTween.Sequence();

            sequence.Append(_leftBrainyBoby.DOLocalRotate(new Vector3(0, 0, -6), 0.3f));
            sequence.Join(_leftBrainyArm1.DOLocalRotate(new Vector3(0, 0, 0), 0.3f));
            sequence.Join(_leftBrainyArm2.DOLocalRotate(new Vector3(0, 0, -23), 0.3f));
            
            sequence.Join(_rightBrainyBoby.DOLocalRotate(new Vector3(0, 0, -6), 0.3f));
            sequence.Join(_rightBrainyArm1.DOLocalRotate(new Vector3(0, 0, -35), 0.3f));
            sequence.Join(_rightBrainyArm2.DOLocalRotate(new Vector3(0, 0, -10), 0.3f));

            sequence.AppendInterval(0.1f);
            
            sequence.Append(_leftBrainyBoby.DOLocalRotate(new Vector3(0, 0, -4), 0.3f));
            sequence.Join(_leftBrainyArm1.DOLocalRotate(new Vector3(0, 0, -2), 0.3f));
            sequence.Join(_leftBrainyArm2.DOLocalRotate(new Vector3(0, 0, 17), 0.3f));
            
            sequence.Join(_rightBrainyBoby.DOLocalRotate(new Vector3(0, 0, -5), 0.3f));
            sequence.Join(_rightBrainyArm1.DOLocalRotate(new Vector3(0, 0, -15), 0.3f));
            sequence.Join(_rightBrainyArm2.DOLocalRotate(new Vector3(0, 0, 0), 0.3f));

            sequence.Append(_leftBrainyArm2.DOLocalRotate(Vector3.zero, 0.3f));
            sequence.Join(_rightBrainyArm2.DOLocalRotate(new Vector3(0, 0, -7), 0.3f));
            
            sequence.Insert(0.5f, SplashAnimation());

            sequence.Append(_leftBrainyEye1Main.DOLocalMove(new Vector3(-44, 28, 0), 0.2f));
            sequence.Join(_leftBrainyEye2Main.DOLocalMove(new Vector3(21, 8, 0), 0.2f));
            sequence.Join(_rightBrainyEye1Main.DOLocalMove(new Vector3(-44, 28, 0), 0.2f));
            sequence.Join(_rightBrainyEye2Main.DOLocalMove(new Vector3(21, 8, 0), 0.2f));
            
            sequence.AppendInterval(1f);
            
            sequence.Append(_leftBrainyEye2Fg.DOScaleY(0, 0.2f));
            sequence.Append(_leftBrainyEye2Fg.DOScaleY(1, 0.2f));
            
            sequence.AppendInterval(1f);
            
            sequence.Append(_rightBrainyEye2Fg.DOScaleY(0, 0.2f));
            sequence.Append(_rightBrainyEye2Fg.DOScaleY(1, 0.2f));
            
            sequence.AppendInterval(1f);
            
            return sequence;
        }

        private Sequence SplashAnimation()
        {
            var sequence = DOTween.Sequence();
            
            sequence.Append(_splash.DOFade(1, 0.2f));
            sequence.Join(_splash.transform.DOScale(1.5f, 0.3f));
            sequence.Append(_splash.DOFade(0, 0.2f));
            
            return sequence;
        }
    }
}