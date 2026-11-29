using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public class TargetAssasinated : WinningCondition
{
    private readonly int assassinatorActorNumber;
    private readonly int assassineeActorNumber;

    public override bool IsSingleton { get => default; }

    public TargetAssasinated(WinningCondition parent, int id, GameStatCounterManager gameCounterManager, int assassinatorActorNumber, int assassineeActorNumber) : base(default(WinningCondition), default(int), default(GameStatCounterManager), default(int), default(bool), default(GameStatCounterType), default(WinningConditionPresentStyle)) { }

    protected override void GameCountersQuery_OnCounterTypeChanged(object sender, OnCounterTypeChangedArgs e) { }
}
