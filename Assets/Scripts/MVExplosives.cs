using System;
using System.Collections.Generic;
using UnityEngine;

public class MVExplosives : MVLogicObject, ILogicWorldObject
{
    private float damageRadius;
    private float damageValue;
    private float shockwaveAcceleration;
    private GameObject audioGO;
    private AudioLogicCube audioLC;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public IInputSignalReceiver InputSignalReceiver { get; private set; }

    public MVExplosives(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    private void InputStateUpdateCallback(LogicInputState logicInputState, LogicObjectManager logicObjectManager) { }
    public void Explode() { }
}
