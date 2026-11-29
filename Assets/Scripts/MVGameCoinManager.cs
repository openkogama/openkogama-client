using System;
using CodeStage.AntiCheat.ObscuredTypes;

public class MVGameCoinManager
{
    private ObscuredFloat startTime;
    private ObscuredFloat interval;
    private ObscuredInt intervalAmount;
    private int currentBoostMultiplier;
    private ObscuredBool boostEnabled;
    private ObscuredFloat boostedInterval;
    private ObscuredInt gameCoinPickupValue;
    private ObscuredInt gameCoins;
    private ObscuredBool isActive;
    private ObscuredInt totalPurchaseAmount;
    public OnActivationChangeDelegate OnActivationChange;
    public OnGameCoinAmountChangeDelegate OnGameCoinAmountChange;
    public Action<bool> BoostStateChanged;

    public int GameCoinAmount { get => default; }
    public int TotalPurchaseAmount { get => default; }
    public bool Active { get => default; }
    public bool BoostEnabled { get => default; }

    public delegate void OnActivationChangeDelegate(bool active);

    public delegate void OnGameCoinAmountChangeDelegate(int amount);

    public MVGameCoinManager() { }

    public void OnGameBoostChanged(bool boostEnabled) { }
    public void Update(MVNetworkGame game) { }
    private int GetBoostedGameCoinCount(int defaultAmount) { return default; }
    public void Reset(MVNetworkGame game) { }
    public void GameCoinCollect() { }
    public void GameCoinChestCollect(int amount) { }
    public bool Consume(GameCoinLogic gameCoinLogic) { return default; }
    public void ReportPurchaseAmountInEditor(int amount) { }
    public void ReportPickupChangeInEditor() { }
    private void Evaluate() { }
    private void HandleActivationChange(bool active) { }
    private void LateInitialize() { }
    private void Initialize() { }
    private void OnGameCoinBoostChanged() { }
}
