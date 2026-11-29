using System;
using System.Collections.Generic;

public class TeamEditor : MVLogicObject
{
    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }

    public TeamEditor(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override bool IsSingletonObject() { return default; }
    public override void Initialize() { }
    public override void InitializeInventory() { }
    public override void OnDataUpdate() { }
    private void UpdateTeamNamesFromData() { }
    public override void Destroy() { }
}
