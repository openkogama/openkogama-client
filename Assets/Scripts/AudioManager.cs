using System;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private GameObject poolTransform;
    private List<Sound> activeSounds;
    private List<Sound> pooledSounds;
    private List<int> soundsToRemove;
    private const int MaxPooledSoundObjects = 128;

    public class Sound
    {
        public GameObject go;
        public AudioSource audio;

        public Sound() { }
    }

    public AudioManager() { }

    private void Awake() { }
    private void Update() { }
    public Sound Play(string name, AudioClip clip, Vector3 position, float volume, SoundRangeDistance range, float pitch = 1f) { return default; }
    public Sound Play(string name, AudioSource audioSource) { return default; }
    public Sound Play(string name, AudioSource audioSource, Vector3 position) { return default; }
    private static float GetMinDistanceFromRange(SoundRangeDistance range) { return default; }
    private static float GetMaxDistanceFromRange(SoundRangeDistance range) { return default; }
}
