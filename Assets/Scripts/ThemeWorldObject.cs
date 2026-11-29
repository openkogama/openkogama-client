using System;
using System.Collections.Generic;

public class ThemeWorldObject : MVWorldObjectClient
{
    public bool SkyboxOverride { get => default; }
    public Dictionary<object, object> SettingsData { get => default; }
    public string Identifier { get => default; }
    public Theme Visualization { get; private set; }

    public ThemeWorldObject(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    public override void Destroy() { }
    public void CommitSettings() { }
    public override void Reset() { }
    public override void OnDataUpdate() { }
}
