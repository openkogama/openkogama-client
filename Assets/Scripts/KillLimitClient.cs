using System;

public class KillLimitClient : KillLimit, IWinningConditionBriefing
{
    public KillLimitClient(WinningCondition parent, int id, GameStatCounterManager gameCounterManager, int killLimit) { }

    public void GetBriefing(IBriefing winningConditionBriefingView) { }
    public void GetDebriefing(IDebriefing winningConditionDebriefingView) { }
}
