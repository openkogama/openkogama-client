using System;
using System.Collections.Generic;

public class MVTeleportGroup : MVBlueprintBase
{
    private MVTeleporter teleporter1;
    private MVTeleporter teleporter2;

    public MVTeleporter Teleporter1 { get => default; }
    public MVTeleporter Teleporter2 { get => default; }
    public override MVWorldObjectDocumentationType DocumentationType { get => default; }

    public MVTeleportGroup(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    private MVTeleporter RetrieveTeleporter(Dictionary<object, object> table, string id) { return default; }
    public override void SetWorldObjectToPurchased() { }
    public override void AddPreviewBox() { }
    private void AddPreviewBoxesToTeleporters() { }
}
