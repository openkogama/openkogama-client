using System;
using UnityEngine;

public class InputToPlayerMovementAndroid : IInputToPlayerMovement
{
    private bool jump;
    private bool jumpFrameUpdate;
    private bool jumpFixedUpdate;
    private Vector3 direction;

    public Vector3 Direction { get => default; }
    public bool Jump { get => default; }

    public InputToPlayerMovementAndroid() { }

    public void HandleInputState(bool fromFrameUpdate) { }
}
