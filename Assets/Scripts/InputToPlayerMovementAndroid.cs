using System;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;

public class InputToPlayerMovementAndroid : IInputToPlayerMovement
{
    private bool jump;
    private bool jumpFrameUpdate;
    private bool jumpFixedUpdate;
    private Vector3 direction = Vector3.zero;

    public Vector3 Direction => direction;
    public bool Jump => jump || jumpFrameUpdate || jumpFixedUpdate;

    public InputToPlayerMovementAndroid() { }

    public void HandleInputState(bool fromFrameUpdate) { }
}
