using System;
using System.Collections.Generic;
using UnityEngine;

public class MVCountingCube : MVLogicObject, ILogicWorldObject
{
    private const float ConnectorOffset = 1.5f;
    private Vector3 ObjectSize;
    private MVCountingCubeObject cubeObject;
    private const string currentValueKey = "currentValue";
    private const string startingValueKey = "startingValue";
    private const string resetValueKey = "reset";
    private OutputSignalTransmitter outputSignalTransmitter;
    private bool isHot;
    private int prevVal;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public override Vector3 OutputConnectorOffset { get => default; }
    public override Vector3 InputConnectorOffset { get => default; }
    public IInputSignalReceiver InputSignalReceiver { get; private set; }
    public int CurrentValue { get => default; set { } }
    public int StartingValue { get => default; set { } }
    public bool ResetDataValue { get => default; set { } }

    public MVCountingCube(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    private void InputStateUpdateCallback(LogicInputState logicInputState, LogicObjectManager logicObjectManager) { }
    public override void OnDataUpdate() { }
    public override Bounds GetLocalBounds(BoundsContext boundsContext) { return default; }
    public override void Reset() { }
    private void SetText() { }
    private void PlaySound() { }
    public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position) { return default; }
}
