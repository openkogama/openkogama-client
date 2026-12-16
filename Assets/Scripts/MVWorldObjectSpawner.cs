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
    private int predictTakeTime = -1;

    public override MVWorldObjectDocumentationType DocumentationType => documentationType;

    protected MVWorldObjectSpawner(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
        : base(data, worldObjects)
    {
    }

    protected MVWorldObjectSpawner(Dictionary<object, object> data, ObjectPrefab prefabObject, Dictionary<int, MVWorldObjectClient> worldObjects)
        : base(data, prefabObject, worldObjects)
    {
    }

    public override void Initialize()
    {
        base.Initialize();
        SpawnStateWrapper.SpawnStateConfiguration spawnStateConfiguration = ReadRespawnStateConfiguration();
        int takenTime = (ObscuredInt)RunTimeData.GetObscuredType("UseTime");
        spawnStateWrapper = new SpawnStateWrapper(spawnStateConfiguration.respawnInterval, spawnStateConfiguration.respawnCount, takenTime, OnSpawnStateChange);
        if (!childIdMap.ContainsKey(SpawnWorldObjectIDKey))
        {
            Debug.LogError("No spawnWorldObject");
            return;
        }
        spawnWorldObjectID = (int)childIdMap[SpawnWorldObjectIDKey];
        triggerBoxEvents = gameObject.GetComponentInChildren<TriggerBoxEvents>();
        if (triggerBoxEvents == null)
        {
            Debug.LogWarning("Did not find triggerBoxEvents");
        }
    }

    private SpawnStateWrapper.SpawnStateConfiguration ReadRespawnStateConfiguration()
    {
        SpawnStateWrapper.SpawnStateConfiguration result = default(SpawnStateWrapper.SpawnStateConfiguration);
        result.respawnInterval = GetDataByKey("RespawnInterval", 10000);
        result.respawnCount = GetDataByKey("RespawnCount", -1);
        return result;
    }

    private int GetDataByKey(string key, int defaultValue)
    {
        if (data.ContainsKey(key))
        {
            return (int)data[key];
        }
        if (blueprintData.ContainsKey(key))
        {
            return (int)blueprintData[key];
        }
        Debug.Log("MVWorldObjectSpawner with type " + GetType() + " without " + key + " defined, falling back to default value: " + defaultValue);
        return defaultValue;
    }

    public override void Destroy()
    {
        base.Destroy();
        if (spawnStateWrapper != null)
        {
            spawnStateWrapper.Destroy();
        }
    }

    public void RollbackPrediction()
    {
        if (predictTakeTime >= 0 && RunTimeData.ContainsObscuredKey("UseTime"))
        {
            Take((ObscuredInt)RunTimeData.GetObscuredType("UseTime"));
        }
    }

    public void TakePrediction(int takeTime)
    {
        predictTakeTime = takeTime;
        spawnStateWrapper.TakenTime = takeTime;
    }

    public void Take(int takeTime)
    {
        predictTakeTime = -1;
        RunTimeData.SetObscuredType("UseTime", (ObscuredInt)takeTime);
        spawnStateWrapper.TakenTime = takeTime;
    }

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
