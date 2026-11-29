using System;
using System.Reflection;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
    public class LoadAdError : AdError
    {
        private ILoadAdErrorClient _client;

        public LoadAdError(ILoadAdErrorClient client) : base(default(IAdErrorClient)) { }

        public override string ToString() { return default; }
    }
}
