using System;
using System.Collections.Generic;
using System.Reflection;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
    public class InitializationStatus
    {
        private IInitializationStatusClient client;

        internal InitializationStatus(IInitializationStatusClient client)
        {
            this.client = client;
        }

        public Dictionary<string, AdapterStatus> getAdapterStatusMap()
        {
            return client.getAdapterStatusMap();
        }
    }
}
