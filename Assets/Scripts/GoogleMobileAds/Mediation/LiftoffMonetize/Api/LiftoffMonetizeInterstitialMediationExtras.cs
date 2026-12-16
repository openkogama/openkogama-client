using System;

namespace GoogleMobileAds.Mediation.LiftoffMonetize.Api
{
    public class LiftoffMonetizeInterstitialMediationExtras : LiftoffMonetizeMediationExtras
    {
        public override string AndroidMediationExtraBuilderClassName => "com.google.unity.mediation.liftoffmonetize.VungleUnityInterstitialExtrasBuilder";

        public LiftoffMonetizeInterstitialMediationExtras() { }
    }
}
