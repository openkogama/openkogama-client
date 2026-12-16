using System;
using UnityEngine;

public class AvatarInputControllerTouch : IAvatarInputController
{
    private Vector3 direction;
    private Quaternion rotation = Quaternion.identity;
    private bool jump;
    private AvatarInputControllerTouchSettings settings;
    private static Camera mainCamera;

    public Vector3 Direction { get => default; set { } }

    public Quaternion Rotation
    {
        get
        {
            return rotation;
        }
        set
        {
            rotation = value;
        }
    }

    public bool Jump => jump;

    public AvatarInputControllerTouch() { }

    public void HandleDead() { }
    public void HandleInput(Vector3 moveDirection, bool jump, bool didShoot, Vector3 velocity, bool inGunMode, bool forceRotateToCamDirection) { }
    private Vector3 GetDirectionBias(Vector3 absolutDirection) { return default; }
    private Vector3 GetBiasedDirection(Vector3 absoluteDirection, Vector3 testDirection) { return default; }
    private static Vector3 ToCameraDirection(Vector3 moveDirection) { return default; }
    private static Quaternion GetCameraYRotation() { return default; }
    private static Quaternion GetRotationMoveDirection(Vector3 moveDirection) { return default; }
}
