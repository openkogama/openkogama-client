using System;
using System.Collections.Generic;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using MV.WorldObject.SpawnRoles;

public class MVLocalPlayerBuilder : MVLocalPlayerRegistered
{
    private EnterPlayStateDataStruct enterPlayStateData = default;

    public EnterPlayStateDataStruct EnterPlayStateData
    {
        get
        {
            return enterPlayStateData;
        }
        set
        {
            enterPlayStateData = value;
        }
    }

    public int BuildModeSpawnRoleId => spawnRolesMetaData.spawnRolesDefaultTypeWoIDMap[DefaultSpawnRoleType.BuildModeSpawnRole];

    public struct EnterPlayStateDataStruct
    {
        public MVTeam selectedTeam;
        public int selectedSpawnRoleCreator;
        public int previousSpawnRoleId;
    }

    public MVLocalPlayerBuilder(int actorNumber, int profileID, string regionCode, int planetOwnershipTypeID, List<int> planetPermissionIDs, UserProfileData userProfileData) : base(default(int), default(int), default(string), default(int), default(List<int>), default(UserProfileData)) { }

    public void SetToDefaultPlayModeSpawnRole()
    {
        MVGameControllerBase.LocalPlayer.SetActiveSpawnRole(spawnRolesMetaData.spawnRolesDefaultTypeWoIDMap[DefaultSpawnRoleType.DefaultPlayModeSpawnRole]);
    }

    public void SetToBuildModeSpawnRole()
    {
        MVGameControllerBase.LocalPlayer.SetActiveSpawnRole(spawnRolesMetaData.spawnRolesDefaultTypeWoIDMap[DefaultSpawnRoleType.BuildModeSpawnRole]);
    }
}
