using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class LobbyStateController : LobbyFlowMenu
{
    [SerializeField]
    private GameObject touristRegisterButton;
    [SerializeField]
    private GameObject accessoryShop;
    [SerializeField]
    private LobbyStateButton lobbyStatePlayButton;
    [SerializeField]
    private LobbyStateButton playButton;
    [SerializeField]
    private GameObject goldIconOnPlayButton;
    [SerializeField]
    private GamePassesUI gamePassesUIPrefab;
    [SerializeField]
    private GameObject startGoldRewardPopupPrefab;
    [SerializeField]
    private BoostMenuController boosterMenu;
    [SerializeField]
    private EmbeddedPlayerConfig embeddedPlayerConfig;
    private GamePassesUI gamePassesUI;

    protected override LobbyFlowMenuType MenuType { get => default; }

    public LobbyStateController() { }

    public override void Start() { }
    private void InitializeLobbyMenuButtons(bool isTourist) { }
    private void InitializeGamePassesUI() { }
    private void InitializeGoldReward(bool isTourist) { }
    public void SetShouldPopOnExit(bool shouldPop) { }
    public void ShowBoostMenu() { }
    public void CreateStartGoldRewardPopup() { }
    private void OnEnable() { }
}
