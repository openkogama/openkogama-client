using System;
using System.Collections.Generic;

public abstract class MVGamePointRewardLogicObject : MVLogicObject
{
    protected virtual int GamePointRewardAmount { get => default; }
    public string GamePointString { get => default; }

    public MVGamePointRewardLogicObject(Dictionary<object, object> data, ObjectPrefab prefabObject, Dictionary<int, MVWorldObjectClient> worldObjects) { }

    public override void OnDataUpdate() { }
    public override void Destroy() { }
    protected bool HasGamePoints(Dictionary<object, object> dataToCheck) { return default; }
    protected int GetGamePointsRewardAmount(Dictionary<object, object> data) { return default; }
}
