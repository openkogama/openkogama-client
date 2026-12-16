using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class StreamedTextMeshProFontToTMPUI : StreamingAsset<TMP_FontAsset, TMP_FontAsset>
{
    private TextMeshProUGUI target;

    public StreamedTextMeshProFontToTMPUI() { }

    protected override void Start()
    {
        target = GetComponent<TextMeshProUGUI>();
        base.Start();
    }

    protected override void OnAssetSet()
    {
        target.font = base.Asset;
    }
}
