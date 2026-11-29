using System;
using System.Reflection;
using GoogleMobileAds.Api;

namespace GoogleMobileAds.Common
{
    public interface IMobileAdsClient
    {
        void Initialize(Action<IInitializationStatusClient> initCompleteAction);
        void SetiOSAppPauseOnBackground(bool pause);
        void SetRequestConfiguration(RequestConfiguration requestConfiguration);
    }
}
