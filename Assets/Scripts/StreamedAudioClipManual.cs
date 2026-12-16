using System;
using UnityEngine;

public class StreamedAudioClipManual : StreamedAudioClip, StreamedAudioClip.IReceiver
{
    public AudioClip Clip { get; private set; }

    public StreamedAudioClipManual() { }

    [Obsolete("This is not supported in this class.", true)]
    public new void Initialize(IReceiver receiver) { }

    protected override void Start()
    {
        receiver = this;
        base.Start();
    }

    public void OnAudioReceived(AudioClip streamedClip)
    {
        Clip = streamedClip;
    }
}
