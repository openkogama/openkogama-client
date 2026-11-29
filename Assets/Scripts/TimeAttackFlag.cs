using System;
using System.Collections.Generic;
using UnityEngine;

public class TimeAttackFlag : MVGamePointRewardLogicObject
{
    private TriggerBoxEvents triggerBoxEvents;
    private bool initializedInWorld;
    private WorldObjectEnableController worldObjectEnableController;
    private UseInteractor useInteractor;
    private float lastCaptureTime;
    private const float captureCooldown = 5f;
    private bool isTimeAttackDebriefingOn;
    private const UseGUIResult purchaseOptions = UseGUIResult.CanAfford | UseGUIResult.CannotAfford;
    private TimeAttackFlagObject timeAttackFlagObject;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public override Vector3 WorldPivot { get => default; }

    public TimeAttackFlag(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position) { return default; }
    public override void Initialize() { }
    private void LateInitialize() { }
    private void InitializeCallbacks() { }
    private void SetupUseInteractor() { }
    public override void OnDataUpdate() { }
    private void triggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e) { }
    private bool DoReachTimeAttackFlag(int instigator) { return default; }
    public void OnStartFlagDebriefing(int captureTime) { }
    public void OnEndFlagDebriefing() { }
    public override void Destroy() { }
}
