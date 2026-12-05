using System;
using System.Collections.Generic;
using UnityEngine;

public class AirCraftCamera : MVPlaymodeCameraBase
{
    public Transform lookAt;
    private float baseDistanceFromLookAt;
    private Vector3 initialLocalCamPosition = Vector3.zero;
    private Vector3 lookAtToCamDir = Vector3.zero;

    public override CameraType CameraType => CameraType.AirCraftCamera;

    public AirCraftCamera() { }

    public override void Enter(MVCameraController camController)
    {
        base.Enter(camController);
        lookAt.localRotation = Quaternion.identity;
        initialLocalCamPosition = lookAt.transform.InverseTransformPoint(transform.position);
        baseDistanceFromLookAt = (lookAt.position - transform.position).magnitude;
    }

    public override void UpdateCamera(MVCameraController camController, ProtectedTransform targetTransform)
    {
        lookAtToCamDir = lookAt.transform.TransformPoint(initialLocalCamPosition) - lookAt.transform.position;
        lookAtToCamDir.Normalize();
        UpdateCameraPosition();
        CameraCollision();
        base.UpdateCamera(camController, targetTransform);
    }

    protected override void CameraCollision() { }

    private void UpdateCameraPosition()
    {
        transform.position = lookAt.position + lookAtToCamDir * baseDistanceFromLookAt;
    }
}
