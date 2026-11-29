using System;

public class TimeLimitClient : TimeLimit, IWinningConditionBriefing
{
    public override bool IsBriefingNode { get => default; }

    public TimeLimitClient(WinningCondition parent, int id, GameStatCounterManager gameCounterManager) : base(default(WinningCondition), default(int), default(GameStatCounterManager)) { }

    public void GetBriefing(IBriefing winningConditionBriefingView) { }
    public void GetDebriefing(IDebriefing winningConditionDebriefingView) { }
}
