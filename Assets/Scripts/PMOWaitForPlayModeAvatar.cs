using System;
using System.Collections.Generic;
using MV.Common;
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

    public override void Enter(PlayModeOnlyStateMachine psm)
    {
        defaultPlayModeSpawnRoleReady = false;
        MVGameControllerBase.LocalPlayer.SpawnRolesManager.OnSpawnRoleActivated += SpawnRolesManagerOnOnSpawnRoleActivated;
        EnterPlayFromObserveSpawnState enterSpawnState = CalculateEnterPlayFromObserveState();
        HandleEnterPlayModeFromObserveSpawn(enterSpawnState);
    }

    private void SpawnRolesManagerOnOnSpawnRoleActivated(int spawnRoleId)
    {
        MVGameControllerBase.LocalPlayer.SpawnRolesManager.OnSpawnRoleActivated -= SpawnRolesManagerOnOnSpawnRoleActivated;
        defaultPlayModeSpawnRoleReady = true;
    }

    public override void Execute(PlayModeOnlyStateMachine psm)
    {
        if (defaultPlayModeSpawnRoleReady)
        {
            psm.Event = PlayModeOnlyEvent.PMOWalkMode;
        }
    }

    public override void Exit(PlayModeOnlyStateMachine psm)
    {
    }

    private EnterPlayFromObserveSpawnState CalculateEnterPlayFromObserveState()
    {
        int selectedSpawnRoleCreator = ((MVLocalPlayerBuilder)MVGameControllerBase.LocalPlayer).EnterPlayStateData.selectedSpawnRoleCreator;
        List<MVWorldObjectClient> worldObjectsByType = MVGameControllerBase.Game.WorldObjectClientManager.GetWorldObjectsByType(WorldObjectType.AvatarSpawnRoleCreator);
        int numSpawnPoint = MVGameControllerBase.Game.TeamManager.NumSpawnPoint;
        bool flag = worldObjectsByType.Count > 0;
        bool flag2 = MVGameControllerBase.Game.TeamManager.TeamCount() > 1;
        bool isTeamValid = MVGameControllerBase.Game.TeamManager.HasTeam(selectedTeam) || !flag2;
        bool isSpawnRoleValid = MVGameControllerBase.Game.WorldObjectClientManager.GetWorldObject(selectedSpawnRoleCreator) != null || !flag;
        if (IsTeamWithoutSpawnRole(flag2, isTeamValid))
        {
            if (IsSelectedSpawnRoleDeleted(isSpawnRoleValid, selectedSpawnRoleCreator))
            {
                isSpawnRoleValid = false;
            }
            else
            {
                flag = false;
                isSpawnRoleValid = true;
            }
            selectedSpawnRoleCreator = -1;
        }
        if (ShouldEnterAsDefaultSpawnRole(isSpawnRoleValid, flag2, numSpawnPoint))
        {
            return EnterPlayFromObserveSpawnState.DefaultSpawnAsSpawnRole;
        }
        if (ShouldEnterAsSelectedSpawnRole(isSpawnRoleValid, flag))
        {
            return EnterPlayFromObserveSpawnState.SpawnAsSelectedSpawnRole;
        }
        return EnterPlayFromObserveSpawnState.SpawnAsDefaultAvatar;
    }

    private bool IsTeamWithoutSpawnRole(bool teamsPresent, bool isTeamValid)
    {
        return teamsPresent && isTeamValid && !MVGameControllerBase.Game.TeamManager.TeamHasSpawnRoles(selectedTeam);
    }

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

    private void HandleEnterPlayModeFromObserveSpawn(EnterPlayFromObserveSpawnState enterSpawnState)
    {
        switch (enterSpawnState)
        {
        case EnterPlayFromObserveSpawnState.DefaultSpawnAsSpawnRole:
            HandleDefaultSpawnAsSpawnRole();
            break;
        case EnterPlayFromObserveSpawnState.SpawnAsDefaultAvatar:
            HandleSpawnAsDefaultPlayModeSpawnRole();
            break;
        case EnterPlayFromObserveSpawnState.SpawnAsSelectedSpawnRole:
            HanldeSpawnAsSelectedSpawnRole();
            break;
        }
    }

    private void HandleDefaultSpawnAsSpawnRole()
    {
        List<MVWorldObjectClient> worldObjectsByType = MVGameControllerBase.Game.WorldObjectClientManager.GetWorldObjectsByType(WorldObjectType.AvatarSpawnRoleCreator);
        int id = worldObjectsByType[0].Id;
        SpawnAsSelectedSpawnRole(id);
    }

    private void HandleSpawnAsDefaultPlayModeSpawnRole()
    {
        SpawnAsDefaultPlayModeSpawnRole();
    }

    private void HanldeSpawnAsSelectedSpawnRole()
    {
        int selectedSpawnRoleCreator = ((MVLocalPlayerBuilder)MVGameControllerBase.LocalPlayer).EnterPlayStateData.selectedSpawnRoleCreator;
        SpawnAsSelectedSpawnRole(selectedSpawnRoleCreator);
    }

    private void SpawnAsSelectedSpawnRole(int spawnRoleId)
    {
        if (CanSpawnAsSelectedSpawnRole(spawnRoleId))
        {
            MVGameControllerBase.Game.LocalPlayer.CreateSpawnRole(spawnRoleId);
            MVLocalPlayerBuilder.EnterPlayStateDataStruct enterPlayStateData = ((MVLocalPlayerBuilder)MVGameControllerBase.LocalPlayer).EnterPlayStateData;
            enterPlayStateData.selectedSpawnRoleCreator = spawnRoleId;
            ((MVLocalPlayerBuilder)MVGameControllerBase.LocalPlayer).EnterPlayStateData = enterPlayStateData;
        }
        else
        {
            SpawnAsDefaultPlayModeSpawnRole();
            MVLocalPlayerBuilder.EnterPlayStateDataStruct enterPlayStateData2 = ((MVLocalPlayerBuilder)MVGameControllerBase.LocalPlayer).EnterPlayStateData;
            enterPlayStateData2.selectedSpawnRoleCreator = MVGameControllerBase.LocalPlayer.DefaultSpawnRoleId;
            ((MVLocalPlayerBuilder)MVGameControllerBase.LocalPlayer).EnterPlayStateData = enterPlayStateData2;
        }
    }

    private void SpawnAsDefaultPlayModeSpawnRole()
    {
        ((MVLocalPlayerBuilder)MVGameControllerBase.LocalPlayer).SetToDefaultPlayModeSpawnRole();
    }

    private bool CanSpawnAsSelectedSpawnRole(int spawnRoleId)
    {
        if (!(MVGameControllerBase.Game.WorldObjectClientManager.GetWorldObject(spawnRoleId) is MVAvatarSpawnRoleCreator))
        {
            return false;
        }
        MVAvatarSpawnRoleCreator mVAvatarSpawnRoleCreator = (MVAvatarSpawnRoleCreator)MVGameControllerBase.Game.WorldObjectClientManager.GetWorldObject(spawnRoleId);
        if (mVAvatarSpawnRoleCreator == null)
        {
            return false;
        }
        GamePassTier gamePassTier = GamePassesManager.PlayerPlanetData.gamePassTier;
        GamePassTier tier = mVAvatarSpawnRoleCreator.Tier;
        if ((int)tier > (int)gamePassTier)
        {
            return false;
        }
        return true;
    }
}
