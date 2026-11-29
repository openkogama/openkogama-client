using System;
using System.Collections.Generic;

public class MVTimeTrigger : MVLogicObject, ILogicWorldObject
{
    private const string timeValueKey = "time";
    private const string durationValueKey = "duration";
    private const string currentTimeValueKey = "cT";
    private const int currentTimeDefaultValue = -1;
    private OutputSignalTransmitter outputSignalTransmitter;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public IInputSignalReceiver InputSignalReceiver { get; private set; }
    public int DelayTime { get => default; }
    public int ActiveDurationTime { get => default; }
    public int CurrentTime { get => default; set { } }

    public MVTimeTrigger(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    private void InputStateUpdateCallback(LogicInputState logicInputState, LogicObjectManager logicObjectManager) { }
    public override void OnDataUpdate() { }
    public override void Reset() { }
}
