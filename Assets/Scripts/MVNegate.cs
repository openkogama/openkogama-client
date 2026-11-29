using System;
using System.Collections.Generic;

public class MVNegate : MVLogicObject, ILogicWorldObject
{
    private OutputSignalTransmitter outputSignalTransmitter;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public IInputSignalReceiver InputSignalReceiver { get; private set; }

    public MVNegate(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) { }

    public override void Initialize() { }
    private void SignalCallback(bool b, bool wasHot, LogicObjectManager logicObjectManager) { }
}
