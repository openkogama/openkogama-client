using System;
using System.Collections.Generic;
using MV.WorldObject.GamePassSystem.GamePassProgressionDataObject;

public class MVGamePassProgressionDataObject : MVWorldObjectClient
{
    public const string gamePassProgressionDataObjectKey = "gamePassProgressionDataObject";
    public const string gamePassProgressionDataObjectValidationKey = "gamePassProgressionDataObjectValidation";
    public const string gamePassProgressionEnabledKey = "gamePassProgressionEnabled";

    public GamePassProgressionDataObjectShared GamePassProgressionDataObjectShared { get => default; set { } }
    public GamePassProgressionDataObjectSharedValidator GamePassProgressionDataObjectSharedValidator { get => default; }
    public bool EnableProgression { get => default; }

    public MVGamePassProgressionDataObject(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void OnDataUpdate() { }
}
