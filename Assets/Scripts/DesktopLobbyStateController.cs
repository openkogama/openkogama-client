using System;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public class DesktopLobbyStateController : LobbyFlowMenu
{
    [SerializeField]
    private GameObject respawnButton;
    [SerializeField]
    private GameObject avatarAccessoriesButton;
    [SerializeField]
    private GameObject touristRegisterButton;
    [SerializeField]
    private LobbyStateButton playButton;
    [SerializeField]
    private GameObject goldIconOnPlayButton;
    [SerializeField]
    private AdOfferGold adOfferGold;
    [SerializeField]
    private LobbyStateButton lobbyStatePlayButton;
    [SerializeField]
    private GamePassesUI gamePassesUIPrefab;
    [SerializeField]
    private GameObject startGoldRewardPopupPrefab;
    [SerializeField]
    private BoostMenuController boosterMenu;
    [SerializeField]
    private EmbeddedPlayerConfig embeddedPlayerConfig;
    [SerializeField]
    private GameObject adminObserveButton;
    [SerializeField]
    private Image lobbyStateBlockingOverlay;
    private GamePassesUI gamePassesUI;

    protected override LobbyFlowMenuType MenuType => LobbyFlowMenuType.LobbyState;

    public DesktopLobbyStateController() { }

    public override void Start()
    {
        base.Start();
        bool isTouristSession = MVGameControllerBase.IsTouristSession;
        InitializeLobbyMenuButtons(isTouristSession);
        SetCamMaskMode();
        InitializeGamePassesUI();
        InitializeGoldReward(isTouristSession);
    }

    private void InitializeLobbyMenuButtons(bool isTourist)
    {
        EmbeddedSiteConfigData currentSiteData = embeddedPlayerConfig.GetCurrentSiteData();
        bool flag = isTourist && MVClientSettings.ShowTouristPromotion;
        bool flag2 = currentSiteData.allowsModals || currentSiteData.allowsOpenInNewTab || currentSiteData.allowsRedirectToWebpage;
        touristRegisterButton.SetActive(flag && flag2);
        avatarAccessoriesButton.SetActive(!currentSiteData.hideGoldShop && (!isTourist || (isTourist && flag2)));
        adminObserveButton.SetActive(MVGameControllerBase.LocalPlayer.IsAdmin);
    }

    private void SetCamMaskMode()
    {
        if (MVGameControllerBase.GameMode != MVGameMode.Edit)
        {
            MVGameControllerBase.MainCameraManager.CamMaskMode = MaskMode.AvatarLobbyFocus;
        }
        else if (MVGameControllerBase.GameMode == MVGameMode.Edit)
        {
            MVGameControllerBase.MainCameraManager.CamMaskMode = MaskMode.Default;
        }
    }

    private void InitializeGamePassesUI()
    {
        if (GamePassesManager.GamePassesActive)
        {
            gamePassesUI = Object.Instantiate(gamePassesUIPrefab, transform, worldPositionStays: false);
            gamePassesUI.Initialize();
            gamePassesUI.TryShowWelcomeReward();
            if (!GamePassProgressionController.IsProgressionEnabled || MVGameControllerBase.GameSessionData.gameMode == MVGameMode.Edit || MVGameControllerBase.GameSessionData.gameMode == MVGameMode.SpaceEdit)
            {
                gamePassesUI.gameObject.SetActive(value: false);
            }
        }
    }

    private void InitializeGoldReward(bool isTourist)
    {
        bool num = MVGameControllerBase.GoldRewardManager.CanGetGoldReward();
        bool isCountingDownGoldReward = MVGameControllerBase.GoldRewardManager.IsCountingDownGoldReward;
        if (num && !isTourist && !isCountingDownGoldReward)
        {
            MVGameControllerBase.GoldRewardManager.StartGoldRewardCountdownWhenReady();
            goldIconOnPlayButton.SetActive(value: true);
        }
        else
        {
            goldIconOnPlayButton.SetActive(value: false);
        }
    }

    private void Update()
    {
        if (MVGameControllerDesktop.LockCursorManager.CursorLock)
        {
            lobbyStateBlockingOverlay.raycastTarget = true;
        }
        else
        {
            lobbyStateBlockingOverlay.raycastTarget = false;
        }
        if (!MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleModeTypeWrapper.IsInMode(SpawnRoleModeType.Playing) && respawnButton.gameObject.activeSelf)
        {
            respawnButton.gameObject.SetActive(value: false);
        }
        else if (MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleModeTypeWrapper.IsInMode(SpawnRoleModeType.Playing) && !respawnButton.gameObject.activeSelf)
        {
            respawnButton.gameObject.SetActive(value: true);
        }
        MVInputWrapper.SuppressInGameInput();
    }

    public void SetShouldPopOnExit(bool shouldPop)
    {
        lobbyStatePlayButton.ShouldPop = shouldPop;
    }

    public void ShowBoostMenu()
    {
        BoostMenuController boostMenu = Object.Instantiate(boosterMenu);
        boostMenu.Initialize();
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(boostMenu.gameObject, UIPushOption.InvisibleBlocker, null, UIGroupFlags.InventoryUI);
        });
        playButton.CancelEnterPlay();
    }

    public void CreateStartGoldRewardPopup()
    {
        GameObject startGoldRewardPopup = Object.Instantiate(startGoldRewardPopupPrefab);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(startGoldRewardPopup.gameObject, UIPushOption.InvisibleBlocker, null, UIGroupFlags.InventoryUI);
        });
    }

    private void OnEnable()
    {
        if (gamePassesUI != null)
        {
            gamePassesUI.gameObject.SetActive(GamePassProgressionController.IsProgressionEnabled && GamePassesManager.GamePassesActive);
        }
        SetCamMaskMode();
    }

    private void OnDisable()
    {
        if (MVGameControllerBase.MainCameraManager.CamMaskMode == MaskMode.AvatarLobbyFocus)
        {
            MVGameControllerBase.MainCameraManager.CamMaskMode = MaskMode.Default;
        }
    }
}
