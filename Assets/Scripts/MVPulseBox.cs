using System;
using System.Collections.Generic;

public class MVPulseBox : MVLogicObject, ILogicWorldObject
{
    private const string currentStartTimeKey = "currentStartTime";
    private OutputSignalTransmitter outputSignalTransmitter;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public IInputSignalReceiver InputSignalReceiver { get; private set; }
    public int CurrentStartTime { get => default; set { } }

    public MVPulseBox(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    private void OnSignal(bool isHot, bool wasHot, LogicObjectManager logicObjectManager) { }
    public override void OnDataUpdate() { }
    public override void Reset() { }
}
