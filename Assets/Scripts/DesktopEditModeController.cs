using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using UGUI.Desktop.Scripts.EditMode.Inventories;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class DesktopEditModeController : ModeControllerBase, IEditStateCommands, IEditModeUI, IGridSnapHandler, IEditModeController
{
    private const float focusTimeInputSupressTimeOut = 5f;
    [SerializeField]
    private EditorWorldObjectCreation editorWorldObjectCreation;
    [SerializeField]
    private UIStack uiStack;
    [SerializeField]
    private InEditMenu inEditMenuPrefab;
    [SerializeField]
    private GameObject stackBottom;
    [SerializeField]
    private GameObject playModeButton;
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
    private FirstTimeSetupTerrainEditTutorial firstTimeSetupTerrainEditTutorial;
    [SerializeField]
    private SetupCubeModelTutorialUI setupCubeModelTutorialUI;
    [SerializeField]
    private GoldPurchasedTracker goldPurchasedTracker;
    private float focusTime;
    private bool enterPlayModeOnceGuard;
    private bool enterBuildModeOnceGuard = true;
    private bool isInPlayInEditMode;
    private bool gridSnap;
    private bool canEdit;
    private bool canEnterPlayMode;
    private bool storedRenderLogicState = true;
    private bool focusSuppressInput = true;
    private Action<EditModeChangeArgs> editModeChange;
    private DesktopPlayModeController desktopPlayModeController;
    private PlayModeOnlyStateMachine playModeOnlyStateMachine;
    private InEditMenu inEditMenu;
    private FSMEntity stateMachine;

    public EditorStateMachine EditModeStateMachine { get; private set; }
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

    public DesktopEditModeController() { }

    private void Awake()
    {
        chatController = UnityEngine.Object.Instantiate(chatController, transform, worldPositionStays: false);
        chatController.SubscribeToMessages();
        chatController.gameObject.SetActive(value: false);
        uiStack.Push(stackBottom, UIPushOption.None, null, UIGroupFlags.StackBottom);
        uiStack.SubscribeToStackChanges(OnStackChanged);
        MVGameControllerDesktop.RegisterEditModeController(this);
        if (MVGameControllerBase.Game.LocalPlayer.IsReady)
        {
            SetUIReady();
        }
        else
        {
            MVGameControllerBase.OnFirstFrameUpdateActorReady = (Action)Delegate.Combine(MVGameControllerBase.OnFirstFrameUpdateActorReady, new Action(SetUIReady));
        }
    }

    protected void OnDestroy()
    {
        if (uiStack != null)
        {
            uiStack.UnSubscribeToStackChanges(OnStackChanged);
        }
        MVGameControllerDesktop.UnregisterEditModeController();
    }

    private void Start()
    {
        RegisterShortcuts();
    }

    private void OnStackChanged()
    {
        if (chatController != null && chatController.gameObject.activeSelf && uiStack.PeakAllowsChatOverlay())
        {
            chatController.transform.SetAsLastSibling();
        }
    }

    private void HandleFocusInputSuppress()
    {
        if (focusSuppressInput)
        {
            bool flag = Input.GetKeyUp(KeyCode.Mouse0) || Input.GetKeyDown(KeyCode.Mouse1);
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
        HandleFocusInputSuppress();
        if (stateMachine != null)
        {
            stateMachine.Update();
        }
        HandleInput();
    }

    private void HandleInput()
    {
        if (MVInputWrapper.GetBooleanControlDown(KogamaControls.PauseMenu) && uiStack.IsStackEmpty())
        {
            inEditMenu = UnityEngine.Object.Instantiate(inEditMenuPrefab, transform, worldPositionStays: false);
            inEditMenu.Initialize();
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
            {
                x.Push(inEditMenu.gameObject, UIPushOption.HideAll | UIPushOption.InvisibleBlocker | UIPushOption.AllowChatOverlay, null, UIGroupFlags.InventoryUI);
            });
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

    public void RegisterPlayModeController(DesktopPlayModeController desktopPlayModeController)
    {
        this.desktopPlayModeController = desktopPlayModeController;
        desktopPlayModeController.gameObject.SetActive(value: false);
        desktopPlayModeController.OnLeaveEditPlayMode = (UnityAction)Delegate.Combine(desktopPlayModeController.OnLeaveEditPlayMode, new UnityAction(LeaveEditPlayMode));
    }

    private bool CanEdit()
    {
        return MVGameControllerBase.Game.LocalPlayer.PlanetPermissions.Contains(PlanetPermissionType.CanEditWorld);
    }

    private bool CanEnterPlayMode()
    {
        return MVGameControllerBase.Game.LocalPlayer.PlanetPermissions.Contains(PlanetPermissionType.CanPlaytest);
    }

    public override void Initialize()
    {
        base.Initialize();
        MVGameControllerBase.MainCameraManager.IsLogicRendered = true;
        chatBubbleController = UnityEngine.Object.Instantiate(chatBubbleController, transform, worldPositionStays: false);
        chatController.Initialize();
        ChatCommandManager.UpdateChatCommandCallback(ChatCommand.HideAllUI, (Action)Delegate.Combine(ChatCommandManager.GetChatCommandCallback(ChatCommand.HideAllUI), new Action(HideUI)));
        MVInputWrapper.SetInputMap(new DesktopPlayMode());
        TogglePlayerIndicators();
        canEdit = CanEdit();
        canEnterPlayMode = CanEnterPlayMode();
        if (!canEdit)
        {
            DestroyFirstTimeEditTutorials();
        }
        else
        {
            InitializeEditSystems();
        }
        if (canEnterPlayMode)
        {
            InitializePlayModeSystems();
        }
    }

    private void InitializeEditSystems()
    {
        EditModeStateMachine = new EditorStateMachine(gameObject, contextMenuController, gizmoController);
        EditModeStateMachine.CubeModelingStateMachine.CurrentMaterialId = 21;
        EditModeStateMachine.Event = EditorEvent.ESTerrainEdit;
        stateMachine = EditModeStateMachine;
        drawPlaneController.Initialize();
        DrawPlane.Initialize(drawPlaneController);
        editorWorldObjectCreation.Initialize(EditModeStateMachine);
        materialsController.Initialize(EditModeStateMachine.CubeModelingStateMachine);
        uiStack.Push(materialsController.SetActive().gameObject, UIPushOption.None, null, UIGroupFlags.MainUI);
        contextMenuController.Initialize(EditModeStateMachine);
        gizmoController.Initialize(EditModeStateMachine);
        clientShopController.Initialize(repositoryController);
        playerInventoryController.Initialize();
        goldPurchasedTracker.Initialize();
        notificationsManager = UnityEngine.Object.Instantiate(notificationsManager, stackBottom.transform, worldPositionStays: false);
        firstTimeSetupTerrainEditTutorial.Initialize(EditModeStateMachine.CubeModelingStateMachine, materialsController);
        setupCubeModelTutorialUI.Initialize(EditModeStateMachine.CubeModelingStateMachine);
    }

    private void InitializePlayModeSystems()
    {
        if (!canEdit)
        {
            playModeOnlyStateMachine = new PlayModeOnlyStateMachine(gameObject);
            playModeOnlyStateMachine.Event = PlayModeOnlyEvent.PMOObserve;
            stateMachine = playModeOnlyStateMachine;
        }
        desktopPlayModeController.Initialize();
        MVGameControllerBase.WOCM.RootGroup.PlayModeInitialize();
        Transform parent = ((!canEdit) ? stackBottom.transform : materialsController.CubeModelingControllerTransform);
        UnityEngine.Object.Instantiate(playModeButton, parent);
    }

    private void DestroyFirstTimeEditTutorials()
    {
        FirstTimeActivatablePopup[] components = stackBottom.GetComponents<FirstTimeActivatablePopup>();
        for (int i = 0; i < components.Length; i++)
        {
            UnityEngine.Object.Destroy(components[i]);
        }
        UnityEngine.Object.Destroy(stackBottom.GetComponent<FirstTimeSetupTerrainEditTutorial>());
        UnityEngine.Object.Destroy(stackBottom.GetComponent<FirstTimeActivatableMessagePopup>());
    }

    private void HideUI()
    {
        gameObject.SetActive(value: false);
    }

    public void DisableEditMode()
    {
        isInPlayInEditMode = true;
        desktopPlayModeController.gameObject.SetActive(value: true);
        gameObject.SetActive(value: false);
        if (editModeChange != null)
        {
            editModeChange(new EditModeChangeArgs(state: true));
        }
        enterBuildModeOnceGuard = false;
    }

    public void EnterPlayMode()
    {
        if (canEnterPlayMode && !enterPlayModeOnceGuard)
        {
            ClearStateStack();
            if (contextMenuController.CurrentContextMenu != null)
            {
                contextMenuController.CurrentContextMenu.Pop();
            }
            if (!canEdit)
            {
                SetState(PlayModeOnlyEvent.PMOWaitForPlayModeAvatar);
            }
            else
            {
                SetState(EditorEvent.ESWaitForPlayModeAvatar);
            }
            storedRenderLogicState = MVGameControllerBase.MainCameraManager.IsLogicRendered;
            MVGameControllerBase.MainCameraManager.IsLogicRendered = false;
            enterPlayModeOnceGuard = true;
        }
    }

    private void LeaveEditPlayMode()
    {
        if (!enterBuildModeOnceGuard)
        {
            desktopPlayModeController.gameObject.SetActive(value: false);
            gameObject.SetActive(value: true);
            if (canEdit)
            {
                SetState(EditorEvent.ESWaitForBuildModeAvatar);
            }
            else
            {
                SetState(PlayModeOnlyEvent.PMOWaitForBuildModeAvatar);
            }
            enterBuildModeOnceGuard = true;
        }
    }

    public void EnterBuildMode()
    {
        isInPlayInEditMode = false;
        MVGameControllerBase.LeavingEditPlayMode = false;
        StartCoroutine(HandleCursorVisible());
        MVGameControllerBase.MainCameraManager.IsLogicRendered = storedRenderLogicState;
        if (editModeChange != null)
        {
            editModeChange(new EditModeChangeArgs(state: false));
        }
        enterPlayModeOnceGuard = false;
    }

    public IState GetCurrentState()
    {
        return stateMachine.CurState;
    }

    public void SetState(EditorEvent editorEvent)
    {
        stateMachine.Event = editorEvent;
    }

    public void SetState(PlayModeOnlyEvent playModeOnlyEvent)
    {
        stateMachine.Event = playModeOnlyEvent;
    }

    public void ClearStateStack()
    {
        stateMachine.ClearStateStack();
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
        chatController.gameObject.SetActive(value: true);
        chatController.transform.SetAsLastSibling();
        MVGameControllerBase.OnFirstFrameUpdateActorReady = (Action)Delegate.Remove(MVGameControllerBase.OnFirstFrameUpdateActorReady, new Action(SetUIReady));
    }
}
