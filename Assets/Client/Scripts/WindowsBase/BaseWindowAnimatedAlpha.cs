using DG.Tweening;
using UnityEngine;

namespace Severex.Windows
{
	public abstract class BaseWindowAnimatedAlpha : BaseWindow
	{
		[Header("Animations")] 
		[SerializeField] protected CanvasGroup _canvasGroup;

		public override void HideFast()
		{
			base.HideFast();
			_canvasGroup.alpha = 0;
		}

		public override void ShowFast()
		{
			base.ShowFast();
			_canvasGroup.alpha = 1;
		}

		public override Sequence Hide()
		{
			var sequence = DOTween.Sequence();
			sequence.Append(_canvasGroup.DOFade(0, 0.3f).SetEase(Ease.InQuad));
			sequence.Append(base.Hide());
			return sequence;
		}

		public override Sequence Show()
		{
			var sequence = DOTween.Sequence();
			sequence.Append(base.Show());
			sequence.Append(_canvasGroup.DOFade(1, 0.3f).SetEase(Ease.OutQuad));
			return sequence;
		}

#if UNITY_EDITOR
		private void Reset()
		{
			if (_canvasGroup == null) _canvasGroup = GetComponentInChildren<CanvasGroup>();
		}
#endif
	}
}