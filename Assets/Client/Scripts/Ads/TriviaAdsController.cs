using System;
using Client.RemoteConfig;
using Severex.Ads;
using Severex.RemoteConfig;
using Severex.Tools;
using UnityEngine.UIElements;

namespace Client.Scripts.Ads
{
    public class TriviaAdsController : AdsDefaultController
    {
        public override event Action<bool> OnBannerEnableChange;
        
        private bool _overrideRemoteBannerEnable = true;
        public bool IsReadyToShowBanner { get; set; }
        
        public TriviaAdsController(IAdsPlatform platform) : base(platform) { }

        public void OnRemoteConfigFetched(bool isFetched)
        {
            if (!isFetched) return;
            
            _isBannerEnabled &= RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.ads_on_banners);
            _afterRewardInterDelay = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.time_reward_inter_delay);
            DDebug.Log($"[Test] {_isBannerEnabled} from OnRemoteConfigFetched TriviaAdsController");
            AdsManager.SetRewardResetInterDelay(RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.reward_inter_delay));

            var daysSpecialDelay = RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.days_of_special_inter_delay);
            var installDate = AppData.InstallDate;


            if (DateTime.Now > installDate.AddDays(daysSpecialDelay))
            {
                AdsManager.SetDefaultInterstitialDelay(RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.inter_delay));
            }else
            {
                AdsManager.SetDefaultInterstitialDelay(RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.inter_delay_special));
            }

            
            SetInterstitialPlacements();
            SetActiveBanners(_isBannerEnabled);
        }
        
        public void SetActiveBanners(bool active)
        {
            if (!IsReadyToShowBanner) return;

            SetBannerActive(active);
        }

        public void SetInterstitialPlacements()
        {
            var placementsString = RemoteConfigManager<RemoteKey>.GetString(RemoteKey.ad_inter_placements_off);
            if (string.IsNullOrEmpty(placementsString)) return;

            var placements = placementsString.Split(',');

            for (var i = 0; i < placements.Length; i++)
            {
                if (string.IsNullOrEmpty(placements[i])) continue;

                AdsManager.SetCustomInterstitialPlaceActive(placements[i], false);
            }
        }

        public void SetCustomInterstitialDelays() //todo maybe remote config
        {
            AdsManager.SetCustomInterstitialDelays(GameConstants.AdsPlacement.UseBooster, 0);
        }

       
        
        public override float GetBannerHeight(float canvasHeight)
        {
            if (!_isBannerEnabled)
            {
                return (_platform.GetBannerHeight() * canvasHeight / Severex.Screen.Screen.ScreenHeight) / 2;
            }

            return _platform.GetBannerHeight() * canvasHeight / Severex.Screen.Screen.ScreenHeight;
        }

        // public override float GetClientBannerHeight(float canvasHeight)
        // {
        //     if (!_isBannerEnabled)
        //     {
        //         return 0;
        //     }
        //
        //     return _platform.GetBannerHeight() * canvasHeight / Severex.Screen.Screen.ScreenHeight;
        // }

        public float GetHeightWithoutBannerArea(float canvasHeight)
        {
            return (_platform.GetBannerHeight() * canvasHeight / Severex.Screen.Screen.ScreenHeight) / 2;
        }
        
        public void SetEnableBanner(bool setEnableStatus)
        {
            _overrideRemoteBannerEnable = setEnableStatus;
        }

        public override void OnAdsChanged(bool enabled)
        {
            DDebug.Log($"[AdsManager] OnAdsChanged {enabled}");
            _requestAdsTime = DateTime.Now;

            _isInterEnabled = enabled;
            IsAdsRequested = true;

            var bannerEnabledChanged = enabled != _isBannerEnabled;
            
            _isBannerEnabled = _overrideRemoteBannerEnable ? enabled : _overrideRemoteBannerEnable;
            DDebug.Log($"[Test] {_isBannerEnabled} from OnAdsChanged TriviaAdsController");

            RecacheAds();

            if (bannerEnabledChanged || enabled != _isBannerVisible)
            {
                OnBannerEnableChange?.Invoke(enabled);
                UpdateBanner();
            }
        }
        
       
    }
}