using System;
using UnityEngine;

public class AdvancedGhostCubeModelWrapper : EditableCubeModelWrapper
{
    private Transform transformParent;
    private bool cubeModelIsBeingEdited;

    public bool CubeModelIsBeingEdited { get => default; }

    public AdvancedGhostCubeModelWrapper(MVCubeModelInstance cubeModelBase, Transform transformParent) : base(default(MVCubeModelInstance)) { }

    public bool OnEnterObject(EditorStateMachine e, Transform transform) { return default; }
    public override bool OnExitObject(EditorStateMachine e) { return default; }
    private void EnterEdit(Transform transform) { }
    public void ExitEdit() { }
    private void SetToTransformParent() { }
}
