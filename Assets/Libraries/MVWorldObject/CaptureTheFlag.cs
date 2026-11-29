using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public class CaptureTheFlag : WinningCondition
{
    public override bool IsSingleton { get => default; }

    public CaptureTheFlag(WinningCondition parent, int id, GameStatCounterManager gameCounterManager) { }

    protected override void GameCountersQuery_OnCounterTypeChanged(object sender, OnCounterTypeChangedArgs e) { }
}
