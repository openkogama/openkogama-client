using System;
using System.Collections.Generic;
using UnityEngine;

public class MVTextMsg : MVLogicObject, ILogicWorldObject
{
    private const float StoredFontSizeValueToTMPFontSize = 1.625f;
    private readonly Bounds localBounds;
    private readonly MVTextMsgObject msgObject;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    public override Vector3 InputConnectorOffset { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public IInputSignalReceiver InputSignalReceiver { get; private set; }

    public MVTextMsg(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override Bounds GetLocalBounds(BoundsContext boundsContext) { return default; }
    public override void Initialize() { }
    private void ToggleText(bool visible) { }
    private void InputStateUpdateCallback(LogicInputState logicInputState, LogicObjectManager logicObjectManager) { }
    public override void InitializeInventory() { }
    public override void OnDataUpdate() { }
    private void UpdateTextMessageSettings() { }
    private void UpdateText() { }
    private void UpdateFontSettings() { }
    private void UpdateTextMessageBackground() { }
    private void UpdateTextObjectBillboardSettings() { }
    private void UpdateTextCulling() { }
}
