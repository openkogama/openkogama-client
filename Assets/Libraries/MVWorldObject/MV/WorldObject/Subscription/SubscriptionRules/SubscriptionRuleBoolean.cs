using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.Subscription;

namespace MV.WorldObject.Subscription.SubscriptionRules
{
    public class SubscriptionRuleBoolean : SubscriptionRule
    {
        private bool Enabled { get; set; }

        public SubscriptionRuleBoolean(bool enabled)
        {
            Enabled = enabled;
        }
    }
}
