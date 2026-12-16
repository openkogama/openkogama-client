using System;

internal class ColorPicker : CubeModelTool
{
    private PickColorCursor cursor;
    private byte lastCubePicked;

    public ColorPicker() { }

    public override void Enter(CubeModelingStateMachine e) { }
    public override void Execute(CubeModelingStateMachine e) { }

    public override void Exit(CubeModelingStateMachine e)
    {
        HideCursor();
        lastCubePicked = byte.MaxValue;
    }

    public override void HideCursor() { }
}
