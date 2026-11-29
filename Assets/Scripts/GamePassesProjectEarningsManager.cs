using System;
using MV.WorldObject.GamePassSystem.GamePassEarnings;

public static class GamePassesProjectEarningsManager
{
    public static Action<ProjectEarningsReport> OnEarningsDataUpdated;
    private static ProjectEarningsReport projectEarningReport;

    public static ProjectEarningsReport ProjectEarningReport { get => default; }

    public static void UpdateProjectEarningReport(ProjectEarningsReport newProjectEarningReport) { }
}
