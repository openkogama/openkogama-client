using System;

public class GameMeterOculus : GameMeterKillBase
{
    private OculusKillLimitClient oculusClient;
    private int prevValue;

    public override GameMeterType GameMeterType { get => default; }

    public GameMeterOculus() { }

    public override void Initialize() { }
    private void OnVictoryConditionMet(object sender, EventArgs args) { }
    private void OnDestroy() { }
    public override bool SetGameMeterVisibility() { return default; }
    public override void UpdateValue() { }
}
