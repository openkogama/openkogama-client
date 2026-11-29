using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameMeterRoundTime : GameMeterBase
{
    [SerializeField]
    private Image roundTimeBar;
    [SerializeField]
    private UnityEngine.UI.Text roundTime;
    [SerializeField]
    private GameObject mainGameObject;
    private MVRoundCube roundCube;
    private List<int> timeNotifications;

    public override GameMeterType GameMeterType { get => default; }

    public GameMeterRoundTime() { }

    public override void Initialize() { }
    private void OnDestroy() { }
    public override bool SetGameMeterVisibility() { return default; }
    public override void UpdateValue() { }
    private void Update() { }
    public override void SetShowGameMeter(bool show) { }
    private void Hide() { }
    private void Show() { }
    private int GetTimeLeft(MVRoundCube roundCube) { return default; }
    private void HandleTimeNotifications(int timeLeft) { }
    private void ResetTimeNotifications() { }
    private void ResetOnRoundEnd(IWinningCondition winningCondition) { }
}
