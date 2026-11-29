using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;

namespace MV.WorldObject.GamePassSystem.GamePassEarnings
{
    public class ProjectMemberEarningsReport
    {
        public EarningsReport earningsReport;

        public ProjectMemberEarningsReport() { }
        public ProjectMemberEarningsReport(EarningsReport earningsReport) { }

        public void AddTierGoldRevenue(int goldAmount, GamePassTier gamePassTier) { }
        public void AddGameBoosterGoldRevenue(int goldAmount, string gameBooster) { }
        public override string ToString() { return default; }
    }
}
