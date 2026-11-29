using System;
using System.Collections.Generic;
using System.Reflection;
using GoogleMobileAds.Api;

namespace GoogleMobileAds.Common
{
    public interface IInitializationStatusClient
    {
        Dictionary<string, AdapterStatus> getAdapterStatusMap();
    }
}
