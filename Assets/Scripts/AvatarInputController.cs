using System;
using UnityEngine;

public class AvatarInputController : IAvatarInputController
{
    private Vector3 direction;
    private Quaternion rotation;
    private bool jump;
    private static Camera mainCamera;

    public Vector3 Direction { get => default; set { } }
    public Quaternion Rotation { get => default; set { } }
    public bool Jump { get => default; }

    public AvatarInputController() { }

    public void HandleInput(Vector3 moveDirection, bool jump, bool didShoot, Vector3 velocity, bool inGunMode, bool forceRotateToCamDirection) { }
    private static Vector3 ToCameraDirection(Vector3 moveDirection) { return default; }
    private static Quaternion GetCameraYRotation() { return default; }
    private static Quaternion GetRotationMoveDirection(Vector3 moveDirection) { return default; }
    private static bool RotateToCameraDirection(bool didShoot, bool inGunOrForce, Vector3 velocity) { return default; }
    private static bool RotateToCameraDirectionBecauseOfShooting(Vector3 velocity) { return default; }
    private static bool RotateToCameraDirection(Vector3 velocity) { return default; }
}
