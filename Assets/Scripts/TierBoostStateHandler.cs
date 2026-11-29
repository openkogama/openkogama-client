using System;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;

public class TierBoostStateHandler : MonoBehaviour
{
    [SerializeField]
    private TeamMenu teamMenuPrefab;
    [SerializeField]
    private SpawnRoleMenu spawnRoleSelectionMenuPrefab;
    private Action<bool> onFinished;

    public TierBoostStateHandler() { }

    public void StopPreviewTier(Action<bool> onFinishPreviewTier) { }
    private void OnPlayerPlanetDataUpdated() { }
    private void ExitContinuePopup() { }
    private void ShowSpawnRoleSelectionMenu() { }
    private void ShowTeamSelectionMenu() { }
    private bool IsInTempClass() { return default; }
    public bool IsInTempTier() { return default; }
    private bool CanSpawnInTeam(MVTeam team) { return default; }
}
