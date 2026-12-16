using System;
using System.Collections.Generic;
using UnityEngine;

internal class ESRotating : ESStateBase
{
    public const string RotationDegreesStepKey = "rotationDegreesStep";
    public const string RotationModeKey = "rotationMode";
    private float rotationSpeed = 15f;
    private RotationMode rotationMode = RotationMode.Y;
    private float prevMouseX;
    private float prevMouseY;
    private float rotateThreshold = 10f;
    private float xAcc;
    private float yAcc;
    private float mouseSensitivity = 10f;
    private List<WorldObjectClientRef> targets = new List<WorldObjectClientRef>();
    private Vector3 pivot;

    public ESRotating() { }

    public override void Enter(EditorStateMachine e)
    {
        Debug.Log(GetType().ToString());
        targets = new List<WorldObjectClientRef>();
        if (!e.NetworkSelector.RequestOwnership(e.SelectedIDs))
        {
            e.PopState();
            return;
        }
        rotationSpeed = (float)e.Data["rotationDegreesStep"];
        prevMouseX = MVInputWrapper.GetPointerPosition().x;
        List<Transform> list = new List<Transform>();
        foreach (int selectedID in e.SelectedIDs)
        {
            WorldObjectClientRef worldObjectClientRef = MVGameControllerBase.WOCM.GetWorldObjectClientRef(selectedID);
            targets.Add(worldObjectClientRef);
            list.Add(worldObjectClientRef.WorldObjectClient.Transform);
        }
        if (targets.Count == 1)
        {
            pivot = targets[0].WorldObjectClient.WorldPivot;
        }
        else
        {
            pivot = SharedCubeFunctions.GetWorldCenter(list);
        }
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.ChangeState(LaserPointerState.Transforming);
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.SetLaserActiveState(isActive: true);
    }

    public override void Execute(EditorStateMachine e) { }
    public override void Exit(EditorStateMachine e) { }
}
