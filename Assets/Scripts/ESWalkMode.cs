using System;
using UnityEngine.EventSystems;

internal class ESWalkMode : ESStateBase
{
    private enum EnterPlayFromEditState
    {
        EnterPlayMode = 0,
        SelectTeamOrSpawnRole = 1,
        WaitForRoundToStart = 2
    }

    public ESWalkMode() { }

    public override void Enter(EditorStateMachine esm) { }
    public override void Execute(EditorStateMachine e) { }
    public override void Exit(EditorStateMachine esm) { }
    private void HandleEnterPlayInEditMode() { }
    private EnterPlayFromEditState CalculateEnterPlayFromEditState() { return default; }
    private bool ShouldSelectTeamOrSpawnRole(bool isSpawnRoleValid, bool isTeamValid) { return default; }
    private void HandleEnterState(EnterPlayFromEditState enterState) { }
    private void HandleEnterPlayMode() { }
    private void HandleSelectTeamOrSpawnRole() { }
    private void HanldeWaitForRoundToStart() { }
    private void TryLockCursor() { }
    private void SetToHiddenMode() { }
    private bool WasPlayingAsDefaultAvatar() { return default; }
    private void OnNewSpawnRoleSelected(int newSpawnRoleId) { }
}
