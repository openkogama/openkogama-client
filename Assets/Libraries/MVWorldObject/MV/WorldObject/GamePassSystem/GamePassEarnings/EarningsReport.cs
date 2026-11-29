using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;

namespace MV.WorldObject.GamePassSystem.GamePassEarnings
{
    public class EarningsReport
    {
        public Dictionary<GamePassTier, int> gamePassTierEarningsGold;
        public Dictionary<string, int> gameBoosterEarningsGold;

        public int TotalEarningsGold { get => default; }

        public EarningsReport() { }
        public EarningsReport(Dictionary<GamePassTier, int> gamePassTierEarningsGold, Dictionary<string, int> gameBoosterEarningsGold) { }

        public void AddTierGoldRevenue(int goldAmount, GamePassTier gamePassTier) { }
        public void AddGameBoosterGoldRevenue(int goldAmount, string gameBooster) { }
        private int GetTotalEarningsGold() { return default; }
        public override string ToString() { return default; }
    }
}
