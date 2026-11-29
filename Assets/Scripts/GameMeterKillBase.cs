using System;
using UnityEngine;
using UnityEngine.UI;

public abstract class GameMeterKillBase : GameMeterBase
{
    [SerializeField]
    protected Image killsBar;
    [SerializeField]
    protected UnityEngine.UI.Text killsText;

    protected GameMeterKillBase() { }

    protected void SetCount(GameStatCounterType gameStatCounterType, int limit) { }
    private static int GetCount(GameStatCounterType gameStatCounterType) { return default; }
    public override void SetShowGameMeter(bool show) { }
}
