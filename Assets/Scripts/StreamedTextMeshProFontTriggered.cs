using System;
using UnityEngine;

public class StreamedTextMeshProFontTriggered : StreamedTextMeshProFont
{
    public StreamedTextMeshProFontTriggered() { }

    protected override void Start()
    {
    }

    public void StreamFont(IReceiver receiver, string url)
    {
        if (string.IsNullOrEmpty(url))
        {
            Debug.LogError("StreamedAsset is missing a reference.");
            return;
        }
        base.url = url;
        this.receiver = receiver;
        DownloadWhenPossible();
    }
}
