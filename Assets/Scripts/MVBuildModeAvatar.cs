using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class MVBuildModeAvatar : MVGroup, IUpdatecontrollerSubscriberLateUpdate
{
    protected MVBody body;
    protected AvatarLimbManager limbManager;
    protected MVRuntimeDataVariable CurrentItem;
    protected LimbRotationRuntimeData limbRotationRuntimeData;

    public AvatarLimbManager LimbManager { get => default; }

    public MVBuildModeAvatar(Dictionary<object, object> data, GameObject prefabObject, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    public override void Destroy() { }
    public override void AddChild(MVWorldObjectClient child) { }
    public void UpdateControllerLateUpdate() { }
    protected LaserPointer InitLaser(bool isLocal) { return default; }
    protected abstract Vector3 GetLookDirection();
}
