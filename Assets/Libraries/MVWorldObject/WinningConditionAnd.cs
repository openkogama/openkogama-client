using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public class WinningConditionAnd : WinningConditionGroup
{
    public override bool IsSingleton { get => default; }

    public WinningConditionAnd(WinningCondition parent, int id, GameStatCounterManager gameCounterManager) { }

    protected override void winnerCondition_OnWinningConditionChanged(object sender, EventArgs e) { }
    private bool AllWinConditionForfilled() { return default; }
    public override string ToString() { return default; }
}
