using System;
using MV.WorldObject.GamePassSystem.GamePassEarnings;

public static class SubscriberRewardDataManager
{
    private static SubscriberRewardData subscriberRewardData;

    public static KogamaVatValues VatValues { get; set; }

    private struct SubscriberRewardData
    {
        public int baseXPBonus;
    }

    static SubscriberRewardDataManager() { }

    public static void SetBaseXPBonus(int baseXpBonus) { }
    public static int GetBaseXpAmount() { return default; }
}
