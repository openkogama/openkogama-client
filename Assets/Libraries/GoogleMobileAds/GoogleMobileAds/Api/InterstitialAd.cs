using System;
using System.Reflection;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
    public class InterstitialAd
    {
        protected internal IInterstitialClient _client;
        protected internal bool _canShowAd;

        public event Action<AdValue> OnAdPaid;
        public event Action OnAdClicked;
        public event Action OnAdImpressionRecorded;
        public event Action OnAdFullScreenContentOpened;
        public event Action OnAdFullScreenContentClosed;
        public event Action<AdError> OnAdFullScreenContentFailed;

        private sealed class _Load_c__AnonStorey0
        {
            internal IInterstitialClient client;
            internal Action<InterstitialAd, LoadAdError> adLoadCallback;

            private sealed class _Load_c__AnonStorey1
            {
                internal InterstitialAd interstitialAd;
                internal _Load_c__AnonStorey0 __f__ref_0;

                public _Load_c__AnonStorey1() { }

                internal void __m__0() { }
            }

            private sealed class _Load_c__AnonStorey2
            {
                internal LoadAdError loadAdError;
                internal _Load_c__AnonStorey0 __f__ref_0;

                public _Load_c__AnonStorey2() { }

                internal void __m__0() { }
            }

            public _Load_c__AnonStorey0() { }

            internal void __m__0(object sender, EventArgs args) { }
            internal void __m__1(object sender, LoadAdErrorClientEventArgs error) { }
        }

        private sealed class _RegisterAdEvents_c__AnonStorey3
        {
            internal AdError adError;
            internal InterstitialAd _this;

            public _RegisterAdEvents_c__AnonStorey3() { }

            internal void __m__0() { }
        }

        private sealed class _RegisterAdEvents_c__AnonStorey4
        {
            internal AdValueEventArgs args;
            internal InterstitialAd _this;

            public _RegisterAdEvents_c__AnonStorey4() { }

            internal void __m__0() { }
        }

        private InterstitialAd(IInterstitialClient client) { }

        public static void Load(string adUnitId, AdRequest request, Action<InterstitialAd, LoadAdError> adLoadCallback) { }
        public bool CanShowAd() { return default; }

        public void Show()
        {
            client.ShowInterstitial();
        }

        public void Destroy()
        {
            client.DestroyInterstitial();
        }

        public ResponseInfo GetResponseInfo() { return default; }
        protected internal virtual void RegisterAdEvents() { }
        private void _RegisterAdEvents_m__0() { }
        private void _RegisterAdEvents_m__1(object sender, EventArgs args) { }
        private void _RegisterAdEvents_m__2(object sender, EventArgs args) { }
        private void _RegisterAdEvents_m__3(object sender, EventArgs args) { }
        private void _RegisterAdEvents_m__4(object sender, AdErrorClientEventArgs error) { }
        private void _RegisterAdEvents_m__5(object sender, AdValueEventArgs args) { }
        private void _RegisterAdEvents_m__6() { }
        private void _RegisterAdEvents_m__7() { }
        private void _RegisterAdEvents_m__8() { }
        private void _RegisterAdEvents_m__9() { }
    }
}
