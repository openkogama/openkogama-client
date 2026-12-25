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
            return TouchControls.Active && zero != Vector3.zero ? new Vector3(TouchControls.Move.x, 0f, TouchControls.Move.y) : zero;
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

    public void HandleInputState(bool fromFrameUpdate)
    {
        if (MVGameControllerBase.PlayModeUI.IsInPauseMenu)
        {
            return;
        }
        MovementMapFlags movementMapFlags = MovementMapFlags.None;
        movementMapState = MovementMapFlags.None;
        if (MVInputWrapper.IsInGameInputSuppressed)
        {
            return;
        }
        if (MVInputWrapper.GetBooleanControl(KogamaControls.MoveForward))
        {
            movementMapFlags |= MovementMapFlags.Forward;
        }
        if (MVInputWrapper.GetBooleanControl(KogamaControls.MoveBackwards))
        {
            movementMapFlags |= MovementMapFlags.Back;
        }
        if (MVInputWrapper.GetBooleanControl(KogamaControls.MoveLeft))
        {
            movementMapFlags |= MovementMapFlags.Left;
        }
        if (MVInputWrapper.GetBooleanControl(KogamaControls.MoveRight))
        {
            movementMapFlags |= MovementMapFlags.Right;
        }
        if (MVInputWrapper.GetBooleanControl(KogamaControls.Jump))
        {
            movementMapFlags |= MovementMapFlags.Jump;
        }
        if (!MVGameControllerBase.PlayModeUI.IsInPauseMenu)
        {
            if (fromFrameUpdate)
            {
                frameUpdateMovementMapState |= movementMapFlags;
                return;
            }
            movementMapState |= movementMapFlags;
            movementMapState |= frameUpdateMovementMapState;
            frameUpdateMovementMapState = MovementMapFlags.None;
        }
    }
}
