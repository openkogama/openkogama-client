using System;
using Assets.Scripts.AdIntegration;

namespace AdIntegration.Dummy
{
    public class DummyAdManager : IAdManager, IUpdatecontrollerSubscriberUpdate
    {
        public const bool PortalUIRealAdManagerInEditor = true;
        private IAdUIManager adUIHandler;
        private float startTime;
        private readonly float delay;
        private bool rewarded;
        private EmbeddedSiteConfigData siteData;
        private bool timeoutAsEnabled;
        private int timeoutSuccessDelay;

        public string RewardedAdNotAvailableText { get => default; }
        public TimeSpan TimeSinceLastAd { get => default; }
        public TimeSpan TimeSinceLastInterstitial { get => default; }
        public TimeSpan TimeSinceLastRewarded { get => default; }
        public bool ReadyForRewardedAdRequest { get => default; }
        public bool ReadyForInterstitialAdRequest { get => default; }

        public DummyAdManager() { }

        public void InitializeAdConfigSettings(AdConfigSettings config) { }
        public bool HideFullscreen() { return default; }
        public void InitializeCallbackManager(IAdUIManager handler) { }
        public void RequestRewardedAd(Action<RewardedAdResult> rewardedAdCallback, AdContext context) { }
        public void RequestInterstitial(Action<InterstitialAdResult> interstitialCallback, AdContext context) { }
        public void UpdateControllerUpdate() { }
    }
}
