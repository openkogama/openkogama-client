using System;
using UnityEngine.EventSystems;

public class CEEditBodyUUI : ESStateBase
{
    private ConstraintVisualizer constraintVisualizer;
    private IWorldObjectWithModelingConstraint modelBody;
    private int targetCubeModelId;

    private MVCubeModelInstance TargetCubeModel { get => default; set { } }

    public CEEditBodyUUI() { }

    public override void Enter(EditorStateMachine esm) { }
    public override void Execute(EditorStateMachine esm) { }
    public override void Exit(EditorStateMachine esm) { }
}
