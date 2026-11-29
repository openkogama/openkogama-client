using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public class OculusKillLimit : WinningCondition
{
    public override bool IsSingleton { get => default; }

    public OculusKillLimit(WinningCondition parent, int id, GameStatCounterManager gameCounterManager, int killLimit) { }

    protected override void GameCountersQuery_OnCounterTypeChanged(object sender, OnCounterTypeChangedArgs e) { }
}
