using System;

namespace Assets.Scripts.AdIntegration.Mobile
{
    public class AdMobCredentials
    {
        public readonly string AppId;
        public readonly string RewardedAdUnitId;
        public readonly string InterstitialAdUnitId;
        public readonly string BannerAdUnitId;

        public AdMobCredentials(string appId, string rewardedAdUnitId, string interstitialAdUnitId, string bannerAdUnitId) { }

        public override string ToString() { return default; }
    }
}
