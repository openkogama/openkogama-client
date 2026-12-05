using System;
using UnityEngine;

public class StreamedAudioClip : StreamingAsset<AudioClip, AudioClip>
{
    protected IReceiver receiver;

    public interface IReceiver
    {
        void OnAudioReceived(AudioClip a);
    }

    public StreamedAudioClip() { }

    public void Initialize(IReceiver receiver)
    {
        this.receiver = receiver;
    }

    protected override void OnAssetSet()
    {
        receiver.OnAudioReceived(Asset);
    }
}
