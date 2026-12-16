using System;
using UnityEngine.EventSystems;

public class PMOWaitForBuildModeAvatar : PMOStateBase
{
    private bool defaultBuildModeSpawnRoleReady;

    public PMOWaitForBuildModeAvatar() { }

    public override void Enter(PlayModeOnlyStateMachine psm) { }
    private void SpawnRolesManagerOnOnSpawnRoleActivated(int spawnRoleId) { }

    public override void Execute(PlayModeOnlyStateMachine psm)
    {
        if (defaultBuildModeSpawnRoleReady)
        {
            psm.Event = PlayModeOnlyEvent.PMOObserve;
        }
    }

    public override void Exit(PlayModeOnlyStateMachine psm) { }
}
