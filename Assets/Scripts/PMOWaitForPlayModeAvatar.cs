using System;
using MV.WorldObject;

public class PMOWaitForPlayModeAvatar : PMOStateBase
{
    private bool defaultPlayModeSpawnRoleReady;
    private MVTeam selectedTeam = MVTeam.None;

    private enum EnterPlayFromObserveSpawnState
    {
        DefaultSpawnAsSpawnRole = 0,
        SpawnAsDefaultAvatar = 1,
        SpawnAsSelectedSpawnRole = 2
    }

    public PMOWaitForPlayModeAvatar() { }

    public override void Enter(PlayModeOnlyStateMachine psm) { }
    private void SpawnRolesManagerOnOnSpawnRoleActivated(int spawnRoleId) { }

    public override void Execute(PlayModeOnlyStateMachine psm)
    {
        if (defaultPlayModeSpawnRoleReady)
        {
            psm.Event = PlayModeOnlyEvent.PMOWalkMode;
        }
    }

    public override void Exit(PlayModeOnlyStateMachine psm) { }
    private EnterPlayFromObserveSpawnState CalculateEnterPlayFromObserveState() { return default; }
    private bool IsTeamWithoutSpawnRole(bool teamsPresent, bool isTeamValid) { return default; }

    private bool IsSelectedSpawnRoleDeleted(bool isSpawnRoleValid, int selectedSpawnRoleCreatorId)
    {
        return !isSpawnRoleValid && selectedSpawnRoleCreatorId >= 0;
    }

    private bool ShouldEnterAsDefaultSpawnRole(bool isSpawnRoleValid, bool teamsPresent, int numberOfSpawnPoints)
    {
        return !isSpawnRoleValid && !teamsPresent && numberOfSpawnPoints == 1;
    }

    private bool ShouldEnterAsSelectedSpawnRole(bool isSpawnRoleValid, bool spawnRolesPresent)
    {
        return isSpawnRoleValid && spawnRolesPresent;
    }

    private void HandleEnterPlayModeFromObserveSpawn(EnterPlayFromObserveSpawnState enterSpawnState) { }
    private void HandleDefaultSpawnAsSpawnRole() { }
    private void HandleSpawnAsDefaultPlayModeSpawnRole() { }
    private void HanldeSpawnAsSelectedSpawnRole() { }
    private void SpawnAsSelectedSpawnRole(int spawnRoleId) { }
    private void SpawnAsDefaultPlayModeSpawnRole() { }
    private bool CanSpawnAsSelectedSpawnRole(int spawnRoleId) { return default; }
}
