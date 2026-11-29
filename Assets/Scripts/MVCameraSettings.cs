using System;
using System.Collections.Generic;

public class MVCameraSettings : MVLogicObject
{
    private bool isPreview;
    private bool needToUnsubscribeToSettingsCallback;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }

    public MVCameraSettings(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    public override void InitializeInventory() { }
    public override void OnDataUpdate() { }
    public override bool IsSingletonObject() { return default; }
    public override void Destroy() { }
    private void OnCameraSettingAdded() { }
    private void UpdateStaticValues() { }
}
