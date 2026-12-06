using System;

public class GameMeterOculus : GameMeterKillBase
{
    private OculusKillLimitClient oculusClient;
    private int prevValue;

    public override GameMeterType GameMeterType => GameMeterType.OculusKills;

    public GameMeterOculus() { }

    public override void Initialize()
    {
        MVGameControllerBase.Game.WinningConditionManager.OnWinningConditionReset += OnVictoryConditionMet;
    }

    private void OnVictoryConditionMet(object sender, EventArgs args)
    {
        UpdateValue();
    }

    private void OnDestroy()
    {
        if (MVGameControllerBase.IsAlive && MVGameControllerBase.Game != null)
        {
            MVGameControllerBase.Game.WinningConditionManager.OnWinningConditionReset -= OnVictoryConditionMet;
        }
    }

    public override bool SetGameMeterVisibility()
    {
        oculusClient = MVGameControllerBase.Game.WinningConditionManager.GetSingletonWinnerConditionByType<OculusKillLimitClient>();
        bool flag = MVGameControllerBase.Game.WinningConditionManager.GetSingletonWinnerConditionByType<OculusKillLimitClient>() != null;
        gameObject.SetActive(flag);
        return flag;
    }

    public override void UpdateValue()
    {
        if (oculusClient == null)
        {
            return;
        }
        SetCount(GameStatCounterType.OculusKill, oculusClient.Limit);
        int gameStat = MVGameControllerBase.Game.LocalPlayer.GetGameStat(GameStatCounterType.OculusKill);
        if (prevValue != gameStat && gameStat != 0)
        {
            prevValue = gameStat;
            for (int i = 0; i < gameMeterVisualEffects.Count; i++)
            {
                gameMeterVisualEffects[i].ExecuteEffect();
            }
        }
    }
}
