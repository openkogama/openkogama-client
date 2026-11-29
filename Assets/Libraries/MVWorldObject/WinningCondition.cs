using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public abstract class WinningCondition : IWinningCondition
{
    private bool forfilled;
    private readonly int id;
    private int limit;
    private OnCounterTypeChangedArgs instigatorCounterTypeChangedEvent;
    private readonly GameStatCounterType gameStatCounterType;
    protected WinningConditionPresentStyle winningConditionPresentStyle;
    protected readonly GameStatCounterManager gameCounterManager;

    public int ID { get => default; }
    public IWinningCondition Parent { get; private set; }
    public int Limit { get => default; }
    public bool Forfilled { get => default; }
    public virtual bool IsBriefingNode { get; private set; }
    public virtual bool IsTeamMode { get => default; }
    public virtual HighScores HighScores { get => default; }
    public GameStatCounterType GameStatCounterType { get => default; }
    public abstract bool IsSingleton { get; }

    public event EventHandler<EventArgs> OnWinningConditionChanged;

    protected WinningCondition(WinningCondition parent, int id, GameStatCounterManager gameCounterManager, int limit, bool isBriefingNode, GameStatCounterType gameStatCounterType, WinningConditionPresentStyle winningConditionPresentStyle) { }

    public virtual bool Traverse(Func<IWinningCondition, bool> callBack) { return default; }
    public void SetLimit(int limit) { }
    public override string ToString() { return default; }
    public virtual void Reset() { }
    private void GameCountersQuery_OnCounterTypeChangedGameStatCounterTypeOnly(object sender, OnCounterTypeChangedArgs e) { }
    protected virtual void GameCountersQuery_OnCounterTypeChanged(object sender, OnCounterTypeChangedArgs e) { }
    protected void SendWinningConditionChangedEvent(EventArgs eventArgs, OnCounterTypeChangedArgs instigatorCounterTypeChangedEvent) { }
}
