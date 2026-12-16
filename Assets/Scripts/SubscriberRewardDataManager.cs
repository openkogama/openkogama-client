using System;
using MV.WorldObject.GamePassSystem.GamePassEarnings;

public static class SubscriberRewardDataManager
{
    private static SubscriberRewardData subscriberRewardData = default;

    public static KogamaVatValues VatValues { get; set; }

    private struct SubscriberRewardData
    {
        public int baseXPBonus;
    }

    public static void SetBaseXPBonus(int baseXpBonus)
    {
        subscriberRewardData.baseXPBonus = baseXpBonus;
    }

    public static int GetBaseXpAmount()
    {
        return subscriberRewardData.baseXPBonus;
    }
}
