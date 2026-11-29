using System;
using GoogleMobileAds.Mediation.LiftoffMonetize.Common;

namespace GoogleMobileAds.Mediation.LiftoffMonetize.Api
{
    public class LiftoffMonetize
    {
        public static readonly ILiftoffMonetizeClient client;

        public LiftoffMonetize() { }
        static LiftoffMonetize() { }

        public static void UpdateConsentStatus(VungleConsentStatus consentStatus, string consentMessageVersion) { }
        public static void UpdateCCPAStatus(VungleCCPAStatus consentStatus) { }
        public static void SetGDPRStatus(bool gdprStatus) { }
        public static void SetGDPRMessageVersion(string gdprMessageVersion) { }
        public static void SetCCPAStatus(bool ccpaStatus) { }
    }
}
