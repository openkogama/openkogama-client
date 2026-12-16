using System;
using System.Collections.Generic;
using UnityEngine;

public class GameMeterGamePoints : GameMeterBase
{
    private const float createGamePointDelayMax = 0.2f;
    private const float createGamePointDelayMin = 0.1f;
    private const int maxAmountOfQueuedGainEffects = 10;
    [SerializeField]
    private GameObject gamePointMeterMainObject;
    [SerializeField]
    private Transform gamePointEffectSpawnPoint;
    [SerializeField]
    private Transform gamePointEffectTarget;
    [SerializeField]
    private GamePointGainEffectCountController countController;
    [SerializeField]
    private GamePointGainEffect gamePointGainEffectPrefab;
    [SerializeField]
    private bool disableSpawnOffset;
    private readonly Vector3 gainEffectSpawnOffset;
    private readonly List<GamePointGainEffect> gamePointGainEffectPool = new List<GamePointGainEffect>();
    private readonly List<GamePointGainEffect> gamePointGainEffectCurrentlyUsed = new List<GamePointGainEffect>();
    private int currentGamePoints;
    private int gamePointsToInstantiate;
    private float createGamePointTime;

    public override GameMeterType GameMeterType => GameMeterType.GamePoints;

    public GameMeterGamePoints() { }

    public override void Initialize() { }
    public override void SetShowGameMeter(bool show) { }
    public override void UpdateValue() { }
    public override bool SetGameMeterVisibility() { return default; }
    private void OnDestroy() { }

    private void OnDisable()
    {
        StopAllGainEffects();
    }

    private void Update() { }
    private void OnPlayerPlanetDataUpdated() { }
    private void OnFakeGainEffect(int newGamePoints) { }
    private void OnInGameGainEffectShown(int gamePointAmountShown) { }
    private void OnHaveShownGainEffect(int gamePointAmountShown) { }
    private void SetGamePoints(int newGamePoints) { }
    private void AddGamePoints(int addedGamePoints) { }
    private void GamePointsModified() { }
    private void StartGamePointGainEffect() { }
    private void CreateGamePointGainEffect() { }
    private void OnGamePointReached(int id) { }
    private void OnGainEffectsDone() { }
    private void StopAllGainEffects() { }
}
