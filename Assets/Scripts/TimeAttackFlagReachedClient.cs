using System;

public class TimeAttackFlagReachedClient : TimeAttackFlagReached, IWinningConditionBriefing
{
    public TimeAttackFlagReachedClient(WinningCondition parent, int id, GameStatCounterManager gameCounterManager) { }

    public void GetBriefing(IBriefing winningConditionBriefingView) { }
    public void GetDebriefing(IDebriefing winningConditionDebriefingView) { }
}
