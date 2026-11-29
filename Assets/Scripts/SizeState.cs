using System;
using System.Collections.Generic;
using UnityEngine;

public class SizeState
{
    private static readonly int layerMask;
    private readonly MVInteractable interactableLocal;
    private readonly MvCharacterController controllerLocal;
    private float currentSize;
    private const float scalePercent = 0.1f;
    private static List<Vector3> relativePositions;

    public float ControllerRadius { get => default; }
    public float ControllerCenterY { get => default; }
    private float AvatarScale { get => default; }

    public event System.EventHandler EquipSlapGunEvent;
    public event EventHandler<ScaleArgs> CameraScaleEvent;
    public event EventHandler<EventArgs> UnEquipSlapGunEvent;

    public SizeState(MVInteractable interactable, MvCharacterController controller) { }
    static SizeState() { }

    public void UpdateScale() { }
    public void OnScalingWhileColliding(MVControllerColliderHit hitData) { }
    public void ScaleChanged() { }
    private Vector3 FindValidMoveLocation(float scale) { return default; }
    public bool GetIsValidScaledRelativePosition(Vector3 relativeTestPos, float scale) { return default; }
    public bool GetIsValidScaledPosition(Vector3 position, float scale) { return default; }
    public void MoveOutOfScalingCollision(MVControllerColliderHit hitData) { }
}
