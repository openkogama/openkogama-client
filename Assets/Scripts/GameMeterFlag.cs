using System;
using UnityEngine;

public class GameMeterFlag : GameMeterBase
{
    [SerializeField]
    private GameObject flagBar;

    public override GameMeterType GameMeterType => GameMeterType.Flag;

    public GameMeterFlag() { }

    public override void Initialize()
    {
    }

    public override bool SetGameMeterVisibility()
    {
        bool flag = MVGameControllerBase.Game.WinningConditionManager.GetSingletonWinnerConditionByType<FlagReachedClient>() != null;
        gameObject.SetActive(flag);
        return flag;
    }

    public override void UpdateValue()
    {
    }

    public override void SetShowGameMeter(bool show)
    {
        flagBar.SetActive(show);
    }
}
