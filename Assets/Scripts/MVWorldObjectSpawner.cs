using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public abstract class MVWorldObjectSpawner : MVBlueprintBase
{
    public const string RespawnIntervalDataKey = "RespawnInterval";
    public const string RespawnCountDataKey = "RespawnCount";
    protected MVWorldObjectDocumentationType documentationType;
    protected const string SpawnWorldObjectIDKey = "spawnWorldObjectID";
    protected UseInteractor useInteractor;
    protected SpawnStateWrapper spawnStateWrapper;
    protected int spawnWorldObjectID = -1;
    protected TriggerBoxEvents triggerBoxEvents;
    private int predictTakeTime;

    public override MVWorldObjectDocumentationType DocumentationType => documentationType;

    protected MVWorldObjectSpawner(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
        : base(data, worldObjects)
    {
    }

    protected MVWorldObjectSpawner(Dictionary<object, object> data, ObjectPrefab prefabObject, Dictionary<int, MVWorldObjectClient> worldObjects)
        : base(data, prefabObject, worldObjects)
    {
    }

    public override void Initialize() { }

    private SpawnStateWrapper.SpawnStateConfiguration ReadRespawnStateConfiguration()
    {
        SpawnStateWrapper.SpawnStateConfiguration result = default(SpawnStateWrapper.SpawnStateConfiguration);
        result.respawnInterval = GetDataByKey("RespawnInterval", 10000);
        result.respawnCount = GetDataByKey("RespawnCount", -1);
        return result;
    }

    private int GetDataByKey(string key, int defaultValue) { return default; }

    public override void Destroy()
    {
        base.Destroy();
        if (spawnStateWrapper != null)
        {
            spawnStateWrapper.Destroy();
        }
    }

    public void RollbackPrediction() { }

    public void TakePrediction(int takeTime)
    {
        predictTakeTime = takeTime;
        spawnStateWrapper.TakenTime = takeTime;
    }

    public void Take(int takeTime) { }

    public override void OnDataUpdate()
    {
        base.OnDataUpdate();
        spawnStateWrapper.UpdateConfiguration(ReadRespawnStateConfiguration());
    }

    protected virtual void OnSpawnStateChange(SpawnState spawnState)
    {
        if (spawnState == SpawnState.None)
        {
            Debug.LogError("SpawnState is none");
        }
        switch (spawnState)
        {
        case SpawnState.Listening:
            Debug.Log("Switch to listening");
            break;
        case SpawnState.Taken:
            Debug.Log("Switch to taken");
            break;
        }
    }

    protected abstract bool CheckCanUse(int woId, MVInteractableBase userWoID);
    protected abstract bool Use(int userWoID);
}
