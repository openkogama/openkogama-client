using System;
using System.Collections.Generic;

public class MVSpawnPointYellow : MVSpawnPoint
{
    public override MVWorldObjectDocumentationType DocumentationType { get => default; }

    public MVSpawnPointYellow(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) { }
}
