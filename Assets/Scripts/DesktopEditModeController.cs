using System;
using System.Collections;
using System.Collections.Generic;
using UGUI.Desktop.Scripts.EditMode.Inventories;
using UnityEngine;
using UnityEngine.EventSystems;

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
    private bool enterBuildModeOnceGuard;
    private bool isInPlayInEditMode;
    private bool gridSnap;
    private bool canEdit;
    private bool canEnterPlayMode;
    private bool storedRenderLogicState;
    private bool focusSuppressInput;
    private Action<EditModeChangeArgs> editModeChange;
    private DesktopPlayModeController desktopPlayModeController;
    private PlayModeOnlyStateMachine playModeOnlyStateMachine;
    private InEditMenu inEditMenu;
    private FSMEntity stateMachine;

    public EditorStateMachine EditModeStateMachine { get; private set; }
    public bool IsInPlayInEditMode { get => default; }
    public PlayerShopInventoryRepository PlayerShopInventoryRepository { get; set; }
    public Action<EditModeChangeArgs> EditModeChange { get => default; set { } }

    public DesktopEditModeController() { }

    private void Awake() { }
    protected void OnDestroy() { }
    private void Start() { }
    private void OnStackChanged() { }
    private void HandleFocusInputSuppress() { }
    private void Update() { }
    private void HandleInput() { }
    private void OnApplicationFocus(bool focus) { }
    public void RegisterPlayModeController(DesktopPlayModeController desktopPlayModeController) { }
    private bool CanEdit() { return default; }
    private bool CanEnterPlayMode() { return default; }
    public override void Initialize() { }
    private void InitializeEditSystems() { }
    private void InitializePlayModeSystems() { }
    private void DestroyFirstTimeEditTutorials() { }
    private void HideUI() { }
    public void DisableEditMode() { }
    public void EnterPlayMode() { }
    private void LeaveEditPlayMode() { }
    public void EnterBuildMode() { }
    public IState GetCurrentState() { return default; }
    public void SetState(EditorEvent editorEvent) { }
    public void SetState(PlayModeOnlyEvent playModeOnlyEvent) { }
    public void ClearStateStack() { }
    private IEnumerator HandleCursorVisible() { return default; }
    public bool IsGridSnap() { return default; }
    public void Set(bool snap) { }
    private void RegisterShortcuts() { }
    public void Respawn() { }
    public void MoveToSelectedObject() { }
    public void DeleteWoid(int woid) { }
    public void SetUIReady() { }
}
