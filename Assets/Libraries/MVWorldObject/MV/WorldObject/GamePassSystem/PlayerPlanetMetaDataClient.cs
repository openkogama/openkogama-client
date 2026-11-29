using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;

namespace MV.WorldObject.GamePassSystem
{
    public class PlayerPlanetMetaDataClient
    {
        public GamePassTier gamePassTierSeen;
        public bool welcomeRewardClaimed;
        public System.DateTime lastDailyWelcomeRewardClaim;

        public PlayerPlanetMetaDataClient() { }
        public PlayerPlanetMetaDataClient(GamePassTier gamePassTierSeen, bool welcomeRewardClaimed, System.DateTime lastDailyWelcomeRewardClaim) { }

        public override string ToString() { return default; }
        public bool DailyWelcomeRewardClaimedToday() { return default; }
    }
}
