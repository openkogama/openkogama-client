using System;
using System.Collections.Generic;

public class MVPointLightPreset : MVPointLight
{
    public MVPointLightPreset(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
}
