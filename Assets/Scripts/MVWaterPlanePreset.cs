using System;
using System.Collections.Generic;

public class MVWaterPlanePreset : MVWaterPlane
{
    public MVWaterPlanePreset(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
}
