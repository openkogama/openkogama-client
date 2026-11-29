using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public class GoldRewardedForLevelData
    {
        public int level;
        public int goldReward;

        public GoldRewardedForLevelData() { }
        public GoldRewardedForLevelData(int level, int goldReward) { }

        public override string ToString() { return default; }
    }
}
