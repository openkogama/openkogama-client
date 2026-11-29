using System;
using System.Collections.Generic;
using System.Reflection;
using GoogleMobileAds.Api.Mediation;

namespace GoogleMobileAds.Api
{
    [Serializable]
    public class AdRequest
    {
        public HashSet<string> Keywords;
        public Dictionary<string, string> Extras;
        public List<MediationExtras> MediationExtras;

        private static string Version { get; set; }

        static AdRequest() { }
        public AdRequest() { }
    }
}
