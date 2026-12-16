using System;

namespace GoogleMobileAds.Mediation.LiftoffMonetize.Api
{
    public class LiftoffMonetizeRewardedVideoMediationExtras : LiftoffMonetizeMediationExtras
    {
        public override string AndroidMediationExtraBuilderClassName => "com.google.unity.mediation.liftoffmonetize.VungleUnityRewardedVideoExtrasBuilder";

        public LiftoffMonetizeRewardedVideoMediationExtras() { }
    }
}
