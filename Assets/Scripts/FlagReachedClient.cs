using System;

public class FlagReachedClient : FlagReached, IWinningConditionBriefing
{
    public FlagReachedClient(WinningCondition parent, int id, GameStatCounterManager gameCounterManager) { }

    public void GetBriefing(IBriefing winningConditionBriefingView) { }
    public void GetDebriefing(IDebriefing winningConditionDebriefingView) { }
}
