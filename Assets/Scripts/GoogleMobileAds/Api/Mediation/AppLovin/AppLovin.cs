using System;
using GoogleMobileAds.Mediation;
using GoogleMobileAds.Mediation.AppLovin.Common;

namespace GoogleMobileAds.Api.Mediation.AppLovin
{
    [Obsolete("Use `GoogleMobileAds.Mediation.AppLovin.Api.AppLovin` instead.")]
    public class AppLovin
    {
        public AppLovin() { }

        public static void Initialize()
        {
            client.Initialize();
        }

        public static void SetHasUserConsent(bool hasUserConsent)
        {
            client.SetHasUserConsent(hasUserConsent);
        }

        public static void SetIsAgeRestrictedUser(bool isAgeRestrictedUser)
        {
            client.SetIsAgeRestrictedUser(isAgeRestrictedUser);
        }

        public static void SetDoNotSell(bool doNotSell) { }

        private static IAppLovinClient GetAppLovinClient()
        {
            return AppLovinClientFactory.AppLovinInstance();
        }
    }
}
