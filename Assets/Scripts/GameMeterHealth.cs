using System;
using UnityEngine;
using UnityEngine.UI;

public class GameMeterHealth : GameMeterBase
{
    [SerializeField]
    private GameObject healthMeter;
    [SerializeField]
    private ProgressBar progressBar;
    [SerializeField]
    private UnityEngine.UI.Text healthText;
    [SerializeField]
    private GameMeterShake shaker;
    private int maxHealthValue;
    private float storedHealthValue;

    public override GameMeterType GameMeterType => GameMeterType.Health;

    public GameMeterHealth() { }

    public override bool SetGameMeterVisibility() { return default; }

    public override void UpdateValue()
    {
    }

    public override void SetShowGameMeter(bool show) { }
    public override void Initialize() { }
    private void OnMaxHealthChange(int maxHealthValue) { }
    private void OnHealthChange(float newHealthValue) { }
}
