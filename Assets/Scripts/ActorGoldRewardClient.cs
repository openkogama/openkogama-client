using System;
using MV.Common;

public class ActorGoldRewardClient : IActorRewardClient
{
    public int goldAmount;

    public RewardType RewardType { get; set; }
    public RewardRarity RewardRarity { get; set; }

    public ActorGoldRewardClient() { }

    public override string ToString() { return default; }
}
