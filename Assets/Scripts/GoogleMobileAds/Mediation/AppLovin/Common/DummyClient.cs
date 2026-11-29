using System;

namespace GoogleMobileAds.Mediation.AppLovin.Common
{
    public class DummyClient : IAppLovinClient
    {
        public DummyClient() { }

        public void Initialize() { }
        public void SetHasUserConsent(bool hasUserConsent) { }
        public void SetIsAgeRestrictedUser(bool isAgeRestrictedUser) { }
        public void SetDoNotSell(bool doNotSell) { }
    }
}
