using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CustomItemAudioPlayer : MonoBehaviour
{
    [SerializeField]
    private CustomItemAudioClip[] audioClips;
    private AudioSource audioSource;
    private float baseVolume = 0.5f;
    private string[] clipNames;
    private int index;

    public bool IsPlaying { get => default; }
    public float ClipLength { get => default; }

    [Serializable]
    private struct CustomItemAudioClip
    {
        public string clipURL;
        [HideInInspector]
        public StreamedAudioClipManual audioStream;
        public float pitchVariation;
        public bool isLooped;
    }

    public CustomItemAudioPlayer() { }

    public void Initialize(string[] clipNames) { }
    private void SetAudioSourceSettings(int index) { }
    public void PlayClip(int index, bool useAudioManager = true, Vector3 position = default) { }
    public void PlayClipFraction(int index, float length) { }
    public void Stop() { }
    public void SetVolume(float volume) { }
    public void SetPitch(float pitch) { }
    public bool IsClipLooped(int index) { return default; }
}
