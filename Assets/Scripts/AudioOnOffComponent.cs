using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioOnOffComponent : MonoBehaviour
{
    public GameObject audioSourcePrefab;
    public bool loop;
    public StartLoop startLoop;
    public AudioClip onClip;
    public float onMinPitch;
    public float onMaxPitch;
    public float onMinVol;
    public float onMaxVol;
    public float fadeSpeed;
    private float fadeNum;
    protected AudioSource onOffAudioSource;

    public AudioOnOffComponent() { }

    private void Awake() { }
    private void Start() { }
    private IEnumerator Fader(float minEndPoint, float maxEndPoint) { return default; }
    public virtual void TurnOn() { }
    public virtual void TurnOff() { }
    protected void PlayClip(AudioSource aS, AudioClip aC, bool loop, float minPitch, float maxPitch, float minVol, float maxVol) { }
}
