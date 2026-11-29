using System;

internal class SprayCubes : CubeModelTool
{
    private SprayCursor sprayCursor;
    private CubePickingInfo cubeNotToBeSprayed;

    public SprayCubes() { }

    public override void Enter(CubeModelingStateMachine e) { }
    public override void Execute(CubeModelingStateMachine e) { }
    public override void Exit(CubeModelingStateMachine e) { }
    public override void HideCursor() { }
}
