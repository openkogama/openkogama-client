using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;

namespace MV.WorldObject.GamePassSystem.GamePassEarnings
{
    public class ProjectEarningsReport
    {
        public EarningsReport earningsReport;
        public Dictionary<int, ProjectMemberEarningsReport> projectMemberEarningsReports;

        public ProjectEarningsReport() { }
        public ProjectEarningsReport(EarningsReport earningsReport, Dictionary<int, ProjectMemberEarningsReport> projectMemberEarningsReports) { }

        public void AddTierGoldRevenue(int goldPerRegularMember, int goldPerSubscriberMember, GamePassTier gamePassTier, Dictionary<int, bool> projectMembers) { }
        public void AddGameBoosterGoldRevenue(int goldPerRegularMember, int goldPerSubscriberMember, string gameBooster, Dictionary<int, bool> projectMembers) { }
        public override string ToString() { return default; }
    }
}
