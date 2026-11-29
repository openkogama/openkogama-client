using System;
using System.Collections.Generic;
using UnityEngine;

public class MVSkybox : MVLogicObject, ILogicWorldObject
{
    private bool inventoryObject;
    protected SkyboxManager skybox;
    private const float sunAngle = 80f;
    private const float fogDensity = 0.007f;
    private InteractionFlags defaultInteractionFlags;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public Color SkyboxColor { get => default; }
    public float SunAngle { get => default; }
    public float FogDensity { get => default; }
    public IInputSignalReceiver InputSignalReceiver { get; private set; }
    public bool SkyboxActive { get => default; }

    public MVSkybox(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    public override void InitializeInventory() { }
    private void InputStateUpdateCallback(LogicInputState logicInputState, LogicObjectManager logicObjectManager) { }
    public override void OnDataUpdate() { }
    public override void Reset() { }
    public override void Destroy() { }
    public void SetDefaultInteractionFlags() { }
    public void SetDeleteOnlyInteractionFlags() { }
}
