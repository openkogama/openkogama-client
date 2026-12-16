using System;
using UnityEngine;

public class SyncRotationWithCurrentCamera : MonoBehaviour
{
    public SyncRotationWithCurrentCamera() { }

    private void LateUpdate()
    {
        base.transform.rotation = MVGameControllerBase.MainCameraManager.CurrentCamera.transform.rotation;
    }
}
