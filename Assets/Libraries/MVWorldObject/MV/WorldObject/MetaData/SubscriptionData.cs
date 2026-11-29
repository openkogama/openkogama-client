using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.Subscription;

namespace MV.WorldObject.MetaData
{
    public class SubscriptionData
    {
        public SubscriptionType SubscriptionType;
        public SubscriptionType ExpiredSubscriptionType;
        public System.DateTime SubscriptionActivateTime;
        public TimeSpan SubscriptionDuration;

        public SubscriptionData() { }

        public static SubscriptionData GetTouristProfileData() { return default; }
        private TimeSpan GetTimeLeft() { return default; }
        public bool GetHasTimeLeft() { return default; }
    }
}
