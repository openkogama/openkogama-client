using System;
using GoogleMobileAds.Api.Mediation;

namespace GoogleMobileAds.Mediation.AdColony.Api
{
    public class AdColonyMediationExtras : MediationExtras
    {
        public const string ShowPrePopupKey = "show_pre_popup";
        public const string ShowPostPopupKey = "show_post_popup";

        public override string AndroidMediationExtraBuilderClassName => "com.google.unity.mediation.adcolony.AdColonyUnityExtrasBuilder";
        public override string IOSMediationExtraBuilderClassName => "AdColonyExtrasBuilder";

        public AdColonyMediationExtras() { }

        public void SetShowPrePopup(bool showPrePopup) { }
        public void SetShowPostPopup(bool showPostPopup) { }
    }
}
