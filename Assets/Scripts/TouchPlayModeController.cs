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

    protected void Awake() { }

    protected void OnDestroy()
    {
        MVGameControllerBase.UnregisterPlayModeController();
    }

    public override void Initialize() { }
    private void HideUI() { }
    private void CreateCanvasGUITemp() { }
    private void OnIsPausedStateChange(bool isPaused) { }
    private void ActivatePauseMenuState() { }
    private void DeActivatePauseMenuState() { }
    private void OnShowTimeAttackFlagDebriefing(int captureTime) { }
    private void OnShowTimeAttackFlagCountDown() { }
    private void OnHideTimeAttackFlagCountDown() { }
    public override void ShowEUseIcon(ShowUseOption option, int woId = 0) { }
    public override void HideEUseIcon() { }
    public override IGUICrossHair GetCrossHair() { return default; }
    public void Activate(ActivateUIElement element) { }
    private void LeavePlayMode() { }
    public void LeaveEditPlayMode() { }
    public void SetPixelPerfect(bool pixelPerfect) { }
    public void SetUIReady() { }

    public void OpenInventoryAtItem(UIPushOption pushOption, AccessoryDataClient displayShopItems)
    {
        accessoryShopController.OpenInventoryAtItem(pushOption, displayShopItems);
    }
}
