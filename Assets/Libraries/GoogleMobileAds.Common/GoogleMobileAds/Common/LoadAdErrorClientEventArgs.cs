using System;
using System.Reflection;

namespace GoogleMobileAds.Common
{
    public class LoadAdErrorClientEventArgs : EventArgs
    {
        public ILoadAdErrorClient LoadAdErrorClient { get; }
    }
}
