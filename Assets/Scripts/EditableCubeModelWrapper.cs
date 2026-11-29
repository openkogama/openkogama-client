using System;
using MV.WorldObject;

public class EditableCubeModelWrapper
{
    private MVCubeModelInstance cubeModelBase;

    public MVCubeModelInstance CubeModel { get => default; }

    public EditableCubeModelWrapper(MVCubeModelInstance cubeModelBase) { }
    public EditableCubeModelWrapper(MVCubeModelInstance cubeModelBase, IntVector min, IntVector max, int minCubeCount) { }

    public virtual bool OnEnterObject(EditorStateMachine e) { return default; }
    public virtual bool OnExitObject(EditorStateMachine e) { return default; }
    protected void SetConstraints(IntVector min, IntVector max, int minCubeCount) { }
}
