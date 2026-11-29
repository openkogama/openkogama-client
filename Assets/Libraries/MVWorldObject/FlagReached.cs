using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public class FlagReached : WinningCondition
{
    public override bool IsSingleton { get => default; }

    public FlagReached(WinningCondition parent, int id, GameStatCounterManager gameCounterManager) { }

    protected override void GameCountersQuery_OnCounterTypeChanged(object sender, OnCounterTypeChangedArgs e) { }
}
