using System;
using GoogleMobileAds.Mediation.IronSource.Common;

namespace GoogleMobileAds.Mediation.IronSource.Api
{
    public class IronSource
    {
        internal static readonly IIronSourceClient client;

        public IronSource() { }

        public static void SetConsent(bool consent) { }
        public static void SetMetaData(string key, string metaDataValue) { }
    }
}
