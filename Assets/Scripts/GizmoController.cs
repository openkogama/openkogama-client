using System;
using UGUI.Desktop.Scripts.EditMode.Gizmo;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

public class GizmoController : MonoBehaviour, IGizmoHandler
{
    private EditorStateMachine editorStateMachine;
    [SerializeField]
    private GizmoMenu gizmoMenuPrefab;
    [SerializeField]
    private GizmoMenuNg gizmoMenuNgPrefab;
    private GizmoMenu gizmoMenuInstance;
    private GizmoMenuNg gizmoMenuNgInstance;
    private RotationHelper rotationHelper;
    private bool ignoreSelectionOnce;

    public bool IgnoreSelectionOnce
    {
        get
        {
            if (!ignoreSelectionOnce)
            {
                return false;
            }
            ignoreSelectionOnce = false;
            return true;
        }
        set
        {
            ignoreSelectionOnce = value;
        }
    }

    public GizmoController() { }

    public void Initialize(EditorStateMachine editorStateMachine)
    {
        this.editorStateMachine = editorStateMachine;
        rotationHelper = new RotationHelper(editorStateMachine);
    }

    public void Show(int woID, Vector3 worldPosition, EditorStateMachine e)
    {
        gizmoMenuNgInstance = Object.Instantiate(gizmoMenuNgPrefab);
        gizmoMenuNgInstance.Initialize(woID, worldPosition, e);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
        {
            handler.PopGroups(UIGroupFlags.GameObjectUI);
        });
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(gizmoMenuNgInstance.gameObject, UIPushOption.None, OnGizmoMenuPop, UIGroupFlags.GameObjectUI);
        });
    }

    private void OnGizmoMenuPop()
    {
    }

    public void Handle(GizmoAction action)
    {
        switch (action)
        {
        case GizmoAction.Rotate:
            RotationMode rotationMode = gizmoMenuInstance != null ? gizmoMenuInstance.RotationMode : RotationMode.Y;
            gizmoMenuNgInstance.Pop();
            editorStateMachine.Data[ESRotating.RotationDegreesStepKey] = 15f;
            editorStateMachine.Data[ESRotating.RotationModeKey] = rotationMode;
            editorStateMachine.PushState(EditorEvent.Rotating);
            break;
        case GizmoAction.RotateStepX:
            rotationHelper.RotateStep(RotationMode.X, 15f);
            break;
        case GizmoAction.RotateStepY:
            rotationHelper.RotateStep(RotationMode.Y, 15f);
            break;
        case GizmoAction.RotateStepZ:
            rotationHelper.RotateStep(RotationMode.Z, 15f);
            break;
        case GizmoAction.ResetRotation:
            rotationHelper.ResetRotation();
            break;
        case GizmoAction.TranslateXZ:
            gizmoMenuNgInstance.Pop();
            editorStateMachine.Data["translateMode"] = TranslateMode.XZ;
            editorStateMachine.Data["moveWithAvatar"] = true;
            editorStateMachine.PushState(EditorEvent.ESTranslate);
            break;
        case GizmoAction.TranslateY:
            gizmoMenuNgInstance.Pop();
            editorStateMachine.Data["translateMode"] = TranslateMode.Y;
            editorStateMachine.Data["moveWithAvatar"] = true;
            editorStateMachine.PushState(EditorEvent.ESTranslate);
            break;
        case GizmoAction.FlipX:
            rotationHelper.RotateStep(RotationMode.X, 180f);
            break;
        case GizmoAction.FlipY:
            rotationHelper.RotateStep(RotationMode.Y, 180f);
            break;
        case GizmoAction.FlipZ:
            rotationHelper.RotateStep(RotationMode.Z, 180f);
            break;
        case GizmoAction.RotateStepXRight:
            rotationHelper.RotateStep(RotationMode.X, -15f);
            break;
        case GizmoAction.RotateStepYRight:
            rotationHelper.RotateStep(RotationMode.Y, -15f);
            break;
        case GizmoAction.RotateStepZRight:
            rotationHelper.RotateStep(RotationMode.Z, -15f);
            break;
        }
    }

    void IGizmoHandler.IgnoreSelectionOnce()
    {
        ignoreSelectionOnce = true;
    }

    public void Hide()
    {
        if (gizmoMenuNgInstance != null)
        {
            gizmoMenuNgInstance.Pop();
        }
    }
}
