using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed unsafe class ScriptsSound
{
    private readonly GameObject host;
    private readonly Dictionary<IntPtr, AudioClip> clips = new Dictionary<IntPtr, AudioClip>();
    private readonly Dictionary<int, AudioSource> voices = new Dictionary<int, AudioSource>();
    private readonly Stack<AudioSource> idle = new Stack<AudioSource>();
    private int next;

    public ScriptsSound(GameObject host)
    {
        this.host = host;
    }

    public int Run(int action, int voice, IntPtr key, float* samples, int count, int channels, int rate, float volume, float pitch, bool loop)
    {
        if (action == 0)
        {
            return Start(key, samples, count, channels, rate, volume, pitch, loop);
        }
        if (action == 4)
        {
            if (clips.TryGetValue(key, out AudioClip clip))
            {
                clips.Remove(key);
                UnityEngine.Object.Destroy(clip);
            }
            return 0;
        }
        if (!voices.TryGetValue(voice, out AudioSource source))
        {
            return 0;
        }
        switch (action)
        {
            case 1:
                source.volume = volume;
                source.pitch = pitch;
                return 1;
            case 2:
                source.Stop();
                source.clip = null;
                voices.Remove(voice);
                idle.Push(source);
                return 1;
            default:
                return source.isPlaying || AudioListener.pause ? 1 : 0;
        }
    }

    private int Start(IntPtr key, float* samples, int count, int channels, int rate, float volume, float pitch, bool loop)
    {
        if (!clips.TryGetValue(key, out AudioClip clip))
        {
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                data[i] = samples[i];
            }
            clip = AudioClip.Create("script", count / channels, channels, rate, false);
            clip.SetData(data, 0);
            clips[key] = clip;
        }
        AudioSource source = idle.Count > 0 ? idle.Pop() : host.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.bypassEffects = true;
        source.bypassListenerEffects = true;
        source.bypassReverbZones = true;
        source.clip = clip;
        source.volume = volume;
        source.pitch = pitch;
        source.loop = loop;
        source.Play();
        voices[++next] = source;
        return next;
    }
}
