using System;
using System.Collections.Generic;

public class MVSpawnPointBlue : MVSpawnPoint
{
    public override MVWorldObjectDocumentationType DocumentationType { get => default; }

    public MVSpawnPointBlue(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }
}
