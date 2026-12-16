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

    public RotationMode RotationMode => rotationMode ?? RotationMode.Y;

    public GizmoMenu() { }

    public void Initialize(int id, Vector3 wp, EditorStateMachine esm)
    {
        woID = id;
        editorStateMachine = esm;
        worldPosition = wp;
        Setup();
        SetToScreenPoint();
    }

    private void Update()
    {
        SetToScreenPoint();
        HandleCloningHotkey();
    }

    private void Setup()
    {
        MVWorldObjectClient worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(woID);
        worldObjectClient.DrawTransformGizmo();
        MVGameControllerBase.WOCM.SubscribeWODestroyedEvent(woID, PopWoDestroyed);
        bool flag = worldObjectClient.HasInteractionFlag(InteractionFlags.CanRotateX);
        bool flag2 = worldObjectClient.HasInteractionFlag(InteractionFlags.CanRotateY);
        bool flag3 = worldObjectClient.HasInteractionFlag(InteractionFlags.CanRotateZ);
        rotate.gameObject.SetActive(flag || flag2 || flag3);
        xRotation.gameObject.SetActive(flag);
        yRotation.gameObject.SetActive(flag2);
        zRotation.gameObject.SetActive(flag3);
        if (flag2)
        {
            ChangeRotationMode(RotationMode.Y, yRotation);
        }
        else if (flag)
        {
            ChangeRotationMode(RotationMode.X, xRotation);
        }
        else if (flag3)
        {
            ChangeRotationMode(RotationMode.Z, zRotation);
        }
        bool active = !worldObjectClient.HasInteractionFlag(InteractionFlags.NotTranslatbleXZ);
        xzTranslate.gameObject.SetActive(active);
        bool active2 = !worldObjectClient.HasInteractionFlag(InteractionFlags.NotTranslatbleY);
        yTranslate.gameObject.SetActive(active2);
    }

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

    public void ChangeRotationModeToX()
    {
        ChangeRotationMode(RotationMode.X, xRotation);
    }

    public void ChangeRotationModeToY()
    {
        ChangeRotationMode(RotationMode.Y, yRotation);
    }

    public void ChangeRotationModeToZ()
    {
        ChangeRotationMode(RotationMode.Z, zRotation);
    }

    private void ChangeRotationMode(RotationMode mode, GizmoRotationModeButton highlight)
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IGizmoHandler handler, BaseEventData data) =>
        {
            handler.IgnoreSelectionOnce();
        });
        rotationMode = mode;
        xRotation.ResetColors();
        yRotation.ResetColors();
        zRotation.ResetColors();
        highlight.Highlight();
    }
}
