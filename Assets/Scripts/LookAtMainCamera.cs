using System;
using UnityEngine;

public class LookAtMainCamera : MonoBehaviour
{
    public LookAtMainCamera() { }

    protected void LateUpdate()
    {
        transform.rotation = MVGameControllerBase.MainCameraManager.MainCamera.transform.rotation;
    }
}
