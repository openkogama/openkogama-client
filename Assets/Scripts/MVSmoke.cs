using System;
using System.Collections.Generic;
using UnityEngine;

public class MVSmoke : MVLogicObject, ILogicWorldObject
{
    private ParticleSystem particleSystem;
    private float lengthCullingScale;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public IInputSignalReceiver InputSignalReceiver { get; private set; }

    public MVSmoke(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    protected CullingSubscriberBase SetupSmokeCulling(float radius, GameObject lodGameObject) { return default; }
    private void OnInputStateUpdate(LogicInputState logicInputState, LogicObjectManager logicObjectManager) { }
    public override void InitializeInventory() { }
    private void ToggleEmitter(bool toggle) { }
    public override void OnDataUpdate() { }
    private void SetSmokeProperties() { }
}
