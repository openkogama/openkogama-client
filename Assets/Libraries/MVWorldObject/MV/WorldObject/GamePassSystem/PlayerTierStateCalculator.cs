using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;

namespace MV.WorldObject.GamePassSystem
{
    public class PlayerTierStateCalculator
    {
        public bool gamePassRewardsActivated;
        public bool gamePointVelocityIsZero;
        public int welcomeReward;
        public Dictionary<GamePassTier, PlayerTierThresholds> progressionThresholds;

        public PlayerTierStateCalculator() { }
        public PlayerTierStateCalculator(bool gamePassRewardsActivated, bool gamePointVelocityIsZero, int welcomeReward, Dictionary<GamePassTier, PlayerTierThresholds> progressionThresholds) { }

        public Dictionary<GamePassTier, PlayerTierState> GetTierPricingState(int playerGamePoints, GamePassTier playerGamePassTier) { return default; }
        private Dictionary<GamePassTier, PlayerTierState> GetTierPricingStateBasedOnUserTier(GamePassTier playerGamePassTier) { return default; }
        private Dictionary<GamePassTier, PlayerTierState> GetTierPricingStateBasedOnUserGamePointAmount(int playerGamePoints, GamePassTier playerGamePassTier) { return default; }
        public GamePassTier GetUnlockedTier(int gamePoints, GamePassTier curGamePassTier) { return default; }
        public override string ToString() { return default; }
    }
}
