using System;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class DesktopPlayModeController : ModeControllerBase, IPlayModeUI, IActivateUIElement, ILeaveEditPlayModeHandler, ICanvasController, IAccessoryPopupHandler
{
    [SerializeField]
    private UIStack uiStack;
    [SerializeField]
    private TeamMenu teamMenu;
    [SerializeField]
    private DesktopInGameGUIController inGameController;
    [SerializeField]
    private RectTransform lobbyState;
    [SerializeField]
    private InGameMenu inGameMenuPrefab;
    [SerializeField]
    private RectTransform playerListButton;
    [SerializeField]
    private RectTransform adminGameMgmtButton;
    [SerializeField]
    private RectTransform notificationsManager;
    [SerializeField]
    private GameObject stackBottom;
    [SerializeField]
    private ChatControllerUGUI chatController;
    [SerializeField]
    private AccessoryShopController accessoryShopController;
    [SerializeField]
    private Canvas canvas;
    [SerializeField]
    private DeathPromotionController deathPromotionController;
    [SerializeField]
    private GameObject fullscreenPlayModeStateTransform;
    [SerializeField]
    private InGameMenuStatePlayModeController lobbyStatePlayModeController;
    [SerializeField]
    private ChatBubbleController chatBubbleController;
    [SerializeField]
    private TimeAttackFlagDebriefing timeAttackFlagDebriefing;
    [SerializeField]
    private GoldPurchasedTracker goldPurchasedTracker;
    [SerializeField]
    private BoostMenuController boosterMenu;
    private ILockCursorManager lockCursorManager;
    public UnityAction OnLeaveEditPlayMode;
    private RectTransform lobbyStateRect;
    private InGameMenu inGameMenu;
    private GameObject playModeState;

    public ILockCursorManager LockCursorManager => lockCursorManager;
    public bool IsPlaying => playModeState.activeInHierarchy && !IsInLobby && !IsInPauseMenu;
    public GameObject InGameUIRoot => inGameController.gameObject;

    public DesktopPlayModeController() { }

    private void Awake()
    {
        uiStack.Push(stackBottom, UIPushOption.None, null, UIGroupFlags.StackBottom);
        CreateGUI();
        uiStack.SubscribeToStackChanges(OnStackChanged);
#if UNITY_WEBGL && !UNITY_EDITOR
        lockCursorManager = gameObject.AddComponent<LockCursorManager3DMode_WebGL>();
#else
        lockCursorManager = gameObject.AddComponent<LockCursorManager3DMode>();
#endif
        MVGameControllerDesktop.RegisterPlayModeController(this);
        if (MVGameControllerBase.Game.LocalPlayer.IsReady)
        {
            SetUIReady();
        }
        else
        {
            MVGameControllerBase.OnFirstFrameUpdateActorReady = (Action)Delegate.Combine(MVGameControllerBase.OnFirstFrameUpdateActorReady, new Action(SetUIReady));
        }
    }

    private void Start()
    {
        RegisterHotkeys();
    }

    private void Update()
    {
        HandleFpsShortcut();
        HandleInput();
    }

    protected void OnDestroy()
    {
        if (uiStack != null)
        {
            uiStack.UnSubscribeToStackChanges(OnStackChanged);
        }
        MVGameControllerDesktop.UnregisterPlayModeController();
    }

    private void OnStackChanged()
    {
        if (chatController != null && chatController.gameObject.activeSelf && uiStack.PeakAllowsChatOverlay())
        {
            chatController.transform.SetAsLastSibling();
        }
    }

    private void HandleInput()
    {
        if (MVInputWrapper.GetBooleanControlDown(KogamaControls.PauseMenu))
        {
            lockCursorManager.CursorLock = false;
        }
        if (MVInputWrapper.GetBooleanControlDown(KogamaControls.Deprecated_ToggleHD) && uiStack.IsStackEmpty())
        {
            NotificationController.ToggleHDIsDeprecated();
        }
        if (MVGameControllerBase.EditModeUI != null && MVInputWrapper.GetBooleanControlDown(KogamaControls.ToggleLogicRendering))
        {
            ToggleLogicVisibility();
        }
    }

    private void RegisterHotkeys()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IShortcutKeyRegister x, BaseEventData y) =>
        {
            x.RegisterShortcutKey(KogamaControls.Respawn, KeyState.Down, Respawn);
        });
    }

    private void Respawn()
    {
        MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.KillSelf();
    }

    public override void Initialize()
    {
        base.Initialize();
        if (MVGameControllerBase.EditModeUI == null)
        {
            MVGameControllerBase.MainCameraManager.CamMaskMode = MaskMode.AvatarLobbyFocus;
        }
        chatBubbleController = UnityEngine.Object.Instantiate(chatBubbleController, transform, worldPositionStays: false);
        lobbyStateRect = UnityEngine.Object.Instantiate(lobbyState, playModeState.transform, worldPositionStays: false);
        inGameMenu = UnityEngine.Object.Instantiate(inGameMenuPrefab, playModeState.transform, worldPositionStays: false);
        inGameMenu.gameObject.SetActive(value: false);
        inGameMenu.Initialize();
        timeAttackFlagDebriefing = UnityEngine.Object.Instantiate(timeAttackFlagDebriefing, playModeState.transform, worldPositionStays: false);
        FlagDebriefingControl flagDebriefingControl = MVGameControllerBase.FlagDebriefingControl;
        flagDebriefingControl.OnFlagDebriefing = (Action<int>)Delegate.Combine(flagDebriefingControl.OnFlagDebriefing, new Action<int>(OnShowTimeAttackFlagDebriefing));
        FlagDebriefingControl flagDebriefingControl2 = MVGameControllerBase.FlagDebriefingControl;
        flagDebriefingControl2.OnFlagCountDown = (Action)Delegate.Combine(flagDebriefingControl2.OnFlagCountDown, new Action(OnShowTimeAttackFlagCountDown));
        FlagDebriefingControl flagDebriefingControl3 = MVGameControllerBase.FlagDebriefingControl;
        flagDebriefingControl3.OnFlagCountDownEnd = (Action)Delegate.Combine(flagDebriefingControl3.OnFlagCountDownEnd, new Action(OnHideTimeAttackFlagCountDown));
        MVNetworkGame game = MVGameControllerBase.Game;
        game.OnWinningConditionFulfilled = (Action<IWinningCondition>)Delegate.Combine(game.OnWinningConditionFulfilled, new Action<IWinningCondition>(OnRoundEnd));
        goldPurchasedTracker.Initialize();
        deathPromotionController.Initialize();
        MVInputWrapper.SetInputMap(new DesktopPlayMode());
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
        {
            handler.PopGroups(UIGroupFlags.InventoryUI | UIGroupFlags.InventoryUISubMenu);
        });
        if (MVGameControllerBase.GameMode == MVGameMode.Play || MVGameControllerBase.GameMode == MVGameMode.SpacePlay)
        {
            IsInLobby = true;
            IsInPauseMenu = true;
        }
        lobbyStatePlayModeController.Initialize(inGameController, lobbyStateRect, inGameMenu, chatController);
        chatController.Initialize();
        playerListButton.gameObject.SetActive(value: true);
        ActivateAdminButton(active: true);
        ChatCommandManager.UpdateChatCommandCallback(ChatCommand.HideAllUI, (Action)Delegate.Combine(ChatCommandManager.GetChatCommandCallback(ChatCommand.HideAllUI), new Action(HideUI)));
    }

    private void ActivateAdminButton(bool active)
    {
        if (adminGameMgmtButton != null)
        {
            adminGameMgmtButton.gameObject.SetActive(active && MVGameControllerBase.LocalPlayer.IsAdmin);
        }
    }

    private void HideUI()
    {
        gameObject.SetActive(value: false);
    }

    private void ToggleLogicVisibility()
    {
        MVGameControllerBase.MainCameraManager.IsLogicRendered = !MVGameControllerBase.MainCameraManager.IsLogicRendered;
    }

    private void CreateGUI()
    {
        chatController = UnityEngine.Object.Instantiate(chatController, transform, worldPositionStays: false);
        chatController.SubscribeToMessages();
        chatController.gameObject.SetActive(value: false);
        playModeState = UnityEngine.Object.Instantiate(fullscreenPlayModeStateTransform);
        uiStack.Push(playModeState, UIPushOption.None, null, UIGroupFlags.MainUI);
        inGameController = UnityEngine.Object.Instantiate(inGameController, playModeState.transform, worldPositionStays: false);
        inGameController.Initialize();
        playerListButton = UnityEngine.Object.Instantiate(playerListButton, playModeState.transform, worldPositionStays: false);
        if (adminGameMgmtButton != null)
        {
            adminGameMgmtButton = UnityEngine.Object.Instantiate(adminGameMgmtButton, playModeState.transform, worldPositionStays: false);
        }
        notificationsManager = UnityEngine.Object.Instantiate(notificationsManager, stackBottom.transform, worldPositionStays: false);
    }

    private void OnShowTimeAttackFlagDebriefing(int captureTime)
    {
        timeAttackFlagDebriefing.gameObject.SetActive(value: true);
        timeAttackFlagDebriefing.Initialize(captureTime);
        lobbyStateRect.gameObject.SetActive(value: false);
        inGameMenu.gameObject.SetActive(value: false);
        playerListButton.gameObject.SetActive(value: false);
        ActivateAdminButton(active: false);
    }

    private void OnShowTimeAttackFlagCountDown()
    {
        timeAttackFlagDebriefing.InitializeCountDown();
        timeAttackFlagDebriefing.gameObject.SetActive(value: true);
        lobbyStateRect.gameObject.SetActive(value: false);
        inGameMenu.gameObject.SetActive(value: false);
        playerListButton.gameObject.SetActive(value: false);
        ActivateAdminButton(active: false);
    }

    private void OnHideTimeAttackFlagCountDown()
    {
        timeAttackFlagDebriefing.gameObject.SetActive(value: false);
        playerListButton.gameObject.SetActive(value: true);
        ActivateAdminButton(active: true);
    }

    private void OnRoundEnd(IWinningCondition winningCondition)
    {
        if (timeAttackFlagDebriefing.isActiveAndEnabled)
        {
            timeAttackFlagDebriefing.OnRoundEnd();
            timeAttackFlagDebriefing.gameObject.SetActive(value: false);
            lobbyStateRect.gameObject.SetActive(value: true);
            inGameMenu.gameObject.SetActive(value: true);
        }
    }

    private void LeavePlayMode()
    {
        timeAttackFlagDebriefing.OnLeavePlayMode();
    }

    public override void ShowEUseIcon(ShowUseOption option, int woID = 0)
    {
        inGameController.ShowEUseIcon(option, woID);
    }

    public override void HideEUseIcon()
    {
        inGameController.HideEUseIcon();
    }

    public override IGUICrossHair GetCrossHair()
    {
        return inGameController.GetCrossHair();
    }

    public void Activate(ActivateUIElement element)
    {
        switch (element)
        {
        case ActivateUIElement.AvatarAccessoryShop:
            accessoryShopController.Activate(UIPushOption.HideAll);
            break;
        case ActivateUIElement.AvatarAccessoryShopBundles:
            accessoryShopController.Activate(UIPushOption.HideAll, AccessoryCategoryClient.Bundles);
            break;
        case ActivateUIElement.BoosterMenu:
        {
            BoostMenuController boostMenuController = UnityEngine.Object.Instantiate(boosterMenu);
            boostMenuController.Initialize();
            uiStack.Push(boostMenuController.gameObject, UIPushOption.InvisibleBlocker, null, UIGroupFlags.GameObjectUI);
            break;
        }
        }
    }

    public void LeaveEditPlayMode()
    {
        if (!CannotLeaveEditPlayMode())
        {
            MVGameControllerBase.LeavingEditPlayMode = true;
            LeavePlayMode();
            if (OnLeaveEditPlayMode != null)
            {
                OnLeaveEditPlayMode();
            }
        }
    }

    public void SetPixelPerfect(bool pixelPerfect)
    {
        canvas.pixelPerfect = pixelPerfect;
    }

    public void SetUIReady()
    {
        uiStack.SetStackReady();
        chatController.gameObject.SetActive(value: true);
        chatController.transform.SetAsLastSibling();
        MVGameControllerBase.OnFirstFrameUpdateActorReady = (Action)Delegate.Remove(MVGameControllerBase.OnFirstFrameUpdateActorReady, new Action(SetUIReady));
    }

    public void OpenInventoryAtItem(UIPushOption pushOption, AccessoryDataClient displayShopItems)
    {
        accessoryShopController.OpenInventoryAtItem(pushOption, displayShopItems);
    }
}
