using MV.Common;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TouchPlayModeController : ModeControllerBase, IPlayModeUI, IActivateUIElement, ILeaveEditPlayModeHandler, ICanvasController, IAccessoryPopupHandler
{
    private PlayModeControlsBase playModeControlsBase;
    private bool rewardReady;
    [SerializeField]
    private UIStack uiStack;
    [SerializeField]
    private GameObject eventSystem;
    [SerializeField]
    private TeamMenu teamMenu;
    [SerializeField]
    private PlayMode3DController playMode3DControllerPrefab;
    [SerializeField]
    private RectTransform lobbyState;
    [SerializeField]
    private AndroidInGameMenu inGameMenu;
    [SerializeField]
    private GameObject stackBottom;
    [SerializeField]
    private AndroidChatController chatController;
    [SerializeField]
    private AccessoryShopController accessoryShopController;
    [SerializeField]
    private GameObject notificationManager;
    [SerializeField]
    protected Canvas canvas;
    [SerializeField]
    protected Sprite spinIcon;
    [SerializeField]
    protected DeathPromotionController deathPromotionController;
    [SerializeField]
    private ChatBubbleController chatBubbleController;
    [SerializeField]
    private TimeAttackFlagDebriefing timeAttackFlagDebriefing;
    [SerializeField]
    private CanvasScaler canvasScaler;
    [SerializeField]
    private BoostMenuController boosterMenu;
    public UnityAction OnLeaveEditPlayMode;

    public TouchPlayModeController() { }

    protected void Awake()
    {
        ResolutionManager.Init(canvasScaler);
        uiStack.Push(stackBottom, UIPushOption.None, null, UIGroupFlags.StackBottom);
        if (MVGameControllerBase.Game.LocalPlayer.IsReady)
        {
            SetUIReady();
        }
        else
        {
            MVGameControllerBase.OnFirstFrameUpdateActorReady = (Action)Delegate.Combine(MVGameControllerBase.OnFirstFrameUpdateActorReady, new Action(SetUIReady));
        }
        CreateCanvasGUITemp();
    }

    protected void OnDestroy()
    {
        MVGameControllerBase.UnregisterPlayModeController();
    }

    public override void Initialize()
    {
        base.Initialize();
        chatBubbleController = UnityEngine.Object.Instantiate(chatBubbleController, transform, worldPositionStays: false);
        lobbyState = UnityEngine.Object.Instantiate(lobbyState, stackBottom.transform, worldPositionStays: false);
        inGameMenu = UnityEngine.Object.Instantiate(inGameMenu, stackBottom.transform, worldPositionStays: false);
        inGameMenu.Initialize();
        inGameMenu.gameObject.SetActive(value: false);
        timeAttackFlagDebriefing = UnityEngine.Object.Instantiate(timeAttackFlagDebriefing, stackBottom.transform, worldPositionStays: false);
        FlagDebriefingControl flagDebriefingControl = MVGameControllerBase.FlagDebriefingControl;
        flagDebriefingControl.OnFlagDebriefing = (Action<int>)Delegate.Combine(flagDebriefingControl.OnFlagDebriefing, new Action<int>(OnShowTimeAttackFlagDebriefing));
        FlagDebriefingControl flagDebriefingControl2 = MVGameControllerBase.FlagDebriefingControl;
        flagDebriefingControl2.OnFlagCountDown = (Action)Delegate.Combine(flagDebriefingControl2.OnFlagCountDown, new Action(OnShowTimeAttackFlagCountDown));
        FlagDebriefingControl flagDebriefingControl3 = MVGameControllerBase.FlagDebriefingControl;
        flagDebriefingControl3.OnFlagCountDownEnd = (Action)Delegate.Combine(flagDebriefingControl3.OnFlagCountDownEnd, new Action(OnHideTimeAttackFlagCountDown));
        MVInputWrapper.SetInputMap(new TouchInputMap());
        playModeControlsBase.transform.SetAsFirstSibling();
        chatController.Initialize();
        deathPromotionController.Initialize();
        if (MVGameControllerBase.GameMode == MVGameMode.Play || MVGameControllerBase.GameMode == MVGameMode.SpacePlay)
        {
            IsInLobby = true;
            IsInPauseMenu = true;
        }
        IsPausedStateChange = (Action<bool>)Delegate.Combine(IsPausedStateChange, new Action<bool>(chatController.OnIsPausedStateChange));
        IsPausedStateChange = (Action<bool>)Delegate.Combine(IsPausedStateChange, new Action<bool>(OnIsPausedStateChange));
        ChatCommandManager.UpdateChatCommandCallback(ChatCommand.HideAllUI, (Action)Delegate.Combine(ChatCommandManager.GetChatCommandCallback(ChatCommand.HideAllUI), new Action(HideUI)));
    }

    private void HideUI()
    {
        gameObject.SetActive(value: false);
    }

    private void CreateCanvasGUITemp()
    {
        chatController = UnityEngine.Object.Instantiate(chatController, stackBottom.transform, worldPositionStays: false);
        playModeControlsBase = UnityEngine.Object.Instantiate(playMode3DControllerPrefab, stackBottom.transform, worldPositionStays: false);
        playModeControlsBase.gameObject.SetActive(value: false);
        UnityEngine.Object.Instantiate(notificationManager, stackBottom.transform, worldPositionStays: false);
    }

    private void OnIsPausedStateChange(bool isPaused)
    {
        if (!timeAttackFlagDebriefing.gameObject.activeSelf)
        {
            if (isPaused)
            {
                ActivatePauseMenuState();
            }
            else
            {
                DeActivatePauseMenuState();
            }
        }
    }

    private void ActivatePauseMenuState()
    {
        lobbyState.gameObject.SetActive(value: false);
        inGameMenu.gameObject.SetActive(value: true);
        playModeControlsBase.gameObject.SetActive(value: false);
    }

    private void DeActivatePauseMenuState()
    {
        lobbyState.gameObject.SetActive(value: false);
        inGameMenu.gameObject.SetActive(value: false);
        playModeControlsBase.gameObject.SetActive(value: true);
    }

    private void OnShowTimeAttackFlagDebriefing(int captureTime)
    {
        timeAttackFlagDebriefing.gameObject.SetActive(value: true);
        timeAttackFlagDebriefing.Initialize(captureTime);
        lobbyState.gameObject.SetActive(value: false);
    }

    private void OnShowTimeAttackFlagCountDown()
    {
        timeAttackFlagDebriefing.InitializeCountDown();
        timeAttackFlagDebriefing.gameObject.SetActive(value: true);
        lobbyState.gameObject.SetActive(value: false);
    }

    private void OnHideTimeAttackFlagCountDown()
    {
        timeAttackFlagDebriefing.gameObject.SetActive(value: false);
    }

    public override void ShowEUseIcon(ShowUseOption option, int woId = 0)
    {
        playModeControlsBase.ShowEUseIcon(option);
    }

    public override void HideEUseIcon()
    {
        playModeControlsBase.HideEUseIcon();
    }

    public override IGUICrossHair GetCrossHair()
    {
        return playModeControlsBase.GetCrossHair();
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

    private void LeavePlayMode()
    {
        timeAttackFlagDebriefing.OnLeavePlayMode();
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
        MVGameControllerBase.OnFirstFrameUpdateActorReady = (Action)Delegate.Remove(MVGameControllerBase.OnFirstFrameUpdateActorReady, new Action(SetUIReady));
    }

    public void OpenInventoryAtItem(UIPushOption pushOption, AccessoryDataClient displayShopItems)
    {
        accessoryShopController.OpenInventoryAtItem(pushOption, displayShopItems);
    }
}
