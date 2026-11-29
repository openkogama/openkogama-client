using System;
using System.Collections.Generic;

public class MVSoundEmitter : MVLogicObject, ILogicWorldObject
{
    private readonly SoundEmitterObject soundEmitterObject;
    private readonly SoundLoader soundLoader;
    private const string DefaultUrl = "AmbientAudio/Nature/kgm_amb_forest.unity3d";
    private const string DataKeyURL = "url";
    private const string DataKeyVolume = "volume";
    private const string DataKeyPitch = "pitch";
    private const string DataKeyLoop = "loop";
    private const string DataKeyRange = "range";
    private const string DataKeyMute = "mute";

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public IInputSignalReceiver InputSignalReceiver { get; private set; }

    public MVSoundEmitter(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    public override void OnDataUpdate() { }
    private void InputStateUpdateCallback(LogicInputState logicInputState, LogicObjectManager logicObjectManager) { }
    public override void Destroy() { }
    public override bool Delete(MVWorldObjectClientManager worldObjectClientManager, ref string errorText) { return default; }
    public void UpdateSound() { }
    private bool ShouldPlay() { return default; }
    private static float GetMinDistanceFromRangeAmbient(SoundRangeDistance range) { return default; }
    private static float GetMaxDistanceFromRangeAmbient(SoundRangeDistance range) { return default; }
}
