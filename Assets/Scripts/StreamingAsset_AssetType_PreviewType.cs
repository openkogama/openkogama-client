using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public abstract class StreamingAsset<AssetType, PreviewType> : StreamingAsset
    where AssetType : UnityEngine.Object
    where PreviewType : UnityEngine.Object
{
    [SerializeField]
    [Tooltip("If true, bundle will be cached in memory, and never unloaded. It will also require a unique bundle name. If false, bundle will be destroyed and resources freed on destruction.")]
    protected bool useCache = true;
    [SerializeField]
    [Tooltip("If true, will not download this asset for WebGL")]
    private bool excludeWebGL;
    [SerializeField]
    [Tooltip("Priority of Download Stream")]
    private WWWRequestPriority requestPriority;
    private AssetType asset;

    public AssetType Asset
    {
        get
        {
            return asset;
        }
        set
        {
            asset = value;
            if (onAssetSetAction != null)
            {
                onAssetSetAction();
            }
        }
    }

    protected StreamingAsset()
    {
    }

    protected virtual void Start()
    {
        if (string.IsNullOrEmpty(url))
        {
            Debug.LogError("StreamedAsset is missing a reference.");
        }
        else
        {
            DownloadWhenPossible();
        }
    }

    protected void DownloadWhenPossible()
    {
        if (Urls.StreamingAssetUrlReady())
        {
            Urls.onStreamingAssetsUrlAvailable = (Urls.OnStreamingAssetsUrlAvailable)Delegate.Remove(Urls.onStreamingAssetsUrlAvailable, new Urls.OnStreamingAssetsUrlAvailable(DownloadWhenPossible));
            if (useCache)
            {
                Download_Cached(url, onAssetSetAction, requestPriority);
            }
            else
            {
                Download_NonCached(url, onAssetSetAction, requestPriority);
            }
        }
        else
        {
            Urls.onStreamingAssetsUrlAvailable = (Urls.OnStreamingAssetsUrlAvailable)Delegate.Combine(Urls.onStreamingAssetsUrlAvailable, new Urls.OnStreamingAssetsUrlAvailable(DownloadWhenPossible));
        }
    }

    protected override void OnDownloadFinished(UnityWebRequest www)
    {
        if (www != null && string.IsNullOrEmpty(www.error))
        {
            if (!useCache)
            {
                Asset = StreamingAsset.UnpackBundle_NonCached<AssetType>(www, this);
            }
            else
            {
                Asset = StreamingAsset.UnpackBundle_Cached<AssetType>(www);
            }
        }
    }

    public static implicit operator AssetType(StreamingAsset<AssetType, PreviewType> a)
    {
        return a.asset;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}
