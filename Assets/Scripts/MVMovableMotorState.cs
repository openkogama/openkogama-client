using System;
using UnityEngine;

public class MVMovableMotorState
{
    public MVMovableMotorState() { }

    public bool Move(Vector3 velocity, MvCharacterController controller, float tolerance, MVGroundState groundState, out Vector3 movableVelocityVector) { movableVelocityVector = default; return default; }
    protected void CheckMoveables(MvCharacterController controller, float tolerance) { }
}
