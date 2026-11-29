using System;
using System.Collections.Generic;
using UnityEngine;

public class MVTriggerBox : MVLogicObject, ITriggerBoxEventsHandler
{
    private TriggerBoxEvents triggerBoxEvents;

    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public override Vector3 OutputConnectorOffset { get => default; }

    public MVTriggerBox(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position) { return default; }
    private void triggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e) { }
    private void triggerBoxEvents_TriggerExit(object sender, TriggerEventArgs e) { }
    public void OnEnter(MVPlayer player) { }
    public void OnExit(MVPlayer player) { }
    public void Enter(int instigatorId) { }
    public void Exit() { }
    public override void Destroy() { }
}
