using System;
using GoogleMobileAds.Mediation;

namespace GoogleMobileAds.Api.Mediation.IronSource
{
    [Obsolete("Use `GoogleMobileAds.Mediation.IronSource.Api.IronSource` instead.")]
    public class IronSource
    {
        public IronSource() { }

        public static void SetConsent(bool consent)
        {
            client.SetConsent(consent);
        }

        public static void SetMetaData(string key, string metaDataValue) { }
    }
}
