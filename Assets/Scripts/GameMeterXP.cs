using System;
using UnityEngine;

public class GameMeterXP : GameMeterBase
{
    [SerializeField]
    private GameObject XPMeter;
    private float interpolateTowardsXPProgress;
    private float previousXPProgress;
    private float elapsedInterpolationTime;

    public override GameMeterType GameMeterType { get => default; }

    public GameMeterXP() { }

    public override void Initialize() { }
    private void Init() { }
    public override bool SetGameMeterVisibility() { return default; }
    public override void UpdateValue() { }
    private void Update() { }
    private void OnProgressUpdate(XPProgressData xpProgress) { }
    public override void SetShowGameMeter(bool show) { }
}
