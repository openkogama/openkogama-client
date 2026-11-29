using System;
using System.Collections.Generic;

public class MVKillLimit : MVGamePointRewardLogicObject
{
    private bool initializedInWorld;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    private int KillLimit { get => default; }
    protected override int GamePointRewardAmount { get => default; }

    public MVKillLimit(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    public override void OnDataUpdate() { }
    public override bool IsSingletonObject() { return default; }
    public override void Destroy() { }
}
