using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.Subscription;

namespace MV.WorldObject.Subscription.SubscriptionRules
{
    public class XpBooster : SubscriptionRule
    {
        public readonly int baseBoost;
        public readonly int firstOtherMemberBoost;
        public readonly int otherMembersBoost;
        public readonly int maxMemberBoost;

        public XpBooster(int baseBoost, int firstOtherMemberBoost, int otherMembersBoost, int maxMemberBoost) { }

        public int GetTotalXPBoost(int membersCount) { return default; }
    }
}
