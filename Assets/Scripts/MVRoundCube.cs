using System;
using System.Collections.Generic;

public class MVRoundCube : MVLogicObject
{
    private bool initializedInWorld;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public int DurationInMilliseconds { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }

    public MVRoundCube(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    public override bool IsSingletonObject() { return default; }
    public override void Destroy() { }
    public int GetTimeLeft() { return default; }
    public string MakeTimeIntoText(int time) { return default; }
    private void OnResetWorldDone(object sender, EventArgs e) { }
}
