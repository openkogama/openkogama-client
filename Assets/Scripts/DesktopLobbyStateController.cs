using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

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

    protected override LobbyFlowMenuType MenuType { get => default; }

    public DesktopLobbyStateController() { }

    public override void Start() { }
    private void InitializeLobbyMenuButtons(bool isTourist) { }
    private void SetCamMaskMode() { }
    private void InitializeGamePassesUI() { }
    private void InitializeGoldReward(bool isTourist) { }
    private void Update() { }
    public void SetShouldPopOnExit(bool shouldPop) { }
    public void ShowBoostMenu() { }
    public void CreateStartGoldRewardPopup() { }
    private void OnEnable() { }
    private void OnDisable() { }
}
