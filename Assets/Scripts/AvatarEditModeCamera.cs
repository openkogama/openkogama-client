using System;
using UnityEngine;

public class AvatarEditModeCamera : JetPackCamera
{
    public override CameraType CameraType { get => default; }

    public AvatarEditModeCamera() { }

    public void ResetPosition(Vector3 lookAtPosition) { }
}
