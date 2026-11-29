using System;
using UnityEngine;
using UnityEngine.UI;

public class GameMeterTimeAttackFlag : GameMeterBase
{
    [SerializeField]
    private Image timeAttackFlagBar;
    [SerializeField]
    private UnityEngine.UI.Text timeAttackFlagText;
    private bool shouldUpdate;

    public override GameMeterType GameMeterType { get => default; }

    public GameMeterTimeAttackFlag() { }

    public override void Initialize() { }
    private void Update() { }
    public override bool SetGameMeterVisibility() { return default; }
    public override void UpdateValue() { }
    public override void SetShowGameMeter(bool show) { }
    private void OnStartFlagCountdown() { }
    private void OnStartFlagCountdown(int captureTime) { }
    private void OnEndFlagCountdown() { }
}
