using System;
using UnityEngine;

public class StreamedFlareToLensFlare : StreamingAsset<Flare, Flare>
{
    [SerializeField]
    private LensFlare lensFlare;

    public StreamedFlareToLensFlare() { }

    protected override void OnAssetSet() { }
    protected void Reset() { }
}
