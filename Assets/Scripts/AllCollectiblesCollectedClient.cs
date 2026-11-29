using System;

public class AllCollectiblesCollectedClient : AllCollectiblesCollected, IWinningConditionBriefing
{
    public AllCollectiblesCollectedClient(WinningCondition parent, int id, GameStatCounterManager gameCounterManager) { }

    public void GetBriefing(IBriefing winningConditionBriefingView) { }
    public void GetDebriefing(IDebriefing winningConditionDebriefingView) { }
}
