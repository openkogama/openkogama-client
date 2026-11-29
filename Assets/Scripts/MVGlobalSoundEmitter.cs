using System;
using System.Collections.Generic;

public class MVGlobalSoundEmitter : MVLogicObject
{
    private SoundEmitterObject soundEmitterObject;
    private SoundLoader soundLoader;
    private const string defaultUrl = "AmbientAudio/Music/slowstones.unity3d";

    protected override bool HasVisualsInPlaymode { get => default; }
    public override MVWorldObjectDocumentationType DocumentationType { get => default; }

    public MVGlobalSoundEmitter(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    public override void OnDataUpdate() { }
    public void UpdateSound() { }
    public override void Destroy() { }
    public override bool Delete(MVWorldObjectClientManager worldObjectClientManager, ref string errorText) { return default; }
    public override bool IsSingletonObject() { return default; }
}
