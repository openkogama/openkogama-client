using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class CollectTheItemDropOff : MVBlueprintBase, ILogicWorldObject
{
    private const string isActiveKey = "isActive";
    private const string doOnce = "doOnce";
    public Action<bool> OnPickupCollected;
    private EditableCubeModelWrapper editableCubeModelWrapper;
    private CollectTheItemDropOffObject triggerObject;
    private CullingSubscriberBase cullingSubscriberBase;
    private CollectTheItem controller;
    private ObscuredIntVector minBounds;
    private ObscuredIntVector maxBounds;
    private ObscuredInt minCubes;
    private OutputSignalTransmitter outputSignalTransmitter;
    private bool sendSignal;

    public override Vector3 OutputConnectorOffset { get => default; }
    public override bool HasOutputConnector { get => default; }
    public override bool HasInputConnector { get => default; }
    public IInputSignalReceiver InputSignalReceiver { get; private set; }
    public bool IsActive { get => default; }
    public bool DoOnce { get => default; }

    public CollectTheItemDropOff(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public void InitializeWithController(CollectTheItem controller) { }
    public override void Initialize() { }
    private void SignalCallback(bool b, bool wasHot, LogicObjectManager logicObjectManager) { }
    private void OnChunkEditReset(object sender, EditStateEventArgs args) { }
    public void ReInitializeVisuals() { }
    private void OnEditModeChange(EditModeChangeArgs arg) { }
    private void OnCollected(bool shouldbeActiveOnCollect) { }
    public override void Reset() { }
    private void SetupCulling() { }
    private new void OnPositionChanged(MVWorldObjectClient arg0, PositionChangedEventArgs positionChangedEventArgs) { }
    public void OnStateChanged(CullingGroupEvent cullingEvent) { }
    public override void OnDataUpdate() { }
    public void DropWoId(int instigatorWoID) { }
    private void TriggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e) { }
    public override void Destroy() { }
    public override bool OnExitObject(EditorStateMachine e) { return default; }
    public override bool OnEnterObject(EditorStateMachine e) { return default; }
    public override bool Delete(MVWorldObjectClientManager worldObjectClientManager, ref string errorText) { return default; }
}
