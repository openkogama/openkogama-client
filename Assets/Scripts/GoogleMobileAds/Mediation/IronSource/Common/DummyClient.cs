using System;

namespace GoogleMobileAds.Mediation.IronSource.Common
{
    public class DummyClient : IIronSourceClient
    {
        public DummyClient() { }

        public void SetConsent(bool consent) { }
        public void SetMetaData(string key, string metaDataValue) { }
    }
}
