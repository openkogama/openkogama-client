using System;
using System.Collections.Generic;

public class MVCameraSettings : MVLogicObject
{
    private bool isPreview;
    private bool needToUnsubscribeToSettingsCallback;

    public override MVWorldObjectDocumentationType DocumentationType => MVWorldObjectDocumentationType.CameraSettings;
    public override bool HasInputConnector => false;
    public override bool HasOutputConnector => false;
    protected override bool HasVisualsInPlaymode => false;

    public MVCameraSettings(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
        : base(data, PrefabPool.Instance.MVCameraSettingsPrefab, worldObjects)
    {
        interactionFlags |= InteractionFlags.HasSettings;
        interactionFlags &= ~InteractionFlags.CanClone;
    }

    public override void Initialize()
    {
        base.Initialize();
        OnDataUpdate();
    }

    public override void InitializeInventory()
    {
        base.InitializeInventory();
        isPreview = true;
    }

    public override void OnDataUpdate() { }

    public override bool IsSingletonObject()
    {
        return true;
    }

    public override void Destroy() { }
    private void OnCameraSettingAdded() { }
    private void UpdateStaticValues() { }
}
