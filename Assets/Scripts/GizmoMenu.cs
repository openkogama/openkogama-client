using System;
using UGUI.Desktop.Scripts.EditMode.Gizmo;
using UnityEngine;
using UnityEngine.EventSystems;

public class GizmoMenu : MonoBehaviour
{
    private Vector3 worldPosition;
    [SerializeField]
    private RectTransform rectTransform;
    [SerializeField]
    private GizmoButton rotate;
    [SerializeField]
    private GizmoButton xzTranslate;
    [SerializeField]
    private GizmoButton yTranslate;
    [SerializeField]
    private GizmoRotationModeButton xRotation;
    [SerializeField]
    private GizmoRotationModeButton yRotation;
    [SerializeField]
    private GizmoRotationModeButton zRotation;
    private RotationMode? rotationMode;
    private int woID;
    private EditorStateMachine editorStateMachine;

    public RotationMode RotationMode { get => default; }

    public GizmoMenu() { }

    public void Initialize(int woID, Vector3 worldPosition, EditorStateMachine esm)
    {
        this.woID = woID;
        editorStateMachine = esm;
        this.worldPosition = worldPosition;
        Setup(woID);
        SetToScreenPoint();
    }

    private void Update()
    {
        SetToScreenPoint();
        HandleCloningHotkey();
    }

    private void Setup() { }

    private void SetToScreenPoint()
    {
        Vector3 position = MVGameControllerBase.MainCameraManager.MainCamera.WorldToScreenPoint(worldPosition);
        rectTransform.transform.position = position;
    }

    private void HandleCloningHotkey()
    {
        if (Input.GetKeyUp(KeyCode.Q))
        {
            if (CanClone())
            {
                Clone();
            }
            else if (CanCloneRoot())
            {
                CloneRoot();
            }
        }
    }

    private void Pop()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
        {
            handler.PopGroups(UIGroupFlags.GameObjectUI);
        });
    }

    private void OnDestroy()
    {
        MVGameControllerBase.WOCM.UnsubscribeWODestroyedEvent(woID, PopWoDestroyed);
    }

    private void PopWoDestroyed(object obj, WorldObjectDestroyedEventArgs args)
    {
        Pop();
    }

    private void Clone()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
        {
            handler.PopGroups(UIGroupFlags.GameObjectUI);
        });
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (ICloneHandler handler, BaseEventData data) =>
        {
            handler.Clone(MVGameControllerBase.WOCM.GetWorldObjectClient(woID), cloneToRoot: false, setAsPreviewItem: false);
        });
    }

    private void CloneRoot()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
        {
            handler.PopGroups(UIGroupFlags.GameObjectUI);
        });
        MVWorldObjectClient root = MVGameControllerBase.WOCM.GetWorldObjectClientRoot(woID);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (ICloneHandler handler, BaseEventData data) =>
        {
            handler.Clone(root, cloneToRoot: false, setAsPreviewItem: false);
        });
    }

    private bool CanClone()
    {
        foreach (MVWorldObjectClient selectedWO in editorStateMachine.SelectedWOs)
        {
            if (!selectedWO.HasInteractionFlag(InteractionFlags.CanClone) || selectedWO.HasInteractionFlag(InteractionFlags.IsPreview))
            {
                return false;
            }
        }
        return true;
    }

    private bool CanCloneRoot()
    {
        foreach (MVWorldObjectClient selectedWO in editorStateMachine.SelectedWOs)
        {
            if (!selectedWO.HasInteractionFlag(InteractionFlags.CanCloneRoot) || selectedWO.HasInteractionFlag(InteractionFlags.IsPreview))
            {
                return false;
            }
        }
        return true;
    }

    public void ChangeRotationModeToX() { }
    public void ChangeRotationModeToY() { }
    public void ChangeRotationModeToZ() { }
    private void ChangeRotationMode(RotationMode mode, GizmoRotationModeButton highlight) { }
}
