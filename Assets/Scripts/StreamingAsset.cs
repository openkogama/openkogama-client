using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public abstract class StreamingAsset : MonoBehaviour
{
    private static HashSet<UnityWebRequest> cachedAssetBundles = new HashSet<UnityWebRequest>();
    private static string assetBundleUrl = null;
    [SerializeField]
    [HideInInspector]
    protected string url = "NOT SET";
    protected UnityAction onAssetSetAction;

    public string Url
    {
        get
        {
            return url;
        }
        set
        {
            url = value;
        }
    }

    public static string AssetBundleUrl
    {
        get
        {
            if (assetBundleUrl == null)
            {
                assetBundleUrl = Urls.StreamingAssets + "AssetBundles/";
            }
            return assetBundleUrl;
        }
    }

    protected StreamingAsset() { }
    static StreamingAsset() { }

    protected abstract void OnAssetSet();
    protected abstract void OnDownloadFinished(UnityWebRequest www);

    public static void ClearCache()
    {
        foreach (UnityWebRequest cachedAssetBundle in cachedAssetBundles)
        {
            try
            {
                AssetBundle content = DownloadHandlerAssetBundle.GetContent(cachedAssetBundle);
                content.Unload(unloadAllLoadedObjects: true);
            }
            catch (Exception ex)
            {
                Debug.LogError("StreamingAsset bundle unload failed: " + ex.Message);
            }
        }
        cachedAssetBundles.Clear();
        cachedAssetBundles.TrimExcess();
    }

    private static AssetType UnpackBundle<AssetType>(UnityWebRequest www) where AssetType : UnityEngine.Object
    {
        AssetBundle content = DownloadHandlerAssetBundle.GetContent(www);
        if (content == null)
        {
            Debug.Log("Attempt to extract bundle: " + www.url);
            Debug.LogError("Unable to extract asset bundle from web request.");
            return (AssetType)null;
        }
        AssetType[] array = content.LoadAllAssets<AssetType>();
        if (array.Length == 0)
        {
            Debug.Log("Attempt to extract bundle: " + www.url);
            Debug.LogError("Download failed. Asset is null after assignment. Most likely asset is of incompatible type.");
            return (AssetType)null;
        }
        if (array.Length > 1)
        {
            Debug.LogWarning(www.url + "\nThere are multiple objects in bundle. Only the first asset will be used, and the download will take longer.");
        }
        return array[0];
    }

    public static AssetType UnpackBundle_Cached<AssetType>(UnityWebRequest www) where AssetType : UnityEngine.Object
    {
        string text = www.url;
        AssetType result = UnpackBundle<AssetType>(www);
        cachedAssetBundles.Add(www);
        return result;
    }

    protected static AssetType UnpackBundle_NonCached<AssetType>(UnityWebRequest www, MonoBehaviour coroutineHost) where AssetType : UnityEngine.Object
    {
        AssetType result = UnpackBundle<AssetType>(www);
        coroutineHost.StartCoroutine(DelayedUnload(www));
        return result;
    }

    protected static IEnumerator DelayedUnload(UnityWebRequest www)
    {
        yield return null;
        AssetBundle assetBundle = DownloadHandlerAssetBundle.GetContent(www);
        assetBundle.Unload(unloadAllLoadedObjects: false);
        Resources.UnloadUnusedAssets();
    }

    public static string DBUrlToServerUrl(string url)
    {
        int num = url.LastIndexOf('/');
        string text = url.Substring(0, num);
        string text2 = url.Substring(num, url.Length - num).ToLowerInvariant();
        return text + text2;
    }

    protected void Download_Cached(string url, UnityAction onAssetSetAction, WWWRequestPriority requestPriority)
    {
        this.onAssetSetAction = (UnityAction)Delegate.Combine(this.onAssetSetAction, new UnityAction(OnAssetSet));
        AsyncWWWManager.WWWRequest(new CachedAssetBundleRequest(AssetBundleUrl + url, OnDownloadFinished, requestPriority));
    }

    protected void Download_NonCached(string url, UnityAction onAssetSetAction, WWWRequestPriority requestPriority)
    {
        this.onAssetSetAction = (UnityAction)Delegate.Combine(this.onAssetSetAction, new UnityAction(OnAssetSet));
        AsyncWWWManager.WWWRequest(new AssetBundleRequest(AssetBundleUrl + url, OnDownloadFinished, requestPriority));
    }

    protected virtual void OnDestroy()
    {
        onAssetSetAction = (UnityAction)Delegate.Remove(onAssetSetAction, new UnityAction(OnAssetSet));
        AsyncWWWManager.UnsubscribeWWWRequest(OnDownloadFinished);
    }
}
