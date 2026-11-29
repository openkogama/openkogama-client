using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public class TargetAssasinatedGroup : WinningConditionOr
{
    public override bool IsSingleton { get => default; }

    public TargetAssasinatedGroup(WinningCondition parent, int id, GameStatCounterManager gameCounterManager) : base(default(WinningCondition), default(int), default(GameStatCounterManager), default(bool), default(GameStatCounterType), default(WinningConditionPresentStyle)) { }
}
