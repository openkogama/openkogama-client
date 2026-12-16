using System;
using MV.WorldObject;
using UnityEngine;

internal class ESTerrainEdit : ESStateBase
{
    private MVCubeModelPrototypeTerrain terrain;

    public ESTerrainEdit() { }

    public override void Enter(EditorStateMachine e)
    {
        MVMaterialRepository.AllowDestructibleMaterialSelection = true;
        if (e.SingleSelectedWO != null)
        {
            e.DeSelectAll();
        }
        terrain = MVGameControllerBase.WOCM.GetSingletonWorldObject<MVCubeModelPrototypeTerrain>();
        e.CubeModelingStateMachine.StartEdit(terrain);
        tintedWo = MVWorldObjectClientManager.GetWorldObjectClientRefNullRef();
    }

    public override void Execute(EditorStateMachine e)
    {
        base.Execute(e);
        VoxelHit hit = default;
        bool flag = EditModeObjectPicker.Pick(ref hit);
        if (flag && (hit.woId == terrain.Id || hit.woId == -1))
        {
            flag = false;
        }
        bool flag2 = ESStateBase.SelectionIsAllowedByLogicEnabled(hit.woId);
        if (!SelectedObject(e, hit, flag, flag2) && !ResettingTerrain(hit))
        {
            e.CubeModelingStateMachine.Update();
            if (hit.woId != 0 && hit.woId != terrain.Id && flag2)
            {
                e.CubeModelingStateMachine.CursorVisible = false;
            }
            SelectedObjectLink(e, flag, hit.distance, flag2);
        }
    }

    private bool SelectedObject(EditorStateMachine esm, VoxelHit targetHit, bool woPickSuccess, bool selectionAllowedByLogicEnabled)
    {
        if (!MVGameControllerBase.WebPlayAsTouch)
        {
            TintObjectsOnMouseOver(esm, woPickSuccess && selectionAllowedByLogicEnabled, targetHit);
        }
        if ((MVInputWrapper.GetBooleanControlDown(KogamaControls.PointerSelect) || MVInputWrapper.GetBooleanControlDown(KogamaControls.PointerSelectAlt)) && selectionAllowedByLogicEnabled)
        {
            WorldObjectClientRef worldObjectClientRef = esm.Select(addToSelection: false);
            if (worldObjectClientRef != null && worldObjectClientRef.WorldObjectClient != null)
            {
                esm.Event = EditorEvent.ObjectSelected;
                return true;
            }
        }
        return false;
    }

    private bool SelectedObjectLink(EditorStateMachine esm, bool didHitObject, float hitDistance, bool selectionAllowedByLogicEnabled)
    {
        if (selectionAllowedByLogicEnabled && MVGameControllerBase.MainCameraManager.IsLogicRendered && MVInputWrapper.GetBooleanControlDown(KogamaControls.PointerSelectAlt))
        {
            if (!didHitObject)
            {
                hitDistance = float.PositiveInfinity;
            }
            Ray ray = MVGameControllerBase.MainCameraManager.MainCamera.ScreenPointToRay(MVInputWrapper.GetPointerPosition());
            int layerMask = 1 << LayerUtil.GetLayerNumber(LayerFlags.Logic);
            Physics.Raycast(ray, out var hitInfo, float.PositiveInfinity, layerMask);
            if (hitInfo.collider != null && hitInfo.distance < hitDistance && hitInfo.collider.gameObject.GetComponentInChildren<LinkObjectBase>() != null)
            {
                esm.Event = EditorEvent.ObjectSelected;
                return true;
            }
        }
        return false;
    }

    private bool ResettingTerrain(VoxelHit targetHit)
    {
        if ((MVInputWrapper.GetBooleanControlUp(KogamaControls.PointerSelect) || MVInputWrapper.GetBooleanControlDown(KogamaControls.PointerSelect)) && targetHit.woId != -1)
        {
            MVWorldObjectClient worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(targetHit.woId);
            if (worldObjectClient != null && (worldObjectClient.WorldObjectType == WorldObjectType.CubeModelTerrainFineGrained || worldObjectClient.WorldObjectType == WorldObjectType.CubeModelPrototypeTerrain))
            {
                MVCubeModelPrototypeTerrain singletonWorldObject = MVGameControllerBase.WOCM.GetSingletonWorldObject<MVCubeModelPrototypeTerrain>();
                MVCubeModelFineGrainedTerrain singletonWorldObject2 = MVGameControllerBase.WOCM.GetSingletonWorldObject<MVCubeModelFineGrainedTerrain>();
                if (singletonWorldObject.RequiresResetToEdit || singletonWorldObject2.RequiresResetToEdit)
                {
                    MVGameControllerBase.Game.World.RuntimeEventManager.ResetTerrain();
                    MVGameControllerBase.OperationRequests.RequestResetTerrain();
                    return true;
                }
            }
        }
        return false;
    }

    public override void Exit(EditorStateMachine e)
    {
        MVMaterialRepository.AllowDestructibleMaterialSelection = false;
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.ChangeState(LaserPointerState.Idle);
        if (e.SelectedIDs.Count == 0)
        {
            DeTintCurrent();
        }
        e.CubeModelingStateMachine.RemoveCursors();
        e.CubeModelingStateMachine.EndEdit();
        terrain = null;
    }
}
