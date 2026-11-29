using System;
using System.Collections.Generic;
using UnityEngine;

public class MVCheckpoint : MVLogicObject
{
    private MVCheckpointObject checkpointObject;
    private UseInteractor useInteractor;
    private const UseGUIResult purchaseOptions = UseGUIResult.CanAfford | UseGUIResult.CannotAfford;
    private bool playingAnimation;

    protected override bool HasVisualsInPlaymode { get => default; }
    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override Vector3 WorldPivot { get => default; }

    public MVCheckpoint(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position) { return default; }
    protected override void OnUpdate() { }
    public override void Initialize() { }
    private void SetupUseInteractor() { }
    public override void OnDataUpdate() { }
    private void triggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e) { }
    public override void Destroy() { }
    private bool DoReachCheckpoint(int instigatorId) { return default; }
    private void DoHeal(int instigator) { }
}
