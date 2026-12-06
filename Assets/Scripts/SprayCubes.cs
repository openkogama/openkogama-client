using System;
using MV.WorldObject;
using UnityEngine;

internal class SprayCubes : CubeModelTool
{
    private SprayCursor sprayCursor;
    private CubePickingInfo cubeNotToBeSprayed;

    public SprayCubes() { }

    public override void Enter(CubeModelingStateMachine e)
    {
        sprayCursor = new SprayCursor(e.CubeCorners);
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.ChangeState(LaserPointerState.SprayCubes);
        waitForMouseUp = MVInputWrapper.GetBooleanControl(KogamaControls.PointerSelect);
    }

    public override void Execute(CubeModelingStateMachine e) { }

    public override void Exit(CubeModelingStateMachine e)
    {
        HideCursor();
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.ChangeState(LaserPointerState.Idle);
    }

    public override void HideCursor()
    {
        sprayCursor.Remove();
    }
}
