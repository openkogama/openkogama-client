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

    private void Awake() { }
    protected void OnDestroy() { }
    private void Start() { }
    private void HandleFocusInputSupress() { }
    private void Update() { }
    private void OnApplicationFocus(bool focus) { }
    public void RegisterPlayModeController(TouchPlayModeController mobilePlayModeController) { }
    public override void Initialize() { }
    private void HideUI() { }
    public void DisableEditMode() { }
    public void EnterPlayMode() { }
    private void LeaveEditPlayMode() { }
    public void EnterBuildMode() { }
    public IState GetCurrentState() { return default; }
    public void SetState(EditorEvent editorEvent) { }
    public void ClearStateStack() { }
    private IEnumerator HandleCursorVisible() { return default; }

    public bool IsGridSnap()
    {
        return gridSnap;
    }

    public void Set(bool snap)
    {
        gridSnap = snap;
    }

    private void RegisterShortcuts() { }

    public void Respawn()
    {
        MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.KillSelf();
    }

    public void MoveToSelectedObject() { }
    public void DeleteWoid(int woid) { }
    public void SetUIReady() { }
}
