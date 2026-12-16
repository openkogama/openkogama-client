using System;
using System.Collections.Generic;
using MV.Common;
using UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera;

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

    public override void OnDataUpdate()
    {
        UpdateStaticValues();
        if (MainCameraManager.HasSetting())
        {
            MainCameraManager.GetSettings().UpdateFromCameraSettings(Data);
            return;
        }
        MainCameraManager.OnCameraSettingAdded = (Action)Delegate.Combine(MainCameraManager.OnCameraSettingAdded, new Action(OnCameraSettingAdded));
        needToUnsubscribeToSettingsCallback = true;
    }

    public override bool IsSingletonObject()
    {
        return true;
    }

    public override void Destroy()
    {
        if (!isPreview)
        {
            if (MainCameraManager.HasSetting())
            {
                MainCameraManager.GetSettings().SetDefaultSettings();
            }
            PostProcessingManager.OnPostProcessCameraCubeAddedRemoved?.Invoke(obj: false);
            PostProcessingManager.HasGamePostProcessEffects = false;
        }
        if (needToUnsubscribeToSettingsCallback)
        {
            MainCameraManager.OnCameraSettingAdded = (Action)Delegate.Remove(MainCameraManager.OnCameraSettingAdded, new Action(OnCameraSettingAdded));
        }
        base.Destroy();
    }

    private void OnCameraSettingAdded()
    {
        if (MainCameraManager.HasSetting())
        {
            MainCameraManager.GetSettings().UpdateFromCameraSettings(Data);
            needToUnsubscribeToSettingsCallback = false;
        }
    }

    private void UpdateStaticValues()
    {
        bool flag = false;
        if (Data.TryGetValue("forceFirstPersonCamera", out var value))
        {
            if (MVGameControllerBase.GameSessionData.gameMode == MVGameMode.Play || MVGameControllerBase.GameSessionData.gameMode == MVGameMode.SpacePlay)
            {
                flag = (bool)value;
            }
            MainCameraManager.DefaultCameraType = (flag ? CameraType.FirstPersonCamera : CameraType.ThirdPerson);
            MainCameraManager.IsCameraForcedFirstPerson = flag;
        }
        MainCameraManager.DistanceToAvatarBase = (float)Data["distanceToAvatar"];
        if (MVGameControllerBase.MainCameraManager != null && !isPreview)
        {
            PostProcessingManager.HasGamePostProcessEffects = MVGameControllerBase.MainCameraManager.PostProcessingManager.Initialize(new PostProcessingSettings(Data));
        }
    }
}
