using System;

public class OculusKillLimitClient : OculusKillLimit, IWinningConditionBriefing
{
    public OculusKillLimitClient(WinningCondition parent, int id, GameStatCounterManager gameCounterManager, int killLimit) : base(default(WinningCondition), default(int), default(GameStatCounterManager), default(int)) { }

    public void GetBriefing(IBriefing winningConditionBriefingView) { }
    public void GetDebriefing(IDebriefing winningConditionDebriefingView) { }
}
