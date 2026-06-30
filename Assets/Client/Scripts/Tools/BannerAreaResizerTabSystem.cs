using Severex.Ads;
using Severex.Screen.BannerArea;
using Severex.Tools;
using UnityEngine;


public  class BannerAreaResizerTabSystem : ABannerArea
	{
		public override float BannerHeight()
		{
			DDebug.Log($"[BannerArea] Try - {AdsManager.GetController<AdsDefaultController>() == null} ");
			if (AdsManager.GetController<AdsDefaultController>() == null) return 0;

#if !NO_APPLOVIN
			if (!AdsManager.IsBannerEnabled)
				return 0;
			return AdsManager.GetBannerHeight(_rootTransform.rect.height);
#else
			return 0;
#endif
		}

		protected override void ApplyBannerArea(float bottom) {
			_rectTransform.offsetMin = new Vector2(0, bottom);
		}
	}


