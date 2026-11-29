using System;
using System.Reflection;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
    public class ResponseInfo
    {
        private IResponseInfoClient _client;

        public ResponseInfo(IResponseInfoClient client) { }

        public override string ToString() { return default; }
    }
}
