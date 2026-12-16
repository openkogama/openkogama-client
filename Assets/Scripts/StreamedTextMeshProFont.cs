using System;
using TMPro;
using UnityEngine;

public class StreamedTextMeshProFont : StreamingAsset<TMP_FontAsset, TMP_FontAsset>
{
    protected IReceiver receiver;

    public interface IReceiver
    {
        void OnFontReceived(TMP_FontAsset a);
    }

    public StreamedTextMeshProFont() { }

    public virtual void Initialize(IReceiver receiver)
    {
        this.receiver = receiver;
    }

    protected override void OnAssetSet()
    {
        if (receiver == null)
        {
            Debug.LogError("Reciever is not set for font stream: " + transform.name);
        }
        receiver.OnFontReceived(base.Asset);
    }
}
