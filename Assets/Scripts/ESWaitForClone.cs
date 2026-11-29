using System;
using UnityEngine;

internal class ESWaitForClone : ESStateBase
{
    private Vector3 pos;
    private Quaternion rot;
    private bool goToInsert;

    public ESWaitForClone() { }

    public override void Enter(EditorStateMachine e) { }
    public override void Execute(EditorStateMachine e) { }
    public override void Exit(EditorStateMachine e) { }
}
