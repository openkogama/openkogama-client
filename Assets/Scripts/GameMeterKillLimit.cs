using System;

public class GameMeterKillLimit : GameMeterKillBase
{
    private KillLimitClient killClient;
    private int prevValue;

    public override GameMeterType GameMeterType { get => default; }

    public GameMeterKillLimit() { }

    public override void Initialize() { }
    private void OnVictoryConditionMet(object sender, EventArgs args) { }
    private void OnDestroy() { }
    public override bool SetGameMeterVisibility() { return default; }
    public override void UpdateValue() { }
}
