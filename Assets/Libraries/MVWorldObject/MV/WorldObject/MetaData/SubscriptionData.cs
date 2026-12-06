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

        public static SubscriptionData GetTouristProfileData()
        {
            SubscriptionData subscriptionData = new SubscriptionData();
            subscriptionData.SubscriptionType = SubscriptionType.None;
            return subscriptionData;
        }

        private TimeSpan GetTimeLeft()
        {
            TimeSpan timeSpan = DateTime.UtcNow - SubscriptionActivateTime;
            return SubscriptionDuration - timeSpan;
        }

        public bool GetHasTimeLeft()
        {
            return GetTimeLeft().TotalSeconds > 0.0;
        }
    }
}
