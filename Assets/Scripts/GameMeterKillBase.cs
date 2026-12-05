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

    protected void SetCount(GameStatCounterType gameStatCounterType, int limit)
    {
        int count = GetCount(gameStatCounterType);
        string text = count + "/" + limit;
        killsText.text = text;
    }

    private static int GetCount(GameStatCounterType gameStatCounterType)
    {
        if (MVGameControllerBase.Game.TeamManager.TeamCount() > 1)
        {
            return MVGameControllerBase.Game.GameStatCounterManager.GetTeamCount(gameStatCounterType, MVGameControllerBase.Game.LocalPlayer.Team);
        }
        return MVGameControllerBase.Game.LocalPlayer.GetGameStat(gameStatCounterType);
    }

    public override void SetShowGameMeter(bool show)
    {
        killsBar.enabled = show;
        killsText.enabled = show;
    }
}
