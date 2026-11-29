using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.Subscription.SubscriptionTypes.BuiltInTypes;

namespace MV.WorldObject.Subscription
{
    public class SubscriptionRulesWrapper
    {
        private readonly SubscriptionBase subscriptionBase;
        private readonly SubscriptionDefault subscriptionDefault;
        public readonly SubscriptionType SubscriptionType;

        public SubscriptionRulesWrapper(SubscriptionType subscriptionType) { }

        public bool HasBenefit(SubscriptionBenefit subscriptionBenefit) { return default; }
        public T GetRule<T>(SubscriptionBenefit subscriptionBenefit) where T : SubscriptionRule { return default; }
        private static SubscriptionBase GetSubscription(SubscriptionType subscriptionType) { return default; }
        public override string ToString() { return default; }
    }
}
