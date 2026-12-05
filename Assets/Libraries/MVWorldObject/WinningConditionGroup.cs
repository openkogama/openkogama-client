using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public abstract class WinningConditionGroup : WinningCondition
{
    protected Dictionary<int, IWinningCondition> winnerConditions = new Dictionary<int, IWinningCondition>();

    public int Length => winnerConditions.Count;
    public override bool IsSingleton => false;

    protected WinningConditionGroup(WinningCondition parent, int id, GameStatCounterManager gameCounterManager, int limit, bool isBriefingNode, GameStatCounterType gameStatCounterType, WinningConditionPresentStyle winningConditionPresentStyle) : base(default(WinningCondition), default(int), default(GameStatCounterManager), default(int), default(bool), default(GameStatCounterType), default(WinningConditionPresentStyle)) { }

    public void AddWinnerCondition(WinningCondition winnerCondition)
    {
        winnerConditions.Add(winnerCondition.ID, winnerCondition);
        winnerCondition.OnWinningConditionChanged += winnerCondition_OnWinningConditionChanged;
    }

    public void RemoveWinnerCondition(int id)
    {
        winnerConditions[id].OnWinningConditionChanged -= winnerCondition_OnWinningConditionChanged;
        winnerConditions.Remove(id);
    }

    public override bool Traverse(Func<IWinningCondition, bool> callBack)
    {
        if (base.Traverse(callBack))
        {
            return true;
        }
        foreach (IWinningCondition value in winnerConditions.Values)
        {
            if (value.Traverse(callBack))
            {
                return true;
            }
        }
        return false;
    }

    protected abstract void winnerCondition_OnWinningConditionChanged(object sender, EventArgs e);
}
