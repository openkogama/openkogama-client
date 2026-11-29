using System;
using System.Collections.Generic;
using MV.WorldObject.MetaData;
using UnityEngine.Networking;

public class MVLocalPlayerRegistered : MVLocalPlayer
{
    public MVLocalPlayerRegistered(int actorNumber, int profileID, string regionCode, int planetOwnershipTypeId, List<int> planetPermissionIDs, UserProfileData userProfileData) : base(default(int), default(int), default(string), default(int), default(List<int>), default(UserProfileData)) { }

    public override void InitializeLeveling(InitialLevelData initialLevelData) { }
    private void OnXPProgressDataChangeRegistered(XPProgressData xpProgress) { }
    private void LevelCallback(UnityWebRequest result) { }
    private void OnLevelChangedLocalReceivedLevelData(int level) { }
    public override void Destroy() { }
}
