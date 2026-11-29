using System;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TeamMenu : LobbyFlowMenu
{
    [SerializeField]
    private VerticalLayoutGroup teamLayoutGroup;
    [SerializeField]
    private TeamSelectButton teamPrefab;
    [SerializeField]
    private GameObject backButton;

    protected override LobbyFlowMenuType MenuType { get => default; }

    public TeamMenu() { }

    public override void Start() { }
    public void UpdateBackButtonVisibility() { }
    private void Update() { }
    private void OnTeamSelected(MVTeam selectedTeam) { }
    protected override bool CanShowSpawnRoleSelect() { return default; }
    private bool CanSpawnAsSelectedClass() { return default; }
    protected override void StartPlaying() { }
}
