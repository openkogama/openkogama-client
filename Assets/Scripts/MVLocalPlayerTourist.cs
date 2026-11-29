using System;
using System.Collections.Generic;
using MV.WorldObject.MetaData;

public class MVLocalPlayerTourist : MVLocalPlayer
{
    public static readonly Dictionary<string, string> Adjectives;
    public static readonly Dictionary<string, string> Nouns;

    public MVLocalPlayerTourist(int actorNumber, int profileID, string regionCode, int planetOwnershipTypeID, List<int> planetPermissionIDs, UserProfileData userProfileData) { }
    static MVLocalPlayerTourist() { }
}
