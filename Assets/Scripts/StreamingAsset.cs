using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public abstract class StreamingAsset : MonoBehaviour
{
    private static readonly HashSet<UnityWebRequest> cachedAssetBundles;
    private static string assetBundleUrl;
    [HideInInspector]
    [SerializeField]
    protected string url;
    protected UnityAction onAssetSetAction;

    public string Url { get => default; set { } }
    public static string AssetBundleUrl { get => default; }

    protected StreamingAsset() { }
    static StreamingAsset() { }

    protected abstract void OnAssetSet();
    protected abstract void OnDownloadFinished(UnityWebRequest www);
    public static void ClearCache() { }
    private static AssetType UnpackBundle<AssetType>(UnityWebRequest www) where AssetType : UnityEngine.Object { return default; }
    public static AssetType UnpackBundle_Cached<AssetType>(UnityWebRequest www) where AssetType : UnityEngine.Object { return default; }
    protected static AssetType UnpackBundle_NonCached<AssetType>(UnityWebRequest www, MonoBehaviour coroutineHost) where AssetType : UnityEngine.Object { return default; }
    protected static IEnumerator DelayedUnload(UnityWebRequest www) { return default; }
    public static string DBUrlToServerUrl(string url) { return default; }
    protected void Download_Cached(string url, UnityAction onAssetSetAction, WWWRequestPriority requestPriority) { }
    protected void Download_NonCached(string url, UnityAction onAssetSetAction, WWWRequestPriority requestPriority) { }
    protected virtual void OnDestroy() { }
}
