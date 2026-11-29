using System;
using UnityEngine;

public class InputToPlayerMovement : IInputToPlayerMovement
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

    public InputToPlayerMovement() { }

    public void HandleInputState(bool fromFrameUpdate) { }
}
