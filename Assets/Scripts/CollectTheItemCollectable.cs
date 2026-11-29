using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class CollectTheItemCollectable : MVBlueprintBase
{
    public Action OnCollectTheItemDestroyed;
    private CullingSubscriberBase cullingSubscriberBase;
    private MVCubeModelInstance collectableModel;
    private CollectTheItemCollectableInstance collectableInstance;
    private EditableCubeModelWrapper editableCubeModelWrapper;
    private CollectTheItem controller;
    private ObscuredIntVector minBounds;
    private ObscuredIntVector maxBounds;
    private ObscuredInt minCubes;

    public bool HasArrowIndicator { get => default; }
    public bool HasDropOff { get => default; }
    public int CollectableModelId { get => default; }
    public int DropOffId { get => default; }

    public CollectTheItemCollectable(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public void InitializeWithController(CollectTheItem controller) { }
    private void SetupCollectableModel() { }
    private new void OnPositionChanged(MVWorldObjectClient arg0, PositionChangedEventArgs positionChangedEventArgs) { }
    public Dictionary<string, object> GetItemData() { return default; }
    public void CreateCollectableInstance(Vector3 position, Quaternion rotation) { }
    public override bool OnExitObject(EditorStateMachine e) { return default; }
    public override bool OnEnterObject(EditorStateMachine e) { return default; }
    public void OnStateChanged(CullingGroupEvent cullingEvent) { }
    public override bool Delete(MVWorldObjectClientManager worldObjectClientManager, ref string errorText) { return default; }
    public override void Destroy() { }
}
