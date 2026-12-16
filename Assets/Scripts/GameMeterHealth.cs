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
    private int maxHealthValue = 100;
    private float storedHealthValue = -1f;

    public override GameMeterType GameMeterType => GameMeterType.Health;

    public GameMeterHealth() { }

    public override bool SetGameMeterVisibility()
    {
        return true;
    }

    public override void UpdateValue()
    {
    }

    public override void SetShowGameMeter(bool show) { }
    public override void Initialize() { }
    private void OnMaxHealthChange(int maxHealthValue) { }
    private void OnHealthChange(float newHealthValue) { }
}
