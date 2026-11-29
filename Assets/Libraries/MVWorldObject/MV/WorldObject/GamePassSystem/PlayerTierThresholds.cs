using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.GamePassSystem
{
    public class PlayerTierThresholds
    {
        public int goldPriceRequirement;
        public int gamePointRequirement;
        public TimeSpan estimatedRequiredPlaytime;

        public PlayerTierThresholds() { }
        public PlayerTierThresholds(int goldPriceRequirement, int gamePointRequirement, TimeSpan estimatedRequiredPlaytime) { }

        public static PlayerTierThresholds operator +(PlayerTierThresholds a, PlayerTierThresholds b) { return default; }
        public override string ToString() { return default; }
    }
}
