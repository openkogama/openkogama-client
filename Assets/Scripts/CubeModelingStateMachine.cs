using System;
using CodeStage.AntiCheat.ObscuredTypes;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.EventSystems.EditorStateMachine.CubeModelingStateMachine;

public class CubeModelingStateMachine : FSMEntity
{
    public bool useLasers = true;
    public OnCurrentMaterialChangeDelegate OnCurrentMaterialChange;
    private ObscuredByte currentMaterialId = (byte)0;
    private IModelingConstraint constraint;
    private GameObject gameObject;
    private Camera mainCamera;

    public CubePickingInfo SelectedCube { get; set; }
    public MVCubeModelBase TargetCubeModel { get; private set; }
    public Vector3[] CubeCorners => CubeBase.IdentityCorners;
    public byte[] ByteCubeCorners => CubeBase.IdentityByteCorners;
    public Material CurrentMaterial => MVGameControllerBase.MaterialLoader.CubeModelMaterial;

    public byte CurrentMaterialId
    {
        get
        {
            return currentMaterialId;
        }
        set
        {
            MaterialsControllerEditMode.targetMaterial = value;
            currentMaterialId = value;
            MVGameControllerBase.OperationRequests.ChangeMaterial(currentMaterialId);
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IHandleMaterial x, BaseEventData y) =>
            {
                x.OnMaterialChanged(currentMaterialId);
            });
        }
    }

    public bool CursorVisible
    {
        get
        {
            return ((CubeModelTool)currentState).CursorVisible;
        }
        set
        {
            ((CubeModelTool)currentState).CursorVisible = value;
        }
    }

    public delegate void OnCurrentMaterialChangeDelegate(byte currentMaterialId, Material currentMaterial);

    public enum HoverType
    {
        Corner = 0,
        Edge = 1,
        Face = 2,
        None = 3
    }

    public CubeModelingStateMachine(GameObject gameObject)
    {
        this.gameObject = gameObject;
        transitionTable = new CubeModelingTransitionTable();
        Event = CubeModelingEvent.EditCubes;
        mainCamera = Camera.main;
    }

    public void StartEdit(MVCubeModelBase targetCubeModel, IModelingConstraint constraint = null)
    {
        if (TargetCubeModel != null)
        {
            TargetCubeModel.BeingEdited = false;
        }
        TargetCubeModel = targetCubeModel;
        SetConstraint(constraint);
        TargetCubeModel.BeingEdited = true;
        Event = curEvent;
    }

    public void SetConstraint(IModelingConstraint constraint)
    {
        this.constraint = constraint;
    }

    public void EndEdit()
    {
        TargetCubeModel.BeingEdited = false;
        TargetCubeModel = null;
    }

    public override void Update()
    {
        if (TargetCubeModel == null)
        {
            return;
        }
        SelectedCube = DoPicking();
        base.Update();
        TargetCubeModel.HandleDelta();
    }

    public HoverType CurrentlyHovered()
    {
        if (SelectedCube != null)
        {
            if (SelectedCube.pickedEdgeIndex0 || SelectedCube.pickedEdgeIndex1)
            {
                return HoverType.Corner;
            }
            if (SelectedCube.pickedEdge != Edge.None)
            {
                return HoverType.Edge;
            }
            return HoverType.Face;
        }
        return HoverType.None;
    }

    public CubePickingInfo DoPicking()
    {
        CubePickingInfo info = new CubePickingInfo();
        if (EditModeObjectPicker.GetPickingInfo(TargetCubeModel, ref info))
        {
            Vector3 hit = Vector3.zero;
            if (DrawPlane.Pick(ref hit))
            {
                float magnitude = (hit - mainCamera.transform.position).magnitude;
                float magnitude2 = (info.point - mainCamera.transform.position).magnitude;
                if (magnitude - 0.01f < magnitude2)
                {
                    return null;
                }
            }
            return info;
        }
        return null;
    }

    public void RemoveCursors()
    {
        Cursor.visible = true;
        ((CubeModelTool)currentState).HideCursor();
    }

    public void HandleAudio(IntVector pos, AudioActions action)
    {
        switch (action)
        {
        case AudioActions.CubeAdded:
            if (TargetCubeModel.GetCube(pos) == null)
            {
                AudioEventHandler.PlaySound(action, pos, TargetCubeModel.GameObject);
            }
            break;
        case AudioActions.FaceMoved:
            AudioEventHandler.PlaySound(action, pos, TargetCubeModel.GameObject);
            break;
        case AudioActions.CubeRemoved:
            if (TargetCubeModel.GetCube(pos) != null)
            {
                AudioEventHandler.PlaySound(action, pos, TargetCubeModel.GameObject);
            }
            break;
        }
    }

    public EditCubeChange AddCube()
    {
        if (Cube.IsFaceBoxSideAligened(SelectedCube.cube, SelectedCube.pickedFace))
        {
            IntVector cubePosAboveFace = Cube.GetCubePosAboveFace(SelectedCube.iLocalPos, SelectedCube.pickedFace);
            CanPerformCubeActionResult canPerformCubeActionResult = CanAddCubeAt(cubePosAboveFace, SelectedCube);
            if (canPerformCubeActionResult == CanPerformCubeActionResult.Yes && TargetCubeModel.GetCube(cubePosAboveFace) == null)
            {
                HandleAudio(cubePosAboveFace, AudioActions.CubeAdded);
                TargetCubeModel.AddCube(cubePosAboveFace, new Cube(CubeDataPacker.CornersToByteArray(Cube.GetCorners(SelectedCube.cube, SelectedCube.pickedFace)), Cube.CreateMaterialArray(CurrentMaterialId)));
                return EditCubeChange.CubeAdded;
            }
            if (canPerformCubeActionResult == CanPerformCubeActionResult.UnlockMaterial)
            {
                throw new UnlockMaterialException();
            }
            return EditCubeChange.None;
        }
        CanPerformCubeActionResult canPerformCubeActionResult2 = CanAddCubeAt(SelectedCube.iLocalPos, SelectedCube);
        if (canPerformCubeActionResult2 == CanPerformCubeActionResult.Yes)
        {
            HandleAudio(SelectedCube.iLocalPos, AudioActions.FaceMoved);
            TargetCubeModel.UnIndentCubeFace(SelectedCube.iLocalPos, SelectedCube.pickedFace, SelectedCube.cube);
            return EditCubeChange.CubeUnindented;
        }
        if (canPerformCubeActionResult2 == CanPerformCubeActionResult.UnlockMaterial)
        {
            throw new UnlockMaterialException();
        }
        return EditCubeChange.None;
    }

    public CanPerformCubeActionResult CanAddCubeAt(IntVector requestedCubePos, CubePickingInfo requestedCube)
    {
        MVMaterialRepository materialRepository = MVGameControllerBase.Game.MaterialRepository;
        byte[] faceMaterials = requestedCube.cube.FaceMaterials;
        if (faceMaterials != null)
        {
            for (int i = 0; i < faceMaterials.Length; i++)
            {
                if (!materialRepository.GetMaterial(faceMaterials[i]).isUnlocked)
                {
                    return CanPerformCubeActionResult.UnlockMaterial;
                }
            }
        }
        return CanAddCubeAt(requestedCubePos);
    }

    public CanPerformCubeActionResult CanAddCubeAt(IntVector requestedCubePos)
    {
        if ((TargetCubeModel.InteractionFlags & InteractionFlags.IsTerrain) != 0)
        {
            return CanPerformCubeActionResult.Yes;
        }
        if (constraint == null)
        {
            return CanPerformCubeActionResult.Yes;
        }
        if (!constraint.CanAddCubeAt(requestedCubePos))
        {
            Debug.Log("Pos " + requestedCubePos.ToString() + " not within constraint ");
            return CanPerformCubeActionResult.No;
        }
        return CanPerformCubeActionResult.Yes;
    }

    public CanPerformCubeActionResult CanRemoveCubeAt(CubePickingInfo requestedCube)
    {
        IntVector iLocalPos = requestedCube.iLocalPos;
        MVMaterialRepository materialRepository = MVGameControllerBase.Game.MaterialRepository;
        byte[] faceMaterials = requestedCube.cube.FaceMaterials;
        if (faceMaterials != null)
        {
            for (int i = 0; i < faceMaterials.Length; i++)
            {
                if (!materialRepository.GetMaterial(faceMaterials[i]).isUnlocked)
                {
                    return CanPerformCubeActionResult.UnlockMaterial;
                }
            }
        }
        if ((TargetCubeModel.InteractionFlags & InteractionFlags.IsTerrain) != 0)
        {
            return CanPerformCubeActionResult.Yes;
        }
        if (constraint == null)
        {
            return CanPerformCubeActionResult.Yes;
        }
        if (!constraint.CanRemoveCubeAt(iLocalPos))
        {
            return CanPerformCubeActionResult.No;
        }
        return CanPerformCubeActionResult.Yes;
    }

    public bool CanEditCubeAt(IntVector requestedCubePos)
    {
        if ((TargetCubeModel.InteractionFlags & InteractionFlags.IsTerrain) != 0)
        {
            return true;
        }
        if (constraint == null)
        {
            return true;
        }
        return constraint.CanEditCubeAt(requestedCubePos);
    }

    public CanPerformCubeActionResult CanReplaceCube(CubePickingInfo requestedCube, byte materialId)
    {
        if (!MVGameControllerBase.Game.MaterialRepository.GetMaterial(materialId).isUnlocked)
        {
            return CanPerformCubeActionResult.UnlockMaterial;
        }
        return CanPerformCubeActionResult.Yes;
    }
}
