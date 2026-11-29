using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public class TimeAttackFlagReached : WinningCondition
{
    public override bool IsSingleton { get => default; }

    public TimeAttackFlagReached(WinningCondition parent, int id, GameStatCounterManager gameCounterManager) : base(default(WinningCondition), default(int), default(GameStatCounterManager), default(int), default(bool), default(GameStatCounterType), default(WinningConditionPresentStyle)) { }

    protected override void GameCountersQuery_OnCounterTypeChanged(object sender, OnCounterTypeChangedArgs e) { }
}
