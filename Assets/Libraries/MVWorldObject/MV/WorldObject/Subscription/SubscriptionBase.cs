using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.Subscription
{
    public abstract class SubscriptionBase
    {
        protected Dictionary<SubscriptionBenefit, SubscriptionRule> benefits;

        protected SubscriptionBase() { }

        public bool HasBenefit(SubscriptionBenefit subscriptionBenefit) { return default; }
        public bool TryGetRule<T>(SubscriptionBenefit subscriptionBenefit, out T rule) where T : SubscriptionRule { rule = default; return default; }
    }
}
