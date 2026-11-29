using System;
using Assets.Scripts.AdIntegration;

namespace Assets.Scripts.AdIntegration.Web
{
    public class AdSDKManager : IAdManager
    {
        private Action<InterstitialAdResult> interstitialCallback;
        private Action<RewardedAdResult> rewardedCallback;
        private IAdSDK adSDK;
        private bool wasInitializedSuccessfully;

        public System.Type AdSDKType { get => default; }
        public bool WasInitializedSuccessfully { get => default; }
        public string RewardedAdNotAvailableText { get => default; }
        public TimeSpan TimeSinceLastAd { get => default; }
        public TimeSpan TimeSinceLastInterstitial { get => default; }
        public TimeSpan TimeSinceLastRewarded { get => default; }
        public bool ReadyForRewardedAdRequest { get => default; }
        public bool ReadyForInterstitialAdRequest { get => default; }

        public AdSDKManager(EmbeddedSite site) { }

        private void OnAdSDKInitReady() { }
        public void RequestInterstitial(Action<InterstitialAdResult> interstitialCallback, AdContext context) { }
        public void RequestRewardedAd(Action<RewardedAdResult> rewardedAdCallback, AdContext context) { }
        public void InitializeAdConfigSettings(AdConfigSettings config) { }
        public bool HideFullscreen() { return default; }
        public void InitializeCallbackManager(IAdUIManager handler) { }
    }
}
