using System;
using System.Collections.Generic;
using UGUI.Desktop.Scripts.EditMode.Gizmo;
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

    public ESRotating()
    {
    }

    public override void Enter(EditorStateMachine e)
    {
        Debug.Log(GetType().ToString());
        targets = new List<WorldObjectClientRef>();
        if (!e.NetworkSelector.RequestOwnership(e.SelectedIDs))
        {
            e.PopState();
            return;
        }
        rotationSpeed = (float)e.Data[RotationDegreesStepKey];
        rotationMode = (RotationMode)e.Data[RotationModeKey];
        prevMouseX = MVInputWrapper.GetPointerPosition().x;
        prevMouseY = MVInputWrapper.GetPointerPosition().y;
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

    public override void Execute(EditorStateMachine e)
    {
        base.Execute(e);
        if (!RotationHelper.ValidateTargets(targets))
        {
            e.PopState();
        }
        else if (MVInputWrapper.GetBooleanControl(KogamaControls.PointerSelect))
        {
            xAcc += (MVInputWrapper.GetPointerPosition().x - prevMouseX) * (mouseSensitivity / rotationSpeed);
            yAcc += (MVInputWrapper.GetPointerPosition().y - prevMouseY) * (mouseSensitivity / rotationSpeed);
            bool flag = Mathf.Abs(xAcc) > rotateThreshold;
            bool flag2 = Mathf.Abs(yAcc) > rotateThreshold;
            while (flag || flag2)
            {
                MVWorldObjectClient worldObjectClient = targets[0].WorldObjectClient;
                bool flag3 = false;
                bool flag4 = false;
                bool flag5 = false;
                float num = xAcc / Mathf.Abs(xAcc);
                float num2 = yAcc / Mathf.Abs(yAcc);
                float num3 = 0f;
                if (targets.Count == 1)
                {
                    worldObjectClient.WorldEulerAngles = MathFunctions.RoundVector(worldObjectClient.WorldEulerAngles, 0);
                    double value = Math.Round(worldObjectClient.WorldEulerAngles.y) % (double)rotationSpeed;
                    num3 = (float)Math.Round(value, 0);
                }
                if (targets.Count == 1)
                {
                    if (flag)
                    {
                        if (worldObjectClient.HasInteractionFlag(InteractionFlags.CanRotateX) && rotationMode == RotationMode.X)
                        {
                            worldObjectClient.RotateAround(pivot, Vector3.right, (0f - num) * rotationSpeed - num3);
                            flag3 = true;
                        }
                        if (worldObjectClient.HasInteractionFlag(InteractionFlags.CanRotateY) && rotationMode == RotationMode.Y)
                        {
                            worldObjectClient.RotateAround(pivot, Vector3.up, (0f - num) * rotationSpeed - num3);
                            flag4 = true;
                        }
                        if (worldObjectClient.HasInteractionFlag(InteractionFlags.CanRotateZ) && !flag3 && rotationMode == RotationMode.Z)
                        {
                            worldObjectClient.RotateAround(pivot, Vector3.forward, (0f - num) * rotationSpeed - num3);
                            flag5 = true;
                        }
                        if (flag3 || flag4 || flag5)
                        {
                            worldObjectClient.SyncRot = worldObjectClient.WorldRotation;
                        }
                    }
                }
                else
                {
                    foreach (WorldObjectClientRef target in targets)
                    {
                        MVWorldObjectClient worldObjectClient2 = target.WorldObjectClient;
                        worldObjectClient2.RotateAround(pivot, Vector3.up, (0f - num) * rotationSpeed - num3);
                        worldObjectClient2.SyncRot = worldObjectClient2.WorldRotation;
                    }
                }
                yAcc -= num2 * rotateThreshold;
                xAcc -= num * rotateThreshold;
                flag = Mathf.Abs(xAcc) > rotateThreshold;
                flag2 = Mathf.Abs(yAcc) > rotateThreshold;
            }
            prevMouseX = MVInputWrapper.GetPointerPosition().x;
            prevMouseY = MVInputWrapper.GetPointerPosition().y;
            MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.UpdatePosition(pivot);
        }
        else
        {
            e.PopState();
        }
    }

    public override void Exit(EditorStateMachine e)
    {
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.ChangeState(LaserPointerState.Idle);
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.SetLaserActiveState(isActive: false);
        RotationHelper.DoGridSnapping(targets);
        e.NetworkSelector.RequestReleaseOwnership(e.SelectedIDs);
    }
}
