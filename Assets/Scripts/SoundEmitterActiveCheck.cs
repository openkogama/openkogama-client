using System;
using UnityEngine;

public class SoundEmitterActiveCheck : MonoBehaviour
{
    private MVGlobalSoundEmitter globalSoundEmitter;
    private MVSoundEmitter soundEmitter;
    private bool initialized;

    public SoundEmitterActiveCheck() { }

    public void Initialize(MVSoundEmitter SoundEmitter) { }
    public void Initialize(MVGlobalSoundEmitter SoundEmitter) { }
    private void Update() { }
}
