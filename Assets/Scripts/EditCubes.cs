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

    public override void Execute(CubeModelingStateMachine e) { }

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

    private void SetEditDetail(CubeModelingStateMachine e) { }
}
