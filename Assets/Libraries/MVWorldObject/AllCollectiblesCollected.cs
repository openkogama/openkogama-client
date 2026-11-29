using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public class AllCollectiblesCollected : WinningCondition
{
    public override HighScores HighScores { get => default; }
    public override bool IsSingleton { get => default; }

    public AllCollectiblesCollected(WinningCondition parent, int id, GameStatCounterManager gameCounterManager) { }

    protected override void GameCountersQuery_OnCounterTypeChanged(object sender, OnCounterTypeChangedArgs e) { }
}
