using System;
using GoogleMobileAds.Mediation.UnityAds.Common;

namespace GoogleMobileAds.Mediation.UnityAds.Api
{
    public class UnityAds
    {
        internal static readonly IUnityAdsClient client;

        public UnityAds() { }
        static UnityAds() { }

        public static void SetConsentMetaData(string key, bool metaDataValue) { }
    }
}
