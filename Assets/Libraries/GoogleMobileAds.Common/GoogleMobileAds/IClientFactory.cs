using System;
using System.Reflection;
using GoogleMobileAds.Common;

namespace GoogleMobileAds
{
    public interface IClientFactory
    {
        IInterstitialClient BuildInterstitialClient();
        IRewardedAdClient BuildRewardedAdClient();
        IMobileAdsClient MobileAdsInstance();
    }
}
