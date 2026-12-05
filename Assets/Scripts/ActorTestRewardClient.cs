using System;
using MV.Common;

public class ActorTestRewardClient : IActorRewardClient
{
    public int xpAmount;

    public RewardType RewardType { get; set; }
    public RewardRarity RewardRarity { get; set; }

    public ActorTestRewardClient() { }

    public override string ToString()
    {
        return $"RewardType {RewardType}. RewardRarity {RewardRarity}. xpAmount {xpAmount}.";
    }
}
