using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum XPRewardType : byte
    {
        None = 0,
        PlayModeRepeatPlayTime = 1,
        EditModeRepeatPlayTime = 2,
        AvatarEditModeRepeatPlayTime = 3,
        SmallFirstTimeReward = 4,
        MediumFirstTimeReward = 5,
        HugeFirstTimeReward = 6,
        TierUnlockedReward = 7,
        RewardedAd = 8
    }
}
