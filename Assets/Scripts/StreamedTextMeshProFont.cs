using System;
using TMPro;

public class StreamedTextMeshProFont : StreamingAsset<TMP_FontAsset, TMP_FontAsset>
{
    protected IReceiver receiver;

    public interface IReceiver
    {
        void OnFontReceived(TMP_FontAsset a);
    }

    public StreamedTextMeshProFont() { }

    public virtual void Initialize(IReceiver receiver) { }
    protected override void OnAssetSet() { }
}
