using System;
using System.Collections.Generic;
using UnityEngine;

public class MVPointLight : MVLogicObject, ILogicWorldObject
{
    private readonly MVPointLightObject lightObject;
    private readonly Light lightComponent;
    private bool inputVisible;

    protected override bool HasVisualsInPlaymode { get => default; }
    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    public IInputSignalReceiver InputSignalReceiver { get; private set; }

    public MVPointLight(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    protected void SetupLightCulling(float radius) { }
    private void OnInputStateUpdate(LogicInputState logicInputState, LogicObjectManager logicObjectManager) { }
    public override void OnDataUpdate() { }
    private bool IsVisible() { return default; }
    private void UpdateVisible() { }
    private void UpdateTexture() { }
    private void UpdateColorForLightSphere() { }
    private void SetLightToData() { }
}
