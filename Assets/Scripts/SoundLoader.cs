using System;
using UnityEngine;
using UnityEngine.Networking;

public class SoundLoader
{
    private string currentUrl;
    private string url;
    private AudioSource audioSource;
    public UpdateSoundCallback callback;

    public AudioSource AudioSource { get => default; set { } }
    public string Url { set { } }

    public delegate void UpdateSoundCallback();

    public SoundLoader() { }

    public void LoadSound() { }
    public void Download(string soundUrl) { }
    private void OnDownloadFinished(UnityWebRequest www) { }
    public void Destroy() { }
    private void UpdateSound(AudioClip clip) { }
    public void StopAndDestroySound() { }
}
