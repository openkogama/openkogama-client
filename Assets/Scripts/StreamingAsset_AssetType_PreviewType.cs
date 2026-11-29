using System;
using UnityEngine;
using UnityEngine.Networking;

public abstract class StreamingAsset<AssetType, PreviewType> : StreamingAsset
    where AssetType : UnityEngine.Object
    where PreviewType : UnityEngine.Object
{
    [SerializeField]
    [Tooltip("If true, bundle will be cached in memory, and never unloaded. It will also require a unique bundle name. If false, bundle will be destroyed and resources freed on destruction.")]
    protected bool useCache;
    [SerializeField]
    [Tooltip("If true, will not download this asset for WebGL")]
    private bool excludeWebGL;
    [SerializeField]
    [Tooltip("Priority of Download Stream")]
    private WWWRequestPriority requestPriority;
    private AssetType asset;

    public AssetType Asset { get => default; set { } }

    protected StreamingAsset() { }

    protected virtual void Start() { }
    protected void DownloadWhenPossible() { }
    protected override void OnDownloadFinished(UnityWebRequest www) { }
    public static implicit operator AssetType(StreamingAsset<AssetType, PreviewType> a) { return default; }
    protected override void OnDestroy() { }
}
