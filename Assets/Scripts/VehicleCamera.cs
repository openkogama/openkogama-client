using System;
using UnityEngine;

public class VehicleCamera : PlaymodeCamera, IVehicleCamera
{
    private float rotationAroundY;
    private Transform originalTransformParent;
    [SerializeField]
    private Transform LookAtTransform;
    private const string mouseX = "Mouse X";
    private const string mouseY = "Mouse Y";

    public float RotationAroundY
    {
        get
        {
            return rotationAroundY;
        }
        set
        {
            rotationAroundY = value;
        }
    }

    public override CameraType CameraType => CameraType.VehicleCamera;

    public VehicleCamera() { }

    public override void Initialize(MVAvatarLocal avatarLocal) { }

    public override void Reset()
    {
        base.Reset();
        rotationAroundY = 0f;
    }

    public override void UpdateCamera(MVCameraController camController, ProtectedTransform targetTransform)
    {
        UpdateTargetRotation();
        base.UpdateCamera(camController, targetTransform);
    }

    public override void Enter(MVCameraController cameraController)
    {
        originalTransformParent = transform.parent;
        transform.parent = null;
        base.Enter(cameraController);
        lookAtTransform = LookAtTransform;
    }

    public override void Exit(MVCameraController camController)
    {
        base.Exit(camController);
        Debug.Log("VehicleCamera exit");
        transform.parent = originalTransformParent;
    }

    private void UpdateTargetRotation() { }
}
