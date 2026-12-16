using System;
using Assets.Scripts.AdIntegration;

namespace AdIntegration.InHouse
{
    public class InHouseAdManager : IAdManager
    {
        private InHouseAdController inHouseAdController;
        private bool rewarded;
        private Action<RewardedAdResult> rewardCallback;
        private Action<InterstitialAdResult> interstitialCallback;
        private AdContext adContext;
        private bool timeoutAsEnabled;
        private int timeoutSuccessDelay = 20;

        public string RewardedAdNotAvailableText => TM._("Ads not set up for this build target.");
        public TimeSpan TimeSinceLastAd => TimeSpan.MaxValue;
        public TimeSpan TimeSinceLastInterstitial => TimeSpan.MaxValue;
        public TimeSpan TimeSinceLastRewarded => TimeSpan.MaxValue;
        public bool ReadyForRewardedAdRequest { get; private set; }
        public bool ReadyForInterstitialAdRequest { get => default; }

        public InHouseAdManager() { }

        public void InitializeAdConfigSettings(AdConfigSettings config)
        {
            timeoutAsEnabled = config.AdTimeoutAsSuccess;
            timeoutSuccessDelay = config.AdTimeoutAsSuccessDelay;
        }

        public bool HideFullscreen()
        {
            return false;
        }

        public void InitializeCallbackManager(IAdUIManager handler)
        {
            UpdateInitStatus();
        }

        public void RequestRewardedAd(Action<RewardedAdResult> rewardedAdCallback, AdContext context) { }

        private void OnRewardedFinished(bool obj)
        {
            OnAdFinished();
            rewardCallback?.Invoke(RewardedAdResult.RewardUnlocked);
        }

        private void OnAdFinished() { }

        private void OnInterstitialFinished(bool obj)
        {
            OnAdFinished();
            interstitialCallback?.Invoke(InterstitialAdResult.Done);
        }

        public void RequestInterstitial(Action<InterstitialAdResult> callback, AdContext context) { }
        private void PrepareAd(bool reward, AdContext context) { }
        public void InitializeAdController(InHouseAdController controller) { }

        private void UpdateInitStatus()
        {
            ReadyForRewardedAdRequest = inHouseAdController != null;
        }
    }
}
