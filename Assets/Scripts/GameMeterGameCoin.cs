using System;
using UnityEngine;
using UnityEngine.UI;

public class GameMeterGameCoin : GameMeterBase
{
    [SerializeField]
    private Image gameCoinBar;
    [SerializeField]
    private GameObject coinAmount;
    [SerializeField]
    private RollingNumberCounterAndroid counter;
    [SerializeField]
    private bool useText;
    [SerializeField]
    private UnityEngine.UI.Text counterText;

    public override GameMeterType GameMeterType { get => default; }

    public GameMeterGameCoin() { }

    public override void Initialize() { }
    public override bool SetGameMeterVisibility() { return default; }
    private void OnGameCoinAmountChanged(int amount) { }
    private void OnDestroy() { }
    public void OnActivationChange(bool wantToShow) { }
    public override void UpdateValue() { }
    public override void SetShowGameMeter(bool show) { }
}
