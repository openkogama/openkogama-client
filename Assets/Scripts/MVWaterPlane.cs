using System;
using System.Collections.Generic;
using UnityEngine;

public class MVWaterPlane : MVLogicObject
{
    protected WaterPlaneManager waterManager;
    private Bounds localBounds;
    private bool addedToWPManager;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public override Vector3 WorldPivot { get => default; }

    public MVWaterPlane(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override bool IsSingletonObject() { return default; }
    public override Bounds GetLocalBounds(BoundsContext boundsContext) { return default; }
    public override void Initialize() { }
    public override void OnDataUpdate() { }
    public override void Destroy() { }
}
