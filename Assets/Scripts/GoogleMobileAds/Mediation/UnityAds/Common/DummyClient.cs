using System;

namespace GoogleMobileAds.Mediation.UnityAds.Common
{
    public class DummyClient : IUnityAdsClient
    {
        public DummyClient() { }

        public void SetConsentMetaData(string key, bool metaDataValue) { }
    }
}
