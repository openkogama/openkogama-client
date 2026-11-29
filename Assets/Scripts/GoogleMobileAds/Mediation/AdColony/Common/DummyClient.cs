using System;
using GoogleMobileAds.Mediation.AdColony.Api;

namespace GoogleMobileAds.Mediation.AdColony.Common
{
    public class DummyClient : IAdColonyAppOptionsClient
    {
        public DummyClient() { }

        public void SetPrivacyFrameworkRequired(AdColonyPrivacyFramework privacyFramework, bool isRequired) { }
        public bool GetPrivacyFrameworkRequired(AdColonyPrivacyFramework privacyFramework) { return default; }
        public void SetPrivacyConsentString(AdColonyPrivacyFramework privacyFramework, string consentString) { }
        public string GetPrivacyConsentString(AdColonyPrivacyFramework privacyFramework) { return default; }
        public void SetUserId(string userId) { }
        public string GetUserId() { return default; }
        public void SetTestMode(bool isTestMode) { }
        public bool IsTestMode() { return default; }
    }
}
