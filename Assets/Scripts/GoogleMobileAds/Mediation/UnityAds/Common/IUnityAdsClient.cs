using System;

namespace GoogleMobileAds.Mediation.UnityAds.Common
{
    public interface IUnityAdsClient
    {
        void SetConsentMetaData(string key, bool metaDataValue);
    }
}
