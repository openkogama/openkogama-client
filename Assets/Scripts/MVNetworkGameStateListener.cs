using System;
using MV.Common;

public class MVNetworkGameStateListener
{
    private int startTime;
    private int duration;
    private MVGameStateType currentGameState;
    private int timeLeft;

    public int TimeLeftMS { get => default; }
    public int CountdownInSeconds { get => default; }
    public float CountdownInPercentage { get => default; }
    public MVGameStateType CurrentGameState { get => default; }
    public int StartTime { get => default; }

    public event EventHandler<GameStateChangeEventArgs> OnGameStateChanged;

    public MVNetworkGameStateListener() { }

    public void ChangeState(MVGameStateType gameStateType, int startTime, int duration, bool fromGameSnapshot) { }
    public void Update(MVNetworkGame game) { }
}
