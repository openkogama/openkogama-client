using System;
using UnityEngine;

public class StreamedAudioClipToAudioSource : StreamingAsset<AudioClip, AudioClip>
{
    [Header("Dependencies")]
    [SerializeField]
    protected AudioSource audioSource;

    public StreamedAudioClipToAudioSource() { }

    public void Reset() { }
    protected override void OnAssetSet() { }
}
