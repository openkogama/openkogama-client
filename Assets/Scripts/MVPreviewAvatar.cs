using System;
using System.Collections.Generic;
using UnityEngine;

public class MVPreviewAvatar : MVGroup
{
    private int spawnRoleCreatorId;

    public int SpawnRoleCreatorId { set { } }

    public MVPreviewAvatar(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override MVWorldObjectClient Clone(int ownerActorNumber, int cloneGroupId, CloneBookkeeping cloneBookkeeping, Dictionary<int, MVWorldObjectClient> worldObjects, Dictionary<int, RuntimePrototypeCubeModel> prototypes) { return default; }
    public override void Select(Color color) { }
    public override void DeSelect() { }
}
