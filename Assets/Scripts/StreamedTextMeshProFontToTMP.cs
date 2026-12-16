using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshPro))]
public class StreamedTextMeshProFontToTMP : StreamingAsset<TMP_FontAsset, TMP_FontAsset>
{
    private TextMeshPro target;

    public StreamedTextMeshProFontToTMP() { }

    protected override void Start()
    {
        target = GetComponent<TextMeshPro>();
        base.Start();
    }

    protected override void OnAssetSet()
    {
        target.font = base.Asset;
    }
}
