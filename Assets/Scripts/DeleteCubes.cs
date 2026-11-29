using System;

internal class DeleteCubes : CubeModelTool
{
    private CubePickingInfo cubeNotToBeDeleted;
    private DeleteCursor deleteCursor;

    public DeleteCubes() { }

    public override void Enter(CubeModelingStateMachine e) { }
    public override void Execute(CubeModelingStateMachine e) { }
    public override void Exit(CubeModelingStateMachine e) { }
    public override void HideCursor() { }
}
