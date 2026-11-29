using System;
using UnityEngine;
using UnityEngine.EventSystems;

internal class ESSelection : ESStateBase
{
    private EditorStateMachine editorStateMachine;
    private LinkObjectBase selectedLinkObject;
    private WorldObjectClientRef selectedWorldObject;
    private PickResult<WorldObjectClientRef> pickedTarget;
    private PickResult<LinkObjectBase> pickedLink;
    private ContextMenuController contextMenuController;
    private GizmoController gizmoController;

    private class PickResult<T>
    {
        public readonly Vector3 mousePosition;
        public readonly VoxelHit hit;
        public readonly T data;

        public PickResult(Vector3 mousePosition, VoxelHit hit, T data) { }
    }

    public ESSelection(ContextMenuController contextMenuController, GizmoController gizmoController) { }

    private void ShowContextMenuGizmo() { }
    private void ShowLinkMenuGizmo() { }
    private void PopMenuGizmos() { }
    public override void Enter(EditorStateMachine e) { }
    private void DeselectAll(EditorStateMachine e) { }
    public override void Execute(EditorStateMachine e) { }
    private void HandleDeleteSelection(EditorStateMachine e) { }
    private void HandleLeftClickDownSelection(EditorStateMachine e, VoxelHit targetHit, bool woPickSuccess) { }
    private void HandleLeftClickDragSelection(EditorStateMachine e, bool woPickSuccess) { }
    private void HandleLeftClickUpSelection(EditorStateMachine e) { }
    private void HandleRightClickDownSelection(EditorStateMachine e, VoxelHit targetHit, bool woPickSuccess) { }
    private void HandleRightClickUpSelection(EditorStateMachine e) { }
    public override void Exit(EditorStateMachine e) { }
    private bool IsMouseUpValid(Vector3 mousePosition) { return default; }
    private bool CheckAndExecuteOnClickHandler(EditorStateMachine e, PickResult<WorldObjectClientRef> pick) { return default; }
    private void SelectionController_SelectedWorldObjectDeletedHandler(object sender, WorldObjectDestroyedEventArgs e) { }
    private LinkObjectBase GetLinkHit(EditorStateMachine e, ref VoxelHit hit) { return default; }
    private bool EnterObject(EditorStateMachine e, MVWorldObjectClient selectedWo) { return default; }
    private void HandleEscapeSelection(EditorStateMachine e) { }
}
