using System;
using System.Collections.Generic;
using MV.WorldObject;

public class MVObjectEnabler : MVLogicObject, ILogicWorldObject
{
    private bool isInitialized;
    private readonly ObjectEnabler goObjectEnabler;
    private bool showingOutline;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    public override bool HasObjectConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public IInputSignalReceiver InputSignalReceiver { get; private set; }
    public bool ShowingOutline { get => default; }

    public MVObjectEnabler(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override bool ValidateObjectLinkTarget(MVWorldObjectClient wo) { return default; }
    public override void Initialize() { }
    private void InputStateUpdateCallback(LogicInputState logicInputState, LogicObjectManager logicObjectManager) { }
    public override void Destroy() { }
    private void OnEditModeChange(EditModeChangeArgs arg) { }
    public override void PlayModeInitialize() { }
    public override void Reset() { }
    private void UpdateShowObjects() { }
    public override void OnObjectLinkChanged(ObjectLinkChangeType changeType, ObjectLink objectLink) { }
    public override void OnDataUpdate() { }
    private void ShowObjects(bool visible) { }
}
