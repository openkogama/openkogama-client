using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public class TimeLimit : WinningCondition
{
    private GameStatCounterType counterType;

    public GameStatCounterType CounterType { get => default; set { } }
    public override HighScores HighScores { get => default; }
    public override bool IsSingleton { get => default; }

    public TimeLimit(WinningCondition parent, int id, GameStatCounterManager gameCounterManager) { }

    private HighScores GetHighScores() { return default; }
    protected override void GameCountersQuery_OnCounterTypeChanged(object sender, OnCounterTypeChangedArgs e) { }
}
