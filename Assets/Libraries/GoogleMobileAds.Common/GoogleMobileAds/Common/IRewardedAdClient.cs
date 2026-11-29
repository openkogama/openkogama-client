using System;
using System.Reflection;
using GoogleMobileAds.Api;

namespace GoogleMobileAds.Common
{
    public interface IRewardedAdClient
    {
        event EventHandler<EventArgs> OnAdLoaded;
        event EventHandler<LoadAdErrorClientEventArgs> OnAdFailedToLoad;
        event EventHandler<AdValueEventArgs> OnPaidEvent;
        event EventHandler<Reward> OnUserEarnedReward;
        event EventHandler<AdErrorClientEventArgs> OnAdFailedToPresentFullScreenContent;
        event EventHandler<EventArgs> OnAdDidPresentFullScreenContent;
        event EventHandler<EventArgs> OnAdDidDismissFullScreenContent;
        event EventHandler<EventArgs> OnAdDidRecordImpression;
        event Action OnAdClicked;

        void CreateRewardedAd();
        void LoadAd(string adUnitID, AdRequest request);
        void Show();
        void DestroyRewardedAd();
    }
}
