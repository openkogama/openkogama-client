using System;
using GoogleMobileAds.Mediation.AdColony.Common;

namespace GoogleMobileAds.Mediation.AdColony.Api
{
    public class AdColonyAppOptions
    {
        internal static readonly IAdColonyAppOptionsClient client;

        public AdColonyAppOptions() { }
        static AdColonyAppOptions() { }

        private static IAdColonyAppOptionsClient GetAdColonyAppOptionsClient() { return default; }
        public static void SetPrivacyFrameworkRequired(AdColonyPrivacyFramework privacyFramework, bool isRequired) { }
        public static bool GetPrivacyFrameworkRequired(AdColonyPrivacyFramework privacyFramework) { return default; }
        public static void SetPrivacyConsentString(AdColonyPrivacyFramework privacyFramework, string consentString) { }
        public static string GetPrivacyConsentString(AdColonyPrivacyFramework privacyFramework) { return default; }
        public static void SetUserId(string userId) { }
        public static string GetUserId() { return default; }
        public static void SetTestMode(bool isTestMode) { }
        public static bool IsTestMode() { return default; }
    }
}
