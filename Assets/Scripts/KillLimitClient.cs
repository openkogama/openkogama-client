using System;

public class KillLimitClient : KillLimit, IWinningConditionBriefing
{
    public KillLimitClient(WinningCondition parent, int id, GameStatCounterManager gameCounterManager, int killLimit) : base(default(WinningCondition), default(int), default(GameStatCounterManager), default(int)) { }

    public void GetBriefing(IBriefing winningConditionBriefingView) { }
    public void GetDebriefing(IDebriefing winningConditionDebriefingView) { }
}
