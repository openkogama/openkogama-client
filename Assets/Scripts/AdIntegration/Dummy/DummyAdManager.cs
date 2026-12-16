using System;
using Assets.Scripts.AdIntegration;

namespace AdIntegration.Dummy
{
    public class DummyAdManager : IAdManager, IUpdatecontrollerSubscriberUpdate
    {
        public const bool PortalUIRealAdManagerInEditor = true;
        private IAdUIManager adUIHandler;
        private float startTime;
        private readonly float delay = 1.5f;
        private bool rewarded;
        private EmbeddedSiteConfigData siteData;
        private bool timeoutAsEnabled;
        private int timeoutSuccessDelay = 30;

        public string RewardedAdNotAvailableText => TM._("Ads not set up for this build target.");
        public TimeSpan TimeSinceLastAd => TimeSpan.MaxValue;
        public TimeSpan TimeSinceLastInterstitial => TimeSpan.MaxValue;
        public TimeSpan TimeSinceLastRewarded => TimeSpan.MaxValue;
        public bool ReadyForRewardedAdRequest => true;
        public bool ReadyForInterstitialAdRequest => true;

        public DummyAdManager() { }

        public void InitializeAdConfigSettings(AdConfigSettings config) { }

        public bool HideFullscreen()
        {
            return siteData.removeFullscreenButton;
        }

        public void InitializeCallbackManager(IAdUIManager handler)
        {
            UpdateController.AddUpdateObject(this, UpdatePriority.UPDATEBUCKET_STANDARD);
            adUIHandler = handler;
        }

        public void RequestRewardedAd(Action<RewardedAdResult> rewardedAdCallback, AdContext context) { }
        public void RequestInterstitial(Action<InterstitialAdResult> interstitialCallback, AdContext context) { }
        public void UpdateControllerUpdate() { }
    }
}
