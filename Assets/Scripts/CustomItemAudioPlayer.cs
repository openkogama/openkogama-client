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

    public bool IsPlaying => audioSource.isPlaying;
    public float ClipLength => (audioSource.clip != null) ? audioSource.clip.length : 0f;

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

    public void Initialize(string[] clipNames)
    {
        audioSource = GetComponent<AudioSource>();
        baseVolume = audioSource.volume;
        this.clipNames = clipNames;
        for (int i = 0; i < audioClips.Length; i++)
        {
            CustomItemAudioClip customItemAudioClip = audioClips[i];
            if (!string.IsNullOrEmpty(customItemAudioClip.clipURL))
            {
                GameObject gameObject = new GameObject(clipNames[i] + "AuidoClipStream");
                gameObject.transform.parent = transform;
                customItemAudioClip.audioStream = gameObject.AddComponent<StreamedAudioClipManual>();
                customItemAudioClip.audioStream.Url = customItemAudioClip.clipURL;
                audioClips[i] = customItemAudioClip;
            }
        }
    }

    private void SetAudioSourceSettings(int index)
    {
        CustomItemAudioClip customItemAudioClip = audioClips[index];
        audioSource.loop = customItemAudioClip.isLooped;
        if (this.index != index)
        {
            this.index = index;
            audioSource.clip = customItemAudioClip.audioStream.Clip;
        }
        audioSource.pitch = ((customItemAudioClip.pitchVariation == 0f) ? 1f : UnityEngine.Random.Range(1f - customItemAudioClip.pitchVariation, 1f + customItemAudioClip.pitchVariation));
    }

    public void PlayClip(int index, bool useAudioManager = true, Vector3 position = default)
    {
        if (audioSource != null && index >= 0 && index < audioClips.Length)
        {
            SetAudioSourceSettings(index);
            if (useAudioManager && !audioSource.loop)
            {
                Vector3 position2 = ((position == Vector3.zero) ? transform.position : position);
                MVGameControllerBase.AudioManager.Play(clipNames[index], audioSource, position2);
            }
            else
            {
                audioSource.Play();
            }
        }
    }

    public void PlayClipFraction(int index, float length)
    {
        if (audioSource != null && index >= 0 && index < audioClips.Length)
        {
            SetAudioSourceSettings(index);
            double dspTime = AudioSettings.dspTime;
            audioSource.loop = false;
            audioSource.PlayScheduled(dspTime);
            audioSource.SetScheduledEndTime(dspTime + (double)length);
        }
    }

    public void Stop()
    {
        audioSource.Stop();
    }

    public void SetVolume(float volume)
    {
        audioSource.volume = volume * baseVolume;
    }

    public void SetPitch(float pitch)
    {
        audioSource.pitch = pitch;
    }

    public bool IsClipLooped(int index)
    {
        return audioClips[index].isLooped;
    }
}
