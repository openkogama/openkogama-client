using System;
using System.Reflection;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
    public class RewardedAd
    {
        private IRewardedAdClient _client;
        private bool _canShowAd;
        private Action<Reward> _userRewardEarnedCallback;

        public event Action<AdValue> OnAdPaid;
        public event Action OnAdClicked;
        public event Action OnAdImpressionRecorded;
        public event Action OnAdFullScreenContentOpened;
        public event Action OnAdFullScreenContentClosed;
        public event Action<AdError> OnAdFullScreenContentFailed;

        private sealed class _Load_c__AnonStorey0
        {
            internal Action<RewardedAd, LoadAdError> adLoadCallback;
            internal IRewardedAdClient client;

            private sealed class _Load_c__AnonStorey1
            {
                internal LoadAdError loadAdError;
                internal _Load_c__AnonStorey0 __f__ref_0;

                public _Load_c__AnonStorey1() { }

                internal void __m__0() { }
            }

            public _Load_c__AnonStorey0() { }

            internal void __m__0(object sender, EventArgs args) { }
            internal void __m__1(object sender, LoadAdErrorClientEventArgs error) { }
            internal void __m__2() { }
        }

        private sealed class _RegisterAdEvents_c__AnonStorey2
        {
            internal AdError adError;
            internal RewardedAd _this;

            public _RegisterAdEvents_c__AnonStorey2() { }

            internal void __m__0() { }
        }

        private sealed class _RegisterAdEvents_c__AnonStorey3
        {
            internal AdValueEventArgs args;
            internal RewardedAd _this;

            public _RegisterAdEvents_c__AnonStorey3() { }

            internal void __m__0() { }
        }

        private sealed class _RegisterAdEvents_c__AnonStorey4
        {
            internal Reward args;
            internal RewardedAd _this;

            public _RegisterAdEvents_c__AnonStorey4() { }

            internal void __m__0() { }
        }

        private RewardedAd(IRewardedAdClient client) { }

        public static void Load(string adUnitId, AdRequest request, Action<RewardedAd, LoadAdError> adLoadCallback) { }
        public bool CanShowAd() { return default; }
        public void Show(Action<Reward> userRewardEarnedCallback) { }
        public void Destroy() { }
        private void RegisterAdEvents() { }
        private void _RegisterAdEvents_m__0() { }
        private void _RegisterAdEvents_m__1(object sender, EventArgs args) { }
        private void _RegisterAdEvents_m__2(object sender, EventArgs args) { }
        private void _RegisterAdEvents_m__3(object sender, EventArgs args) { }
        private void _RegisterAdEvents_m__4(object sender, AdErrorClientEventArgs error) { }
        private void _RegisterAdEvents_m__5(object sender, AdValueEventArgs args) { }
        private void _RegisterAdEvents_m__6(object sender, Reward args) { }
        private void _RegisterAdEvents_m__7() { }
        private void _RegisterAdEvents_m__8() { }
        private void _RegisterAdEvents_m__9() { }
        private void _RegisterAdEvents_m__A() { }
    }
}
