using System;
using UnityEngine;

public class InputToPlayerMovement : IInputToPlayerMovement
{
    private MovementMapFlags frameUpdateMovementMapState;
    private MovementMapFlags movementMapState;

    public Vector3 Direction
    {
        get
        {
            Vector3 zero = Vector3.zero;
            if ((movementMapState & MovementMapFlags.Forward) != 0)
            {
                zero += Vector3.forward;
            }
            if ((movementMapState & MovementMapFlags.Back) != 0)
            {
                zero -= Vector3.forward;
            }
            if ((movementMapState & MovementMapFlags.Left) != 0)
            {
                zero -= Vector3.right;
            }
            if ((movementMapState & MovementMapFlags.Right) != 0)
            {
                zero += Vector3.right;
            }
            return zero;
        }
    }

    public bool Jump => (movementMapState & MovementMapFlags.Jump) != 0;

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
