using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class LobbyFlowMenu : MonoBehaviour
{
    [SerializeField]
    protected MaskMode cameraMaskMode;
    [SerializeField]
    protected ProfileSettingsMenu profileSettingsMenuPrefab;
    [SerializeField]
    protected TeamMenu teamMenuPrefab;
    [SerializeField]
    protected WinningConditionBriefing winningConditionBriefingMenuPrefab;
    [SerializeField]
    protected SpawnRoleMenu spawnRoleMenuPrefab;
    private bool haveSetSelectedTeam;
    protected MVTeam selectedTeam;
    private List<LobbyFlowMenuType> menuOrder;

    protected abstract LobbyFlowMenuType MenuType { get; }
    protected MVTeam SelectedTeam { set { } }

    protected enum LobbyFlowMenuType
    {
        LobbyState = 0,
        Briefing = 1,
        Settings = 2,
        TeamSelect = 3,
        SpawnRoleSelect = 4,
        None = 5
    }

    protected LobbyFlowMenu() { }

    public virtual void Start() { }
    protected virtual void OnDestroy() { }
    protected void UpdateAvailableMenues() { }
    protected virtual bool CanShowTeamSelect() { return default; }
    protected virtual bool CanShowBreifing() { return default; }
    protected virtual bool CanShowSpawnRoleSelect() { return default; }
    public void GoToNextMenu() { }
    public virtual void GoToPreviousMenu() { }
    protected bool CanGoToNextMenu() { return default; }
    protected LobbyFlowMenuType GetNextMenuType() { return default; }
    protected LobbyFlowMenuType GetPreviousMenuType() { return default; }
    protected void GoToMenu(LobbyFlowMenuType newMenuType) { }
    protected virtual void StartPlaying() { }
}
