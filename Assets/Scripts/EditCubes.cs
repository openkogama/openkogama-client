using System;
using MV.WorldObject;
using UnityEngine;

internal class EditCubes : CubeModelTool
{
    private float delta;
    private float deltaAccum;
    private byte prevMaterial;
    private bool edgeHasMoved;
    private float mouseSensitivity;
    private const float MouseSensitivityExtrude = 2.02f;
    private const float MouseUpTimeBeforeMoveEdge = 0.3f;
    private const float DetailEditModeMaxDistance = 30f;
    private float prevMouseUpTime;
    private BuildState currentInternalState = BuildState.MainState;
    private CubePickingInfo prevSelectedCube;
    private CubePickingInfo movingEdgeCube;
    private Cube prevCubeState;
    private ModelCursor3D modelCursor;

    public override bool CursorVisible
    {
        get
        {
            return modelCursor.CursorVisible;
        }
        set
        {
            modelCursor.CursorVisible = value;
        }
    }

    public EditCubes() { }

    private static void DebugLog(string msg) { }

    public override void Enter(CubeModelingStateMachine e)
    {
        delta = 0f;
        deltaAccum = 0f;
        modelCursor = new ModelCursor3D(e.CubeCorners);
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.ChangeState(LaserPointerState.EditingCube);
        waitForMouseUp = MVInputWrapper.GetBooleanControl(KogamaControls.PointerSelect);
        currentInternalState = BuildState.MainState;
    }

    public override void Execute(CubeModelingStateMachine e)
    {
        base.Execute(e);
        EditCubeChange editCubeChange = EditCubeChange.None;
        if (waitForMouseUp)
        {
            waitForMouseUp = MVInputWrapper.GetBooleanControl(KogamaControls.PointerSelect);
            return;
        }
        bool flag = true;
        if (movingEdgeCube != null)
        {
            flag = false;
        }
        if (modelCursor.IndentArea != null && flag && e.SelectedCube != null)
        {
            modelCursor.IndentArea.UpdateIndentArea(e.SelectedCube, e.TargetCubeModel.GameObject);
            if (modelCursor.IndentArea.IsColliding())
            {
                e.SelectedCube.pickedEdge = Edge.None;
                modelCursor.IndentArea.GameObject.SetActive(value: true);
            }
            else
            {
                modelCursor.IndentArea.GameObject.SetActive(value: false);
            }
        }
        if (MVInputWrapper.GetBooleanControlUp(KogamaControls.PointerSelect))
        {
            prevMouseUpTime = Time.time;
        }
        SetEditDetail(e);
        bool addCube = false;
        switch (currentInternalState)
        {
        case BuildState.Idle:
            if (currentInternalState == BuildState.Idle && MVInputWrapper.GetBooleanControlUp(KogamaControls.PointerSelect))
            {
                Cursor.visible = true;
                currentInternalState = BuildState.MainState;
            }
            break;
        case BuildState.MainState:
            DebugLog("### EditCube main state");
            if (e.SelectedCube != null)
            {
                if (MVInputWrapper.GetBooleanControlUp(KogamaControls.PointerSelect))
                {
                    editCubeChange = e.AddCube();
                    CubeModelTool.SendCubeEvent(e.TargetCubeModel.CubeCount, editCubeChange);
                    if (editCubeChange == EditCubeChange.None)
                    {
                        IntVector cubePosAboveFace = Cube.GetCubePosAboveFace(e.SelectedCube.iLocalPos, e.SelectedCube.pickedFace);
                        modelCursor.SetErrorCursor(cubePosAboveFace, e.TargetCubeModel.GameObject, showUnlockNotification: false);
                    }
                    else
                    {
                        addCube = true;
                    }
                    break;
                }
            }
            else if (MVInputWrapper.GetBooleanControlDown(KogamaControls.PointerSelect) && DrawPlane.IsDrawPlaneActive)
            {
                currentInternalState = BuildState.PaintCubes;
                break;
            }
            if (MVInputWrapper.GetBooleanControl(KogamaControls.PointerSelect) && Time.time - prevMouseUpTime > MouseUpTimeBeforeMoveEdge)
            {
                if (GotoMultiChangeCubes())
                {
                    byte material = CubeBase.GetMaterial(prevSelectedCube.cube, prevSelectedCube.pickedFace);
                    if (!MVGameControllerBase.Game.MaterialRepository.GetMaterial(material).isUnlocked)
                    {
                        modelCursor.SetErrorCursor(prevSelectedCube.iLocalPos, e.TargetCubeModel.GameObject, showUnlockNotification: true);
                    }
                    else
                    {
                        prevMaterial = e.CurrentMaterialId;
                        e.CurrentMaterialId = material;
                        movingEdgeCube = prevSelectedCube;
                        currentInternalState = BuildState.MultiChangeCubes;
                        deltaAccum = 0f;
                        Cursor.visible = false;
                    }
                }
                else
                {
                    DebugLog("### EditCube move edge - pointer has not moved");
                }
            }
            break;
        case BuildState.PaintCubes:
            DebugLog("### EditCube paint state");
            if (!MVInputWrapper.GetBooleanControlUp(KogamaControls.PointerSelect))
            {
                if (DrawPlane.GetCubePosOnDrawplane(e.TargetCubeModel.GameObject, out var intVectorHitPosition) && e.CanAddCubeAt(intVectorHitPosition) == CanPerformCubeActionResult.Yes)
                {
                    e.HandleAudio(intVectorHitPosition, AudioActions.CubeAdded);
                    e.TargetCubeModel.AddCube(intVectorHitPosition, new Cube(CubeDataPacker.CornersToByteArray(CubeBase.IdentityCorners), Cube.CreateMaterialArray(e.CurrentMaterialId)));
                }
            }
            else
            {
                currentInternalState = BuildState.MainState;
            }
            break;
        case BuildState.MultiChangeCubes:
        {
            if (movingEdgeCube == null)
            {
                currentInternalState = BuildState.Idle;
                e.CurrentMaterialId = prevMaterial;
                edgeHasMoved = false;
                break;
            }
            if (MVInputWrapper.GetBooleanControlUp(KogamaControls.PointerSelect))
            {
                DebugLog("### EditCube multi change - pointer select");
                currentInternalState = BuildState.MainState;
                e.CurrentMaterialId = prevMaterial;
                Cursor.visible = true;
                if (edgeHasMoved)
                {
                    DebugLog("### EditCube multi change - pointer select - edge moved");
                    CanPerformCubeActionResult canPerformCubeActionResult = e.CanRemoveCubeAt(movingEdgeCube);
                    if (canPerformCubeActionResult == CanPerformCubeActionResult.UnlockMaterial)
                    {
                        DebugLog("### EditCube multi change - pointer select - edge moved - unlock");
                        modelCursor.SetErrorCursor(movingEdgeCube.iLocalPos, e.TargetCubeModel.GameObject, showUnlockNotification: true);
                        movingEdgeCube = null;
                    }
                    else if (Cube.IsCollapsed(movingEdgeCube.cube.Corners))
                    {
                        DebugLog("### EditCube multi change - pointer select - edge moved - cube collapsed");
                        if (canPerformCubeActionResult == CanPerformCubeActionResult.Yes)
                        {
                            DebugLog("### EditCube multi change - pointer select - edge moved - cube collapsed - yes");
                            e.HandleAudio(movingEdgeCube.iLocalPos, AudioActions.CubeRemoved);
                            e.TargetCubeModel.RemoveCube(movingEdgeCube.iLocalPos);
                        }
                        else
                        {
                            DebugLog("### EditCube multi change - pointer select - edge moved - cube collapsed - no");
                            modelCursor.SetErrorCursor(movingEdgeCube.iLocalPos, e.TargetCubeModel.GameObject, showUnlockNotification: false);
                            e.HandleAudio(movingEdgeCube.iLocalPos, AudioActions.FaceMoved);
                            e.TargetCubeModel.CornersChangedDone(movingEdgeCube.iLocalPos, prevCubeState);
                        }
                    }
                    else
                    {
                        DebugLog("### EditCube multi change - pointer select - edge moved - cube not collapsed");
                        e.HandleAudio(movingEdgeCube.iLocalPos, AudioActions.EdgeMoved);
                        e.TargetCubeModel.CornersChangedDone(movingEdgeCube.iLocalPos, movingEdgeCube.cube);
                    }
                }
                else
                {
                    DebugLog("### EditCube multi change - edge has not moved");
                    e.SelectedCube = movingEdgeCube;
                    e.HandleAudio(e.SelectedCube.iLocalPos, AudioActions.CubeAdded);
                    editCubeChange = e.AddCube();
                    CubeModelTool.SendCubeEvent(e.TargetCubeModel.CubeCount, editCubeChange);
                    if (editCubeChange == EditCubeChange.None)
                    {
                        IntVector cubePosAboveFace2 = Cube.GetCubePosAboveFace(e.SelectedCube.iLocalPos, e.SelectedCube.pickedFace);
                        modelCursor.SetErrorCursor(cubePosAboveFace2, e.TargetCubeModel.GameObject, showUnlockNotification: false);
                    }
                }
                movingEdgeCube = null;
                edgeHasMoved = false;
                break;
            }
            Vector3 mousePositionDelta = MouseSensitivityExtrude * new Vector3(MVInputWrapper.GetAxisRawWithoutSensitivity("Mouse X"), MVInputWrapper.GetAxisRawWithoutSensitivity("Mouse Y"), 0f);
            bool edgeMoved = false;
            CubeOutOfBoundState cubeOutOfBoundState = SharedCubeFunctions.MoveEdge(e.TargetCubeModel, movingEdgeCube, mousePositionDelta, ref delta, ref deltaAccum, mouseSensitivity, ref edgeMoved, movingEdgeCube.pickedEdgeIndex0, movingEdgeCube.pickedEdgeIndex1, ref editCubeChange);
            if (cubeOutOfBoundState == CubeOutOfBoundState.WithinBounds)
            {
                CubeModelTool.SendCubeEvent(e.TargetCubeModel.CubeCount, editCubeChange);
            }
            if (!edgeHasMoved && edgeMoved)
            {
                edgeHasMoved = true;
            }
            switch (cubeOutOfBoundState)
            {
            case CubeOutOfBoundState.OutOfBoundsAdd:
            {
                IntVector cubePosAboveFace5 = Cube.GetCubePosAboveFace(movingEdgeCube.iLocalPos, movingEdgeCube.pickedFace);
                CanPerformCubeActionResult canPerformCubeActionResult4 = e.CanAddCubeAt(cubePosAboveFace5, movingEdgeCube);
                if (canPerformCubeActionResult4 == CanPerformCubeActionResult.Yes && e.TargetCubeModel.GetCube(cubePosAboveFace5) == null)
                {
                    DebugLog("### EditCube OutOfBoundsAdd - adding");
                    e.HandleAudio(cubePosAboveFace5, AudioActions.FaceMoved);
                    e.TargetCubeModel.AddCube(cubePosAboveFace5, new Cube(CubeDataPacker.CornersToByteArray(Cube.GetCorners(movingEdgeCube.cube, movingEdgeCube.pickedFace)), Cube.CreateMaterialArray(e.CurrentMaterialId)));
                    CubeModelTool.SendCubeEvent(e.TargetCubeModel.CubeCount, EditCubeChange.CubeAdded);
                    CubePickingInfo cubePickingInfo2 = new CubePickingInfo(movingEdgeCube);
                    cubePickingInfo2.cube = Cube.Clone(e.TargetCubeModel.GetCube(cubePosAboveFace5));
                    cubePickingInfo2.iLocalPos = cubePosAboveFace5;
                    e.TargetCubeModel.CornersChangedDone(movingEdgeCube.iLocalPos, movingEdgeCube.cube);
                    movingEdgeCube = cubePickingInfo2;
                    CubeOutOfBoundState outOfBoundState2 = CubeOutOfBoundState.WithinBounds;
                    Cube.MoveFace(movingEdgeCube, -0.75f, Cube.GetFaceAxis(movingEdgeCube.pickedFace), ref outOfBoundState2);
                    e.TargetCubeModel.CornersChanged(movingEdgeCube.iLocalPos, movingEdgeCube.cube);
                }
                else
                {
                    DebugLog("### EditCube OutOfBoundsAdd - error: " + canPerformCubeActionResult4);
                    modelCursor.SetErrorCursor(cubePosAboveFace5, e.TargetCubeModel.GameObject, canPerformCubeActionResult4 == CanPerformCubeActionResult.UnlockMaterial);
                    e.TargetCubeModel.CornersChangedDone(movingEdgeCube.iLocalPos, movingEdgeCube.cube);
                    movingEdgeCube = null;
                }
                break;
            }
            case CubeOutOfBoundState.OutOfBoundsAddEdge:
            {
                IntVector cubePosAboveFace4 = Cube.GetCubePosAboveFace(movingEdgeCube.iLocalPos, movingEdgeCube.pickedFace);
                CanPerformCubeActionResult canPerformCubeActionResult3 = e.CanAddCubeAt(cubePosAboveFace4, movingEdgeCube);
                if (canPerformCubeActionResult3 == CanPerformCubeActionResult.Yes && e.TargetCubeModel.GetCube(cubePosAboveFace4) == null)
                {
                    DebugLog("### EditCube OutOfBoundsAddEdge - adding");
                    e.HandleAudio(movingEdgeCube.iLocalPos, AudioActions.CubeAdded);
                    e.TargetCubeModel.AddCube(cubePosAboveFace4, new Cube(CubeDataPacker.CornersToByteArray(Cube.GetCorners(movingEdgeCube.cube, movingEdgeCube.pickedFace)), Cube.CreateMaterialArray(e.CurrentMaterialId)));
                    CubePickingInfo cubePickingInfo = new CubePickingInfo(movingEdgeCube);
                    cubePickingInfo.cube = Cube.Clone(e.TargetCubeModel.GetCube(cubePosAboveFace4));
                    cubePickingInfo.iLocalPos = cubePosAboveFace4;
                    e.TargetCubeModel.CornersChangedDone(movingEdgeCube.iLocalPos, movingEdgeCube.cube);
                    movingEdgeCube = cubePickingInfo;
                    CubeOutOfBoundState outOfBoundState = CubeOutOfBoundState.WithinBounds;
                    Cube.MoveFace(movingEdgeCube, -1f, Cube.GetFaceAxis(movingEdgeCube.pickedFace), ref outOfBoundState);
                    Cube.MoveEdge(movingEdgeCube, -0.75f, Cube.GetFaceAxis(movingEdgeCube.pickedFace), ref outOfBoundState);
                    e.TargetCubeModel.CornersChanged(movingEdgeCube.iLocalPos, movingEdgeCube.cube);
                }
                else
                {
                    DebugLog("### EditCube OutOfBoundsAddEdge - error: " + canPerformCubeActionResult3);
                    modelCursor.SetErrorCursor(cubePosAboveFace4, e.TargetCubeModel.GameObject, canPerformCubeActionResult3 == CanPerformCubeActionResult.UnlockMaterial);
                    e.TargetCubeModel.CornersChangedDone(movingEdgeCube.iLocalPos, movingEdgeCube.cube);
                    movingEdgeCube = null;
                }
                break;
            }
            case CubeOutOfBoundState.OutOfBoundsAddVertex:
            {
                IntVector cubePosAboveFace3 = Cube.GetCubePosAboveFace(movingEdgeCube.iLocalPos, movingEdgeCube.pickedFace);
                CanPerformCubeActionResult canPerformCubeActionResult2 = e.CanAddCubeAt(cubePosAboveFace3, movingEdgeCube);
                if (canPerformCubeActionResult2 == CanPerformCubeActionResult.Yes && e.TargetCubeModel.GetCube(cubePosAboveFace3) == null)
                {
                    DebugLog("### EditCube OutOfBoundsAddVertex - add");
                    e.HandleAudio(movingEdgeCube.iLocalPos, AudioActions.CubeAdded);
                    e.TargetCubeModel.AddCube(cubePosAboveFace3, new Cube(CubeDataPacker.CornersToByteArray(Cube.GetCorners(movingEdgeCube.cube, movingEdgeCube.pickedFace)), Cube.CreateMaterialArray(e.CurrentMaterialId)));
                    CubePickingInfo cubePickingInfo3 = new CubePickingInfo(movingEdgeCube);
                    cubePickingInfo3.cube = Cube.Clone(e.TargetCubeModel.GetCube(cubePosAboveFace3));
                    cubePickingInfo3.iLocalPos = cubePosAboveFace3;
                    e.TargetCubeModel.CornersChangedDone(movingEdgeCube.iLocalPos, movingEdgeCube.cube);
                    movingEdgeCube = cubePickingInfo3;
                    CubeOutOfBoundState outOfBoundState3 = CubeOutOfBoundState.WithinBounds;
                    Cube.MoveFace(movingEdgeCube, -1f, Cube.GetFaceAxis(movingEdgeCube.pickedFace), ref outOfBoundState3);
                    Cube.MoveVertex(movingEdgeCube, -0.75f, Cube.GetFaceAxis(movingEdgeCube.pickedFace), movingEdgeCube.pickedEdgeIndex0, movingEdgeCube.pickedEdgeIndex1, ref outOfBoundState3);
                    e.TargetCubeModel.CornersChanged(movingEdgeCube.iLocalPos, movingEdgeCube.cube);
                }
                else
                {
                    DebugLog("### EditCube OutOfBoundsAddVertex - error" + canPerformCubeActionResult2);
                    modelCursor.SetErrorCursor(cubePosAboveFace3, e.TargetCubeModel.GameObject, canPerformCubeActionResult2 == CanPerformCubeActionResult.UnlockMaterial);
                    e.TargetCubeModel.CornersChangedDone(movingEdgeCube.iLocalPos, movingEdgeCube.cube);
                    movingEdgeCube = null;
                }
                break;
            }
            case CubeOutOfBoundState.OutOfBoundsRemove:
            {
                CanPerformCubeActionResult canPerformCubeActionResult5 = e.CanRemoveCubeAt(movingEdgeCube);
                if (canPerformCubeActionResult5 == CanPerformCubeActionResult.Yes)
                {
                    DebugLog("### EditCube OutOfBoundsRemove - remove");
                    IntVector cubePosNeighborOppositeFace = GetCubePosNeighborOppositeFace(movingEdgeCube.iLocalPos, movingEdgeCube.pickedFace);
                    e.HandleAudio(movingEdgeCube.iLocalPos, AudioActions.CubeRemoved);
                    e.TargetCubeModel.RemoveCube(movingEdgeCube.iLocalPos);
                    Cube cube = e.TargetCubeModel.GetCube(cubePosNeighborOppositeFace);
                    if (cube != null)
                    {
                        CubePickingInfo cubePickingInfo4 = new CubePickingInfo(movingEdgeCube);
                        cubePickingInfo4.cube = Cube.Clone(cube);
                        cubePickingInfo4.iLocalPos = cubePosNeighborOppositeFace;
                        movingEdgeCube = cubePickingInfo4;
                    }
                    else
                    {
                        movingEdgeCube = null;
                    }
                }
                else
                {
                    DebugLog("### EditCube OutOfBoundsRemove - NO");
                    modelCursor.SetErrorCursor(movingEdgeCube.iLocalPos, e.TargetCubeModel.GameObject, canPerformCubeActionResult5 == CanPerformCubeActionResult.UnlockMaterial);
                    e.TargetCubeModel.CornersChangedDone(movingEdgeCube.iLocalPos, prevCubeState);
                    movingEdgeCube = null;
                }
                break;
            }
            case CubeOutOfBoundState.WithinBounds:
            {
                CanPerformCubeActionResult canPerformCubeActionResult6 = e.CanRemoveCubeAt(movingEdgeCube);
                if (Cube.IsCollapsed(movingEdgeCube.cube.Corners) && canPerformCubeActionResult6 == CanPerformCubeActionResult.No)
                {
                    DebugLog("### EditCube WithinBounds - error");
                    modelCursor.SetErrorCursor(movingEdgeCube.iLocalPos, e.TargetCubeModel.GameObject, showUnlockNotification: false);
                    e.TargetCubeModel.CornersChangedDone(movingEdgeCube.iLocalPos, prevCubeState);
                    movingEdgeCube = null;
                }
                else if (canPerformCubeActionResult6 == CanPerformCubeActionResult.UnlockMaterial)
                {
                    DebugLog("### EditCube WithinBounds - unlock material");
                    modelCursor.SetErrorCursor(movingEdgeCube.iLocalPos, e.TargetCubeModel.GameObject, showUnlockNotification: true);
                    movingEdgeCube = null;
                }
                else
                {
                    DebugLog("### EditCube WithinBounds - corner changing");
                    e.HandleAudio(movingEdgeCube.iLocalPos, AudioActions.FaceMoved);
                    e.TargetCubeModel.CornersChanged(movingEdgeCube.iLocalPos, movingEdgeCube.cube);
                }
                break;
            }
            }
            break;
        }
        }
        if (movingEdgeCube != null)
        {
            prevCubeState = movingEdgeCube.cube.Clone();
        }
        else
        {
            prevCubeState = null;
        }
        prevSelectedCube = e.SelectedCube;
        if (modelCursor != null)
        {
            modelCursor.UpdateCursor(movingEdgeCube, e.SelectedCube, e.TargetCubeModel.GameObject, currentInternalState, addCube);
        }
    }

    public override void Exit(CubeModelingStateMachine e)
    {
        CubeModelTool.SendCubeEvent(0, EditCubeChange.None);
        if (currentInternalState == BuildState.MultiChangeCubes)
        {
            currentInternalState = BuildState.MainState;
            e.CurrentMaterialId = prevMaterial;
            MaterialsControllerEditMode.targetMaterial = prevMaterial;
            if (movingEdgeCube != null)
            {
                movingEdgeCube.cube.Corners = CubeBase.IdentityCorners;
                e.TargetCubeModel.CornersChanged(movingEdgeCube.iLocalPos, movingEdgeCube.cube);
            }
            movingEdgeCube = null;
            edgeHasMoved = false;
        }
        HideCursor();
        Cursor.visible = true;
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.ChangeState(LaserPointerState.Idle);
    }

    public override void HideCursor()
    {
        modelCursor.Remove();
    }

    private bool GotoMultiChangeCubes()
    {
        if (prevSelectedCube != null)
        {
            float num = Mathf.Abs(MVInputWrapper.GetAxisWithoutSensitivity("Mouse X"));
            float num2 = Mathf.Abs(MVInputWrapper.GetAxisWithoutSensitivity("Mouse Y"));
            if (num != 0f || num2 != 0f)
            {
                return true;
            }
        }
        return false;
    }

    private static IntVector GetCubePosNeighborOppositeFace(IntVector localPos, Face face)
    {
        IntVector result = new IntVector(localPos.x, localPos.y, localPos.z);
        Vector3 faceAxis = Cube.GetFaceAxis(face);
        result.x -= (short)faceAxis.x;
        result.y -= (short)faceAxis.y;
        result.z -= (short)faceAxis.z;
        return result;
    }

    private void SetEditDetail(CubeModelingStateMachine e)
    {
        if (e.SelectedCube != null && movingEdgeCube == null)
        {
            Vector3 vector = SharedCubeFunctions.LocalToWorld(e.TargetCubeModel.GameObject, e.SelectedCube.iLocalPos);
            if ((MVGameControllerBase.MainCameraManager.transform.position - vector).magnitude > DetailEditModeMaxDistance * e.TargetCubeModel.Scale.y)
            {
                mouseSensitivity = 0.1325f;
                modelCursor.SetIndentAreaSize(1f);
            }
            else
            {
                mouseSensitivity = 0.0225f;
                modelCursor.SetIndentAreaSize(0.5f);
            }
        }
    }
}
