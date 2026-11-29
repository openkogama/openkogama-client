using System;
using System.Collections.Generic;
using MV.WorldObject;
using MV.WorldObject.MetaData;

public class MVLocalPlayerBuilder : MVLocalPlayerRegistered
{
    private EnterPlayStateDataStruct enterPlayStateData;

    public EnterPlayStateDataStruct EnterPlayStateData { get => default; set { } }
    public int BuildModeSpawnRoleId { get => default; }

    public struct EnterPlayStateDataStruct
    {
        public MVTeam selectedTeam;
        public int selectedSpawnRoleCreator;
        public int previousSpawnRoleId;
    }

    public MVLocalPlayerBuilder(int actorNumber, int profileID, string regionCode, int planetOwnershipTypeID, List<int> planetPermissionIDs, UserProfileData userProfileData) { }

    public void SetToDefaultPlayModeSpawnRole() { }
    public void SetToBuildModeSpawnRole() { }
}
