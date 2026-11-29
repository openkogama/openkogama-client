using System;
using System.Collections.Generic;

public class MVSpawnPointGreen : MVSpawnPoint
{
    public override MVWorldObjectDocumentationType DocumentationType { get => default; }

    public MVSpawnPointGreen(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) { }
}
