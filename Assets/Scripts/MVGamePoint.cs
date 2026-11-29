using System;
using System.Collections.Generic;

public class MVGamePoint : MVGamePointRewardLogicObject
{
    private GamePointClientState state;
    private bool isVisible;
    private bool canRespawn;
    private int respawnTime;
    private float pickUpTime;
    private const string respawnString = "respawnTime";
    private MVGamePointObject gamePointObject;

    protected override int GamePointRewardAmount { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    public override MVWorldObjectDocumentationType DocumentationType { get => default; }

    public enum GamePointClientState
    {
        Visible = 0,
        PickedUp = 1,
        ReShowing = 2,
        Invisible = 3
    }

    public MVGamePoint(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    private void Create() { }
    public override void Initialize() { }
    public override void Destroy() { }
    private void Enter(object sender, TriggerEventArgs e) { }
    private void SetVisible() { }
    public override void Reset() { }
    private void OnWinningConditionFulfilled(IWinningCondition winningCondition) { }
    private void HandleStandaloneDisabling() { }
    private void Disable() { }
    private void UpdateCanRespawn(Dictionary<object, object> newData) { }
    public override void OnDataUpdate() { }
    public override void PartialUpdateWOData(Dictionary<object, object> woData) { }
    protected override void OnUpdate() { }
}
