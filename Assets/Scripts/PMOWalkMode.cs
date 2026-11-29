using System;
using UnityEngine.EventSystems;

internal class PMOWalkMode : PMOStateBase
{
    private enum EnterPlayFromObserveState
    {
        EnterObserveMode = 0,
        SelectTeamOrSpawnRole = 1,
        WaitForRoundToStart = 2
    }

    public PMOWalkMode() { }

    public override void Enter(PlayModeOnlyStateMachine psm) { }
    public override void Execute(PlayModeOnlyStateMachine psm) { }
    public override void Exit(PlayModeOnlyStateMachine psm) { }
    private void HandleEnterPlayInObserveMode() { }
    private EnterPlayFromObserveState CalculateEnterPlayFromObserveState() { return default; }
    private bool ShouldSelectTeamOrSpawnRole(bool isSpawnRoleValid, bool isTeamValid) { return default; }
    private void HandleEnterState(EnterPlayFromObserveState enterState) { }
    private void HandleEnterPlayMode() { }
    private void HandleSelectTeamOrSpawnRole() { }
    private void HanldeWaitForRoundToStart() { }
    private void TryLockCursor() { }
    private void SetToHiddenMode() { }
    private bool WasPlayingAsDefaultAvatar() { return default; }
    private void OnNewSpawnRoleSelected(int newSpawnRoleId) { }
}
