using System;

internal class DeleteCubes : CubeModelTool
{
    private CubePickingInfo cubeNotToBeDeleted;
    private DeleteCursor deleteCursor;

    public DeleteCubes() { }

    public override void Enter(CubeModelingStateMachine e)
    {
        deleteCursor = new DeleteCursor(e.CubeCorners);
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.ChangeState(LaserPointerState.DeletingCubes);
        waitForMouseUp = MVInputWrapper.GetBooleanControl(KogamaControls.PointerSelect);
    }

    public override void Execute(CubeModelingStateMachine e) { }

    public override void Exit(CubeModelingStateMachine e)
    {
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.ChangeState(LaserPointerState.Idle);
        HideCursor();
    }

    public override void HideCursor()
    {
        deleteCursor.Remove();
    }
}
