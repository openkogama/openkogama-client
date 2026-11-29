using System;

public class TimeAttackFlagReachedClient : TimeAttackFlagReached, IWinningConditionBriefing
{
    public TimeAttackFlagReachedClient(WinningCondition parent, int id, GameStatCounterManager gameCounterManager) : base(default(WinningCondition), default(int), default(GameStatCounterManager)) { }

    public void GetBriefing(IBriefing winningConditionBriefingView) { }
    public void GetDebriefing(IDebriefing winningConditionDebriefingView) { }
}
