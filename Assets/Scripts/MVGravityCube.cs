using System;
using System.Collections.Generic;

public class MVGravityCube : MVLogicObject
{
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }

    public MVGravityCube(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    public override void OnDataUpdate() { }
    public override bool IsSingletonObject() { return default; }
    public override void Destroy() { }
}
