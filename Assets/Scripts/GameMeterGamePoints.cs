using System;
using System.Collections.Generic;
using MV.Common;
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
    private readonly Vector3 gainEffectSpawnOffset = new Vector3(0f, -250f, 1f);
    private readonly List<GamePointGainEffect> gamePointGainEffectPool = new List<GamePointGainEffect>();
    private readonly List<GamePointGainEffect> gamePointGainEffectCurrentlyUsed = new List<GamePointGainEffect>();
    private int currentGamePoints;
    private int gamePointsToInstantiate;
    private float createGamePointTime;

    public override GameMeterType GameMeterType => GameMeterType.GamePoints;

    public GameMeterGamePoints() { }

    public override void Initialize()
    {
        if (GamePassesManager.GamePassesActive)
        {
            currentGamePoints = GamePassesManager.PlayerPlanetData.highScoreGamePoints;
            GamePassesManager.OnPlayerPlanetDataUpdated = (Action)Delegate.Combine(GamePassesManager.OnPlayerPlanetDataUpdated, new Action(OnPlayerPlanetDataUpdated));
            FakeGamePointGainEffectManager.OnFakeGamePointGainEffect = (Action<int>)Delegate.Combine(FakeGamePointGainEffectManager.OnFakeGamePointGainEffect, new Action<int>(OnFakeGainEffect));
            GamePointGainEffectManager.OnGamePointGainEffectShown = (Action<int>)Delegate.Combine(GamePointGainEffectManager.OnGamePointGainEffectShown, new Action<int>(OnHaveShownGainEffect));
            GamePointGainEffectManager.OnInGamePointGainEffectShown = (Action<int>)Delegate.Combine(GamePointGainEffectManager.OnInGamePointGainEffectShown, new Action<int>(OnInGameGainEffectShown));
            for (int i = 0; i < 5; i++)
            {
                CreateGamePointGainEffect();
            }
        }
    }

    public override void SetShowGameMeter(bool show)
    {
        gamePointEffectSpawnPoint.gameObject.SetActive(show);
        gamePointMeterMainObject.SetActive(show);
    }

    public override void UpdateValue() { }

    public override bool SetGameMeterVisibility()
    {
        bool flag = GamePassesManager.GamePassesActive && !MVClientSettings.IsFlagSet(ClientSettingFlags.GamePassSilentReleaseEnabled);
        gamePointEffectSpawnPoint.gameObject.SetActive(flag);
        gamePointMeterMainObject.SetActive(flag);
        return flag;
    }

    private void OnDestroy()
    {
        FakeGamePointGainEffectManager.OnFakeGamePointGainEffect = (Action<int>)Delegate.Remove(FakeGamePointGainEffectManager.OnFakeGamePointGainEffect, new Action<int>(OnFakeGainEffect));
    }

    private void OnDisable()
    {
        StopAllGainEffects();
    }

    private void Update()
    {
        if (gamePointsToInstantiate > 0 && createGamePointTime < Time.time)
        {
            StartGamePointGainEffect();
        }
    }

    private void OnPlayerPlanetDataUpdated()
    {
        if (GamePassesManager.GamePassesActive)
        {
            int highScoreGamePoints = GamePassesManager.PlayerPlanetData.highScoreGamePoints;
            if (currentGamePoints < highScoreGamePoints)
            {
                SetGamePoints(highScoreGamePoints);
            }
            GamePointGainEffectManager.OnInGamePointGainEffectShown(highScoreGamePoints);
        }
    }

    private void OnFakeGainEffect(int newGamePoints)
    {
        AddGamePoints(newGamePoints);
    }

    private void OnInGameGainEffectShown(int gamePointAmountShown)
    {
        if (!gameObject.activeInHierarchy)
        {
            OnHaveShownGainEffect(gamePointAmountShown);
        }
    }

    private void OnHaveShownGainEffect(int gamePointAmountShown)
    {
        currentGamePoints = gamePointAmountShown;
        countController.UpdateGamePointAmountTextToValue(gamePointAmountShown);
        StopAllGainEffects();
        countController.HideCount();
    }

    private void SetGamePoints(int newGamePoints)
    {
        AddGamePoints(newGamePoints - currentGamePoints);
    }

    private void AddGamePoints(int addedGamePoints)
    {
        gamePointsToInstantiate += addedGamePoints;
        currentGamePoints += addedGamePoints;
        GamePointsModified();
    }

    private void GamePointsModified()
    {
        if (gamePointsToInstantiate > maxAmountOfQueuedGainEffects)
        {
            gamePointsToInstantiate = maxAmountOfQueuedGainEffects;
        }
        countController.SetupAmountCatchingUp(currentGamePoints, gamePointsToInstantiate + gamePointGainEffectCurrentlyUsed.Count);
        if (Time.time > createGamePointTime)
        {
            StartGamePointGainEffect();
        }
    }

    private void StartGamePointGainEffect()
    {
        if (gamePointGainEffectPool.Count == 0)
        {
            CreateGamePointGainEffect();
        }
        GamePointGainEffect gamePointGainEffect = gamePointGainEffectPool[gamePointGainEffectPool.Count - 1];
        gamePointGainEffectPool.RemoveAt(gamePointGainEffectPool.Count - 1);
        if (!disableSpawnOffset)
        {
            gamePointGainEffect.transform.localPosition = gainEffectSpawnOffset;
        }
        gamePointGainEffect.StartEffect(gamePointEffectTarget);
        gamePointGainEffect.gameObject.SetActive(value: true);
        gamePointGainEffectCurrentlyUsed.Add(gamePointGainEffect);
        gamePointsToInstantiate--;
        createGamePointTime = Time.time + UnityEngine.Random.Range(createGamePointDelayMin, createGamePointDelayMax);
        if (!disableSpawnOffset)
        {
            countController.OnGamePointGainEffectStarted();
        }
    }

    private void CreateGamePointGainEffect()
    {
        GamePointGainEffect gamePointGainEffect = UnityEngine.Object.Instantiate(gamePointGainEffectPrefab, gamePointEffectSpawnPoint, worldPositionStays: false);
        gamePointGainEffect.gameObject.SetActive(value: false);
        gamePointGainEffect.Initialize(OnGamePointReached, gamePointGainEffectPool.Count + gamePointGainEffectCurrentlyUsed.Count);
        gamePointGainEffectPool.Add(gamePointGainEffect);
    }

    private void OnGamePointReached(int id)
    {
        for (int i = 0; i < gamePointGainEffectCurrentlyUsed.Count; i++)
        {
            if (gamePointGainEffectCurrentlyUsed[i].ID == id)
            {
                GamePointGainEffect gamePointGainEffect = gamePointGainEffectCurrentlyUsed[i];
                gamePointGainEffect.gameObject.SetActive(value: false);
                gamePointGainEffectPool.Add(gamePointGainEffect);
                gamePointGainEffectCurrentlyUsed.RemoveAt(i);
                countController.OnGamePointGainEffectReached();
            }
        }
        if (gamePointGainEffectCurrentlyUsed.Count <= 0 && gamePointsToInstantiate <= 0)
        {
            OnGainEffectsDone();
        }
    }

    private void OnGainEffectsDone()
    {
        if (MVGameControllerBase.GameSessionData.gameMode == MVGameMode.Edit || MVGameControllerBase.GameSessionData.gameMode == MVGameMode.SpaceEdit || MVGameControllerBase.IsTouristSession)
        {
            countController.UpdateGamePointAmountTextToValue(currentGamePoints);
        }
    }

    private void StopAllGainEffects()
    {
        gamePointsToInstantiate = 0;
        for (int num = gamePointGainEffectCurrentlyUsed.Count - 1; num >= 0; num--)
        {
            GamePointGainEffect gamePointGainEffect = gamePointGainEffectCurrentlyUsed[num];
            gamePointGainEffect.gameObject.SetActive(value: false);
            gamePointGainEffectPool.Add(gamePointGainEffect);
            gamePointGainEffectCurrentlyUsed.RemoveAt(num);
        }
    }
}
