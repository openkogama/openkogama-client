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

    public override void SetShowGameMeter(bool show)
    {
        healthMeter.SetActive(show);
    }

    public override void Initialize()
    {
        MVGameControllerBase.SpawnRoleDataMediatorLocal.Health.OnChange += OnHealthChange;
        MVGameControllerBase.SpawnRoleDataMediatorLocal.MaxHealth.OnChange += OnMaxHealthChange;
        enabled = true;
        OnHealthChange(MVGameControllerBase.SpawnRoleDataMediatorLocal.Health.Value);
    }

    private void OnMaxHealthChange(int maxHealthValue)
    {
        this.maxHealthValue = maxHealthValue;
        OnHealthChange(storedHealthValue);
    }

    private void OnHealthChange(float newHealthValue)
    {
        if (newHealthValue < storedHealthValue && shaker.gameObject.activeSelf)
        {
            shaker.StartShake();
        }
        healthText.text = string.Format("{0} / {1}", Mathf.Floor(newHealthValue).ToString(), maxHealthValue);
        storedHealthValue = newHealthValue;
        progressBar.Progress = newHealthValue / (float)maxHealthValue;
        for (int i = 0; i < gameMeterVisualEffects.Count; i++)
        {
            gameMeterVisualEffects[i].ExecuteEffect();
        }
    }
}
