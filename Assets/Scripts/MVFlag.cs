using System;
using System.Collections.Generic;
using UnityEngine;

public class MVFlag : MVGamePointRewardLogicObject
{
    private TriggerBoxEvents triggerBoxEvents;
    private bool initializedInWorld;
    private WorldObjectEnableController worldObjectEnableController;
    private UseInteractor useInteractor;
    private const UseGUIResult purchaseOptions = UseGUIResult.CanAfford | UseGUIResult.CannotAfford;
    private FlagObject flagObject;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public override Vector3 WorldPivot { get => default; }

    public MVFlag(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position) { return default; }
    public override void Initialize() { }
    private void SetupUseInteractor() { }
    public override void OnDataUpdate() { }
    private void triggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e) { }
    private bool DoCaptureFlag(int instigator) { return default; }
    public override void Destroy() { }
}
