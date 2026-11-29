using System;
using UnityEngine;

public class InputToPlayerMovementAvatarEdit : IInputToPlayerMovement
{
    private MovementMapFlags frameUpdateMovementMapState;
    private MovementMapFlags movementMapState;

    public Vector3 Direction { get => default; }
    public bool Jump { get => default; }

    [Flags]
    private enum MovementMapFlags
    {
        None = 0,
        Left = 1,
        Forward = 2,
        Right = 4,
        Back = 8,
        Jump = 16
    }

    public InputToPlayerMovementAvatarEdit() { }

    public void HandleInputState(bool fromFrameUpdate) { }
}
