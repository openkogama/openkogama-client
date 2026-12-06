using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;

internal class ESSelection : ESStateBase
{
    private EditorStateMachine editorStateMachine;
    private LinkObjectBase selectedLinkObject;
    private WorldObjectClientRef selectedWorldObject = MVWorldObjectClientManager.GetWorldObjectClientRefNullRef();
    private PickResult<WorldObjectClientRef> pickedTarget;
    private PickResult<LinkObjectBase> pickedLink;
    private ContextMenuController contextMenuController;
    private GizmoController gizmoController;

    private class PickResult<T>
    {
        public readonly Vector3 mousePosition;
        public readonly VoxelHit hit;
        public readonly T data;

        public PickResult(Vector3 mousePosition, VoxelHit hit, T data)
        {
            this.mousePosition = mousePosition;
            this.hit = hit;
            this.data = data;
        }
    }

    public ESSelection(ContextMenuController contextMenuController, GizmoController gizmoController)
    {
        this.contextMenuController = contextMenuController;
        this.gizmoController = gizmoController;
    }

    private void ShowContextMenuGizmo()
    {
        if (selectedWorldObject.WorldObjectClient != null)
        {
            ContextMenuController contextMenuController = this.contextMenuController;
            int id = selectedWorldObject.WorldObjectClient.Id;
            VoxelHit hit = pickedTarget.hit;
            contextMenuController.ShowContextMenu(id, hit.point);
        }
    }

    private void ShowLinkMenuGizmo()
    {
        ContextMenuController contextMenuController = this.contextMenuController;
        int linkID = selectedLinkObject.linkID;
        bool isObjectLink = selectedLinkObject.isObjectLink;
        VoxelHit hit = pickedLink.hit;
        contextMenuController.ShowContextMenuLink(linkID, isObjectLink, hit.point);
    }

    private void PopMenuGizmos()
    {
        contextMenuController.PopGizmos();
    }

    public override void Enter(EditorStateMachine e)
    {
        bool flag = e.SingleSelectedWO != null && (e.SingleSelectedWO.InteractionFlags & InteractionFlags.DirectlySelectable) != 0;
        if (e.Data.ContainsKey("FromTranslateState"))
        {
            if (e.ParentGroupIsRoot)
            {
                e.DeSelectAll();
                e.Event = EditorEvent.ESTerrainEdit;
                return;
            }
            if (flag)
            {
                SharedCubeFunctions.SetLayerRecursively(e.ParentGroup.GameObject.transform, select: false);
                e.ExitGroup();
                if (e.ParentGroupIsRoot)
                {
                    e.Event = EditorEvent.ESTerrainEdit;
                }
            }
        }
        editorStateMachine = e;
        editorStateMachine.SelectionController.SelectedWorldObjectDeleted += SelectionController_SelectedWorldObjectDeletedHandler;
        if (!e.ParentGroupIsRoot && !flag)
        {
            e.MainCameraManager.BlueModeEnabled = true;
        }
        VoxelHit hit = default;
        if (EditModeObjectPicker.Pick(ref hit))
        {
            pickedTarget = new PickResult<WorldObjectClientRef>(MVInputWrapper.GetPointerPosition(), hit, MVGameControllerBase.WOCM.GetWorldObjectClientRef(hit.woId));
            if (e.SingleSelectedWO == null)
            {
                selectedWorldObject = MVWorldObjectClientManager.GetWorldObjectClientRefNullRef();
            }
            else
            {
                selectedWorldObject = MVGameControllerBase.WOCM.GetWorldObjectClientRef(e.SingleSelectedWO.Id);
            }
        }
        LinkObjectBase linkHit = GetLinkHit(e, ref hit);
        pickedLink = ((!(linkHit != null)) ? null : new PickResult<LinkObjectBase>(MVInputWrapper.GetPointerPosition(), hit, linkHit));
    }

    private void DeselectAll(EditorStateMachine e) { }
    public override void Execute(EditorStateMachine e) { }
    private void HandleDeleteSelection(EditorStateMachine e) { }
    private void HandleLeftClickDownSelection(EditorStateMachine e, VoxelHit targetHit, bool woPickSuccess) { }
    private void HandleLeftClickDragSelection(EditorStateMachine e, bool woPickSuccess) { }
    private void HandleLeftClickUpSelection(EditorStateMachine e) { }
    private void HandleRightClickDownSelection(EditorStateMachine e, VoxelHit targetHit, bool woPickSuccess) { }
    private void HandleRightClickUpSelection(EditorStateMachine e) { }

    public override void Exit(EditorStateMachine e)
    {
        if (e.ParentGroupIsRoot || (e.SingleSelectedWO != null && e.SingleSelectedWO.HasInteractionFlag(InteractionFlags.DirectlySelectable)))
        {
            e.MainCameraManager.BlueModeEnabled = false;
        }
        editorStateMachine.SelectionController.SelectedWorldObjectDeleted -= SelectionController_SelectedWorldObjectDeletedHandler;
    }

    private bool IsMouseUpValid(Vector3 mousePosition)
    {
        return (mousePosition - MVInputWrapper.GetPointerPosition()).sqrMagnitude < 20f;
    }

    private bool CheckAndExecuteOnClickHandler(EditorStateMachine e, PickResult<WorldObjectClientRef> pick)
    {
        if (pick.data.WorldObjectClient == null)
        {
            return false;
        }
        MVWorldObjectClient worldObjectClient = pick.data.WorldObjectClient;
        VoxelHit hit = pick.hit;
        return worldObjectClient.OnClickHandler(e, hit.collider);
    }

    private void SelectionController_SelectedWorldObjectDeletedHandler(object sender, WorldObjectDestroyedEventArgs e)
    {
        if (selectedWorldObject.WorldObjectClient != null && selectedWorldObject.WorldObjectClient.Id == e.WordObjectID)
        {
            editorStateMachine.PopState();
        }
    }

    private LinkObjectBase GetLinkHit(EditorStateMachine e, ref VoxelHit hit)
    {
        if (MVGameControllerBase.MainCameraManager.IsLogicRendered)
        {
            float num = float.PositiveInfinity;
            if (EditModeObjectPicker.Pick(ref hit))
            {
                num = hit.distance;
            }
            Ray ray = MVGameControllerBase.MainCameraManager.MainCamera.ScreenPointToRay(MVInputWrapper.GetPointerPosition());
            int layerMask = 1 << LayerMask.NameToLayer("Logic");
            Physics.Raycast(ray, out var hitInfo, float.PositiveInfinity, layerMask);
            if (hitInfo.collider != null && hitInfo.distance < num)
            {
                Debug.Log(hitInfo.collider.gameObject.name);
                hit.point = hitInfo.point;
                return hitInfo.collider.gameObject.GetComponentInChildren<LinkObjectBase>();
            }
        }
        return null;
    }

    private bool EnterObject(EditorStateMachine e, MVWorldObjectClient selectedWo)
    {
        Debug.Log("EnterObject");
        return selectedWo.OnEnterObject(e);
    }

    private void HandleEscapeSelection(EditorStateMachine e) { }
}
