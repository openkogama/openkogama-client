using System;

namespace Assets.Scripts.AdIntegration
{
    public enum RewardedAdResult
    {
        ErrorClient = 0,
        ErrorInternal = 1,
        ErrorTimeout = 2,
        RewardUnlocked = 3,
        RewardNotUnlocked = 4
    }
}
