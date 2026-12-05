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

    public override bool SetGameMeterVisibility() { return default; }

    public override void UpdateValue()
    {
    }

    public override void SetShowGameMeter(bool show)
    {
        flagBar.SetActive(show);
    }
}
