using System;
using System.Collections.Generic;
using System.Reflection;

namespace GoogleMobileAds.Api
{
    [Serializable]
    public class RequestConfiguration
    {
        public TagForChildDirectedTreatment? TagForChildDirectedTreatment;
        public TagForUnderAgeOfConsent? TagForUnderAgeOfConsent;
        public List<string> TestDeviceIds;
        [Obsolete("Use PublisherFirstPartyIdEnabled instead.")]
        public bool? SameAppKeyEnabled;

        public RequestConfiguration() { }
    }
}
