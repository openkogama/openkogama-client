using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public abstract class WinningConditionGroup : WinningCondition
{
    protected Dictionary<int, IWinningCondition> winnerConditions;

    public int Length { get => default; }
    public override bool IsSingleton { get => default; }

    protected WinningConditionGroup(WinningCondition parent, int id, GameStatCounterManager gameCounterManager, int limit, bool isBriefingNode, GameStatCounterType gameStatCounterType, WinningConditionPresentStyle winningConditionPresentStyle) : base(default(WinningCondition), default(int), default(GameStatCounterManager), default(int), default(bool), default(GameStatCounterType), default(WinningConditionPresentStyle)) { }

    public void AddWinnerCondition(WinningCondition winnerCondition) { }
    public void RemoveWinnerCondition(int id) { }
    public override bool Traverse(Func<IWinningCondition, bool> callBack) { return default; }
    protected abstract void winnerCondition_OnWinningConditionChanged(object sender, EventArgs e);
}
