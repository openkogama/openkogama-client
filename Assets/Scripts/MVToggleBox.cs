using System;
using System.Collections.Generic;

public class MVToggleBox : MVLogicObject, ILogicWorldObject
{
    private const string toggledValueKey = "toggled";
    private const string onceValueKey = "once";
    private OutputSignalTransmitter outputSignalTransmitter;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public IInputSignalReceiver InputSignalReceiver { get; private set; }
    public bool Toggled { get => default; set { } }
    public bool Once { get => default; set { } }

    public MVToggleBox(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    private void InputStateUpdateCallback(LogicInputState logicInputState, LogicObjectManager logicObjectManager) { }
    public override void Reset() { }
    public override void OnDataUpdate() { }
}
