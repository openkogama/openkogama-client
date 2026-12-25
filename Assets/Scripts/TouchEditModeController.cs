using UnityEngine.Events;
using MV.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using UGUI.Desktop.Scripts.EditMode.Inventories;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TouchEditModeController : ModeControllerBase, IEditStateCommands, IEditModeUI, IGridSnapHandler, IEditModeController
{
    [SerializeField]
    private EditorWorldObjectCreation editorWorldObjectCreation;
    [SerializeField]
    private UIStack uiStack;
    [SerializeField]
    private InEditMenu inEditMenuPrefab;
    [SerializeField]
    private GameObject stackBottom;
    [SerializeField]
    private ChatControllerUGUI chatController;
    [SerializeField]
    private DrawPlaneControllerUUI drawPlaneController;
    [SerializeField]
    private MaterialsControllerEditMode materialsController;
    [SerializeField]
    private ContextMenuController contextMenuController;
    [SerializeField]
    private GizmoController gizmoController;
    [SerializeField]
    private EditModeRepositoryController repositoryController;
    [SerializeField]
    private EditModeClientShopController clientShopController;
    [SerializeField]
    private PlayerInventoryController playerInventoryController;
    [SerializeField]
    private CreateCubeModelController createCubeModelController;
    [SerializeField]
    private RectTransform notificationsManager;
    [SerializeField]
    private ChatBubbleController chatBubbleController;
    [SerializeField]
    private CanvasScaler canvasScaler;
    [SerializeField]
    private EditMode3DController editMode3DControllerPrefab;
    [SerializeField]
    private FirstTimeSetupTerrainEditTutorial firstTimeSetupTerrainEditTutorial;
    [SerializeField]
    private SetupCubeModelTutorialUI setupCubeModelTutorialUI;
    [SerializeField]
    private GoldPurchasedTracker goldPurchasedTracker;
    private bool enterPlayModeOnceGuard;
    private bool enterBuildModeOnceGuard = true;
    private bool isInPlayInEditMode;
    private Action<EditModeChangeArgs> editModeChange;
    private bool gridSnap;
    private TouchPlayModeController mobilePlayModeController;
    private InEditMenu inEditMenu;
    private float focusTime;
    private bool focusSuppressInput = true;
    private const float focusTimeInputSupressTimeOut = 5f;

    public EditorStateMachine EditModeStateMachine { get; set; }
    public bool IsInPlayInEditMode => isInPlayInEditMode;
    public PlayerShopInventoryRepository PlayerShopInventoryRepository { get; set; }

    public Action<EditModeChangeArgs> EditModeChange
    {
        get
        {
            return editModeChange;
        }
        set
        {
            editModeChange = value;
        }
    }

    public TouchEditModeController() { }

    private void Awake()
    {
        chatController = UnityEngine.Object.Instantiate(chatController, stackBottom.transform, worldPositionStays: false);
        chatController.SubscribeToMessages();
        ResolutionManager.Init(canvasScaler);
        editMode3DControllerPrefab = UnityEngine.Object.Instantiate(editMode3DControllerPrefab, stackBottom.transform, worldPositionStays: false);
        uiStack.Push(stackBottom, UIPushOption.None, null, UIGroupFlags.StackBottom);
        if (MVGameControllerBase.Game.LocalPlayer.IsReady)
        {
            SetUIReady();
        }
        else
        {
            MVGameControllerBase.OnFirstFrameUpdateActorReady = (Action)Delegate.Combine(MVGameControllerBase.OnFirstFrameUpdateActorReady, new Action(SetUIReady));
        }
    }

    protected void OnDestroy() { }

    private void Start()
    {
        RegisterShortcuts();
    }

    private void HandleFocusInputSupress()
    {
        if (focusSuppressInput)
        {
            bool flag = Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began;
            if (Time.realtimeSinceStartup - focusTime > focusTimeInputSupressTimeOut || flag)
            {
                focusSuppressInput = false;
            }
            else
            {
                MVInputWrapper.SuppressAllInput();
            }
        }
    }

    private void Update()
    {
        HandleFpsShortcut();
        HandleFocusInputSupress();
        if (EditModeStateMachine != null)
        {
            EditModeStateMachine.Update();
        }
        if (MVInputWrapper.GetBooleanControlDown(KogamaControls.Deprecated_ToggleHD) && uiStack.IsStackEmpty())
        {
            NotificationController.ToggleHDIsDeprecated();
        }
    }

    private void OnApplicationFocus(bool focus)
    {
        if (focus)
        {
            focusSuppressInput = true;
            focusTime = Time.realtimeSinceStartup;
        }
    }

    public void RegisterPlayModeController(TouchPlayModeController mobilePlayModeController)
    {
        this.mobilePlayModeController = mobilePlayModeController;
        mobilePlayModeController.gameObject.SetActive(value: false);
        mobilePlayModeController.OnLeaveEditPlayMode = (UnityAction)Delegate.Combine(mobilePlayModeController.OnLeaveEditPlayMode, new UnityAction(LeaveEditPlayMode));
    }

    public override void Initialize()
    {
        base.Initialize();
        MVGameControllerBase.MainCameraManager.IsLogicRendered = true;
        drawPlaneController.Initialize();
        DrawPlane.Initialize(drawPlaneController);
        chatBubbleController = UnityEngine.Object.Instantiate(chatBubbleController, transform, worldPositionStays: false);
        EditModeStateMachine = new EditorStateMachine(gameObject, contextMenuController, gizmoController);
        editorWorldObjectCreation.Initialize(EditModeStateMachine);
        materialsController.Initialize(EditModeStateMachine.CubeModelingStateMachine);
        uiStack.Push(materialsController.SetActive().gameObject, UIPushOption.None, null, UIGroupFlags.MainUI);
        EditModeStateMachine.CubeModelingStateMachine.CurrentMaterialId = 21;
        inEditMenu = UnityEngine.Object.Instantiate(inEditMenuPrefab, stackBottom.transform, worldPositionStays: false);
        inEditMenu.gameObject.SetActive(value: false);
        inEditMenu.Initialize();
        chatController.Initialize();
        contextMenuController.Initialize(EditModeStateMachine);
        gizmoController.Initialize(EditModeStateMachine);
        MVInputWrapper.SetInputMap(new TouchInputMap());
        EditModeStateMachine.Event = EditorEvent.ESTerrainEdit;
        clientShopController.Initialize(repositoryController);
        playerInventoryController.Initialize();
        mobilePlayModeController.Initialize();
        MVGameControllerBase.WOCM.RootGroup.PlayModeInitialize();
        goldPurchasedTracker.Initialize();
        notificationsManager = UnityEngine.Object.Instantiate(notificationsManager, stackBottom.transform, worldPositionStays: false);
        firstTimeSetupTerrainEditTutorial.Initialize(EditModeStateMachine.CubeModelingStateMachine, materialsController);
        setupCubeModelTutorialUI.Initialize(EditModeStateMachine.CubeModelingStateMachine);
        ChatCommandManager.UpdateChatCommandCallback(ChatCommand.HideAllUI, (Action)Delegate.Combine(ChatCommandManager.GetChatCommandCallback(ChatCommand.HideAllUI), new Action(HideUI)));
    }

    private void HideUI()
    {
        gameObject.SetActive(value: false);
    }

    public void DisableEditMode()
    {
        isInPlayInEditMode = true;
        mobilePlayModeController.gameObject.SetActive(value: true);
        gameObject.SetActive(value: false);
        if (editModeChange != null)
        {
            editModeChange(new EditModeChangeArgs(state: true));
        }
        enterBuildModeOnceGuard = false;
    }

    public void EnterPlayMode()
    {
        if (!enterPlayModeOnceGuard)
        {
            ClearStateStack();
            if (contextMenuController.CurrentContextMenu != null)
            {
                contextMenuController.CurrentContextMenu.Pop();
            }
            SetState(EditorEvent.ESWaitForPlayModeAvatar);
            enterPlayModeOnceGuard = true;
        }
    }

    private void LeaveEditPlayMode()
    {
        if (!enterBuildModeOnceGuard && !MVGameControllerBase.LocalPlayer.SpawnRoleDataMediator.SpawnRoleModeTypeWrapper.IsInMode(SpawnRoleModeType.Dead))
        {
            mobilePlayModeController.gameObject.SetActive(value: false);
            gameObject.SetActive(value: true);
            SetState(EditorEvent.ESWaitForBuildModeAvatar);
            enterBuildModeOnceGuard = true;
        }
    }

    public void EnterBuildMode()
    {
        isInPlayInEditMode = false;
        StartCoroutine(HandleCursorVisible());
        if (editModeChange != null)
        {
            editModeChange(new EditModeChangeArgs(state: false));
        }
        enterPlayModeOnceGuard = false;
    }

    public IState GetCurrentState()
    {
        return EditModeStateMachine.CurState;
    }

    public void SetState(EditorEvent editorEvent)
    {
        EditModeStateMachine.Event = editorEvent;
    }

    public void ClearStateStack()
    {
        EditModeStateMachine.ClearStateStack();
    }

    private IEnumerator HandleCursorVisible()
    {
        if (!Cursor.visible)
        {
            Cursor.visible = true;
            yield return null;
        }
    }

    public bool IsGridSnap()
    {
        return gridSnap;
    }

    public void Set(bool snap)
    {
        gridSnap = snap;
    }

    private void RegisterShortcuts()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IShortcutKeyRegister x, BaseEventData y) =>
        {
            x.RegisterShortcutKey(KogamaControls.Respawn, KeyState.Up, Respawn);
        });
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IShortcutKeyRegister x, BaseEventData y) =>
        {
            x.RegisterShortcutKey(KogamaControls.FocusOnSelectedModel, KeyState.Up, MoveToSelectedObject);
        });
    }

    public void Respawn()
    {
        MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.KillSelf();
    }

    public void MoveToSelectedObject()
    {
        MVWorldObjectClient singleSelectedWO = EditModeStateMachine.SingleSelectedWO;
        if (singleSelectedWO != null)
        {
            MVGameControllerBase.MainCameraManager.CurrentCamera.FocusOnObject(singleSelectedWO);
        }
    }

    public void DeleteWoid(int woid)
    {
        EditModeStateMachine.DeSelectAll();
        string errorText = string.Empty;
        if (!MVGameControllerBase.WOCM.GetWorldObjectClient(woid).Delete(MVGameControllerBase.WOCM, ref errorText))
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IModalPopupCreator x, BaseEventData y) =>
            {
                x.CreateErrorNotificationPopup(errorText);
            });
        }
        else
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
            {
                handler.Pop();
            });
        }
    }

    public void SetUIReady()
    {
        uiStack.SetStackReady();
        MVGameControllerBase.OnFirstFrameUpdateActorReady = (Action)Delegate.Remove(MVGameControllerBase.OnFirstFrameUpdateActorReady, new Action(SetUIReady));
    }
}
