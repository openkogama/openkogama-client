using System;
using GoogleMobileAds.Mediation;
using GoogleMobileAds.Mediation.AdColony.Api;

namespace GoogleMobileAds.Api.Mediation.AdColony
{
    [Obsolete("Use `GoogleMobileAds.Mediation.AdColony.Api.AdColonyAppOptions` instead.")]
    public class AdColonyAppOptions
    {
        public AdColonyAppOptions() { }

        public static void SetPrivacyFrameworkRequired(AdColonyPrivacyFramework privacyFramework, bool isRequired) { }
        public static bool GetPrivacyFrameworkRequired(AdColonyPrivacyFramework privacyFramework) { return default; }
        public static void SetPrivacyConsentString(AdColonyPrivacyFramework privacyFramework, string consentString) { }
        public static string GetPrivacyConsentString(AdColonyPrivacyFramework privacyFramework) { return default; }

        public static void SetUserId(string userId)
        {
            client.SetUserId(userId);
        }

        public static string GetUserId()
        {
            return client.GetUserId();
        }

        public static void SetTestMode(bool isTestMode)
        {
            client.SetTestMode(isTestMode);
        }

        public static bool IsTestMode()
        {
            return client.IsTestMode();
        }
    }
}
