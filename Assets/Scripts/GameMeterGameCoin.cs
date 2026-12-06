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

    public override GameMeterType GameMeterType => GameMeterType.GameCoins;

    public GameMeterGameCoin() { }

    public override void Initialize()
    {
        MVGameCoinManager gameCoinManager = MVGameControllerBase.Game.GameCoinManager;
        gameCoinManager.OnActivationChange = (MVGameCoinManager.OnActivationChangeDelegate)Delegate.Combine(gameCoinManager.OnActivationChange, new MVGameCoinManager.OnActivationChangeDelegate(OnActivationChange));
        MVGameCoinManager gameCoinManager2 = MVGameControllerBase.Game.GameCoinManager;
        gameCoinManager2.OnGameCoinAmountChange = (MVGameCoinManager.OnGameCoinAmountChangeDelegate)Delegate.Combine(gameCoinManager2.OnGameCoinAmountChange, new MVGameCoinManager.OnGameCoinAmountChangeDelegate(OnGameCoinAmountChanged));
    }

    public override bool SetGameMeterVisibility()
    {
        bool active = MVGameControllerBase.Game.GameCoinManager.Active;
        OnActivationChange(active);
        return active;
    }

    private void OnGameCoinAmountChanged(int amount)
    {
        counter.SetCounter(amount);
    }

    private void OnDestroy()
    {
        if (MVGameControllerBase.IsAlive && MVGameControllerBase.Game != null)
        {
            MVGameCoinManager gameCoinManager = MVGameControllerBase.Game.GameCoinManager;
            gameCoinManager.OnActivationChange = (MVGameCoinManager.OnActivationChangeDelegate)Delegate.Remove(gameCoinManager.OnActivationChange, new MVGameCoinManager.OnActivationChangeDelegate(OnActivationChange));
            MVGameCoinManager gameCoinManager2 = MVGameControllerBase.Game.GameCoinManager;
            gameCoinManager2.OnGameCoinAmountChange = (MVGameCoinManager.OnGameCoinAmountChangeDelegate)Delegate.Remove(gameCoinManager2.OnGameCoinAmountChange, new MVGameCoinManager.OnGameCoinAmountChangeDelegate(OnGameCoinAmountChanged));
        }
    }

    public void OnActivationChange(bool wantToShow)
    {
        base.MeterActive = wantToShow;
        gameObject.SetActive(wantToShow);
    }

    public override void UpdateValue()
    {
    }

    public override void SetShowGameMeter(bool show)
    {
        gameCoinBar.enabled = show;
        coinAmount.SetActive(show);
    }
}
