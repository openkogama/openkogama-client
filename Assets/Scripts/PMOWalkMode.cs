using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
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

    public override void Enter(PlayModeOnlyStateMachine psm)
    {
        ExecuteEvents.ExecuteHierarchy(psm.GameObject, null, (IEditModeController x, BaseEventData y) =>
        {
            x.DisableEditMode();
        });
        MVGameControllerBase.WOCM.RootGroup.PlayModeInitialize();
        HandleEnterPlayInObserveMode();
        MVGameControllerBase.WOCM.MoveableController.ResetMoveables();
        MVTeam team = MVGameControllerBase.Game.LocalPlayer.Team;
        MVTeamManager teamManager = MVGameControllerBase.Game.TeamManager;
        if (team != MVTeam.None && !teamManager.IsTeamActive(team))
        {
            List<MVTeam> teamList = teamManager.GetTeamList();
            MVGameControllerBase.OperationRequests.SetTeam(teamList[0]);
        }
        SpawnRoleMenu.OnNewSpawnRoleSelected = (Action<int>)Delegate.Combine(SpawnRoleMenu.OnNewSpawnRoleSelected, new Action<int>(OnNewSpawnRoleSelected));
    }

    public override void Execute(PlayModeOnlyStateMachine psm)
    {
    }

    public override void Exit(PlayModeOnlyStateMachine psm)
    {
        SpawnRoleMenu.OnNewSpawnRoleSelected = (Action<int>)Delegate.Remove(SpawnRoleMenu.OnNewSpawnRoleSelected, new Action<int>(OnNewSpawnRoleSelected));
    }

    private void HandleEnterPlayInObserveMode()
    {
        EnterPlayFromObserveState enterState = CalculateEnterPlayFromObserveState();
        HandleEnterState(enterState);
    }

    private EnterPlayFromObserveState CalculateEnterPlayFromObserveState()
    {
        MVTeam selectedTeam = ((MVLocalPlayerBuilder)MVGameControllerBase.LocalPlayer).EnterPlayStateData.selectedTeam;
        int selectedSpawnRoleCreator = ((MVLocalPlayerBuilder)MVGameControllerBase.LocalPlayer).EnterPlayStateData.selectedSpawnRoleCreator;
        List<MVWorldObjectClient> worldObjectsByType = MVGameControllerBase.Game.WorldObjectClientManager.GetWorldObjectsByType(WorldObjectType.AvatarSpawnRoleCreator);
        bool flag = worldObjectsByType.Count > 0;
        bool flag2 = MVGameControllerBase.Game.TeamManager.TeamCount() > 1;
        bool isTeamValid = MVGameControllerBase.Game.TeamManager.HasTeam(selectedTeam) || !flag2;
        bool isSpawnRoleValid = MVGameControllerBase.Game.WorldObjectClientManager.GetWorldObject(selectedSpawnRoleCreator) != null || !flag;
        bool flag3 = MVGameControllerBase.Game.NetworkGameStateListener.CurrentGameState == MVGameStateType.RoundEnded;
        if (ShouldSelectTeamOrSpawnRole(isSpawnRoleValid, isTeamValid))
        {
            return EnterPlayFromObserveState.SelectTeamOrSpawnRole;
        }
        if (flag3)
        {
            return EnterPlayFromObserveState.WaitForRoundToStart;
        }
        return EnterPlayFromObserveState.EnterObserveMode;
    }

    private bool ShouldSelectTeamOrSpawnRole(bool isSpawnRoleValid, bool isTeamValid)
    {
        return (!isSpawnRoleValid && !WasPlayingAsDefaultAvatar()) || !isTeamValid;
    }

    private void HandleEnterState(EnterPlayFromObserveState enterState)
    {
        switch (enterState)
        {
        case EnterPlayFromObserveState.EnterObserveMode:
            HandleEnterPlayMode();
            break;
        case EnterPlayFromObserveState.SelectTeamOrSpawnRole:
            HandleSelectTeamOrSpawnRole();
            break;
        case EnterPlayFromObserveState.WaitForRoundToStart:
            HanldeWaitForRoundToStart();
            break;
        }
    }

    private void HandleEnterPlayMode()
    {
        TryLockCursor();
    }

    private void HandleSelectTeamOrSpawnRole()
    {
        MVGameControllerBase.GameEventManager.GameState.OnEnableLobbyState();
        MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.RemoveFromGame();
        if (!MVGameControllerBase.WebPlayAsTouch)
        {
            MVGameControllerDesktop.LockCursorManager.CursorLock = false;
        }
    }

    private void HanldeWaitForRoundToStart()
    {
        SetToHiddenMode();
    }

    private void TryLockCursor()
    {
        if (!MVGameControllerBase.WebPlayAsTouch)
        {
            MVGameControllerDesktop.LockCursorManager.CursorLock = true;
        }
    }

    private void SetToHiddenMode()
    {
        MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.RemoveFromGame();
        if (!MVGameControllerBase.WebPlayAsTouch)
        {
            MVGameControllerDesktop.LockCursorManager.CursorLock = false;
        }
    }

    private bool WasPlayingAsDefaultAvatar()
    {
        return ((MVLocalPlayerBuilder)MVGameControllerBase.LocalPlayer).EnterPlayStateData.previousSpawnRoleId == MVGameControllerBase.LocalPlayer.DefaultSpawnRoleId;
    }

    private void OnNewSpawnRoleSelected(int newSpawnRoleId)
    {
        MVLocalPlayerBuilder.EnterPlayStateDataStruct enterPlayStateData = ((MVLocalPlayerBuilder)MVGameControllerBase.LocalPlayer).EnterPlayStateData;
        enterPlayStateData.selectedSpawnRoleCreator = newSpawnRoleId;
        ((MVLocalPlayerBuilder)MVGameControllerBase.LocalPlayer).EnterPlayStateData = enterPlayStateData;
    }
}
