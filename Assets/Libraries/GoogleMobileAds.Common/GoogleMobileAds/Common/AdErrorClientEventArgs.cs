using System;
using System.Reflection;

namespace GoogleMobileAds.Common
{
    public class AdErrorClientEventArgs : EventArgs
    {
        public IAdErrorClient AdErrorClient { get; }
    }
}
